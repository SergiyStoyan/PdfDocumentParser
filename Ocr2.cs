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
        public static SKBitmap GetSKBitmap(Bitmap b)
        {
            return GetSKBitmap(b, new RectangleF(0, 0, b.Width, b.Height));
        }

        public static SKBitmap GetSKBitmap(Bitmap b, RectangleF f)
        {
            var r = new Rectangle(
                (int)(f.X / Settings.Config.Pdf2ImageResolutionRatio),
                (int)(f.Y / Settings.Config.Pdf2ImageResolutionRatio),
                (int)(f.Width / Settings.Config.Pdf2ImageResolutionRatio),
                (int)(f.Height / Settings.Config.Pdf2ImageResolutionRatio)
                );
            r.Intersect(new Rectangle(0, 0, b.Width, b.Height));
            if (Math.Abs(r.Width) < Settings.Constants.CoordinateDeviationMargin || Math.Abs(r.Height) < Settings.Constants.CoordinateDeviationMargin)
                return null;
            var imageInfo = new SKImageInfo(
                r.Width,
                r.Height,
                SKColorType.Bgra8888,
                SKAlphaType.Premul,
                SKColorSpace.CreateSrgb());
            var skBitmap = new SKBitmap(imageInfo);
            // Ensure source Bitmap is 32-bit BGRA
            Bitmap lockTarget = b;
            bool createdClone = false;
            if (b.PixelFormat != PixelFormat.Format32bppArgb)
            {
                lockTarget = b.Clone(r, PixelFormat.Format32bppArgb);
                createdClone = true;
            }
            try
            {
                // Lock ONLY the cropped region in memory
                BitmapData bmpData = lockTarget.LockBits(
                    createdClone ? new Rectangle(0, 0, r.Width, r.Height) : r,
                    ImageLockMode.ReadOnly,
                    PixelFormat.Format32bppArgb);
                try
                {
                    IntPtr srcBase = bmpData.Scan0;
                    IntPtr dstBase = skBitmap.GetPixels();
                    int dstRowBytes = skBitmap.RowBytes;
                    int copyBytesPerRow = r.Width * 4;
                    byte[] rowBuffer = new byte[copyBytesPerRow];
                    for (int y = 0; y < r.Height; y++)
                    {
                        IntPtr srcRow = srcBase + (y * bmpData.Stride);
                        IntPtr dstRow = dstBase + y * dstRowBytes;
                        Marshal.Copy(srcRow, rowBuffer, 0, copyBytesPerRow);
                        Marshal.Copy(rowBuffer, 0, dstRow, copyBytesPerRow);
                    }
                }
                finally
                {
                    lockTarget.UnlockBits(bmpData);
                }
            }
            finally
            {
                if (createdClone)
                    lockTarget.Dispose();
            }
            return skBitmap;
        }

        public List<CharBox> GetCharBoxsSurroundedByRectangle2(Bitmap b, RectangleF r, RapidOcrOptions rapidOcrOptions = null)
        {
            using SKBitmap sKBitmap = GetSKBitmap(b, r);
            var or = engine2.Detect(sKBitmap, rapidOcrOptions ?? config.RapidOcrOptions);
            List<CharBox> cbs = new List<CharBox>();
            foreach (var t in or.TextBlocks)
            {
                if (t.WordResults != null)
                    foreach (var w in t.WordResults)
                    {
                        CharBox cb = new CharBox
                        {
                            Char = w.Text,
                            R = new RectangleF(
                                (w.BoxPoints[0].X + r.X) * Settings.Config.Pdf2ImageResolutionRatio,
                                (w.BoxPoints[1].Y + r.Y) * Settings.Config.Pdf2ImageResolutionRatio,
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
                            (t.BoxPoints[0].X + r.X) * Settings.Config.Pdf2ImageResolutionRatio,
                            (t.BoxPoints[1].Y + r.Y) * Settings.Config.Pdf2ImageResolutionRatio,
                            (t.BoxPoints[2].X - t.BoxPoints[0].X) * Settings.Config.Pdf2ImageResolutionRatio,
                            (t.BoxPoints[3].Y - t.BoxPoints[1].Y) * Settings.Config.Pdf2ImageResolutionRatio
                            )
                    };
                    cbs.Add(cb);
                }
            }
            return cbs;
        }

        //public List<string> GetTextLinesSurroundedByRectangle2(Bitmap b, RectangleF r, RapidOcrOptions rapidOcrOptions = null)
        //{
        //    var ls = GetLinesSurroundedByRectangle2(b, r, rapidOcrOptions);
        //    return ls.Select(a => string.Join(" ", a.CharBoxs.Select(b => b.Char))).ToList();
        //}
    }
}
