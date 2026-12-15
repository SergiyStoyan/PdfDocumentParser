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
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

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

            ocrConfig.CommentBarHeight = 0;

            FormClosing += delegate (object sender, FormClosingEventArgs e)
            {
                e.Cancel = true;
                Visible = false;
            };

            bOK.Click += delegate
            {
                Close();
            };
        }
        TemplateForm templateForm;
        Template.Field.Ocr field;

        public void Set(Template.Field.Ocr field)
        {
            this.field = field;
            ocrConfig.SetValue(field.OcrConfig, templateForm.ocrTemplateForm.GetCompleteValue());
        }
        public void Test(params JObject[] js)//!!!delete me
        {
            ocrConfig.SetValue(js);
        }

        public void Show(string templateName)
        {
            Text = $"OCR Config [{templateName}]/Field: [{field.Name}]";
            Show();
            Activate();
            //ocrFieldForm.ShowDialog();
        }

        public JObject GetLeafScopeValue()
        {
            var v = ocrConfig.GetValue(JsonControl.ValueMode.MarkedLeaf);
            return v?.HasValues == true ? v : null;
        }
    }
}
