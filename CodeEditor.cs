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
        static void applyCSharpTheme(Scintilla editor)
        {
            editor.StyleResetDefault();
            editor.Styles[Style.Default].Font = "Consolas";
            editor.Styles[Style.Default].Size = 10;
            editor.StyleClearAll();

            editor.LexerName = "cpp";

            // Enable C# interpolated strings ($"...") and raw strings ("""...""")
            editor.SetProperty("lexer.cpp.allow.dollars", "1");
            editor.SetProperty("lexer.cpp.backquoted.strings", "1");

            // Visual Studio Light Theme Colors
            editor.Styles[Style.Cpp.Default].ForeColor = Color.Black;
            editor.Styles[Style.Cpp.Comment].ForeColor = Color.FromArgb(0, 128, 0);
            editor.Styles[Style.Cpp.CommentLine].ForeColor = Color.FromArgb(0, 128, 0);
            editor.Styles[Style.Cpp.CommentDoc].ForeColor = Color.FromArgb(128, 128, 128);
            editor.Styles[Style.Cpp.Number].ForeColor = Color.FromArgb(9, 134, 88);
            editor.Styles[Style.Cpp.Word].ForeColor = Color.Blue;                        // Control & declaration keywords
            editor.Styles[Style.Cpp.Word2].ForeColor = Color.FromArgb(43, 145, 175);     // Built-in & common types
            editor.Styles[Style.Cpp.String].ForeColor = Color.FromArgb(163, 21, 21);
            editor.Styles[Style.Cpp.StringEol].ForeColor = Color.FromArgb(163, 21, 21);
            editor.Styles[Style.Cpp.Verbatim].ForeColor = Color.FromArgb(163, 21, 21);
            editor.Styles[Style.Cpp.Character].ForeColor = Color.FromArgb(163, 21, 21);
            editor.Styles[Style.Cpp.Preprocessor].ForeColor = Color.FromArgb(128, 128, 128);

            // Keyword Set 0: C# Keywords
            editor.SetKeywords(0, "abstract as base break case catch checked class const continue default delegate do else enum event explicit extern false finally fixed for foreach goto if implicit in interface internal is lock namespace new null operator out override params private protected public readonly ref return sealed sizeof stackalloc static struct switch this throw true try typeof unchecked unsafe using virtual while async await var record init required file scoped");

            // Keyword Set 1: C# Types
            editor.SetKeywords(1, "bool byte char decimal double float int long nint nuint object sbyte short string uint ulong ushort void dynamic Task ValueTask List Dictionary HashSet IEnumerable DateTime DateTimeOffset TimeSpan Guid Exception");

            editor.Margins[0].Width = 40;
            editor.VScrollBar = true;
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                syntaxHighlighter?.Dispose();
            }
            base.Dispose(disposing);
        }

        public CodeEditor() : base()
        {
            VisibleChanged += delegate (object? sender, EventArgs e)
            {
                if (hasBeenShown || !this.Visible)
                    return;

                hasBeenShown = true;

                //applyCSharpTheme(this);

                syntaxHighlighter = new RoslynScintillaSyntaxHighlighter(this);

                Margins[0].Type = MarginType.Number;
                Margins[0].Width = 35;

                errorIndicatorId = CreateIndicator(foreColor: Color.Red);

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
            };
        }
        private bool hasBeenShown;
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
        }

        private void InitializeStyles()
        {
            _editor.StyleResetDefault();
            _editor.Styles[Style.Default].Font = "Consolas";
            _editor.Styles[Style.Default].Size = 10;
            _editor.StyleClearAll();

            // Disable built-in Lexilla lexer so we control styling manually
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
            // Load core .NET references so System types (String, List, Task, etc.) resolve semantically
            var references = new[]
            {
                MetadataReference.CreateFromFile(typeof(object).Assembly.Location),
                MetadataReference.CreateFromFile(typeof(Console).Assembly.Location),
                MetadataReference.CreateFromFile(typeof(Enumerable).Assembly.Location),
                MetadataReference.CreateFromFile(typeof(List<>).Assembly.Location),
                MetadataReference.CreateFromFile(typeof(Task).Assembly.Location)
            };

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