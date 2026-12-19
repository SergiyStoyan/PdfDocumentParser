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
using System.Drawing.Drawing2D;
using SkiaSharp.Views.Desktop;

namespace Cliver.PdfDocumentParser
{
    public static class ImageRoutines
    {
        /// <summary>
        /// (!)The source SKBitmap is disposed.
        /// </summary>
        /// <param name="b"></param>
        /// <param name="factor"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentNullException"></exception>
        /// <exception cref="ArgumentOutOfRangeException"></exception>
        /// <exception cref="InvalidOperationException"></exception>
        public static void Scale(ref SKBitmap b, float factor)
        {
            if (b == null)
                throw new ArgumentNullException(nameof(b));
            if (factor <= 0)
                throw new ArgumentOutOfRangeException(nameof(factor), "Scale factor must be greater than zero.");
            if (Math.Abs(factor - 1f) < 0.0001f)
                return;

            int newWidth = Math.Max(1, (int)Math.Round(b.Width * factor));
            int newHeight = Math.Max(1, (int)Math.Round(b.Height * factor));

            var info = new SKImageInfo(newWidth, newHeight, b.ColorType, b.AlphaType);
            var sampling = new SKSamplingOptions(SKCubicResampler.Mitchell);

            var b2 = b.Resize(info, sampling) ?? throw new InvalidOperationException("Failed to resize SKBitmap.");
            b.Dispose();
            b = b2;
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

        public enum Rotations
        {
            NONE = 0,
            Clockwise90 = 90,
            Clockwise180 = 180,
            Clockwise270 = 270,
        }
        /// <summary>
        /// (!)The source SKBitmap is disposed.
        /// </summary>
        /// <param name="b"></param>
        /// <param name="rotation"></param>
        public static void RotateOrthogonal(ref SKBitmap b, Rotations rotation)
        {
            if (rotation == Rotations.NONE)
                return;
            bool swapDimensions = rotation == Rotations.Clockwise90 || rotation == Rotations.Clockwise270;
            int newWidth = swapDimensions ? b.Height : b.Width;
            int newHeight = swapDimensions ? b.Width : b.Height;

            var rotated = new SKBitmap(newWidth, newHeight, b.ColorType, b.AlphaType);

            using (var canvas = new SKCanvas(rotated))
            {
                canvas.Translate(newWidth / 2f, newHeight / 2f);
                canvas.RotateDegrees((float)rotation);
                canvas.DrawBitmap(b, -b.Width / 2f, -b.Height / 2f, SKSamplingOptions.Default);
            }

            b.Dispose();
            b = rotated;
        }

        /// <summary>
        /// (!)The source Bitmap is disposed.
        /// </summary>
        /// <param name="b"></param>
        /// <param name="angleDegrees"></param>
        public static void Rotate(ref Bitmap b, double angleDegrees, Color? fillColor = null)
        {
            if (Math.Abs(angleDegrees) < Settings.Constants.MinimalImageRotationAngle)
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

        /// <summary>
        /// (!)The source SKBitmap is disposed.
        /// </summary>
        /// <param name="b"></param>
        /// <param name="angleDegrees"></param>
        /// <param name="fillColor"></param>
        public static void Rotate(ref SKBitmap b, double angleDegrees, SKColor? fillColor = null)
        {
            if (Math.Abs(angleDegrees) < Settings.Constants.MinimalImageRotationAngle)
                return;
            SKColor bg = fillColor ?? SKColor.Empty;
            var (newWidth, newHeight) = getRotatedDimensions(b.Width, b.Height, angleDegrees);
            var b2 = new SKBitmap(newWidth, newHeight, b.ColorType, b.AlphaType);
            using (var canvas = new SKCanvas(b2))
            {
                canvas.Clear(bg);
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
    }
}
