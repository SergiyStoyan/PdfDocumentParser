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
using TesseractOCR;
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

            engine = new Engine(@"./tessdata", config.Language, config.EngineMode);
            if (config.VariableNames2value != null)
            {
                string m1 = "Could not set Tesseract variable: ";
                foreach (var v in config.VariableNames2value)
                    if (v.Value is string)
                    {
                        if (!engine.SetVariable(v.Key, (string)v.Value))
                            throw new Exception(m1 + v.ToString());
                    }
                    else if (v.Value is int)
                    {
                        if (!engine.SetVariable(v.Key, (int)v.Value))
                            throw new Exception(m1 + v.ToString());
                    }
                    else if (v.Value is double)
                    {
                        if (!engine.SetVariable(v.Key, (double)v.Value))
                            throw new Exception(m1 + v.ToString());
                    }
                    else if (v.Value is bool)
                    {
                        if (!engine.SetVariable(v.Key, (bool)v.Value))
                            throw new Exception(m1 + v.ToString());
                    }
                    else
                        throw new Exception(m1 + v.ToString() + " Not supported type.");
            }

            engine2 = new RapidOcr();
            engine2.InitModels();
        }
        Config config;
        public class Config
        {
            public TesseractOCR.Enums.Language Language = TesseractOCR.Enums.Language.English;
            public TesseractOCR.Enums.EngineMode EngineMode = TesseractOCR.Enums.EngineMode.Default;
            public Dictionary<string, object> VariableNames2value = null;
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

        TesseractOCR.Engine engine = null;
        RapidOcrNet.RapidOcr engine2 = null;

        ~Ocr()
        {
            Dispose();
        }

        public void Dispose()
        {
            lock (this)
            {
                engine?.Dispose();
                engine = null;
                engine2?.Dispose();
                engine2 = null;
            }
        }

        public static TesseractOCR.Pix.Image GetTesseractImage(Bitmap bitmap)
        {
            using var stream = new MemoryStream();
            // PNG is lossless and compact; ImageFormat.Bmp is slightly faster if CPU speed matters
            bitmap.Save(stream, ImageFormat.Png);
            return TesseractOCR.Pix.Image.LoadFromMemory(stream.ToArray());
        }

        public int DetectOrientationAngle(TesseractOCR.Pix.Image b, out float confidence)
        {
            using (TesseractOCR.Page page = engine.Process(b, TesseractOCR.Enums.PageSegMode.OsdOnly))
            {
                page.DetectOrientation(out int o, out confidence);
                return o;
            }
        }

        public List<CharBox> GetCharBoxsSurroundedByRectangle(TesseractOCR.Pix.Image b, RectangleF r, TesseractOCR.Enums.PageSegMode pageSegMode)
        {
            r = new RectangleF(r.X / Settings.Config.Pdf2ImageResolutionRatio, r.Y / Settings.Config.Pdf2ImageResolutionRatio, r.Width / Settings.Config.Pdf2ImageResolutionRatio, r.Height / Settings.Config.Pdf2ImageResolutionRatio);
            r.Intersect(new Rectangle(0, 0, b.Width, b.Height));
            if (Math.Abs(r.Width) < Settings.Constants.CoordinateDeviationMargin || Math.Abs(r.Height) < Settings.Constants.CoordinateDeviationMargin)
                return null;
            using (TesseractOCR.Page page = engine.Process(b, new Rect((int)r.X, (int)r.Y, (int)r.Width, (int)r.Height), pageSegMode))
            {
                return getCharBoxs(page);
            }
        }

        public List<CharBox> GetCharBoxs(TesseractOCR.Pix.Image b, TesseractOCR.Enums.PageSegMode pageSegMode)
        {
            using (TesseractOCR.Page page = engine.Process(b, pageSegMode))
            {
                return getCharBoxs(page);
            }
        }
        List<CharBox> getCharBoxs(TesseractOCR.Page page)
        {
            List<CharBox> cbs = new List<CharBox>();

            foreach (var block in page.Layout)
            {
                foreach (var paragraph in block.Paragraphs)
                {
                    foreach (var textLine in paragraph.TextLines)
                    {
                        foreach (var word in textLine.Words)
                        {
                            foreach (var symbol in word.Symbols)
                            {
                                if (symbol.BoundingBox.HasValue)
                                {
                                    var r = symbol.BoundingBox.Value;
                                    cbs.Add(new CharBox
                                    {
                                        Char = symbol.Text,
                                        R = new RectangleF(r.X1 * Settings.Config.Pdf2ImageResolutionRatio, r.Y1 * Settings.Config.Pdf2ImageResolutionRatio, r.Width * Settings.Config.Pdf2ImageResolutionRatio, r.Height * Settings.Config.Pdf2ImageResolutionRatio)
                                    });
                                }
                            }
                        }
                    }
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
