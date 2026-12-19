//********************************************************************************************
//Author: Sergiy Stoyan
//        s.y.stoyan@gmail.com, sergiy.stoyan@outlook.com, stoyan@cliversoft.com
//        http://www.cliversoft.com
//********************************************************************************************
using Newtonsoft.Json.Linq;
using RapidOcrNet;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;

namespace Cliver.PdfDocumentParser
{
    /// <summary>
    /// parsing rules corresponding to certain pdf document layout
    /// </summary>
    public partial class Template
    {
        public JObject OcrConfig = null;//Ocr.Config

        public CharFilter CharFilter;

        public Field.OcrModes OcrMode = 0;
        internal bool AdjustLineBorders
        {
            get { return OcrMode.HasFlag(Field.OcrModes.AdjustLineBorders); }
            set
            {
                if (value) OcrMode |= Field.OcrModes.AdjustLineBorders;
                else OcrMode &= ~Field.OcrModes.AdjustLineBorders;
            }
        }
        internal bool SingleFieldFromFieldImage
        {
            get { return OcrMode.HasFlag(Field.OcrModes.SingleFieldFromFieldImage); }
            set
            {
                if (value) OcrMode |= Field.OcrModes.SingleFieldFromFieldImage;
                else OcrMode &= ~Field.OcrModes.SingleFieldFromFieldImage;
            }
        }
        internal bool ColumnCellFromCellImage
        {
            get { return OcrMode.HasFlag(Field.OcrModes.ColumnCellFromCellImage); }
            set
            {
                if (value) OcrMode |= Field.OcrModes.ColumnCellFromCellImage;
                else OcrMode &= ~Field.OcrModes.ColumnCellFromCellImage;
            }
        }

        public int LinePaddingY = 1;

        public PageRotations PageRotation = PageRotations.AutoDetection;
        public enum PageRotations
        {
            AutoDetection = 1,
            NONE = 0,
            Clockwise90 = 90,
            Clockwise180 = 180,
            Clockwise270 = 270,
        }

        public Deskewer.Config Deskew = null;

        public int CvImageScalePyramidStep = 2;

        public int ScalingAnchorId = -1;

        public Anchor.CvImage GetScalingAnchor()
        {
            return (Anchor.CvImage)Anchors?.FirstOrDefault(a => a.Id == ScalingAnchorId);
        }

        //public List<CvImage> SubtractingImages;
        //public class CvImage
        //{
        //    public PdfDocumentParser.CvImage Image;
        //    public float Threshold = 0.70f;
        //    public float ScaleDeviation = 0.05f;
        //}

        public string BitmapPreprocessorClassDefinition = null;
        //public bool PreprocessBitmap { get { return !string.IsNullOrWhiteSpace(Compiler.GetOnlyCode(BitmapPreprocessorClassDefinition)); } }

        internal BitmapPreprocessor BitmapPreprocessor
        {
            get
            {
                if (bitmapPreprocessor == null)
                {
                    if (string.IsNullOrWhiteSpace(Compiler.RemoveComments(BitmapPreprocessorClassDefinition)))
                        bitmapPreprocessor = new EmptyBitmapPreprocessor();
                    else
                        bitmapPreprocessor = BitmapPreprocessor.CreateBitmapPreprocessor(this);
                }
                return bitmapPreprocessor;
            }
        }
        BitmapPreprocessor bitmapPreprocessor;
        internal class EmptyBitmapPreprocessor : BitmapPreprocessor
        {
            public override void GetProcessed(ref Bitmap bitmap)
            {
            }
        }
    }
}