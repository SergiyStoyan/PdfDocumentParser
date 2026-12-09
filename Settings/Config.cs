//********************************************************************************************
//Author: Sergiy Stoyan
//        s.y.stoyan@gmail.com, sergiy.stoyan@outlook.com, stoyan@cliversoft.com
//        http://www.cliversoft.com
//********************************************************************************************

using System.Collections.Generic;

namespace Cliver.PdfDocumentParser
{
    public partial class Settings
    {
        public static ConfigSettings Config;
    }

    public class ConfigSettings : Cliver.UserSettings
    {
        public const int PdfResolution = 72;//It is the basic resolution. All template parameters that depend on bitmap are scaled to it!
        public int PdfPageImageResolution = 300;//OCR requires at least 300

        //[Newtonsoft.Json.JsonIgnore]
        //public float Image2PdfResolutionRatio { get; private set; }

        //[Newtonsoft.Json.JsonIgnore] !!!to avoid 0 when cloning
        public float Pdf2ImageResolutionRatio { get; set; }
        public Ocr.Config OcrConfig { get; set; }      

        ///// <summary>
        ///// To be called from the host if cloning this object by CreateCloneByJson() to a derived type
        ///// </summary>
        //public void Initialize()
        //{
        //}

        /// <summary>
        /// (!)Call me if overriding!
        /// </summary>
        protected override void __Created()
        {
            Pdf2ImageResolutionRatio = (float)PdfResolution / PdfPageImageResolution;
            //Image2PdfResolutionRatio = (float)PdfPageImageResolution / PdfResolution;

            if (OcrConfig == null)
                OcrConfig = new Ocr.Config
                {
                    Language = TesseractOCR.Enums.Language.English,
                    EngineMode = TesseractOCR.Enums.EngineMode.Default,
                    VariableNames2value = new Dictionary<string, object>
                        {
                            { "load_system_dawg", false },//don't load dictionary
                            { "load_freq_dawg", false },//don't load dictionary
                            //(name: "tessedit_char_whitelist", "0123456789.,"),
                        },
                    RapidOcrOptions = RapidOcrNet.RapidOcrOptions.Default with
                    {
                        // 1. Prevent downscaling of 300 DPI pages (default 1024 shrinks A4/Letter pages by >50%)
                        ImgResize = 0,//2560, // Or set to 0 to disable long-side downscaling completely

                        // 2. Slightly expand the detected text box so the right-hand tail of '&' isn't clipped
                        UnClipRatio = 1.8f, // Default is 1.6f; wider box preserves character ascenders/tails

                        // 3. Preserve aspect ratio during orientation check so glyphs aren't squished horizontally
                        ClsPreserveAspectRatio = true
                    }
                };
        }

        protected override bool __Saving()
        {
            return __IsAttached();//the object can be replaced by the host and be detached
        }
    }
}
