namespace Cliver.PdfDocumentParser
{
    partial class OcrFieldForm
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
            label3 = new Label();
            tOcrConfig = new RichTextBox();
            SuspendLayout();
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
            tOcrConfig.Size = new Size(436, 312);
            tOcrConfig.TabIndex = 103;
            tOcrConfig.Text = "";
            // 
            // OcrFieldForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(436, 327);
            ControlBox = false;
            Controls.Add(tOcrConfig);
            Controls.Add(label3);
            Margin = new Padding(4, 3, 4, 3);
            MinimizeBox = false;
            Name = "OcrFieldForm";
            Text = "Scanned Document Settings";
            ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Label label3;
        private RichTextBox tOcrConfig;
    }
}