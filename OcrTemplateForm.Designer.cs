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
            bCancel = new Button();
            flowLayoutPanel1 = new FlowLayoutPanel();
            bOK = new Button();
            label3 = new Label();
            tOcrConfig = new RichTextBox();
            flowLayoutPanel1.SuspendLayout();
            SuspendLayout();
            // 
            // bCancel
            // 
            bCancel.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            bCancel.Location = new Point(344, 3);
            bCancel.Margin = new Padding(4, 3, 4, 3);
            bCancel.Name = "bCancel";
            bCancel.Size = new Size(88, 27);
            bCancel.TabIndex = 50;
            bCancel.Text = "Cancel";
            bCancel.UseVisualStyleBackColor = true;
            bCancel.Click += bCancel_Click;
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.Controls.Add(bCancel);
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
            bOK.Location = new Point(248, 3);
            bOK.Margin = new Padding(4, 3, 4, 3);
            bOK.Name = "bOK";
            bOK.Size = new Size(88, 27);
            bOK.TabIndex = 51;
            bOK.Text = "OK";
            bOK.UseVisualStyleBackColor = true;
            bOK.Click += bOK_Click;
            // 
            // label3
            // 
            label3.Dock = DockStyle.Top;
            label3.Location = new Point(0, 0);
            label3.Margin = new Padding(13, 0, 4, 0);
            label3.Name = "label3";
            label3.Size = new Size(436, 15);
            label3.TabIndex = 88;
            label3.Text = "OCR Options:";
            // 
            // tOcrConfig
            // 
            tOcrConfig.Dock = DockStyle.Fill;
            tOcrConfig.Location = new Point(0, 15);
            tOcrConfig.Name = "tOcrConfig";
            tOcrConfig.Size = new Size(436, 276);
            tOcrConfig.TabIndex = 103;
            tOcrConfig.Text = "";
            // 
            // OcrTemplateForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(436, 327);
            ControlBox = false;
            Controls.Add(tOcrConfig);
            Controls.Add(label3);
            Controls.Add(flowLayoutPanel1);
            Margin = new Padding(4, 3, 4, 3);
            Name = "OcrTemplateForm";
            Text = "Scanned Document Settings";
            flowLayoutPanel1.ResumeLayout(false);
            ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Button bCancel;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanel1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button bOK;
        private RichTextBox tOcrConfig;
    }
}