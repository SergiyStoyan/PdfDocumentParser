//********************************************************************************************
//Author: Sergiy Stoyan
//        s.y.stoyan@gmail.com, sergiy.stoyan@outlook.com, stoyan@cliversoft.com
//        http://www.cliversoft.com
//********************************************************************************************
using System;
using System.Windows.Forms;
using System.Text.RegularExpressions;
using System.Linq;
using System.Collections.Generic;
using System.ComponentModel;

namespace Cliver.PdfDocumentParser
{
    public partial class OcrTemplateForm : Form
    {
        public OcrTemplateForm(TemplateForm templateForm)
        {
            InitializeComponent();

            Icon = Win.AssemblyRoutines.GetAppIcon();

            this.templateForm = templateForm;
            //Owner = templateForm;

            FormClosing += delegate (object sender, FormClosingEventArgs e)
            {
                e.Cancel = true;
                Visible = false;
            };
        }

        TemplateForm templateForm;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Ocr.Config OcrConfig
        {
            set
            {
                ocrConfig = value;
                tOcrConfig.Text = ocrConfig?.ToStringByJson();
            }
            get
            {
                return ocrConfig;
            }
        }
        Ocr.Config ocrConfig;

        private void bCancel_Click(object sender, EventArgs e)
        {
            tOcrConfig.Text = OcrConfig?.ToStringByJson();
            Close();
        }

        private void bOK_Click(object sender, EventArgs e)
        {
            if (validate())
                Close();
        }

        private bool validate()
        {
            if (ocrConfig != null ? ocrConfig.ToStringByJson() != tOcrConfig.Text : !string.IsNullOrWhiteSpace(tOcrConfig.Text))
            {
                try
                {
                    ocrConfig = Serialization.Json.Deserialize<Ocr.Config>(tOcrConfig.Text);
                    templateForm.ReloadPageActiveTemplateBitmap();
                }
                catch (Exception ex)
                {
                    Message.Error2(ex);
                    return false;
                }
            }
            return true;
        }
    }
}
