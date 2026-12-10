//********************************************************************************************
//Author: Sergiy Stoyan
//        s.y.stoyan@gmail.com, sergiy.stoyan@outlook.com, stoyan@cliversoft.com
//        http://www.cliversoft.com
//********************************************************************************************
using System;
using System.Windows.Forms;

namespace Cliver.PdfDocumentParser
{
    public partial class SettingsForm : Form
    {
        public SettingsForm()
        {
            InitializeComponent();

            this.Icon = Win.AssemblyRoutines.GetAppIcon();
            Text = Program.FullName + ": Settings";

            load_settings();
        }

        void load_settings()
        {
            AnchorBoxColor.ForeColor = Settings.Appearance.AnchorBoxColor;
            AscendantAnchorBoxColor.ForeColor = Settings.Appearance.AscendantAnchorBoxColor;
            SelectionBoxColor.ForeColor = Settings.Appearance.SelectionBoxColor;
            TableBoxColor.ForeColor = Settings.Appearance.TableBoxColor;
            SelectionBoxBorderWidth.Value = (decimal)Settings.Appearance.SelectionBoxBorderWidth;
            AnchorBoxBorderWidth.Value = (decimal)Settings.Appearance.AnchorBoxBorderWidth;
            AscendantAnchorBoxBorderWidth.Value = (decimal)Settings.Appearance.SelectionBoxBorderWidth;
            TableBoxBorderWidth.Value = (decimal)Settings.Appearance.TableBoxBorderWidth;

            CoordinateDeviationMargin.Value = (decimal)Settings.Constants.CoordinateDeviationMargin;
            InitialSearchRectangleMargin.Value = Settings.Constants.InitialSearchRectangleMargin;

            PdfPageImageResolution.Value = Settings.Config.PdfPageImageResolution;
            OcrConfig.Text = Settings.Config.OcrConfig?.ToStringByJson();
        }

        private void bCancel_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void bSave_Click(object sender, EventArgs e)
        {
            try
            {
                AppearanceSettings appearance = Settings.Appearance.__CreateClone();
                appearance.AnchorBoxColor = AnchorBoxColor.ForeColor;
                appearance.AscendantAnchorBoxColor = AscendantAnchorBoxColor.ForeColor;
                appearance.SelectionBoxColor = SelectionBoxColor.ForeColor;
                appearance.TableBoxColor = TableBoxColor.ForeColor;
                appearance.SelectionBoxBorderWidth = (float)SelectionBoxBorderWidth.Value;
                appearance.AnchorBoxBorderWidth = (float)AnchorBoxBorderWidth.Value;
                appearance.AscendantAnchorBoxBorderWidth = (float)AscendantAnchorBoxBorderWidth.Value;
                appearance.TableBoxBorderWidth = (float)TableBoxBorderWidth.Value;

                ConstantsSettings constants = Settings.Constants.__CreateClone();
                constants.CoordinateDeviationMargin = (float)CoordinateDeviationMargin.Value;
                constants.InitialSearchRectangleMargin = (int)InitialSearchRectangleMargin.Value;

                ConfigSettings config = Settings.Config.__CreateClone();
                if (string.IsNullOrWhiteSpace(OcrConfig.Text))
                    throw new Exception("OcrConfig is empty.");
                config.OcrConfig = Serialization.Json.Deserialize<Ocr.Config>(OcrConfig.Text);
                config.PdfPageImageResolution = (int)PdfPageImageResolution.Value;

                Settings.Appearance = appearance;
                Settings.Appearance.__Save();
                Settings.Constants = constants;
                Settings.Constants.__Save();
                Settings.Config = config;
                Settings.Config.__Save();

                Program.Initialize();

                this.Warning("Some settings may require restarting the application in order to come into effect.");
                Close();
            }
            catch (Exception ex)
            {
                //Settings.Config.__Reload();!!!does not work because Settings.Config is derived
                this.Error2(ex);
            }
        }

        private void bReset_Click(object sender, EventArgs e)
        {
            Settings.Appearance.__Reset();
            Settings.Constants.__Reset();
            Settings.Config.__Reset();
            load_settings();
        }

        private void About_Click(object sender, EventArgs e)
        {
            AboutBox ab = new AboutBox();
            ab.ShowDialog();
        }

        private void SelectionBoxColor_Click(object sender, EventArgs e)
        {
            ColorDialog cd = new ColorDialog();
            cd.Color = Settings.Appearance.SelectionBoxColor;
            if (cd.ShowDialog() == DialogResult.OK)
                SelectionBoxColor.ForeColor = cd.Color;
        }

        private void AnchorMasterBoxColor_Click(object sender, EventArgs e)
        {
            ColorDialog cd = new ColorDialog();
            cd.Color = Settings.Appearance.AnchorBoxColor;
            if (cd.ShowDialog() == DialogResult.OK)
                AnchorBoxColor.ForeColor = cd.Color;
        }

        private void AnchorSecondaryBoxColor_Click(object sender, EventArgs e)
        {
            ColorDialog cd = new ColorDialog();
            cd.Color = Settings.Appearance.AscendantAnchorBoxColor;
            if (cd.ShowDialog() == DialogResult.OK)
                AscendantAnchorBoxColor.ForeColor = cd.Color;
        }

        private void TableBoxColor_Click(object sender, EventArgs e)
        {
            ColorDialog cd = new ColorDialog();
            cd.Color = Settings.Appearance.TableBoxColor;
            if (cd.ShowDialog() == DialogResult.OK)
                TableBoxColor.ForeColor = cd.Color;
        }
    }
}