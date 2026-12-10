//********************************************************************************************
//Author: Sergiy Stoyan
//        s.y.stoyan@gmail.com, sergiy.stoyan@outlook.com, stoyan@cliversoft.com
//        http://www.cliversoft.com
//********************************************************************************************
using System;
using System.Windows.Forms;
using System.Collections.Generic;

namespace Cliver.PdfDocumentParser
{
    public partial class FieldControl : UserControl
    {
        public FieldControl()
        {
            InitializeComponent();
            
            Validating += delegate (object sender, System.ComponentModel.CancelEventArgs e)
            {
               e.Cancel =! SetTagFromControl();
            };
        }

        public void Initialize(DataGridViewRow row, object value, Template template/*, IEnumerable<Template.Field> fields*//*, TemplateForm templateForm*/, Action<DataGridViewRow> onLeft)
        {
            Row = row;
            this.template = template;
            //this.fields = fields;
            //this.templateForm = templateForm;
            this.onLeft = onLeft;
            initialize(row, value);
        }
        public DataGridViewRow Row;
        //protected TemplateForm templateForm;
        protected Action<DataGridViewRow> onLeft = null;
        //protected IEnumerable<Template.Field> fields = null;
        protected Template template;

        virtual protected void initialize(DataGridViewRow row, object value/*, TemplateForm templateForm*/)
        {
            throw new Exception("Not overridden!");
        }

        virtual protected object getObject()
        {
            throw new Exception("Not overridden!");
        }

        virtual public bool SetTagFromControl()
        {
            try
            {
                Row.Tag = getObject();
            }
            catch (Exception e)
            {
                this.Error2(e);
                return false;
            }
            onLeft?.Invoke(Row);
            return true;
        }
    }
}