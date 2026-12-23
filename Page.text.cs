//********************************************************************************************
//Author: Sergiy Stoyan
//        s.y.stoyan@gmail.com, sergiy.stoyan@outlook.com, stoyan@cliversoft.com
//        http://www.cliversoft.com
//********************************************************************************************
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Drawing.Imaging;
using System.Drawing.Drawing2D;
using iText.Kernel.Font;

namespace Cliver.PdfDocumentParser
{
    public partial class Page
    {
        public class CharBox
        {
            public string Char;
            /// <summary>
            /// (!)Y is the distance from the page's top to the char's top. But it is actually culculated from the char's baseline which is its bottom. It is because the baseline is considred most reliable position given by iText, while ascentLine or descentLine are not.
            /// </summary>
            public RectangleF R;

            /// <summary>
            /// !!!Used for debugging tips only
            /// </summary>
            /// <returns></returns>
            public override string ToString()
            {
                return "{" + Char + "}" + ", " + R.ToString();
            }
        }

        public static class AdaptiveLineTextBuilder
        {
            public static string BuildLineText<CharBoxT>(List<CharBoxT> orderedLineChars, string spaceRepresentative = " ") where CharBoxT : CharBox, new()
            {
                if (orderedLineChars == null || orderedLineChars.Count == 0)
                    return string.Empty;

                // Filter out zero-width control artifacts while retaining explicit space boxes
                var chars = orderedLineChars
                    .Where(c => c.R.Width > 0 || c.Char == " ")
                    .OrderBy(c => c.R.Left)
                    .ToList();

                if (chars.Count == 0)
                    return string.Empty;

                // 1. Collect normalized horizontal gaps between consecutive non-space glyphs
                var nonSpaceChars = chars.Where(c => c.Char != " ").ToList();
                if (nonSpaceChars.Count == 0)
                    return string.Empty;

                var normalizedGaps = new List<float>();
                for (int i = 1; i < nonSpaceChars.Count; i++)
                {
                    float gap = nonSpaceChars[i].R.Left - nonSpaceChars[i - 1].R.Right;
                    float localHeight = Math.Max(nonSpaceChars[i].R.Height, nonSpaceChars[i - 1].R.Height);
                    if (localHeight > 0)
                        normalizedGaps.Add(Math.Max(0f, gap / localHeight));
                }

                // 2. Determine the adaptive normalized threshold for this line
                float splitRatio = ComputeAdaptiveSplitRatio(normalizedGaps);

                // 3. Reconstruct string using non-space glyphs + adaptive threshold
                //    (Ignoring raw PDF space entities avoids double-spaces and broken source spaces)
                var result = new List<string> { nonSpaceChars[0].Char };

                for (int i = 1; i < nonSpaceChars.Count; i++)
                {
                    var prev = nonSpaceChars[i - 1];
                    var curr = nonSpaceChars[i];

                    float gap = curr.R.Left - prev.R.Right;
                    float localHeight = Math.Max(curr.R.Height, prev.R.Height);
                    float ratio = localHeight > 0 ? gap / localHeight : 0f;

                    // Optional: tighten threshold slightly when transitioning letter <-> digit or lowercase -> Uppercase
                    float effectiveThreshold = splitRatio;
                    if ((char.IsDigit(prev.Char[0]) != char.IsDigit(curr.Char[0])) ||
                        (char.IsLower(prev.Char[0]) && char.IsUpper(curr.Char[0])))
                    {
                        effectiveThreshold *= 0.85f;
                    }

                    if (ratio >= effectiveThreshold)
                        result.Add(spaceRepresentative);

                    result.Add(curr.Char.ToString());
                }

                return string.Concat(result);
            }

            /// <summary>
            /// Uses 1D 2-means clustering on height-normalized gaps to separate intra-word kerning
            /// from inter-word spaces, bounded by safe typography priors [0.18, 0.35].
            /// </summary>
            private static float ComputeAdaptiveSplitRatio(List<float> ratios)
            {
                const float defaultRatio = 0.22f; // ~22% of glyph height is a reliable cross-font baseline
                const float minRatio = 0.16f;     // Prevents splitting wide-kerned uppercase letters (e.g. "T O T A L")
                const float maxRatio = 0.36f;     // Prevents merging tightly packed table columns/words

                if (ratios.Count < 4)
                    return defaultRatio;

                // Ignore huge column gaps (> 1.0x height) so they don't skew the inter-word cluster centroid
                var wordScaleRatios = ratios.Where(r => r < 1.0f).ToList();
                if (wordScaleRatios.Count < 4)
                    return defaultRatio;

                float cIntra = wordScaleRatios.Min(); // Initial intra-word centroid (tight kerning)
                float cInter = wordScaleRatios.Max(); // Initial inter-word centroid (word space)

                // If all gaps on the line are uniformly tight (single long word/ID), don't force a split
                if (cInter - cIntra < 0.12f)
                    return Math.Max(defaultRatio, cInter + 0.05f);

                // 6 iterations of 1D 2-means convergence
                for (int iter = 0; iter < 6; iter++)
                {
                    float mid = (cIntra + cInter) / 2f;
                    var intraGroup = wordScaleRatios.Where(r => r <= mid).ToList();
                    var interGroup = wordScaleRatios.Where(r => r > mid).ToList();

                    if (intraGroup.Count == 0 || interGroup.Count == 0)
                        break;

                    cIntra = intraGroup.Average();
                    cInter = interGroup.Average();
                }

                // Verify the two clusters are genuinely distinct (inter-word gap at least ~2x intra-word gap)
                if (cInter < Math.Max(minRatio, cIntra * 1.8f))
                    return defaultRatio;

                float boundary = (cIntra + cInter) / 2f;
                return Math.Clamp(boundary, minRatio, maxRatio);
            }
        }

        public static List<Line<CharBoxT>> GetLines<CharBoxT>(IEnumerable<CharBoxT> cbs, TextAutoInsertSpace textAutoInsertSpace, CharFilter charFilter) where CharBoxT : CharBox, new()
        {
            if (textAutoInsertSpace?.IgnoreSourceSpaces == true)
                cbs = cbs.Where(a => a.Char != " ");
            if (charFilter != null)//to filter out wrong OCR chars like borders etc which brakes lines
            {
                //SizeF s=new SizeF(ignoreCharsBiggerThan.Width*Settings.Config.Pdf2ImageResolutionRatio)
                float maxWidth = charFilter.MaxWidth <= 0 ? float.MaxValue : charFilter.MaxWidth;
                float maxHeight = charFilter.MaxHeight <= 0 ? float.MaxValue : charFilter.MaxHeight;
                cbs = cbs.Where(a => a.R.Width >= charFilter.MinWidth && a.R.Width <= maxWidth && a.R.Height >= charFilter.MinHeight && a.R.Height <= maxHeight);
            }
            List<Line<CharBoxT>> lines = new List<Line<CharBoxT>>();
            foreach (CharBoxT cb in cbs)
            {
                for (int i = 0; i < lines.Count; i++)
                {
                    float mY = cb.R.Bottom - cb.R.Height / 2;
                    if (mY < lines[i].Top)
                    {
                        Line<CharBoxT> l = new Line<CharBoxT> { Top = cb.R.Top, Bottom = cb.R.Bottom };
                        l.CharBoxs.Add(cb);
                        lines.Insert(i, l);
                        goto NEXT_CHAR;
                    }
                    if (mY <= lines[i].Bottom)//the char's center is in the line
                    {
                        lines[i].CharBoxs.Add(cb);
                        if (lines[i].Top > cb.R.Top)
                            lines[i].Top = cb.R.Top;
                        if (lines[i].Bottom < cb.R.Bottom)
                            lines[i].Bottom = cb.R.Bottom;
                        goto NEXT_CHAR;
                    }
                }
                {
                    Line<CharBoxT> l = new Line<CharBoxT> { Top = cb.R.Top, Bottom = cb.R.Bottom };
                    l.CharBoxs.Add(cb);
                    lines.Add(l);
                }
            NEXT_CHAR:;
            }

            for (int i = 1; i < lines.Count; i++)
            {
                float intersectionH2 = (lines[i - 1].Bottom - lines[i].Top) * 2;
                if (intersectionH2 > lines[i - 1].Height || intersectionH2 > lines[i].Height)
                {
                    lines[i - 1].CharBoxs.AddRange(lines[i].CharBoxs);
                    if (lines[i - 1].Top > lines[i].Top)
                        lines[i - 1].Top = lines[i].Top;
                    if (lines[i - 1].Bottom < lines[i].Bottom)
                        lines[i - 1].Bottom = lines[i].Bottom;
                    lines.RemoveAt(i);
                    i--;
                }
            }

            lines.ForEach(a => a.CharBoxs = a.CharBoxs.OrderBy(b => b.R.X).ToList());

            if (textAutoInsertSpace?.Threshold > 0)
                foreach (Line<CharBoxT> l in lines)
                    for (int i = 1; i < l.CharBoxs.Count; i++)
                    {
                        CharBox cb0 = l.CharBoxs[i - 1];
                        CharBox cb = l.CharBoxs[i];
                        if (/*cb0.Char != " " && */cb.R.Left - cb0.R.Right > (/*cb0.R.Width*/0.8 / cb0.R.Height + /*cb.R.Width*/0.8 / cb.R.Height) * textAutoInsertSpace.Threshold
                            && cb0.R.Width > Settings.Constants.CoordinateDeviationMargin && cb.R.Width > Settings.Constants.CoordinateDeviationMargin//(!)otherwise it can be tiny and thus make spaceNumber a huge number.
                            )
                        {
                            float spaceWidth = (cb0.R.Width + cb.R.Width) / 2;
                            int spaceNumber = (int)Math.Ceiling((cb.R.Left - cb0.R.Right) / spaceWidth);
                            for (int j = 0; j < spaceNumber; j++)
                                l.CharBoxs.Insert(i, new CharBoxT { Char = textAutoInsertSpace.Representative, R = new RectangleF(cb0.R.Right + spaceWidth * j, cb0.R.Y, spaceWidth, cb.R.Height) });
                            i += spaceNumber;
                        }
                    }
            //   AdaptiveLineTextBuilder.BuildLineText(l.CharBoxs);

            return lines;
        }

        /// <summary>
        /// Splits the chars onto non-intesecting lines.
        /// </summary>
        /// <typeparam name="CharBoxT"></typeparam>
        /// <param name="cbs"></param>
        /// <param name="textAutoInsertSpace"></param>
        /// <returns></returns>
        public static List<Line<CharBoxT>> GetLines2<CharBoxT>(IEnumerable<CharBoxT> cbs, TextAutoInsertSpace textAutoInsertSpace) where CharBoxT : CharBox, new()
        {//!!!no line must intersect with an other!!!
            bool spaceAutoInsert = textAutoInsertSpace?.Threshold > 0;
            if (textAutoInsertSpace?.IgnoreSourceSpaces == true)
                cbs = cbs.Where(a => a.Char != " ");

            List<Line<CharBoxT>> lines = new List<Line<CharBoxT>>();
            foreach (CharBoxT cb in cbs)
            {
                for (int i = 0; i < lines.Count; i++)
                {
                    if (cb.R.Bottom < lines[i].Top)
                    {
                        Line<CharBoxT> l = new Line<CharBoxT> { Top = cb.R.Top, Bottom = cb.R.Bottom };
                        l.CharBoxs.Add(cb);
                        lines.Insert(i, l);
                        goto NEXT_CHAR;
                    }
                    if (cb.R.Top <= lines[i].Bottom)//the char is on the line
                    {
                        if (i + 1 < lines.Count && cb.R.Bottom >= lines[i + 1].Top)//the char is also on the next line
                        {
                            lines[i].CharBoxs.AddRange(lines[i + 1].CharBoxs);
                            if (lines[i].Top > lines[i + 1].Top)
                                lines[i].Top = lines[i + 1].Top;
                            if (lines[i].Bottom < lines[i + 1].Bottom)
                                lines[i].Bottom = lines[i + 1].Bottom;
                            lines.RemoveAt(i + 1);
                        }
                        lines[i].CharBoxs.Add(cb);
                        if (lines[i].Top > cb.R.Top)
                            lines[i].Top = cb.R.Top;
                        if (lines[i].Bottom < cb.R.Bottom)
                            lines[i].Bottom = cb.R.Bottom;
                        goto NEXT_CHAR;
                    }
                }
                {
                    Line<CharBoxT> l = new Line<CharBoxT> { Top = cb.R.Top, Bottom = cb.R.Bottom };
                    l.CharBoxs.Add(cb);
                    lines.Add(l);
                }
            NEXT_CHAR:;
            }

            for (int i = 1; i < lines.Count; i++)
            {
                float intersetionH2 = (lines[i - 1].Bottom - lines[i].Top) * 2;
                if (intersetionH2 > lines[i - 1].Height || intersetionH2 > lines[i].Height)
                {
                    lines[i - 1].CharBoxs.AddRange(lines[i].CharBoxs);
                    if (lines[i - 1].Top > lines[i].Top)
                        lines[i - 1].Top = lines[i].Top;
                    if (lines[i - 1].Bottom < lines[i].Bottom)
                        lines[i - 1].Bottom = lines[i].Bottom;
                    lines.RemoveAt(i);
                    i--;
                }
            }

            lines.ForEach(a => a.CharBoxs = a.CharBoxs.OrderBy(b => b.R.X).ToList());

            if (spaceAutoInsert)
                foreach (Line<CharBoxT> l in lines)
                    for (int i = 1; i < l.CharBoxs.Count; i++)
                    {
                        CharBox cb0 = l.CharBoxs[i - 1];
                        CharBox cb = l.CharBoxs[i];
                        if (/*cb0.Char != " " && */cb.R.Left - cb0.R.Right > (/*cb0.R.Width*/0.8 / cb0.R.Height + /*cb.R.Width*/0.8 / cb.R.Height) * textAutoInsertSpace.Threshold)
                        {
                            float spaceWidth = (cb0.R.Width + cb.R.Width) / 2;
                            int spaceNumber = (int)Math.Ceiling((cb.R.Left - cb0.R.Right) / spaceWidth);
                            for (int j = 0; j < spaceNumber; j++)
                                l.CharBoxs.Insert(i, new CharBoxT { Char = textAutoInsertSpace.Representative, R = new RectangleF(cb0.R.Right + spaceWidth * j, cb0.R.Y, spaceWidth, cb.R.Height) });
                            i += spaceNumber;
                        }
                    }
            return lines;
        }

        public class Line<T> where T : CharBox
        {
            public float Left { get { return CharBoxs.Count > 0 ? CharBoxs[0].R.Left : -1; } }
            public float Right { get { return CharBoxs.Count > 0 ? CharBoxs[CharBoxs.Count - 1].R.Right : -1; } }
            public float Top;
            public float Bottom;
            public float Height { get { return Bottom - Top; } }
            public List<T> CharBoxs = new List<T>();

            /// <summary>
            /// to avoid cropping text
            /// </summary>
            internal void Pad(int linePaddingY)
            {
                Top = CharBoxs.Min(a => a.R.Top) - linePaddingY;
                Bottom = CharBoxs.Max(a => a.R.Bottom) + linePaddingY;
                //Height = Bottom - Top;
            }

            internal void SetTopBottomFromCharBoxs()
            {
                Top = CharBoxs.Min(a => a.R.Top);
                Bottom = CharBoxs.Max(a => a.R.Bottom);
            }

            /// <summary>
            /// !!!Used for debugging tips only
            /// </summary>
            /// <returns></returns>
            public override string ToString()
            {
                StringBuilder sb = new StringBuilder();
                foreach (CharBox cb in CharBoxs)
                    sb.Append(cb.Char);
                return "{" + sb.ToString() + "}" + ", {Left=" + Left + ",Right=" + Right + ",Top=" + Top + ",Bottom=" + Bottom + ",Height=" + Height + "}";
            }

            public string GetString()
            {
                StringBuilder sb = new StringBuilder();
                foreach (CharBox cb in CharBoxs)
                    sb.Append(cb.Char);
                return sb.ToString();
            }
        }

        public static List<string> GetTextLines<CharBoxT>(IEnumerable<CharBoxT> cbs, TextAutoInsertSpace textAutoInsertSpace, CharFilter charFilter) where CharBoxT : CharBox, new()
        {
            return GetLines(cbs, textAutoInsertSpace, charFilter).Select(a => a.GetString()).ToList();
        }

        public static string GetText(IEnumerable<CharBox> cbs, TextAutoInsertSpace textAutoInsertSpace, CharFilter charFilter)
        {
            return string.Join("\r\n", GetTextLines(cbs, textAutoInsertSpace, charFilter));
        }

        public static List<(string Text, PdfFont Font)> GetTextLines2(IEnumerable<Pdf.CharBox> cbs, TextAutoInsertSpace textAutoInsertSpace, CharFilter charFilter)
        {
            List<(string Text, PdfFont Font)> ls = new List<(string Text, PdfFont Font)>();
            (string Text, PdfFont Font) l = (string.Empty, null);
            foreach (var r in GetLines(cbs, textAutoInsertSpace, charFilter))
                foreach (var cb in r.CharBoxs)
                {
                    if (l.Font != cb.Font)
                    {
                        ls.Add(l);
                        l = (string.Empty, cb.Font);
                    }
                    l.Text += cb.Char;
                }
            ls.Add(l);
            return ls;
        }

        public static string GetText2(IEnumerable<Pdf.CharBox> cbs, TextAutoInsertSpace textAutoInsertSpace, CharFilter charFilter, out List<(int start, int length, PdfFont font)> fonts)
        {
            StringBuilder sb = new StringBuilder();
            StringBuilder ssb = new StringBuilder();
            fonts = new List<(int start, int length, PdfFont font)>();
            PdfFont font = null;
            foreach (var r in GetLines(cbs, textAutoInsertSpace, charFilter))
            {
                foreach (var cb in r.CharBoxs)
                {
                    if (font != cb.Font)
                    {
                        fonts.Add((sb.Length, ssb.Length, font));
                        sb.Append(ssb);
                        ssb.Clear();
                        font = cb.Font;
                    }
                    ssb.Append(cb.Char);
                }
                ssb.Append("\r\n");
            }
            fonts.Add((sb.Length, ssb.Length, font));
            sb.Append(ssb);
            fonts.RemoveAll(a => a.font == null);
            return sb.ToString();
        }

        internal static void AdjustBorders<CharBoxT>(List<Line<CharBoxT>> ls, RectangleF ar) where CharBoxT : CharBox, new()
        {
            for (int i = 0; i < ls.Count; i++)
            {
                Line<CharBoxT> l = ls[i];
                if (ar.Top > l.Top)
                    continue;
                if (ar.Bottom < l.Bottom)
                    continue;
                if (i == 0)
                    l.Top = (l.Bottom - l.Top) < (l.Top - ar.Top) ? (l.Bottom + l.Top) / 2 : ar.Top;
                if (i < ls.Count - 1)
                {
                    if (l.Bottom >= ls[i + 1].Top)
                        continue;
                    l.Bottom = (ls[i + 1].Top + l.Bottom) / 2;
                    ls[i + 1].Top = l.Bottom;
                }
                else
                    l.Bottom = (l.Bottom - l.Top) < (ar.Bottom - l.Bottom) ? l.Bottom : ar.Bottom;
            }
        }

        public static void PadLines<CharBoxT>(List<Line<CharBoxT>> ls, int linePaddingY) where CharBoxT : CharBox, new()
        {
            if (linePaddingY > 0)
                ls.ForEach(a => a.Pad(linePaddingY));
        }

        /// <summary>
        /// Auxiliary method which can be applied to a string during post-processing.
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public static string NormalizeText(string value)
        {
            if (value == null)
                return null;
            value = FieldPreparation.ReplaceNonPrintableChars(value);
            value = Regex.Replace(value, @"\s+", " ");
            value = value.Trim();
            return value;
        }

        /// <summary>
        /// Auxiliary method which can be applied to a string collection during post-processing.
        /// </summary>
        /// <param name="values"></param>
        public static void NormalizeText(List<string> values)
        {
            for (int i = 0; i < values.Count; i++)
                values[i] = NormalizeText(values[i]);
        }
    }
}