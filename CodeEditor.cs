//********************************************************************************************
//Author: Sergiy Stoyan
//        s.y.stoyan@gmail.com, sergiy.stoyan@outlook.com, stoyan@cliversoft.com
//        http://www.cliversoft.com
//********************************************************************************************
using ScintillaNET;
using System;
using System.ComponentModel;

namespace Cliver
{
    public class CodeEditor : ScintillaNET.Scintilla
    {
        public static void ApplyCSharpTheme(Scintilla editor)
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

        public CodeEditor() : base()
        {
            VisibleChanged += delegate (object? sender, EventArgs e)
            {
                if (this.Visible && !hasBeenShown)
                {
                    hasBeenShown = true;

                    ApplyCSharpTheme(this);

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
                }
            };
        }
        private bool hasBeenShown;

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
}