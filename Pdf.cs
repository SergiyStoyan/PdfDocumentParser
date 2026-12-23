//********************************************************************************************
//Author: Sergiy Stoyan
//        s.y.stoyan@gmail.com, sergiy.stoyan@outlook.com, stoyan@cliversoft.com
//        http://www.cliversoft.com
//********************************************************************************************
using System;
using System.Linq;
using System.Text;
using System.Collections.Generic;
using System.IO;
using PDFtoImage;
using SkiaSharp;
using SkiaSharp.Views.Desktop;
using iText.Kernel.Geom;
using iText.Kernel.Pdf;
using iText.Kernel.Pdf.Canvas.Parser;
using iText.Kernel.Pdf.Canvas.Parser.Data;
using iText.Kernel.Pdf.Canvas.Parser.Listener;
using iText.Kernel.Font;
using System.Text.RegularExpressions;
using Microsoft.ML.OnnxRuntime;

namespace Cliver.PdfDocumentParser
{
    /// <summary>
    /// PDF routines
    /// </summary>
    public static partial class Pdf
    {
        static public SKBitmap RenderSKBitmap(string pdfFile, int pageI, int resolution)
        {
            var options = new RenderOptions(Dpi: resolution)
            {
                BackgroundColor = SKColors.White, // Ensures transparent pages render on white instead of black
                WithAnnotations = true
            };
            using var pdfStream = File.OpenRead(pdfFile);
            return Conversion.ToImage(pdfStream, page: pageI - 1/*0-based*/, options: options);
        }

        static public List<CharBox> GetCharBoxsFromPage(PdfDocument pdfDocument, int pageI, bool removeDuplicates)
        {
            var page = pdfDocument.GetPage(pageI);
            iText.Kernel.Geom.Rectangle r = page.GetPageSize();
            var pageSize = new RectangleF(r.GetX(), r.GetY(), r.GetWidth(), r.GetHeight());
            var listener = new CharBoxExtractionListener(CharBoxExtractionListener.Modes.Legacy, pageSize);
            var processor = new PdfCanvasProcessor(listener);
            try
            {
                processor.ProcessPageContent(page);
            }
            catch (Exception e)//on some scanned PDFs it throws the error: 'BuiltIn' is not a supported encoding name 
            {
                //if (!e.Message.Contains("'BuiltIn'"))
                //    throw;
                string m = "Either the page has no native Pdf chars or the PDF is unconventional/broken.";
                Log.Error(m, e);
                Message.Error2(m + "\r\nSee details in the log.", e);
            }
            var cbs = listener.CharBoxs;
            if (removeDuplicates)
                cbs = RemoveDuplicates(cbs);
            return cbs;
        }

        public sealed class CharBoxExtractionListener : IEventListener
        {
            private static readonly ICollection<EventType> SupportedEvents = [EventType.RENDER_TEXT];
            private readonly RectangleF pageSize;

            public List<CharBox> CharBoxs { get; } = [];

            public enum Modes
            {
                Legacy,
                Standard,
                Tightest,
            }

            public CharBoxExtractionListener(Modes mode, RectangleF pageSize)
            {
                this.pageSize = pageSize;
                switch (mode)
                {
                    case Modes.Legacy:
                        getBox = getBox_Legacy;
                        break;
                    case Modes.Standard:
                        getBox = getBox_Standard;
                        break;
                    case Modes.Tightest:
                        getBox = getBox_Tight;
                        break;
                    default:
                        throw new Exception($"Unknown option: {mode.ToString()}");
                }
            }
            private delegate RectangleF GetBoxFunc(TextRenderInfo cri);
            GetBoxFunc getBox;

            public ICollection<EventType> GetSupportedEvents() => SupportedEvents;

            public void EventOccurred(IEventData data, EventType type)
            {
                var renderInfo = (TextRenderInfo)data;

                foreach (TextRenderInfo cri in renderInfo.GetCharacterRenderInfos())
                {
                    CharBoxs.Add(new CharBox
                    {
                        Char = cri.GetText(),
                        R = getBox(cri),
                        Font = cri.GetFont()
                    });
                }
            }

            private RectangleF getBox_Legacy(TextRenderInfo cri)
            {
                Vector baseLeft = cri.GetBaseline().GetStartPoint();
                Vector topRight = cri.GetAscentLine().GetEndPoint();

                float x = baseLeft.Get(Vector.I1);
                float y = topRight.Get(Vector.I2);

                return new RectangleF(
                        x - pageSize.X,
                        pageSize.Height + pageSize.Y - y,
                        topRight.Get(Vector.I1) - x,
                        y - baseLeft.Get(Vector.I2)
                    );
            }

            private RectangleF getBox_Standard(TextRenderInfo cri)
            {
                LineSegment descent = cri.GetDescentLine();
                LineSegment ascent = cri.GetAscentLine();

                Vector p1 = descent.GetStartPoint();
                Vector p2 = descent.GetEndPoint();
                Vector p3 = ascent.GetStartPoint();
                Vector p4 = ascent.GetEndPoint();

                float minX = Math.Min(Math.Min(p1.Get(0), p2.Get(0)), Math.Min(p3.Get(0), p4.Get(0)));
                float maxX = Math.Max(Math.Max(p1.Get(0), p2.Get(0)), Math.Max(p3.Get(0), p4.Get(0)));
                float minY = Math.Min(Math.Min(p1.Get(1), p2.Get(1)), Math.Min(p3.Get(1), p4.Get(1)));
                float maxY = Math.Max(Math.Max(p1.Get(1), p2.Get(1)), Math.Max(p3.Get(1), p4.Get(1)));

                return new RectangleF(
                    minX - pageSize.X,
                    pageSize.Height + pageSize.Y - minY,
                    maxX - minX,
                    maxY - minY
                );
            }

            /// <summary>
            /// Queries the embedded font program's glyph bounding box (GetCharBBox) and transforms
            /// it into page user space for the tightest visual box around the actual glyph ink.
            /// </summary>
            private RectangleF getBox_Tight(TextRenderInfo charInfo)
            {
                int charCode = charInfo.GetPdfString().GetValue()[0];
                int[] glyphBBox = charInfo.GetFont().GetFontProgram().GetCharBBox(charCode);

                // Fall back to standard ascent/descent if the font lacks individual glyph metrics
                if (glyphBBox == null || glyphBBox.Length < 4)
                    return getBox_Standard(charInfo);

                // Glyph metrics are in 1000-unit glyph space; scale to text space
                float llx = glyphBBox[0] / 1000f;
                float lly = glyphBBox[1] / 1000f;
                float urx = glyphBBox[2] / 1000f;
                float ury = glyphBBox[3] / 1000f;

                // Transform the 4 corners from text space to page user space using the text matrix
                Matrix textMatrix = charInfo.GetTextMatrix();
                Vector[] corners =
                {
                    new Vector(llx, lly, 1).Cross(textMatrix),
                    new Vector(urx, lly, 1).Cross(textMatrix),
                    new Vector(llx, ury, 1).Cross(textMatrix),
                    new Vector(urx, ury, 1).Cross(textMatrix)
                };

                float minX = float.MaxValue, minY = float.MaxValue;
                float maxX = float.MinValue, maxY = float.MinValue;

                foreach (Vector v in corners)
                {
                    minX = Math.Min(minX, v.Get(0));
                    minY = Math.Min(minY, v.Get(1));
                    maxX = Math.Max(maxX, v.Get(0));
                    maxY = Math.Max(maxY, v.Get(1));
                }

                return new RectangleF(
                    minX - pageSize.X,
                    pageSize.Height + pageSize.Y - minY,
                    maxX - minX,
                    maxY - minY
                );
            }
        }

        public static string GetFontName(PdfFont pdfFont)
        {
            var fontNames = pdfFont.GetFontProgram().GetFontNames();
            // GetFontName() returns the PostScript name (e.g., "ABCDEF+Arial-BoldMT")
            string rawName = fontNames.GetFontName() ?? string.Empty;
            // Strip the 6-letter subset prefix (e.g., "ABCDEF+") if present
            int plusIndex = rawName.IndexOf('+');
            return (plusIndex == 6) ? rawName.Substring(7) : rawName;
        }

        public static List<string> GetTextLinesSurroundedByRectangle(IEnumerable<CharBox> cbs, System.Drawing.RectangleF r, TextAutoInsertSpace textAutoInsertSpace)
        {
            cbs = GetCharBoxsSurroundedByRectangle(cbs, r);
            return Page.GetLines(cbs, textAutoInsertSpace, null).Select(a => a.GetString()).ToList();
        }

        public static List<CharBox> GetCharBoxsSurroundedByRectangle(IEnumerable<CharBox> cbs, System.Drawing.RectangleF r, bool excludeInvisibleCharacters = false)
        {
            //cbs = RemoveDuplicates(cbs.Where(a => (r.Contains(a.R) /*|| d.IntersectsWith(a.R)*/)));
            cbs = cbs.Where(a => (r.Contains(a.R) /*|| d.IntersectsWith(a.R)*/));
            if (excludeInvisibleCharacters)
                return cbs.Where(a => !InvisibleCharacters.Contains(a.Char)).ToList();
            return cbs.ToList();
        }

        public static List<CharBox> RemoveDuplicates(IEnumerable<CharBox> cbs)
        {
            List<CharBox> bs = cbs.Where(a => a.R.Width >= 0 && a.R.Height >= 0).ToList();//some symbols are duplicated with negative width and height
            for (int i = 0; i < bs.Count; i++)
                for (int j = bs.Count - 1; j > i; j--)
                {
                    if (Math.Abs(bs[i].R.X - bs[j].R.X) > Settings.Constants.CoordinateDeviationMargin)//some symbols are duplicated in [almost] same position
                        continue;
                    if (Math.Abs(bs[i].R.Y - bs[j].R.Y) > Settings.Constants.CoordinateDeviationMargin)//some symbols are duplicated in [almost] same position
                        continue;
                    if (bs[i].Char != bs[j].Char)
                        continue;
                    bs.RemoveAt(j);
                }
            return bs;
        }

        public static IEnumerable<CharBox> RemoveInvisibles(IEnumerable<CharBox> cbs)
        {
            return cbs.Where(x => !InvisibleCharacters.Contains(x.Char));
        }
        public static readonly string InvisibleCharacters = " \t";

        //public record FontInfo
        //{
        //    public string FontName;
        //    public float FontSize;
        //    public bool IsBold;
        //    public bool IsItalic;
        //    public iText.Kernel.Colors.Color FillColor;
        //}

        public class CharBox : Page.CharBox
        {
            //public bool AutoInserted = false;
            //public string FontName;
            //public FontInfo Font;
            public PdfFont Font;
        }
    }
}