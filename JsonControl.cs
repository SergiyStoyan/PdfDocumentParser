using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using Newtonsoft.Json.Linq;

namespace Cliver.PdfDocumentParser
{
    public partial class JsonControl : UserControl
    {
        public event EventHandler ValueChanged;

        private readonly ToolStripButton btnMarkOverride;
        private readonly ToolStripButton btnResetOverride;
        private readonly ToolStripButton btnPasteFromClipboard;
        private readonly ToolStripButton btnCopyToClipboard;
        private readonly ToolStripButton btnMarkSingularity;
        private readonly ToolStripMenuItem menuMarkOverride;
        private readonly ToolStripMenuItem menuResetOverride;
        private readonly ToolStripMenuItem menuPasteFromClipboard;
        private readonly ToolStripMenuItem menuCopyToClipboard;

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int CommentBarHeight
        {
            set
            {
                if (value <= 0)
                {
                    propertyGrid.HelpVisible = false;//hide the DocComment
                    field = 0;
                    return;
                }
                foreach (Control ctrl in propertyGrid.Controls)
                {
                    if (ctrl.GetType().Name == "DocComment")
                    {
                        ctrl.Height = value;
                        field = value;
                        return;
                    }
                }
            }
            get
            {
                return field;
            }
        }

        public JsonControl()
        {
            InitializeComponent();

            // 1. Create the toolbar buttons
            btnMarkOverride = new ToolStripButton("Override")
            {
                DisplayStyle = ToolStripItemDisplayStyle.Text,
                ToolTipText = "Pin the current inherited value as an explicit override in this scope."
            };
            btnResetOverride = new ToolStripButton("Reset")
            {
                DisplayStyle = ToolStripItemDisplayStyle.Text,
                ToolTipText = "Remove override and revert to the inherited parent value."
            };
            btnMarkSingularity = new ToolStripButton("Singularity")
            {
                DisplayStyle = ToolStripItemDisplayStyle.Text,
                ToolTipText = "Pin only singulare values as an explicit override in this scope."
            };
            btnCopyToClipboard = new ToolStripButton("Copy")
            {
                DisplayStyle = ToolStripItemDisplayStyle.Text,
                ToolTipText = "Copy the current value to clipboard."
            };
            btnPasteFromClipboard = new ToolStripButton("Paste")
            {
                DisplayStyle = ToolStripItemDisplayStyle.Text,
                ToolTipText = "Replace the current value with the clipboard content."
            };

            btnMarkOverride.Click += (s, e) => markSelectedAsOverride();
            btnResetOverride.Click += (s, e) => resetSelectedOverride();
            btnCopyToClipboard.Click += (s, e) => copySelectedToCliboard();
            btnPasteFromClipboard.Click += (s, e) => replaceSelectedFromCliboard();
            btnMarkSingularity.Click += (s, e) => markSingularityOnly();

            // 2. Find PropertyGrid's internal ToolStrip and add the buttons directly into it
            var internalToolbar = propertyGrid.Controls.OfType<ToolStrip>().FirstOrDefault();
            if (internalToolbar != null)
            {
                internalToolbar.Items.Add(new ToolStripSeparator());
                internalToolbar.Items.Add(btnMarkOverride);
                internalToolbar.Items.Add(btnResetOverride);
                internalToolbar.Items.Add(btnCopyToClipboard);
                internalToolbar.Items.Add(btnPasteFromClipboard);
                internalToolbar.Items.Add(btnMarkSingularity);
            }

            // 3. Also attach a right-click ContextMenuStrip directly on the PropertyGrid rows
            var contextMenu = new ContextMenuStrip();
            menuMarkOverride = new ToolStripMenuItem("Mark as Override", null, (s, e) => markSelectedAsOverride());
            menuResetOverride = new ToolStripMenuItem("Reset to Inherited", null, (s, e) => resetSelectedOverride());
            menuCopyToClipboard = new ToolStripMenuItem("Copy", null, (s, e) => copySelectedToCliboard());
            menuPasteFromClipboard = new ToolStripMenuItem("Replace from Clipboard", null, (s, e) => replaceSelectedFromCliboard());
            contextMenu.Items.Add(menuMarkOverride);
            contextMenu.Items.Add(menuResetOverride);
            contextMenu.Items.Add(menuCopyToClipboard);
            contextMenu.Items.Add(menuPasteFromClipboard);
            propertyGrid.ContextMenuStrip = contextMenu;

            // 4. Keep toolbar & context menu state synced with the currently selected node
            propertyGrid.SelectedGridItemChanged += (s, e) => updateToolbarState();
            propertyGrid.PropertyValueChanged += (s, e) =>
            {
                updateToolbarState();
                ValueChanged?.Invoke(this, EventArgs.Empty);
            };

            updateToolbarState();
        }

        public T GetUpdated<T>(T @object)
        {
            return JsonRoutines.GetUpdated(@object, rootMergedBaseline);
        }

        public enum ValueMode
        {
            Complete,
            MarkedLeaf,
            LeafSingularity
        }

        //public JObject GetCompleteValue()
        //{
        //    return JsonRoutines.GetCombined((propertyGrid.SelectedObject as DynamicJObjectDescriptor)?.CurrentScope, rootMergedBaseline);
        //}

        public JObject GetValue(ValueMode valueMode)
        {
            switch (valueMode)
            {
                case ValueMode.Complete:
                    return JsonRoutines.GetCombined((propertyGrid.SelectedObject as DynamicJObjectDescriptor)?.CurrentScope, rootMergedBaseline);
                case ValueMode.MarkedLeaf:
                    return (JObject)(propertyGrid.SelectedObject as DynamicJObjectDescriptor)?.CurrentScope.DeepClone();
                case ValueMode.LeafSingularity:
                    return JsonRoutines.GetSingularity((propertyGrid.SelectedObject as DynamicJObjectDescriptor)?.CurrentScope, rootMergedBaseline);
                default:
                    throw new Exception($"Unknown option: {valueMode.ToString()}");
            }
        }

        /// <summary>
        /// Loads a leaf scope object for editing, layered over any number of parent scopes.
        /// </summary>
        /// <param name="scopeValues">(!)must be ordered from leaf to root. They can be a mix of JObjects and strongly-typed objects.</param>
        public void SetValue(params object[] scopeValues)
        {
            SetValue(scopeValues.Select(a => a is JObject j ? j : JObject.FromObject(a)).ToArray());
        }

        /// <summary>
        /// Loads a leaf scope JObject for editing, layered over any number of parent scopes.
        /// </summary>
        /// <param name="scopeValues">(!)must be ordered from leaf to root</param>
        public void SetValue(params JObject[] scopeValues)
        {
            if (scopeValues == null || scopeValues.Length < 1)
                scopeValues = [new JObject()];
            JObject leafScopeValue = (JObject)scopeValues[0]?.DeepClone();
            if (leafScopeValue == null)
                leafScopeValue = new JObject();
            IEnumerable<JObject> parentScopeValues = scopeValues.Length > 1 ? scopeValues.CopyRanges((1, scopeValues.Length - 1)) : [];
            rootMergedBaseline = JsonRoutines.GetCombined(parentScopeValues);
            propertyGrid.SelectedObject = new DynamicJObjectDescriptor(leafScopeValue, rootMergedBaseline);
            propertyGrid.ExpandAllGridItems();
            updateToolbarState();
            ValueChanged?.Invoke(this, EventArgs.Empty);
        }
        JObject rootMergedBaseline;

        void markSingularityOnly()
        {
            var l = GetValue(ValueMode.LeafSingularity);
            SetValue(l, rootMergedBaseline);
        }

        void copySelectedToCliboard()
        {
            object o;
            GridItem item = propertyGrid.SelectedGridItem;
            //if (item == null)
            //    o = GetCompleteValue();
            //else
            o = getNodeCompleteValue(item);
            if (o != null)
                Clipboard.SetText(o.ToString());
        }

        void replaceSelectedFromCliboard()
        {
            try
            {
                var t = Clipboard.GetText();
                JToken newValue = JToken.Parse(t);
                newValue = JsonRoutines.GetSingularity(newValue, rootMergedBaseline);
                GridItem item = propertyGrid.SelectedGridItem;
                //if (item == null)
                //    SetScopedValue(newValue, rootMergedBaseline);
                //else
                replaceNodeValue(item, newValue, true);
            }
            catch (Exception e)
            {
                Message.Error2(e);
            }
        }

        JToken getNodeCompleteValue(GridItem item)
        {
            if (propertyGrid.SelectedObject is not DynamicJObjectDescriptor rootDescriptor)
                return null;

            // Case 1: Root node is selected (or no specific row is focused) -> returns JObject
            if (item == null || item.GridItemType == GridItemType.Root)
                return JsonRoutines.GetCombined(rootDescriptor.CurrentScope, rootDescriptor.Baseline);

            // Case 2: Nested dictionary branch row is selected -> returns JObject
            if (item.Value is DynamicJObjectDescriptor branchDescriptor)
                return JsonRoutines.GetCombined(branchDescriptor.CurrentScope, branchDescriptor.Baseline);

            // Case 3: Primitive leaf property is selected -> returns JValue
            if (item.PropertyDescriptor is ScopedJPropertyDescriptor leafPropDesc && !leafPropDesc.IsReadOnly)
                return leafPropDesc.EffectiveToken?.DeepClone() ?? JValue.CreateNull();

            return null;
        }

        void replaceNodeValue(GridItem item, JToken newValue, bool overrideSingularityOnly)
        {
            if (propertyGrid.SelectedObject is not DynamicJObjectDescriptor rootDescriptor)
                return;

            // Case 1: Root node is selected (or nothing specific is focused) -> expects JObject or null
            if (item == null || item.GridItemType == GridItemType.Root)
            {
                if (newValue != null && newValue is not JObject)
                    throw new Exception("A primitive value was passed for the root object.");

                if (overrideSingularityOnly && item.Value is DynamicJObjectDescriptor branchDescriptor)
                    newValue = JsonRoutines.GetSingularity(newValue, rootMergedBaseline);
                SetValue(newValue, rootMergedBaseline);
                //ValueChanged?.Invoke(this, EventArgs.Empty);
                return;
            }

            // Case 2: Nested dictionary branch row is selected -> expects JObject or null
            if (item.Value is DynamicJObjectDescriptor && item.PropertyDescriptor is ScopedJPropertyDescriptor branchPropDesc)
            {
                if (newValue != null && newValue is not JObject)
                    throw new Exception("A primitive value was passed for a dictionary branch.");

                if (overrideSingularityOnly && item.Value is DynamicJObjectDescriptor branchDescriptor)
                    newValue = JsonRoutines.GetSingularity(newValue, branchDescriptor.Baseline);
                var parentDescriptor = (item.Parent?.Value as DynamicJObjectDescriptor) ?? rootDescriptor;
                parentDescriptor.ReplaceBranch(branchPropDesc.Name, (JObject)newValue);
                bool wasExpanded = item.Expanded;
                propertyGrid.Refresh();
                if (wasExpanded)
                {
                    item.Expanded = false;
                    item.Expanded = true;
                }
                updateToolbarState();
                ValueChanged?.Invoke(this, EventArgs.Empty);
                return;
            }

            // Case 3: Primitive leaf property is selected -> expects a primitive value or JValue
            if (item.PropertyDescriptor is ScopedJPropertyDescriptor leafPropDesc && !leafPropDesc.IsReadOnly)
            {
                if (newValue is JObject)
                    throw new Exception("A JObject was passed for a primitive leaf node.");

                // Unwrap JValue if a JToken primitive was passed directly
                object rawValue = newValue is JValue jVal ? jVal.Value : newValue;
                object owner = item.Parent?.Value ?? rootDescriptor;

                leafPropDesc.SetValue(owner, rawValue);
                propertyGrid.Refresh();
                updateToolbarState();
                ValueChanged?.Invoke(this, EventArgs.Empty);
            }
        }

        /// <summary>
        /// Marks the selected leaf property OR all properties inside a selected branch as overridden.
        /// </summary>
        void markSelectedAsOverride()
        {
            GridItem item = propertyGrid.SelectedGridItem;
            if (item == null) return;

            // Case 1: Branch node (a nested JObject or the Root GridItem)
            if (tryGetBranchDescriptor(item, out var branchDescriptor))
            {
                branchDescriptor.MarkAllAsOverride();
                propertyGrid.Refresh();
                updateToolbarState();
                ValueChanged?.Invoke(this, EventArgs.Empty);
                return;
            }

            // Case 2: Leaf property
            if (item.PropertyDescriptor is ScopedJPropertyDescriptor propDesc && !propDesc.IsReadOnly)
            {
                object owner = item.Parent?.Value ?? propertyGrid.SelectedObject;
                if (!propDesc.CanResetValue(owner))
                {
                    object currentValue = propDesc.GetValue(owner);
                    propDesc.SetValue(owner, currentValue);
                    propertyGrid.Refresh();
                    updateToolbarState();
                    ValueChanged?.Invoke(this, EventArgs.Empty);
                }
            }
        }

        /// <summary>
        /// Resets the selected leaf property OR all overrides inside a selected branch.
        /// </summary>
        void resetSelectedOverride()
        {
            if (rootMergedBaseline?.HasValues != true)
                return;
            GridItem item = propertyGrid.SelectedGridItem;
            if (item == null)
                return;

            // Case 1: Branch node (a nested JObject or the Root GridItem)
            if (tryGetBranchDescriptor(item, out var branchDescriptor))
            {
                branchDescriptor.ResetAllOverrides();
                propertyGrid.Refresh();
                updateToolbarState();
                ValueChanged?.Invoke(this, EventArgs.Empty);
                return;
            }

            // Case 2: Leaf property
            object owner = item.Parent?.Value ?? propertyGrid.SelectedObject;
            if (item.PropertyDescriptor != null && item.PropertyDescriptor.CanResetValue(owner))
            {
                propertyGrid.ResetSelectedProperty();
                updateToolbarState();
                ValueChanged?.Invoke(this, EventArgs.Empty);
            }
        }

        private void updateToolbarState()
        {
            GridItem item = propertyGrid.SelectedGridItem;
            bool canMark = false;
            bool canReset = false;

            if (item != null)
            {
                // Check if a branch node (nested dictionary or root) is selected
                if (tryGetBranchDescriptor(item, out var branchDescriptor))
                {
                    canMark = branchDescriptor.HasAnyInherited();
                    canReset = branchDescriptor.HasAnyOverridden();
                }
                // Otherwise check if a leaf property is selected
                else if (item.PropertyDescriptor is ScopedJPropertyDescriptor propDesc && !propDesc.IsReadOnly)
                {
                    object owner = item.Parent?.Value ?? propertyGrid.SelectedObject;
                    bool isOverridden = propDesc.CanResetValue(owner);
                    canMark = !isOverridden;
                    canReset = isOverridden;
                }
            }

            btnMarkOverride.Enabled = menuMarkOverride.Enabled = canMark;
            btnResetOverride.Enabled = menuResetOverride.Enabled = canReset;
            btnPasteFromClipboard.Enabled = menuPasteFromClipboard.Enabled = !string.IsNullOrWhiteSpace(Clipboard.GetText());
        }

        /// <summary>
        /// Helper to extract DynamicJObjectDescriptor when a branch row or the root row is selected.
        /// </summary>
        private bool tryGetBranchDescriptor(GridItem item, out DynamicJObjectDescriptor descriptor)
        {
            if (item.Value is DynamicJObjectDescriptor desc)
            {
                descriptor = desc;
                return true;
            }

            if (item.GridItemType == GridItemType.Root && propertyGrid.SelectedObject is DynamicJObjectDescriptor rootDesc)
            {
                descriptor = rootDesc;
                return true;
            }

            descriptor = null;
            return false;
        }
    }

    // ============================================================================
    // Dynamic PropertyGrid Descriptors with Recursive Branch Support
    // ============================================================================

    public class DynamicJObjectDescriptor : CustomTypeDescriptor
    {
        public JObject CurrentScope { get; }
        public JObject Baseline { get; }
        private readonly Action _onAttach;
        private readonly Action _onCleanup;

        public DynamicJObjectDescriptor(
            JObject currentScope,
            JObject baseline,
            Action onAttach = null,
            Action onCleanup = null)
        {
            CurrentScope = currentScope ?? throw new ArgumentNullException(nameof(currentScope));
            Baseline = baseline ?? new JObject();
            _onAttach = onAttach;
            _onCleanup = onCleanup;
        }

        public void ReplaceBranch(string key, JObject newValue)
        {
            if (newValue == null || !newValue.HasValues)
            {
                CurrentScope.Remove(key);
                _onCleanup?.Invoke();
            }
            else
            {
                _onAttach?.Invoke();
                CurrentScope[key] = (JObject)newValue.DeepClone();
            }
        }

        public override PropertyDescriptorCollection GetProperties()
        {
            var props = new List<PropertyDescriptor>();

            var allKeys = Baseline.Properties().Select(p => p.Name)
                .Union(CurrentScope.Properties().Select(p => p.Name));

            foreach (string key in allKeys)
            {
                props.Add(new ScopedJPropertyDescriptor(CurrentScope, Baseline, key, _onAttach, _onCleanup));
            }

            return new PropertyDescriptorCollection(props.ToArray());
        }

        /// <summary>
        /// Recursively marks every leaf property under this branch as overridden.
        /// </summary>
        public void MarkAllAsOverride()
        {
            foreach (ScopedJPropertyDescriptor prop in GetProperties())
            {
                if (prop.IsReadOnly)
                {
                    // Recurse into nested dictionary
                    if (prop.GetValue(this) is DynamicJObjectDescriptor childDesc)
                    {
                        childDesc.MarkAllAsOverride();
                    }
                }
                else if (!prop.CanResetValue(this))
                {
                    prop.SetValue(this, prop.GetValue(this));
                }
            }
        }

        /// <summary>
        /// Recursively removes every override under this branch and cleans up empty JObjects.
        /// </summary>
        public void ResetAllOverrides()
        {
            foreach (ScopedJPropertyDescriptor prop in GetProperties())
            {
                if (prop.IsReadOnly)
                {
                    if (prop.GetValue(this) is DynamicJObjectDescriptor childDesc)
                    {
                        childDesc.ResetAllOverrides();
                    }
                }
                else if (prop.CanResetValue(this))
                {
                    prop.ResetValue(this);
                }
            }
        }

        /// <summary>
        /// Returns true if at least one leaf under this branch is currently inherited (not overridden).
        /// </summary>
        public bool HasAnyInherited()
        {
            foreach (ScopedJPropertyDescriptor prop in GetProperties())
            {
                if (prop.IsReadOnly)
                {
                    if (prop.GetValue(this) is DynamicJObjectDescriptor childDesc && childDesc.HasAnyInherited())
                        return true;
                }
                else if (!prop.CanResetValue(this))
                {
                    return true;
                }
            }
            return false;
        }

        /// <summary>
        /// Returns true if at least one leaf under this branch is currently overridden.
        /// </summary>
        public bool HasAnyOverridden()
        {
            foreach (ScopedJPropertyDescriptor prop in GetProperties())
            {
                if (prop.IsReadOnly)
                {
                    if (prop.GetValue(this) is DynamicJObjectDescriptor childDesc && childDesc.HasAnyOverridden())
                        return true;
                }
                else if (prop.CanResetValue(this))
                {
                    return true;
                }
            }
            return false;
        }

        public override PropertyDescriptorCollection GetProperties(Attribute[] attributes) => GetProperties();
        public override object GetPropertyOwner(PropertyDescriptor pd) => this;

        public override bool Equals(object obj) =>
            obj is DynamicJObjectDescriptor other &&
            ReferenceEquals(CurrentScope, other.CurrentScope) &&
            ReferenceEquals(Baseline, other.Baseline);

        public override int GetHashCode() => HashCode.Combine(CurrentScope, Baseline);

        public override string ToString()
        {
            if (!HasAnyOverridden()) return "{ Inherited }";
            if (!HasAnyInherited()) return "{ Overridden }";
            return "{ Partially Overridden }";
        }
    }

    public class ScopedJPropertyDescriptor : PropertyDescriptor
    {
        private readonly JObject _currentScope;
        private readonly JObject _baseline;
        private readonly string _key;
        private readonly Action _onAttach;
        private readonly Action _onCleanup;

        public ScopedJPropertyDescriptor(
            JObject currentScope,
            JObject baseline,
            string key,
            Action onAttach,
            Action onCleanup) : base(key, null)
        {
            _currentScope = currentScope;
            _baseline = baseline;
            _key = key;
            _onAttach = onAttach;
            _onCleanup = onCleanup;
        }

        public JToken EffectiveToken => _currentScope[_key] ?? _baseline[_key];
        private bool IsNestedObject => EffectiveToken is JObject;

        public override Type PropertyType
        {
            get
            {
                var token = EffectiveToken;
                if (token is JObject) return typeof(DynamicJObjectDescriptor);

                return token?.Type switch
                {
                    JTokenType.Boolean => typeof(bool),
                    JTokenType.Integer => typeof(long),
                    JTokenType.Float => typeof(decimal),
                    _ => typeof(string)
                };
            }
        }

        public override object GetValue(object component)
        {
            var token = EffectiveToken;
            if (token is JObject)
            {
                var childCurrent = _currentScope[_key] as JObject ?? new JObject();
                var childBaseline = _baseline[_key] as JObject ?? new JObject();

                Action attachChild = () =>
                {
                    if (_currentScope[_key] == null)
                        _currentScope[_key] = childCurrent;
                    _onAttach?.Invoke();
                };

                Action cleanupChild = () =>
                {
                    if (!childCurrent.HasValues)
                        _currentScope.Remove(_key);
                    _onCleanup?.Invoke();
                };

                return new DynamicJObjectDescriptor(childCurrent, childBaseline, attachChild, cleanupChild);
            }

            return token?.Type switch
            {
                JTokenType.Boolean => token.Value<bool>(),
                JTokenType.Integer => token.Value<long>(),
                // Convert via float string ("0.3") -> decimal (0.3m) to strip 32-bit float noise
                JTokenType.Float => decimal.Parse(
                    token.Value<float>().ToString("G7", CultureInfo.InvariantCulture),
                    CultureInfo.InvariantCulture),
                _ => token?.ToString() ?? string.Empty
            };
        }

        public override void SetValue(object component, object value)
        {
            if (IsNestedObject) return;

            _onAttach?.Invoke();

            if (_currentScope[_key] is JValue existingVal)
            {
                existingVal.Value = value;
            }
            else
            {
                _currentScope[_key] = value != null ? new JValue(value) : JValue.CreateNull();
            }

            OnValueChanged(component, EventArgs.Empty);
        }

        public override bool ShouldSerializeValue(object component) =>
            !IsNestedObject && _currentScope.ContainsKey(_key);

        public override bool CanResetValue(object component) =>
            !IsNestedObject && _currentScope.ContainsKey(_key);

        public override void ResetValue(object component)
        {
            _currentScope.Remove(_key);
            _onCleanup?.Invoke();
            OnValueChanged(component, EventArgs.Empty);
        }

        public override TypeConverter Converter =>
            IsNestedObject ? new ExpandableObjectConverter() : base.Converter;

        public override bool IsReadOnly => IsNestedObject;
        public override Type ComponentType => typeof(DynamicJObjectDescriptor);
    }
}