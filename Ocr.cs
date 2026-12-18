//********************************************************************************************
//Author: Sergiy Stoyan
//        s.y.stoyan@gmail.com, sergiy.stoyan@outlook.com, stoyan@cliversoft.com
//        http://www.cliversoft.com
//********************************************************************************************
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Drawing;
using System.Drawing.Imaging;
using RapidOcrNet;
using SkiaSharp;
using System.Runtime.InteropServices;
using System.Drawing;
using System.Drawing.Drawing2D;
using SkiaSharp.Views.Desktop;

namespace Cliver.PdfDocumentParser
{
    /// <summary>
    /// OCR routines
    /// </summary>
    public partial class Ocr : IDisposable
    {
        public void Dispose()
        {
            lock (this)
            {
                engine?.Dispose();
                engine = null;
            }
        }
        ~Ocr()
        {
            Dispose();
        }

        public static Ocr This
        {
            get
            {
                if (_This == null)
                    _This = new Ocr(JsonRoutines.GetUpdated(new Config(), Settings.Config.OcrConfig));
                return _This;
            }
        }
        static Ocr _This = null;

        public static void DisposeThis()
        {
            _This?.Dispose();
            _This = null;
        }

        Ocr(Config config)
        {
            if (config == null)
                throw new Exception($"{nameof(Config)} is not set!");

            defaultConfig = config;
            engine = new RapidOcr();
            engine.InitModels();
        }
        RapidOcrNet.RapidOcr engine = null;
        Config defaultConfig { get; }
        public class Config
        {
            public RapidOcrOptions RapidOcrOptions = RapidOcrOptions.Default;
            //    with
            //{
            //    // 1. Prevent downscaling of 300 DPI pages (default 1024 shrinks A4/Letter pages by >50%)
            //    ImgResize = 2560, // Or set to 0 to disable long-side downscaling completely

            //    // 2. Slightly expand the detected text box so the right-hand tail of '&' isn't clipped
            //    UnClipRatio = 1.8f, // Default is 1.6f; wider box preserves character ascenders/tails

            //    // 3. Preserve aspect ratio during orientation check so glyphs aren't squished horizontally
            //    ClsPreserveAspectRatio = true
            //};
        }

        public static SKBitmap GetSKBitmap(Bitmap b)
        {
            return b.ToSKBitmap();
        }

        //public static SKBitmap GetSKBitmap(Bitmap b)//works well but the built-in method seems to be more effective
        //{
        //    var imageInfo = new SKImageInfo(
        //        b.Width,
        //        b.Height,
        //        SKColorType.Bgra8888,
        //        SKAlphaType.Premul,
        //        SKColorSpace.CreateSrgb());
        //    var skBitmap = new SKBitmap(imageInfo);
        //    // Passing Format32bppPArgb converts any source format on-the-fly without Clone()
        //    BitmapData bmpData = b.LockBits(
        //        new Rectangle(0, 0, b.Width, b.Height),
        //        ImageLockMode.ReadOnly,
        //        PixelFormat.Format32bppPArgb);
        //    try
        //    {
        //        IntPtr srcBase = bmpData.Scan0;
        //        IntPtr dstBase = skBitmap.GetPixels();
        //        int dstRowBytes = skBitmap.RowBytes;
        //        int copyBytesPerRow = b.Width * 4;
        //        byte[] rowBuffer = new byte[copyBytesPerRow];

        //        for (int y = 0; y < b.Height; y++)
        //        {
        //            IntPtr srcRow = srcBase + (y * bmpData.Stride);
        //            IntPtr dstRow = dstBase + (y * dstRowBytes);
        //            Marshal.Copy(srcRow, rowBuffer, 0, copyBytesPerRow);
        //            Marshal.Copy(rowBuffer, 0, dstRow, copyBytesPerRow);
        //        }
        //    }
        //    finally
        //    {
        //        b.UnlockBits(bmpData);
        //    }
        //    return skBitmap;
        //}

        public const double MinimalRotationAngle = 0.15;

        /// <summary>
        /// (!)The source Bitmap is disposed.
        /// </summary>
        /// <param name="b"></param>
        /// <param name="angleDegrees"></param>
        public static void RotateImage(ref Bitmap b, double angleDegrees, Color? fillColor = null)
        {
            if (Math.Abs(angleDegrees) < MinimalRotationAngle)
                return;
            Color bg = fillColor ?? Color.Transparent;
            double rad = angleDegrees * Math.PI / 180.0;
            double cos = Math.Abs(Math.Cos(rad));
            double sin = Math.Abs(Math.Sin(rad));
            int newWidth = (int)Math.Ceiling(b.Width * cos + b.Height * sin);
            int newHeight = (int)Math.Ceiling(b.Width * sin + b.Height * cos);
            // Use 32bppArgb so Graphics.FromImage works even if the source was an indexed format (e.g., 1bpp/8bpp)
            var b2 = new Bitmap(newWidth, newHeight, PixelFormat.Format32bppArgb);
            b2.SetResolution(b.HorizontalResolution, b.VerticalResolution);
            using (Graphics g = Graphics.FromImage(b2))
            {
                g.Clear(bg); // Paints all four empty corner triangles with the chosen/sampled color
                g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                g.SmoothingMode = SmoothingMode.HighQuality;
                g.PixelOffsetMode = PixelOffsetMode.HighQuality;
                g.TranslateTransform(newWidth / 2f, newHeight / 2f);
                g.RotateTransform((float)angleDegrees);
                g.TranslateTransform(-b.Width / 2f, -b.Height / 2f);
                g.DrawImage(b, new Rectangle(0, 0, b.Width, b.Height));
            }
            b.Dispose();
            b = b2;
        }

        public void StraightenImage(ref SKBitmap b, out double angleDegrees, Config config = null)
        {
            var options = (config?.RapidOcrOptions ?? defaultConfig.RapidOcrOptions) with
            {
                ImgResize = 2048,
                DoAngle = true,                  // Must be explicitly true so the cls model runs
                MostAngle = true,                // Majority vote across all text lines on the page
                ClsPreserveAspectRatio = true,   // Required by PP-OCRv5 cls model (letterbox pad instead of stretch)
                ClsThresh = 0.65f                // Lower from 0.9f so 180° detections actually trigger
            };
            OcrResult or = engine.Detect(b, options);
            // 2. Calculate total correction angle (90°/180°/270° + fine 1°-5° skew)
            angleDegrees = getRotationAngle(or);
            RotateImage(ref b, angleDegrees);
        }

        public static void RotateImage(ref SKBitmap b, double angleDegrees)
        {
            if (Math.Abs(angleDegrees) < MinimalRotationAngle)
                return;
            var (newWidth, newHeight) = getRotatedDimensions(b.Width, b.Height, angleDegrees);
            var b2 = new SKBitmap(newWidth, newHeight, b.ColorType, b.AlphaType);
            using (var canvas = new SKCanvas(b2))
            {
                canvas.Clear(SKColors.White);
                canvas.Translate(newWidth / 2f, newHeight / 2f);
                canvas.RotateDegrees((float)angleDegrees);
                canvas.Translate(-b.Width / 2f, -b.Height / 2f);

                using var image = SKImage.FromBitmap(b);
                using var paint = new SKPaint { IsAntialias = true };
                canvas.DrawImage(image, 0, 0, new SKSamplingOptions(SKCubicResampler.Mitchell), paint);
            }
            b.Dispose();
            b = b2;
        }

        private static (int Width, int Height) getRotatedDimensions(int width, int height, double angleDegrees)
        {
            double rad = angleDegrees * Math.PI / 180.0;
            double cos = Math.Abs(Math.Cos(rad));
            double sin = Math.Abs(Math.Sin(rad));

            int newWidth = (int)Math.Ceiling(width * cos + height * sin);
            int newHeight = (int)Math.Ceiling(width * sin + height * cos);
            return (newWidth, newHeight);
        }

        //static double getRotationAngle(OcrResult result)//good bulletproof method but a simpler one is used
        //{
        //    if (result.TextBlocks == null || result.TextBlocks.Length == 0)
        //        return 0;

        //    int verticalBoxes = 0;
        //    int flippedBoxes = 0;

        //    foreach (var block in result.TextBlocks)
        //    {
        //        var p = block.BoxPoints;
        //        double width = Math.Sqrt(Math.Pow(p[1].X - p[0].X, 2) + Math.Pow(p[1].Y - p[0].Y, 2));
        //        double height = Math.Sqrt(Math.Pow(p[3].X - p[0].X, 2) + Math.Pow(p[3].Y - p[0].Y, 2));

        //        if (height > width * 1.2)
        //            verticalBoxes++;

        //        // Trigger flip if cls detected 180° OR if recognition confidence is low (upside-down text)
        //        float avgCharScore = (block.CharScores != null && block.CharScores.Length > 0)
        //            ? block.CharScores.Average()
        //            : 1.0f;

        //        if (block.AngleIndex == 1 || avgCharScore < 0.75f)
        //            flippedBoxes++;
        //    }

        //    bool isSideways = verticalBoxes > result.TextBlocks.Length / 2.0;
        //    bool isFlipped180 = flippedBoxes > result.TextBlocks.Length / 2.0;

        //    // Note: (true, false) MUST be +90 (clockwise) to fix a -90° (CCW) page!
        //    double coarseAngle = (isSideways, isFlipped180) switch
        //    {
        //        (false, false) => 0,     // Upright
        //        (true, false) => 90,    // Page is -90° (CCW) -> rotate +90° (CW) to fix
        //        (false, true) => 180,   // Page is 180° -> rotate 180° to fix
        //        (true, true) => -90    // Page is +90° (CW) -> rotate -90° (CCW) to fix
        //    };

        //    var skewAngles = new List<double>();
        //    foreach (var block in result.TextBlocks)
        //    {
        //        var p = block.BoxPoints;
        //        double dx = isSideways ? (p[3].X - p[0].X) : (p[1].X - p[0].X);
        //        double dy = isSideways ? (p[3].Y - p[0].Y) : (p[1].Y - p[0].Y);

        //        if (Math.Sqrt(dx * dx + dy * dy) < 80) continue;

        //        double angleDeg = Math.Atan2(dy, dx) * (180.0 / Math.PI);
        //        while (angleDeg > 45) angleDeg -= 90;
        //        while (angleDeg < -45) angleDeg += 90;

        //        skewAngles.Add(angleDeg);
        //    }

        //    double fineSkew = 0;
        //    if (skewAngles.Count > 0)
        //    {
        //        skewAngles.Sort();
        //        fineSkew = skewAngles[skewAngles.Count / 2];
        //    }

        //    return coarseAngle - fineSkew;
        //}

        static double getRotationAngle(OcrResult result)
        {
            if (result.TextBlocks == null || result.TextBlocks.Length == 0)
                return 0;

            int verticalBoxes = 0;
            int flippedBoxes = 0;

            foreach (var block in result.TextBlocks)
            {
                var p = block.BoxPoints;
                double width = double.Hypot(p[1].X - p[0].X, p[1].Y - p[0].Y);
                double height = double.Hypot(p[3].X - p[0].X, p[3].Y - p[0].Y);

                if (height > width * 1.2) verticalBoxes++;
                if (block.AngleIndex == 1) flippedBoxes++;
            }

            bool isSideways = verticalBoxes > result.TextBlocks.Length / 2.0;
            bool isFlipped180 = flippedBoxes > result.TextBlocks.Length / 2.0;

            double coarseAngle = (isSideways, isFlipped180) switch
            {
                (false, false) => 0,     // 0° page   -> AngleIndex=0 -> rotate   0°
                (true, false) => 90,    // -90° page -> AngleIndex=0 -> rotate +90° (CW) to upright
                (false, true) => 180,   // 180° page -> AngleIndex=1 -> rotate 180° to upright
                (true, true) => -90    // +90° page -> AngleIndex=1 -> rotate -90° (CCW) to upright
            };

            var skewAngles = new List<double>();
            foreach (var block in result.TextBlocks)
            {
                var p = block.BoxPoints;
                double dx = isSideways ? (p[3].X - p[0].X) : (p[1].X - p[0].X);
                double dy = isSideways ? (p[3].Y - p[0].Y) : (p[1].Y - p[0].Y);

                if (double.Hypot(dx, dy) < 80) continue;

                double angleDeg = Math.Atan2(dy, dx) * (180.0 / Math.PI);
                while (angleDeg > 45) angleDeg -= 90;
                while (angleDeg < -45) angleDeg += 90;

                skewAngles.Add(angleDeg);
            }

            double fineSkew = 0;
            if (skewAngles.Count > 0)
            {
                skewAngles.Sort();
                fineSkew = skewAngles[skewAngles.Count / 2];
            }

            return coarseAngle - fineSkew;
        }

        public List<CharBox> GetCharBoxsSurroundedByRectangle(SKBitmap b, RectangleF r, Config config)
        {
            var d = GetCroppedSKBitmap(b, r);
            return GetCharBoxs(d, config);
        }

        public static SKBitmap GetCroppedSKBitmap(SKBitmap b, RectangleF r)
        {
            SKRectI s = new SKRectI(
               (int)(r.X / Settings.Config.Pdf2ImageResolutionRatio),
               (int)(r.Y / Settings.Config.Pdf2ImageResolutionRatio),
               (int)(r.Right / Settings.Config.Pdf2ImageResolutionRatio),
               (int)(r.Bottom / Settings.Config.Pdf2ImageResolutionRatio)
                );
            var imageBounds = new SKRectI(0, 0, b.Width, b.Height);
            s.Intersect(imageBounds);
            if (Math.Abs(s.Width) < Settings.Constants.CoordinateDeviationMargin || Math.Abs(s.Height) < Settings.Constants.CoordinateDeviationMargin)
                return null;
            var cropped = new SKBitmap(s.Width, s.Height, b.ColorType, b.AlphaType);
            using (var canvas = new SKCanvas(cropped))
            {
                var sourceRect = new SKRect(s.Left, s.Top, s.Right, s.Bottom);
                var destRect = new SKRect(0, 0, s.Width, s.Height);
                canvas.DrawBitmap(b, sourceRect, destRect, SKSamplingOptions.Default);
                canvas.Flush();
            }
            return cropped;
        }

        public List<CharBox> GetCharBoxs(SKBitmap b, Config config)
        {
            OcrResult or = null;
            if (b != null)
                or = engine.Detect(b, config?.RapidOcrOptions ?? defaultConfig.RapidOcrOptions);
            return getCharBoxs(or);
        }

        List<CharBox> getCharBoxs(OcrResult or)
        {
            List<CharBox> cbs = new List<CharBox>();
            if (or == null)
                return cbs;
            foreach (var t in or.TextBlocks)
            {
                if (t.WordResults != null)
                    foreach (var w in t.WordResults)
                    {
                        CharBox cb = new CharBox
                        {
                            Char = w.Text,
                            R = new RectangleF(
                                w.BoxPoints[0].X * Settings.Config.Pdf2ImageResolutionRatio,
                                w.BoxPoints[1].Y * Settings.Config.Pdf2ImageResolutionRatio,
                                (w.BoxPoints[2].X - w.BoxPoints[0].X) * Settings.Config.Pdf2ImageResolutionRatio,
                                (w.BoxPoints[3].Y - w.BoxPoints[1].Y) * Settings.Config.Pdf2ImageResolutionRatio
                                )
                        };
                        cbs.Add(cb);
                    }
                else
                {
                    CharBox cb = new CharBox
                    {
                        Char = t.Text,
                        R = new RectangleF(
                            t.BoxPoints[0].X * Settings.Config.Pdf2ImageResolutionRatio,
                            t.BoxPoints[1].Y * Settings.Config.Pdf2ImageResolutionRatio,
                            (t.BoxPoints[2].X - t.BoxPoints[0].X) * Settings.Config.Pdf2ImageResolutionRatio,
                            (t.BoxPoints[3].Y - t.BoxPoints[1].Y) * Settings.Config.Pdf2ImageResolutionRatio
                            )
                    };
                    cbs.Add(cb);
                }
            }
            return cbs;
        }

        //public string GetHtml(Bitmap b, PageSegMode pageSegMode)
        //{
        //    using (Tesseract.Page page = engine.Process(b, pageSegMode))
        //    {
        //        return page.GetHOCRText(0, false);
        //    }
        //}

        public class CharBox : Page.CharBox
        {
            //public bool AutoInserted = false;
        }

        public static List<Page.Line<CharBox>> GetLinesSurroundedByRectangle(List<CharBox> cbs, RectangleF r, TextAutoInsertSpace textAutoInsertSpace, CharFilter charFilter)
        {
            cbs = GetCharBoxsSurroundedByRectangle(cbs, r);
            return Page.GetLines(cbs, textAutoInsertSpace, charFilter);
        }

        public static List<string> GetTextLinesSurroundedByRectangle(List<CharBox> cbs, RectangleF r, TextAutoInsertSpace textAutoInsertSpace, CharFilter charFilter)
        {
            cbs = GetCharBoxsSurroundedByRectangle(cbs, r);
            return Page.GetLines(cbs, textAutoInsertSpace, charFilter).Select(a => a.GetString()).ToList();
        }

        public static List<CharBox> GetCharBoxsSurroundedByRectangle(List<CharBox> cbs, System.Drawing.RectangleF r)
        {
            return cbs.Where(a => /*selectedR.IntersectsWith(a.R) || */r.Contains(a.R)).ToList();
        }
    }
}
