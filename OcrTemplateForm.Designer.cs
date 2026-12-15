namespace Cliver.PdfDocumentParser
{
    partial class OcrTemplateForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            flowLayoutPanel1 = new FlowLayoutPanel();
            bOK = new Button();
            ocrConfig = new JsonControl();
            flowLayoutPanel1.SuspendLayout();
            SuspendLayout();
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.Controls.Add(bOK);
            flowLayoutPanel1.Dock = DockStyle.Bottom;
            flowLayoutPanel1.FlowDirection = FlowDirection.RightToLeft;
            flowLayoutPanel1.Location = new Point(0, 291);
            flowLayoutPanel1.Margin = new Padding(4, 3, 4, 3);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Size = new Size(436, 36);
            flowLayoutPanel1.TabIndex = 60;
            // 
            // bOK
            // 
            bOK.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            bOK.Location = new Point(344, 3);
            bOK.Margin = new Padding(4, 3, 4, 3);
            bOK.Name = "bOK";
            bOK.Size = new Size(88, 27);
            bOK.TabIndex = 51;
            bOK.Text = "OK";
            bOK.UseVisualStyleBackColor = true;
            // 
            // ocrConfig
            // 
            ocrConfig.Dock = DockStyle.Fill;
            ocrConfig.Location = new Point(0, 0);
            ocrConfig.Name = "ocrConfig";
            ocrConfig.Size = new Size(436, 291);
            ocrConfig.TabIndex = 61;
            // 
            // OcrTemplateForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(436, 327);
            Controls.Add(ocrConfig);
            Controls.Add(flowLayoutPanel1);
            Margin = new Padding(4, 3, 4, 3);
            MinimizeBox = false;
            Name = "OcrTemplateForm";
            Text = "OCR Settings";
            flowLayoutPanel1.ResumeLayout(false);
            ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanel1;
        private System.Windows.Forms.Button bOK;
        JsonControl ocrConfig;
    }
}