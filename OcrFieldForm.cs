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
    public partial class OcrFieldForm : Form
    {
        public OcrFieldForm(TemplateForm templateForm)
        {
            InitializeComponent();

            Icon = Win.AssemblyRoutines.GetAppIcon();

            this.templateForm = templateForm;
            Owner = templateForm;

            FormClosing += delegate (object sender, FormClosingEventArgs e)
            {
                e.Cancel = true;
                this.Visible = false;
            };

            Validating += delegate (object sender, CancelEventArgs e)
            {
                if (OcrConfig != null ? OcrConfig.ToStringByJson() != tOcrConfig.Text : !string.IsNullOrWhiteSpace(tOcrConfig.Text))
                {
                    try
                    {
                        OcrConfig = Serialization.Json.Deserialize<Ocr.Config>(tOcrConfig.Text);
                        templateForm.ReloadPageActiveTemplateBitmap();
                    }
                    catch (Exception ex)
                    {
                        e.Cancel = true;
                        Message.Error2(ex);
                        return;
                    }
                }
            };
        }

        TemplateForm templateForm;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Ocr.Config OcrConfig
        {
            set
            {
                tOcrConfig.Text = field?.ToStringByJson();
            }
            get;
        }

        private void bCancel_Click(object sender, EventArgs e)
        {
            tOcrConfig.Text = OcrConfig?.ToStringByJson();
            Close();
        }
    }
}
