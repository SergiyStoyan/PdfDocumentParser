using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;

namespace Cliver.PdfDocumentParser
{
    public static class TextSpaceManager
    {
        //public readonly struct SpaceOptions
        //{
        //    public string SpaceRepresentative { get; init; }
        //    public string BlockSeparatorRepresentative { get; init; }
        //    public float? OverrideWordRatio { get; init; }
        //    public float? OverrideBlockRatio { get; init; }

        //    public static SpaceOptions Default => new()
        //    {
        //        SpaceRepresentative = " ",
        //        BlockSeparatorRepresentative = "\t"
        //    };

        //    // Use for scalar fields (InvoiceId, TotalAmount, PoNumber) where tabs are unwanted
        //    public static SpaceOptions ScalarField => new()
        //    {
        //        SpaceRepresentative = " ",
        //        BlockSeparatorRepresentative = " "
        //    };

        //    // Use for dense tables where narrow column gutters should still split as \t
        //    public static SpaceOptions DenseTable => new()
        //    {
        //        SpaceRepresentative = " ",
        //        BlockSeparatorRepresentative = "\t",
        //        OverrideBlockRatio = 0.55f
        //    };
        //}

        public class TextMetrics
        {
            public float WordSpaceRatio { get; init; }
            public float BlockJumpRatio { get; init; }

            /// <summary>
            /// !!!added for legacy compatibility. May disagree with the rest parameters.
            /// </summary>
            public bool IgnoreSourceSpaces = true;
        }

        /// <summary>
        /// An entire page or a region, preferrably of unified text, can be analyzed.
        /// </summary>
        /// <param name="blockCharBoxes"></param>
        /// <returns></returns>
        public static TextMetrics DetermineTextMetrics<CharBoxT>(IEnumerable<CharBoxT> charBoxes) where CharBoxT : Page.CharBox, new()
        {
            const float defaultWordRatio = 0.22f;
            const float defaultBlockRatio = 0.95f;

            if (charBoxes == null)
                return new TextMetrics { WordSpaceRatio = defaultWordRatio, BlockJumpRatio = defaultBlockRatio };

            var visible = charBoxes
                .Where(c => !string.IsNullOrWhiteSpace(c.Char) && c.R.Width > 0 && c.R.Height > 0)
                .OrderBy(c => Math.Round(c.R.Top / 3f))
                .ThenBy(c => c.R.Left)
                .ToList();

            var wordCandidates = new List<float>();
            for (int i = 1; i < visible.Count; i++)
            {
                var prev = visible[i - 1];
                var curr = visible[i];

                float verticalOverlap = Math.Min(prev.R.Bottom, curr.R.Bottom)
                                      - Math.Max(prev.R.Top, curr.R.Top);
                float minHeight = Math.Min(prev.R.Height, curr.R.Height);
                if (verticalOverlap < minHeight * 0.4f)
                    continue;

                float gap = curr.R.Left - prev.R.Right;
                float h = Math.Max(prev.R.Height, curr.R.Height);
                float ratio = gap / h;

                if (ratio >= 0.16f && ratio <= 0.65f)
                    wordCandidates.Add(ratio);
            }

            if (wordCandidates.Count < 5)
                return new TextMetrics { WordSpaceRatio = defaultWordRatio, BlockJumpRatio = defaultBlockRatio };

            wordCandidates.Sort();
            float medianWordGap = wordCandidates[wordCandidates.Count / 2];

            return new TextMetrics
            {
                WordSpaceRatio = Math.Clamp(medianWordGap * 0.72f, 0.16f, 0.34f),
                BlockJumpRatio = Math.Clamp(medianWordGap * 2.60f, 0.75f, 1.60f)
            };
        }

        public static void ManageSpaces<CharBoxT>(
          Page.Line<CharBoxT> line,
            string spaceRepresentative = " ",
            string blockSeparatorRepresentative = null,
            TextMetrics textMetrics = null) where CharBoxT : Page.CharBox, new()
        {
            blockSeparatorRepresentative = blockSeparatorRepresentative ?? spaceRepresentative;

            // 1. Strip native whitespace boxes and sort visible glyph boxes left-to-right
            var glyphs = line.CharBoxs
                .Where(c => !string.IsNullOrWhiteSpace(c.Char) && c.R.Width > 0)
                .OrderBy(c => c.R.Left)
                .ToList();

            line.CharBoxs.Clear();
            if (glyphs.Count == 0)
                return;

            // 2. Resolve local vs. page-wide thresholds
            textMetrics = textMetrics ?? DetermineTextMetrics(glyphs);
            float lineWordRatio = computeLocalLineWordRatio(glyphs, textMetrics.WordSpaceRatio);
            float blockRatio = textMetrics.BlockJumpRatio;

            // 3. Rebuild the line with clean single string separators
            line.CharBoxs.Add(glyphs[0]);

            for (int i = 1; i < glyphs.Count; i++)
            {
                var prev = glyphs[i - 1];
                var curr = glyphs[i];

                float gap = curr.R.Left - prev.R.Right;
                float localHeight = Math.Max(prev.R.Height, curr.R.Height);

                if (localHeight > 0 && gap > 0)
                {
                    float ratio = gap / localHeight;

                    // Inspect boundary characters of each string (handles ligatures / multi-char boxes safely)
                    char prevLastChar = prev.Char[^1];
                    char currFirstChar = curr.Char[0];

                    float effectiveWordRatio = lineWordRatio;
                    if ((char.IsDigit(prevLastChar) != char.IsDigit(currFirstChar)) ||
                        (char.IsLower(prevLastChar) && char.IsUpper(currFirstChar)))
                    {
                        effectiveWordRatio *= 0.85f;
                    }

                    if (ratio >= blockRatio && !string.IsNullOrEmpty(blockSeparatorRepresentative))
                    {
                        line.CharBoxs.Add(createSyntheticBox(blockSeparatorRepresentative, prev, curr));
                    }
                    else if (ratio >= effectiveWordRatio && !string.IsNullOrEmpty(spaceRepresentative))
                    {
                        line.CharBoxs.Add(createSyntheticBox(spaceRepresentative, prev, curr));
                    }
                }

                line.CharBoxs.Add(curr);
            }
        }

        private static float computeLocalLineWordRatio<CharBoxT>(List<CharBoxT> glyphs, float fallbackWordRatio) where CharBoxT : Page.CharBox, new()
        {
            var ratios = new List<float>();
            for (int i = 1; i < glyphs.Count; i++)
            {
                float gap = glyphs[i].R.Left - glyphs[i - 1].R.Right;
                float h = Math.Max(glyphs[i].R.Height, glyphs[i - 1].R.Height);
                if (h > 0)
                {
                    float r = gap / h;
                    if (r >= 0f && r < 0.75f)
                        ratios.Add(r);
                }
            }

            if (ratios.Count < 4)
                return fallbackWordRatio;

            float cIntra = ratios.Min();
            float cInter = ratios.Max();

            if (cInter - cIntra < 0.12f)
                return Math.Max(fallbackWordRatio, cInter + 0.05f);

            for (int iter = 0; iter < 6; iter++)
            {
                float mid = (cIntra + cInter) / 2f;
                var low = ratios.Where(r => r <= mid).ToList();
                var high = ratios.Where(r => r > mid).ToList();
                if (low.Count == 0 || high.Count == 0) break;

                cIntra = low.Average();
                cInter = high.Average();
            }

            if (cInter < Math.Max(0.16f, cIntra * 1.8f))
                return fallbackWordRatio;

            return Math.Clamp((cIntra + cInter) / 2f, 0.16f, 0.35f);
        }

        private static CharBoxT createSyntheticBox<CharBoxT>(string representative, CharBoxT prev, CharBoxT curr) where CharBoxT : Page.CharBox, new()
        {
            float left = prev.R.Right;
            float width = Math.Max(0.1f, curr.R.Left - prev.R.Right);
            float top = Math.Min(prev.R.Top, curr.R.Top);
            float height = Math.Max(prev.R.Height, curr.R.Height);

            return new CharBoxT
            {
                Char = representative,
                R = new RectangleF(left, top, width, height)
            };
        }
    }

    //public static class AdaptiveLineTextBuilder
    //{
    //    public static string BuildLineText<CharBoxT>(List<CharBoxT> orderedLineChars, string spaceRepresentative = " ") where CharBoxT : CharBox, new()
    //    {
    //        if (orderedLineChars == null || orderedLineChars.Count == 0)
    //            return string.Empty;

    //        // Filter out zero-width control artifacts while retaining explicit space boxes
    //        var chars = orderedLineChars
    //            .Where(c => c.R.Width > 0 || c.Char == " ")
    //            .OrderBy(c => c.R.Left)
    //            .ToList();

    //        if (chars.Count == 0)
    //            return string.Empty;

    //        // 1. Collect normalized horizontal gaps between consecutive non-space glyphs
    //        var nonSpaceChars = chars.Where(c => c.Char != " ").ToList();
    //        if (nonSpaceChars.Count == 0)
    //            return string.Empty;

    //        var normalizedGaps = new List<float>();
    //        for (int i = 1; i < nonSpaceChars.Count; i++)
    //        {
    //            float gap = nonSpaceChars[i].R.Left - nonSpaceChars[i - 1].R.Right;
    //            float localHeight = Math.Max(nonSpaceChars[i].R.Height, nonSpaceChars[i - 1].R.Height);
    //            if (localHeight > 0)
    //                normalizedGaps.Add(Math.Max(0f, gap / localHeight));
    //        }

    //        // 2. Determine the adaptive normalized threshold for this line
    //        float splitRatio = computeAdaptiveSplitRatio(normalizedGaps);

    //        // 3. Reconstruct string using non-space glyphs + adaptive threshold
    //        //    (Ignoring raw PDF space entities avoids double-spaces and broken source spaces)
    //        var result = new List<string> { nonSpaceChars[0].Char };

    //        for (int i = 1; i < nonSpaceChars.Count; i++)
    //        {
    //            var prev = nonSpaceChars[i - 1];
    //            var curr = nonSpaceChars[i];

    //            float gap = curr.R.Left - prev.R.Right;
    //            float localHeight = Math.Max(curr.R.Height, prev.R.Height);
    //            float ratio = localHeight > 0 ? gap / localHeight : 0f;

    //            // Optional: tighten threshold slightly when transitioning letter <-> digit or lowercase -> Uppercase
    //            float effectiveThreshold = splitRatio;
    //            if ((char.IsDigit(prev.Char[0]) != char.IsDigit(curr.Char[0])) ||
    //                (char.IsLower(prev.Char[0]) && char.IsUpper(curr.Char[0])))
    //            {
    //                effectiveThreshold *= 0.85f;
    //            }

    //            if (ratio >= effectiveThreshold)
    //                result.Add(spaceRepresentative);

    //            result.Add(curr.Char.ToString());
    //        }

    //        return string.Concat(result);
    //    }

    //    public static void ManageSpaces(Line<CharBox> line, string spaceRepresentative = " ")
    //    {
    //        // Filter out zero-width control artifacts while retaining explicit space boxes
    //        var chars = line.CharBoxs
    //            .Where(c => c.R.Width > 0 || c.Char == " ")
    //            .OrderBy(c => c.R.Left)
    //            .ToList();

    //        if (chars.Count == 0)
    //            return;

    //        // 1. Collect normalized horizontal gaps between consecutive non-space glyphs
    //        var nonSpaceChars = chars.Where(c => c.Char != " ").ToList();
    //        if (nonSpaceChars.Count == 0)
    //            return string.Empty;

    //        var normalizedGaps = new List<float>();
    //        for (int i = 1; i < nonSpaceChars.Count; i++)
    //        {
    //            float gap = nonSpaceChars[i].R.Left - nonSpaceChars[i - 1].R.Right;
    //            float localHeight = Math.Max(nonSpaceChars[i].R.Height, nonSpaceChars[i - 1].R.Height);
    //            if (localHeight > 0)
    //                normalizedGaps.Add(Math.Max(0f, gap / localHeight));
    //        }

    //        // 2. Determine the adaptive normalized threshold for this line
    //        float splitRatio = computeAdaptiveSplitRatio(normalizedGaps);

    //        // 3. Reconstruct string using non-space glyphs + adaptive threshold
    //        //    (Ignoring raw PDF space entities avoids double-spaces and broken source spaces)
    //        var result = new List<string> { nonSpaceChars[0].Char };

    //        for (int i = 1; i < nonSpaceChars.Count; i++)
    //        {
    //            var prev = nonSpaceChars[i - 1];
    //            var curr = nonSpaceChars[i];

    //            float gap = curr.R.Left - prev.R.Right;
    //            float localHeight = Math.Max(curr.R.Height, prev.R.Height);
    //            float ratio = localHeight > 0 ? gap / localHeight : 0f;

    //            // Optional: tighten threshold slightly when transitioning letter <-> digit or lowercase -> Uppercase
    //            float effectiveThreshold = splitRatio;
    //            if ((char.IsDigit(prev.Char[0]) != char.IsDigit(curr.Char[0])) ||
    //                (char.IsLower(prev.Char[0]) && char.IsUpper(curr.Char[0])))
    //            {
    //                effectiveThreshold *= 0.85f;
    //            }

    //            if (ratio >= effectiveThreshold)
    //                result.Add(spaceRepresentative);

    //            result.Add(curr.Char.ToString());
    //        }

    //        return string.Concat(result);
    //    }

    //    /// <summary>
    //    /// Uses 1D 2-means clustering on height-normalized gaps to separate intra-word kerning
    //    /// from inter-word spaces, bounded by safe typography priors [0.18, 0.35].
    //    /// </summary>
    //    private static float computeAdaptiveSplitRatio(List<float> ratios)
    //    {
    //        const float defaultRatio = 0.22f; // ~22% of glyph height is a reliable cross-font baseline
    //        const float minRatio = 0.16f;     // Prevents splitting wide-kerned uppercase letters (e.g. "T O T A L")
    //        const float maxRatio = 0.36f;     // Prevents merging tightly packed table columns/words

    //        if (ratios.Count < 4)
    //            return defaultRatio;

    //        // Ignore huge column gaps (> 1.0x height) so they don't skew the inter-word cluster centroid
    //        var wordScaleRatios = ratios.Where(r => r < 1.0f).ToList();
    //        if (wordScaleRatios.Count < 4)
    //            return defaultRatio;

    //        float cIntra = wordScaleRatios.Min(); // Initial intra-word centroid (tight kerning)
    //        float cInter = wordScaleRatios.Max(); // Initial inter-word centroid (word space)

    //        // If all gaps on the line are uniformly tight (single long word/ID), don't force a split
    //        if (cInter - cIntra < 0.12f)
    //            return Math.Max(defaultRatio, cInter + 0.05f);

    //        // 6 iterations of 1D 2-means convergence
    //        for (int iter = 0; iter < 6; iter++)
    //        {
    //            float mid = (cIntra + cInter) / 2f;
    //            var intraGroup = wordScaleRatios.Where(r => r <= mid).ToList();
    //            var interGroup = wordScaleRatios.Where(r => r > mid).ToList();

    //            if (intraGroup.Count == 0 || interGroup.Count == 0)
    //                break;

    //            cIntra = intraGroup.Average();
    //            cInter = interGroup.Average();
    //        }

    //        // Verify the two clusters are genuinely distinct (inter-word gap at least ~2x intra-word gap)
    //        if (cInter < Math.Max(minRatio, cIntra * 1.8f))
    //            return defaultRatio;

    //        float boundary = (cIntra + cInter) / 2f;
    //        return Math.Clamp(boundary, minRatio, maxRatio);
    //    }
    //}
}