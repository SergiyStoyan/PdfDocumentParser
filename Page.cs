//********************************************************************************************
//Author: Sergiy Stoyan
//        s.y.stoyan@gmail.com, sergiy.stoyan@outlook.com, stoyan@cliversoft.com
//        http://www.cliversoft.com
//********************************************************************************************
using Emgu.CV;
using SkiaSharp;
using SkiaSharp.Views.Desktop;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;

namespace Cliver.PdfDocumentParser
{
    /// <summary>
    /// pdf page parsing API
    /// </summary>
    public partial class Page : IDisposable
    {
        internal Page(PageCollection pageCollection, int pageI)
        {
            PageCollection = pageCollection;
            Number = pageI;
        }
        public readonly int Number;
        public readonly PageCollection PageCollection;

        ~Page()
        {
            Dispose();
        }

        public void Dispose()
        {
            lock (this)
            {
                _skBitmap?.Dispose();
                _skBitmap = null;
                _activeTemplateBitmap?.Dispose();
                _activeTemplateBitmap = null;
                _activeTemplateSKBitmap?.Dispose();
                _activeTemplateSKBitmap = null;
                _activeTemplateCvImage?.Dispose();
                _activeTemplateCvImage = null;
                _activeTemplateImageData = null;
                _pdfCharBoxs = null;
                _activeTemplateOcrCharBoxs = null;
                fieldNames2fieldActualInfos.Clear();
            }
        }

        internal SKBitmap SKBitmap
        {
            get
            {
                if (_skBitmap == null)//!!!consider switch SKBitmap
                    _skBitmap = Pdf.RenderSKBitmap(PageCollection.PdfFile, Number, Settings.Config.PdfPageImageResolution);
                return _skBitmap;
            }
        }
        SKBitmap _skBitmap;

        internal void OnActiveTemplateUpdating(Template newTemplate)
        {
            if (PageCollection.ActiveTemplate == null)
                return;

            if (newTemplate == null
                || newTemplate.PageRotation != PageCollection.ActiveTemplate.PageRotation
                || !Serialization.Json.IsEqual(newTemplate.Deskew, PageCollection.ActiveTemplate.Deskew)
                || newTemplate.ScalingAnchorId != PageCollection.ActiveTemplate.ScalingAnchorId
                || newTemplate.ScalingAnchorId != null && !Serialization.Json.IsEqual(newTemplate.GetScalingAnchor(), PageCollection.ActiveTemplate.GetScalingAnchor())
                || newTemplate.BitmapPreprocessorClassDefinition != PageCollection.ActiveTemplate.BitmapPreprocessorClassDefinition
                )
            {
                _activeTemplateImageData = null;
                _activeTemplateBitmap?.Dispose();
                _activeTemplateBitmap = null;
                _activeTemplateSKBitmap?.Dispose();
                _activeTemplateSKBitmap = null;
                _activeTemplateOcrCharBoxs = null;
                _activeTemplateCvImage?.Dispose();
                _activeTemplateCvImage = null;
            }
            else if (!Serialization.Json.IsEqual(newTemplate.OcrConfig, PageCollection.ActiveTemplate.OcrConfig)
                || !Serialization.Json.IsEqual(
                    newTemplate.Fields.Where(a => a is Template.Field.Ocr).Select(a => ((Template.Field.Ocr)a).OcrConfig).ToList(),
                    PageCollection.ActiveTemplate.Fields.Where(a => a is Template.Field.Ocr).Select(a => ((Template.Field.Ocr)a).OcrConfig).ToList()
                    )
                )
            {
                Ocr.DisposeThis();
                _activeTemplateOcrCharBoxs = null;
            }

            if (!Serialization.Json.IsEqual(PageCollection.ActiveTemplate, newTemplate))
            {
                anchorIds2anchorActualInfo.Clear();
                fieldNames2fieldActualInfos.Clear();
            }
        }

        internal Bitmap GetRectangleFromActiveTemplateBitmap(float x, float y, float w, float h)
        {
            Rectangle r = new Rectangle(0, 0, ActiveTemplateBitmap.Width, ActiveTemplateBitmap.Height);
            r.Intersect(new Rectangle((int)x, (int)y, (int)w, (int)h));
            if (r.Width < 1 || r.Height < 1)
                return null;
            return ActiveTemplateBitmap.Clone(r, ActiveTemplateBitmap.PixelFormat);
            //return Cliver.Win.ImageRoutines.GetCopy(ActiveTemplateBitmap, r);
        }

        internal Bitmap ActiveTemplateBitmap
        {
            get
            {
                if (_activeTemplateBitmap == null)
                {
                    if (PageCollection.ActiveTemplate == null)
                        return null;
                    _activeTemplateBitmap = ActiveTemplateSKBitmap.ToBitmap();
                }
                return _activeTemplateBitmap;
            }
        }
        Bitmap _activeTemplateBitmap = null;

        internal SKBitmap ActiveTemplateSKBitmap
        {
            get
            {
                if (_activeTemplateSKBitmap == null)
                {
                    _activeTemplateImageData = null;
                    _activeTemplateBitmap?.Dispose();
                    _activeTemplateBitmap = null;
                    _activeTemplateSKBitmap?.Dispose();
                    _activeTemplateSKBitmap = null;
                    _activeTemplateOcrCharBoxs = null;
                    _activeTemplateCvImage?.Dispose();
                    _activeTemplateCvImage = null;

                    if (PageCollection.ActiveTemplate == null)
                        return null;

                    _activeTemplateSKBitmap = SKBitmap.Copy();
                    //_activeTemplateSKBitmap.SetResolution(Bitmap.HorizontalResolution, Bitmap.VerticalResolution);

                    switch (PageCollection.ActiveTemplate.PageRotation)
                    {
                        case Template.PageRotations.NONE:
                            RotationAngle = 0;
                            break;
                        case Template.PageRotations.Clockwise90:
                            ImageRoutines.RotateOrthogonal(ref _activeTemplateSKBitmap, ImageRoutines.Rotations.Clockwise90);
                            RotationAngle = 90;
                            break;
                        case Template.PageRotations.Clockwise180:
                            ImageRoutines.RotateOrthogonal(ref _activeTemplateSKBitmap, ImageRoutines.Rotations.Clockwise180);
                            RotationAngle = 180;
                            break;
                        case Template.PageRotations.Clockwise270:
                            ImageRoutines.RotateOrthogonal(ref _activeTemplateSKBitmap, ImageRoutines.Rotations.Clockwise270);
                            RotationAngle = -90;
                            break;
                        case Template.PageRotations.AutoDetection:
                            if (PageCollection.ActiveTemplate.UsesOCR())//ignore if not OCR
                                try
                                {
                                    Ocr.This.StraightenImage(ref _activeTemplateSKBitmap, out double angleDegrees, JsonRoutines.GetUpdated(new Ocr.Config(), PageCollection.ActiveTemplate.OcrConfig));
                                    RotationAngle = angleDegrees;
                                }
                                catch (Exception e)//on page with no text
                                {
                                    Log.Warning2(e);
                                }
                                finally
                                {
                                }
                            break;
                        default:
                            throw new Exception("Unknown option: " + PageCollection.ActiveTemplate.PageRotation);
                    }

                    if (PageCollection.ActiveTemplate.UsesOCR())//ignore if not OCR
                    {
                        if (PageCollection.ActiveTemplate.Deskew != null)
                        {
                            Bitmap b = _activeTemplateSKBitmap.ToBitmap();
                            Deskewer.Deskew(ref b, PageCollection.ActiveTemplate.Deskew);//!!!consider to rewrite for SKBitmap
                            _activeTemplateSKBitmap = b.ToSKBitmap();
                            b.Dispose();
                        }

                        if (PageCollection.ActiveTemplate.BitmapPreprocessor != null)
                            PageCollection.ActiveTemplate.BitmapPreprocessor.GetProcessed(ref _activeTemplateSKBitmap);//!!!consider to switch to SKBitmpa

                        if (PageCollection.ActiveTemplate.ScalingAnchorId != null)
                        {
                            DetectedImageScale = detectScaleByScalingAnchor();
                            if (DetectedImageScale == 0)
                                Log.Warning("Could not detect image scale.");
                            else if (DetectedImageScale != 1)
                                ImageRoutines.Scale(ref _activeTemplateSKBitmap, 1f / DetectedImageScale);
                            Log.Inform("Detected image scale: " + DetectedImageScale);
                        }
                        else
                            DetectedImageScale = -1;
                    }
                }
                return _activeTemplateSKBitmap;
            }
        }
        SKBitmap _activeTemplateSKBitmap;

        public float DetectedImageScale { get; private set; } = -1;

        public double RotationAngle { get; private set; } = -1;

        internal ImageData ActiveTemplateImageData
        {
            get
            {
                if (_activeTemplateImageData == null)
                    _activeTemplateImageData = new ImageData(ActiveTemplateBitmap);
                return _activeTemplateImageData;
            }
        }
        ImageData _activeTemplateImageData;

        internal CvImage ActiveTemplateCvImage
        {
            get
            {
                if (_activeTemplateCvImage == null)
                    _activeTemplateCvImage = new CvImage(ActiveTemplateBitmap);
                return _activeTemplateCvImage;
            }
        }
        CvImage _activeTemplateCvImage;

        internal List<Pdf.CharBox> PdfCharBoxs
        {
            get
            {
                if (_pdfCharBoxs == null)
                    _pdfCharBoxs = Pdf.GetCharBoxsFromPage(PageCollection.PdfDocument, Number, true);
                return _pdfCharBoxs;
            }
        }
        List<Pdf.CharBox> _pdfCharBoxs;

        public bool IsScan { get { return PdfCharBoxs.Count < 1; } }

        internal Size Size
        {
            get
            {
                if (_size == Size.Empty)
                {
                    var r = PageCollection.PdfDocument.GetPage(Number).GetPageSize();
                    _size = new System.Drawing.Size((int)r.GetWidth(), (int)r.GetHeight());
                }
                return _size;
            }
        }
        Size _size = Size.Empty;

        internal List<Ocr.CharBox> ActiveTemplateOcrCharBoxs
        {
            get
            {
                if (_activeTemplateOcrCharBoxs == null)
                    _activeTemplateOcrCharBoxs = Ocr.This.GetCharBoxs(ActiveTemplateSKBitmap, JsonRoutines.GetUpdated(new Ocr.Config(), PageCollection.ActiveTemplate.OcrConfig));
                return _activeTemplateOcrCharBoxs;
            }
        }
        List<Ocr.CharBox> _activeTemplateOcrCharBoxs;

        float detectScaleByScalingAnchor()
        {
            Template.Anchor.CvImage sda = PageCollection.ActiveTemplate.GetScalingAnchor();
            if (sda == null)
                return 0;
            CvImage searchRectangleCI;
            if (sda.SearchRectangleMargin >= 0)
            {
                RectangleF sr = getSearchRectangle(sda.Rectangle(), sda.SearchRectangleMargin);
                using (Bitmap b = GetRectangleFromActiveTemplateBitmap(sr.X / Settings.Config.Pdf2ImageResolutionRatio, sr.Y / Settings.Config.Pdf2ImageResolutionRatio, sr.Width / Settings.Config.Pdf2ImageResolutionRatio, sr.Height / Settings.Config.Pdf2ImageResolutionRatio))
                {
                    if (b == null)
                        throw new Exception("The scaling anchor's rectangle is null.");
                    searchRectangleCI = new CvImage(b);
                }
            }
            else
                searchRectangleCI = ActiveTemplateCvImage;
            CvImage.Match m = sda.Image.FindBestMatchWithinImage(searchRectangleCI, sda.Threshold, sda.ScaleDeviation, PageCollection.ActiveTemplate.CvImageScalePyramidStep);
            if (m != null)
                return m.Scale;
            return 0;
        }

        public Color GetColor(float x, float y)
        {
            return ActiveTemplateBitmap.GetPixel((int)Math.Round(x / Settings.Config.Pdf2ImageResolutionRatio), (int)Math.Round(y / Settings.Config.Pdf2ImageResolutionRatio));
        }
    }
}