//********************************************************************************************
//Author: Sergiy Stoyan
//        s.y.stoyan@gmail.com, sergiy.stoyan@outlook.com, stoyan@cliversoft.com
//        http://www.cliversoft.com
//********************************************************************************************
using ScintillaNET;
using System;
using System.ComponentModel;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Classification;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Text;

namespace Cliver
{
    public class CodeEditor : ScintillaNET.Scintilla
    {
        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                syntaxHighlighter?.Dispose();
                syntaxHighlighter = null;
            }
            base.Dispose(disposing);
        }

        public CodeEditor() : base()
        {
            //VisibleChanged += delegate (object? sender, EventArgs e)
            //{
            //    if (hasBeenShown || !this.Visible)
            //        return;
            //    hasBeenShown = true;

            syntaxHighlighter = new RoslynScintillaSyntaxHighlighter(this);

            Margins[0].Type = MarginType.Number;
            Margins[0].Width = 35;

            errorIndicatorId = CreateIndicator(foreColor: Color.Red, style: IndicatorStyle.Squiggle);

            MouseDwellTime = 400;
            DwellStart += (s, e) =>
            {
                if (e.Position < 0)
                    return;

                // Find any mark covering the hovered character position
                foreach (var marks in indicatorIds2Mark.Values)
                    foreach (var m in marks.Where(a => a.Message != null && e.Position >= a.Offset && e.Position < a.Offset + a.Length))
                        CallTipShow(e.Position, m.Message);
            };
            DwellEnd += (s, e) => CallTipCancel();
            //};
        }
        //private bool hasBeenShown;
        private RoslynScintillaSyntaxHighlighter syntaxHighlighter;

        public Indicator GetIndicator(int indicatorId)
        {
            return Indicators[indicatorId];
        }

        public int CreateIndicator(IndicatorStyle? style = null, Color? foreColor = null, int? alpha = null, int? outlineAlpha = null, bool? under = null)
        {
            int indicatorId = lastIndicatorId++;
            if (style != null)
                Indicators[indicatorId].Style = style.Value;
            if (foreColor != null)
                Indicators[indicatorId].ForeColor = foreColor.Value;
            if (alpha != null)
                Indicators[indicatorId].Alpha = alpha.Value;
            if (outlineAlpha != null)
                Indicators[indicatorId].OutlineAlpha = outlineAlpha.Value;
            if (under != null)
                Indicators[indicatorId].Under = under.Value;
            return indicatorId;
        }
        int lastIndicatorId = 8;// Slots 0-7 are sometimes used by lexers; 8+ are safe for user highlights
        int errorIndicatorId;
        public record Mark(int Offset, int Length, string Message);
        public readonly Dictionary<int, List<Mark>> indicatorIds2Mark = new();
        //public readonly Dictionary<Indicator, EventHandler<DwellEventArgs>> indicators2Handler = new();

        public void ClearErrors()
        {
            ClearMarks(errorIndicatorId);
        }

        public void AddError(int offset, int length, string message)
        {
            tuneErrorRange(ref offset, ref length);
            AddMark(errorIndicatorId, offset, length, message);
        }

        public void ClearMarks(params int[] indicatorIds)
        {
            foreach (var iid in indicatorIds)
            {
                if (indicatorIds2Mark.TryGetValue(iid, out var marks))
                    marks?.Clear();
                IndicatorCurrent = iid;
                IndicatorClearRange(0, TextLength);
            }
        }

        public void AddMark(int indicatorId, int offset, int length, string message = null)
        {
            if (!indicatorIds2Mark.TryGetValue(indicatorId, out var marks))
            {
                marks = new List<Mark>();
                indicatorIds2Mark[indicatorId] = marks;
            }
            marks.Add(new Mark(offset, length, message));
            IndicatorCurrent = indicatorId;
            IndicatorFillRange(offset, length);
        }

        void tuneErrorRange(ref int offset, ref int length)
        {
            int textLen = TextLength;
            if (textLen == 0) 
                return;
            // Clamp offset within valid bounds
            offset = Math.Clamp(offset, 0, textLen - 1);
            length = Math.Max(1, length);//for errors like: ; expected
            // If the target range starts on a newline (\r or \n), step back onto the preceding visible character
            while (offset > 0 && (GetCharAt(offset) == '\r' || GetCharAt(offset) == '\n'))
                offset--;
            // Prevent the indicator from spilling across line breaks onto \r or \n
            int maxLengthOnLine = 0;
            while (offset + maxLengthOnLine < textLen &&
                   maxLengthOnLine < length &&
                   GetCharAt(offset + maxLengthOnLine) != '\r' &&
                   GetCharAt(offset + maxLengthOnLine) != '\n')
                maxLengthOnLine++;
            length = Math.Max(1, maxLengthOnLine);
        }
    }

    public class RoslynScintillaSyntaxHighlighter : IDisposable
    {
        private readonly Scintilla _editor;
        private readonly AdhocWorkspace _workspace;
        private DocumentId _documentId;
        private CancellationTokenSource? _cts;

        // Custom Scintilla style indices (0-31 are safe, avoiding 32-39 reserved by Scintilla)
        private const int StyleDefault = 0;
        private const int StyleKeyword = 1;
        private const int StyleType = 2;       // Classes, Structs, Interfaces, Enums, Delegates
        private const int StyleString = 3;
        private const int StyleComment = 4;
        private const int StyleNumber = 5;
        private const int StyleMethod = 6;
        private const int StyleLocalOrParam = 7;

        public RoslynScintillaSyntaxHighlighter(Scintilla editor)
        {
            _editor = editor;
            _workspace = new AdhocWorkspace();

            InitializeStyles();
            InitializeWorkspace();

            // Trigger Roslyn classification whenever Scintilla requests styling
            _editor.StyleNeeded += OnStyleNeeded;
            // Also trigger on TextChanged so programmatic assignments (editor.Text = "...") always colorize
            _editor.TextChanged += (s, e) => HighlightAll();
        }

        // Call this manually after setting editor.Text if needed
        public void HighlightAll()
        {
            OnStyleNeeded(_editor, new StyleNeededEventArgs(_editor, _editor.TextLength));
        }

        private void InitializeStyles()
        {
            _editor.StyleResetDefault();
            _editor.Styles[Style.Default].Font = "Consolas";
            _editor.Styles[Style.Default].Size = 10;
            _editor.StyleClearAll();

            // Setting LexerName to null activates Scintilla's manual container mode (SCLEX_CONTAINER)
            _editor.LexerName = null;

            // Visual Studio Light Theme Palette
            _editor.Styles[StyleDefault].ForeColor = Color.Black;
            _editor.Styles[StyleKeyword].ForeColor = Color.Blue;
            _editor.Styles[StyleType].ForeColor = Color.FromArgb(43, 145, 175);      // Teal (Custom & built-in types)
            _editor.Styles[StyleString].ForeColor = Color.FromArgb(163, 21, 21);      // Dark Red
            _editor.Styles[StyleComment].ForeColor = Color.FromArgb(0, 128, 0);       // Green
            _editor.Styles[StyleNumber].ForeColor = Color.FromArgb(9, 134, 88);       // Dark Green
            _editor.Styles[StyleMethod].ForeColor = Color.FromArgb(116, 83, 31);      // Brown/Gold
            _editor.Styles[StyleLocalOrParam].ForeColor = Color.FromArgb(31, 55, 127);// Navy
        }

        private void InitializeWorkspace()
        {
            //// Load core .NET references so System types (String, List, Task, etc.) resolve semantically
            //var references = new[]
            //{
            //    MetadataReference.CreateFromFile(typeof(object).Assembly.Location),
            //    MetadataReference.CreateFromFile(typeof(Console).Assembly.Location),
            //    MetadataReference.CreateFromFile(typeof(Enumerable).Assembly.Location),
            //    MetadataReference.CreateFromFile(typeof(List<>).Assembly.Location),
            //    MetadataReference.CreateFromFile(typeof(Task).Assembly.Location)
            //};

            // Load ALL .NET runtime & loaded assemblies so every framework/NuGet type & method resolves
            var references = new List<MetadataReference>();
            var trustedAssemblies = AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES") as string;
            if (!string.IsNullOrEmpty(trustedAssemblies))
                foreach (var path in trustedAssemblies.Split(Path.PathSeparator))
                    if (File.Exists(path))
                        references.Add(MetadataReference.CreateFromFile(path));

            var projectInfo = ProjectInfo.Create(
                ProjectId.CreateNewId(),
                VersionStamp.Create(),
                "EditorProject",
                "EditorProject",
                LanguageNames.CSharp,
                compilationOptions: new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary),
                metadataReferences: references);

            var project = _workspace.AddProject(projectInfo);
            var document = _workspace.AddDocument(project.Id, "Script.cs", SourceText.From(_editor.Text));
            _documentId = document.Id;
        }

        private async void OnStyleNeeded(object? sender, StyleNeededEventArgs e)
        {
            // Cancel any in-flight classification if the user is typing fast
            _cts?.Cancel();
            _cts = new CancellationTokenSource();
            var token = _cts.Token;

            string code = _editor.Text;
            if (string.IsNullOrEmpty(code)) return;

            try
            {
                // Update the in-memory Roslyn document with the latest editor text
                var sourceText = SourceText.From(code);
                var solution = _workspace.CurrentSolution.WithDocumentText(_documentId, sourceText);
                _workspace.TryApplyChanges(solution);

                var document = _workspace.CurrentSolution.GetDocument(_documentId);
                if (document == null) return;

                // Classify the entire document (or narrow to visible lines for huge files)
                var fullSpan = new TextSpan(0, sourceText.Length);
                var classifiedSpans = await Classifier.GetClassifiedSpansAsync(document, fullSpan, token);

                if (token.IsCancellationRequested || _editor.IsDisposed) return;

                ApplyStylesToScintilla(code.Length, classifiedSpans);
            }
            catch (OperationCanceledException)
            {
                // Expected when rapid typing cancels previous pass
            }
        }

        private void ApplyStylesToScintilla(int textLength, IEnumerable<ClassifiedSpan> spans)
        {
            // 1. Reset entire text to StyleDefault first
            _editor.StartStyling(0);
            _editor.SetStyling(textLength, StyleDefault);

            // 2. Apply each classified span's style
            // Note: StartStyling/SetStyling in Scintilla5.NET uses character offsets
            foreach (var span in spans.OrderBy(s => s.TextSpan.Start))
            {
                int style = MapClassificationToStyle(span.ClassificationType);
                if (style == StyleDefault) continue;

                _editor.StartStyling(span.TextSpan.Start);
                _editor.SetStyling(span.TextSpan.Length, style);
            }
        }

        private static int MapClassificationToStyle(string classificationType) => classificationType switch
        {
            ClassificationTypeNames.Keyword or
            ClassificationTypeNames.ControlKeyword => StyleKeyword,

            ClassificationTypeNames.ClassName or
            ClassificationTypeNames.StructName or
            ClassificationTypeNames.InterfaceName or
            ClassificationTypeNames.EnumName or
            ClassificationTypeNames.DelegateName or
            ClassificationTypeNames.RecordClassName or
            ClassificationTypeNames.RecordStructName or
            ClassificationTypeNames.TypeParameterName => StyleType,

            ClassificationTypeNames.StringLiteral or
            ClassificationTypeNames.VerbatimStringLiteral => StyleString,

            ClassificationTypeNames.Comment or
            ClassificationTypeNames.XmlDocCommentText or
            ClassificationTypeNames.XmlDocCommentDelimiter or
            ClassificationTypeNames.XmlDocCommentName => StyleComment,

            ClassificationTypeNames.NumericLiteral => StyleNumber,

            ClassificationTypeNames.MethodName or
            ClassificationTypeNames.ExtensionMethodName => StyleMethod,

            ClassificationTypeNames.LocalName or
            ClassificationTypeNames.ParameterName => StyleLocalOrParam,

            _ => StyleDefault
        };

        public void Dispose()
        {
            _cts?.Cancel();
            _editor.StyleNeeded -= OnStyleNeeded;
            _workspace.Dispose();
        }
    }
}