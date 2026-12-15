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
using Newtonsoft.Json.Linq;

namespace Cliver.PdfDocumentParser
{
    public partial class OcrTemplateForm : Form
    {
        public OcrTemplateForm(TemplateForm templateForm)
        {
            InitializeComponent();

            Icon = Win.AssemblyRoutines.GetAppIcon();

            Owner = templateForm;

            ocrConfig.CommentBarHeight = 0;

            FormClosing += delegate (object sender, FormClosingEventArgs e)
            {
                e.Cancel = true;
                Visible = false;
            };

            bOK.Click += delegate
            {
                templateForm.ReloadPageActiveTemplateBitmap();
                Close();
            };
        }

        public void Show(string templateName)
        {
            Text = $"OCR Config [{templateName}]";
            Show();
            Activate();
            //ocrFieldForm.ShowDialog();
        }

        public void SetScopedValue(params JObject[] scopeValues)
        {
            ocrConfig.SetValue(scopeValues);
        }

        public JObject GetLeafScopeValue()
        {
            var v = ocrConfig.GetValue(JsonControl.ValueMode.MarkedLeaf);
            return v?.HasValues == true ? v : null;
        }

        public JObject GetCompleteValue()
        {
            return ocrConfig.GetValue(JsonControl.ValueMode.Complete);
        }
    }
}
