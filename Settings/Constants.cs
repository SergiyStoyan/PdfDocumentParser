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
        public static ConstantsSettings Constants;
    }

    public class ConstantsSettings : Cliver.UserSettings
    {
        public string HelpFile = @"docs\index.html";
        public float CoordinateDeviationMargin = 1f;
        public int InitialSearchRectangleMargin = 100;
        public double MinimalImageRotationAngle = 0.15;
    }
}
