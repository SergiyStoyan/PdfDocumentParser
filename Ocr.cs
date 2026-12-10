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
                    _This = new Ocr(Settings.Config.OcrConfig);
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

            this.config = config;
            engine = new RapidOcr();
            engine.InitModels();
        }
        RapidOcrNet.RapidOcr engine = null;
        Config config;
        public class Config
        {
            public RapidOcrOptions RapidOcrOptions = RapidOcrOptions.Default with
            {
                // 1. Prevent downscaling of 300 DPI pages (default 1024 shrinks A4/Letter pages by >50%)
                ImgResize = 2560, // Or set to 0 to disable long-side downscaling completely

                // 2. Slightly expand the detected text box so the right-hand tail of '&' isn't clipped
                UnClipRatio = 1.8f, // Default is 1.6f; wider box preserves character ascenders/tails

                // 3. Preserve aspect ratio during orientation check so glyphs aren't squished horizontally
                ClsPreserveAspectRatio = true
            };
        }

        public static SKBitmap GetSKBitmap(Bitmap b)
        {
            var imageInfo = new SKImageInfo(
                b.Width,
                b.Height,
                SKColorType.Bgra8888,
                SKAlphaType.Premul,
                SKColorSpace.CreateSrgb());
            var skBitmap = new SKBitmap(imageInfo);
            // Passing Format32bppPArgb converts any source format on-the-fly without Clone()
            BitmapData bmpData = b.LockBits(
                new Rectangle(0, 0, b.Width, b.Height),
                ImageLockMode.ReadOnly,
                PixelFormat.Format32bppPArgb);
            try
            {
                IntPtr srcBase = bmpData.Scan0;
                IntPtr dstBase = skBitmap.GetPixels();
                int dstRowBytes = skBitmap.RowBytes;
                int copyBytesPerRow = b.Width * 4;
                byte[] rowBuffer = new byte[copyBytesPerRow];

                for (int y = 0; y < b.Height; y++)
                {
                    IntPtr srcRow = srcBase + (y * bmpData.Stride);
                    IntPtr dstRow = dstBase + (y * dstRowBytes);
                    Marshal.Copy(srcRow, rowBuffer, 0, copyBytesPerRow);
                    Marshal.Copy(rowBuffer, 0, dstRow, copyBytesPerRow);
                }
            }
            finally
            {
                b.UnlockBits(bmpData);
            }
            return skBitmap;
        }

        //public enum CombinationMode
        //    {
        //    ExceptionOnMissingField,
        //    SetMissingFieldWithDefault
        //}
        public static void SetCombined<T>(/*CombinationMode combinationMode, */ T t, params object[] os)
        {
            var ns2fi = ReflectionRoutines.GetFieldInfos(os[0]);
            foreach (var fi in ns2fi.Values)
            {
                var v = getValue(fi, os);
                //if (v == null)
                //    if (combinationMode == CombinationMode.ExceptionOnMissingField)
                //        throw new Exception($"Field {fi.Name} is not set");
                fi.SetValue(t, v ?? fi.FieldType.GetDefault());
            }

            object getValue(System.Reflection.FieldInfo fi, object[] os)
            {
                foreach (var o in os)
                {
                    var v = fi.GetValue(o);
                    if (v != null)
                        return v;
                }
                return null;
            }
        }
        public static void GetSingular<T>(/*CombinationMode combinationMode, */ T t, params object[] os)
        {
            var ns2fi = ReflectionRoutines.GetFieldInfos(os[0]);
            foreach (var fi in ns2fi.Values)
            {
                var v = getValue(fi, os);
                //if (v == null)
                //    if (combinationMode == CombinationMode.ExceptionOnMissingField)
                //        throw new Exception($"Field {fi.Name} is not set");
                fi.SetValue(t, v ?? fi.FieldType.GetDefault());
            }

            object getValue(System.Reflection.FieldInfo fi, object[] os)
            {
                foreach (var o in os)
                {
                    var v = fi.GetValue(o);
                    if (v != null)
                        return v;
                }
                return null;
            }
        }

        public int DetectOrientationAngle(SKBitmap bitmap)
        {
            var options = RapidOcrOptions.Default with
            {
                DoAngle = true,
                MostAngle = true, // Use majority vote across all lines on the page
                ClsThresh = 0.7f  // Lower threshold slightly if 180° flips are being missed
            };
            OcrResult result = engine.Detect(bitmap, options);
            if (result.TextBlocks.Length == 0)
                return 0;
            // Count how many text boxes are vertical (height > width)
            int verticalBoxes = result.TextBlocks.Count(b =>
            {
                float width = Math.Abs(b.BoxPoints[1].X - b.BoxPoints[0].X);
                float height = Math.Abs(b.BoxPoints[2].Y - b.BoxPoints[0].Y);
                return height > width * 1.2f;
            });
            bool isSideways = verticalBoxes > result.TextBlocks.Length / 2;
            if (!isSideways)
            {
                // AngleIndex == 1 means the 0/180 classifier flipped it 180 degrees
                bool isUpsideDown = result.TextBlocks.Count(b => b.AngleIndex == 1) > result.TextBlocks.Length / 2;
                return isUpsideDown ? 180 : 0;
            }
            // Rotate 90 degrees clockwise and check if it is now upright (0) or upside-down (180)
            using var rotated90 = GetRotated(bitmap, 90);
            OcrResult rotatedResult = engine.Detect(rotated90, options);
            bool isRotatedUpsideDown = rotatedResult.TextBlocks.Count(b => b.AngleIndex == 1) > rotatedResult.TextBlocks.Length / 2;
            return isRotatedUpsideDown ? 270 : 90;
        }

        public static SKBitmap GetRotated(SKBitmap source, int angle)
        {
            // Normalize angle to 0, 90, 180, or 270
            angle = ((angle % 360) + 360) % 360;
            if (angle == 0)
                return source.Copy();
            // Swap width and height if rotating 90 or 270 degrees
            bool swapDimensions = angle == 90 || angle == 270;
            int newWidth = swapDimensions ? source.Height : source.Width;
            int newHeight = swapDimensions ? source.Width : source.Height;
            var rotated = new SKBitmap(newWidth, newHeight, source.ColorType, source.AlphaType);
            using (var canvas = new SKCanvas(rotated))
            {
                // Move origin to the center of the new canvas, rotate, and shift back
                canvas.Translate(newWidth / 2f, newHeight / 2f);
                canvas.RotateDegrees(angle);
                canvas.Translate(-source.Width / 2f, -source.Height / 2f);

                canvas.DrawBitmap(source, 0, 0, SKSamplingOptions.Default);
                canvas.Flush();
            }
            return rotated;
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
            List<CharBox> cbs = new List<CharBox>();
            if (b == null)
                return cbs;
            var or = engine.Detect(b, config?.RapidOcrOptions ?? this.config.RapidOcrOptions);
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

        //public Bitmap CardinalDeskew(Bitmap b)//!!!debug
        //{
        //    Bitmap b2 = new Bitmap(b.Width, b.Height);
        //    using (Graphics g = Graphics.FromImage(b2))
        //    {
        //        Tesseract.Page page = getPage(b);
        //        Tesseract.PixToBitmapConverter c = new PixToBitmapConverter();
        //        using (var i = page.GetIterator())
        //        {
        //            do
        //            {
        //                string t = i.GetText(PageIteratorLevel.Block);

        //                Pix p = i.GetImage(PageIteratorLevel.Block, 0, out int x, out int y).Deskew(out Scew scew);
        //              //p=  p.Rotate(scew.Angle, RotationMethod.AreaMap);
        //                Bitmap b_ = c.Convert(p);
        //                //System.Drawing.Imaging.BitmapData bd = b2.LockBits(new Rectangle(0, 0, w, h), System.Drawing.Imaging.ImageLockMode.ReadOnly, System.Drawing.Imaging.PixelFormat.Format32bppArgb);
        //                 //   System.Runtime.InteropServices.Marshal.Copy(bd.Scan0, rawImageData, 0, w * h);
        //                 //bitmap.UnlockBits(bd);                        
        //                    g.DrawImage(b_, x, y);                 

        //                //string t3 = i.GetText(PageIteratorLevel.Para);
        //            } while (i.Next(PageIteratorLevel.Block));
        //        }
        //    }
        //    b.Dispose();
        //    return b2;
        //}
    }
}
