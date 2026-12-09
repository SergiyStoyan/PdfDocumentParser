namespace Cliver.PdfDocumentParser
{
    partial class SettingsForm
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
            PdfPageImageResolution = new NumericUpDown();
            label8 = new Label();
            bReset = new Button();
            bSave = new Button();
            bCancel = new Button();
            flowLayoutPanel1 = new FlowLayoutPanel();
            About = new Button();
            TextLineSeparatorWidth = new NumericUpDown();
            label9 = new Label();
            TableBoxBorderWidth = new NumericUpDown();
            label6 = new Label();
            AscendantAnchorBoxBorderWidth = new NumericUpDown();
            AnchorBoxBorderWidth = new NumericUpDown();
            SelectionBoxBorderWidth = new NumericUpDown();
            label5 = new Label();
            label7 = new Label();
            label4 = new Label();
            panel2 = new Panel();
            TableBoxColor = new Button();
            AscendantAnchorBoxColor = new Button();
            SelectionBoxColor = new Button();
            AnchorBoxColor = new Button();
            label1 = new Label();
            label3 = new Label();
            label2 = new Label();
            CoordinateDeviationMargin = new NumericUpDown();
            tabControl1 = new TabControl();
            tabPage1 = new TabPage();
            tabPage2 = new TabPage();
            label11 = new Label();
            tabPage3 = new TabPage();
            InitialSearchRectangleMargin = new NumericUpDown();
            label10 = new Label();
            OcrConfig = new RichTextBox();
            ((System.ComponentModel.ISupportInitialize)PdfPageImageResolution).BeginInit();
            flowLayoutPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)TextLineSeparatorWidth).BeginInit();
            ((System.ComponentModel.ISupportInitialize)TableBoxBorderWidth).BeginInit();
            ((System.ComponentModel.ISupportInitialize)AscendantAnchorBoxBorderWidth).BeginInit();
            ((System.ComponentModel.ISupportInitialize)AnchorBoxBorderWidth).BeginInit();
            ((System.ComponentModel.ISupportInitialize)SelectionBoxBorderWidth).BeginInit();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)CoordinateDeviationMargin).BeginInit();
            tabControl1.SuspendLayout();
            tabPage1.SuspendLayout();
            tabPage2.SuspendLayout();
            tabPage3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)InitialSearchRectangleMargin).BeginInit();
            SuspendLayout();
            // 
            // PdfPageImageResolution
            // 
            PdfPageImageResolution.Location = new Point(245, 22);
            PdfPageImageResolution.Margin = new Padding(4, 3, 4, 3);
            PdfPageImageResolution.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            PdfPageImageResolution.Minimum = new decimal(new int[] { 72, 0, 0, 0 });
            PdfPageImageResolution.Name = "PdfPageImageResolution";
            PdfPageImageResolution.Size = new Size(80, 23);
            PdfPageImageResolution.TabIndex = 47;
            PdfPageImageResolution.Value = new decimal(new int[] { 72, 0, 0, 0 });
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(9, 24);
            label8.Margin = new Padding(4, 0, 4, 0);
            label8.Name = "label8";
            label8.Size = new Size(219, 15);
            label8.TabIndex = 46;
            label8.Text = "Image Resolution (OCR requires >=300):";
            // 
            // bReset
            // 
            bReset.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            bReset.Location = new Point(214, 3);
            bReset.Margin = new Padding(4, 3, 4, 3);
            bReset.Name = "bReset";
            bReset.Size = new Size(88, 27);
            bReset.TabIndex = 48;
            bReset.Text = "Reset";
            bReset.UseVisualStyleBackColor = true;
            bReset.Click += bReset_Click;
            // 
            // bSave
            // 
            bSave.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            bSave.Location = new Point(310, 3);
            bSave.Margin = new Padding(4, 3, 4, 3);
            bSave.Name = "bSave";
            bSave.Size = new Size(88, 27);
            bSave.TabIndex = 49;
            bSave.Text = "Save";
            bSave.UseVisualStyleBackColor = true;
            bSave.Click += bSave_Click;
            // 
            // bCancel
            // 
            bCancel.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            bCancel.Location = new Point(406, 3);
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
            flowLayoutPanel1.Controls.Add(bSave);
            flowLayoutPanel1.Controls.Add(bReset);
            flowLayoutPanel1.Controls.Add(About);
            flowLayoutPanel1.Dock = DockStyle.Bottom;
            flowLayoutPanel1.FlowDirection = FlowDirection.RightToLeft;
            flowLayoutPanel1.Location = new Point(0, 421);
            flowLayoutPanel1.Margin = new Padding(4, 3, 4, 3);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Size = new Size(498, 36);
            flowLayoutPanel1.TabIndex = 51;
            // 
            // About
            // 
            About.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            About.Location = new Point(118, 3);
            About.Margin = new Padding(4, 3, 4, 3);
            About.Name = "About";
            About.Size = new Size(88, 27);
            About.TabIndex = 51;
            About.Text = "About";
            About.UseVisualStyleBackColor = true;
            About.Click += About_Click;
            // 
            // TextLineSeparatorWidth
            // 
            TextLineSeparatorWidth.Location = new Point(282, 235);
            TextLineSeparatorWidth.Margin = new Padding(4, 3, 4, 3);
            TextLineSeparatorWidth.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            TextLineSeparatorWidth.Name = "TextLineSeparatorWidth";
            TextLineSeparatorWidth.Size = new Size(49, 23);
            TextLineSeparatorWidth.TabIndex = 65;
            TextLineSeparatorWidth.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.BackColor = Color.Transparent;
            label9.Location = new Point(27, 238);
            label9.Margin = new Padding(4, 0, 4, 0);
            label9.Name = "label9";
            label9.Size = new Size(144, 15);
            label9.TabIndex = 64;
            label9.Text = "Text Line Separator Width:";
            // 
            // TableBoxBorderWidth
            // 
            TableBoxBorderWidth.Location = new Point(282, 160);
            TableBoxBorderWidth.Margin = new Padding(4, 3, 4, 3);
            TableBoxBorderWidth.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            TableBoxBorderWidth.Name = "TableBoxBorderWidth";
            TableBoxBorderWidth.Size = new Size(49, 23);
            TableBoxBorderWidth.TabIndex = 63;
            TableBoxBorderWidth.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.BackColor = Color.Transparent;
            label6.Location = new Point(27, 163);
            label6.Margin = new Padding(4, 0, 4, 0);
            label6.Name = "label6";
            label6.Size = new Size(60, 15);
            label6.TabIndex = 62;
            label6.Text = "Table Box:";
            // 
            // AscendantAnchorBoxBorderWidth
            // 
            AscendantAnchorBoxBorderWidth.Location = new Point(282, 128);
            AscendantAnchorBoxBorderWidth.Margin = new Padding(4, 3, 4, 3);
            AscendantAnchorBoxBorderWidth.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            AscendantAnchorBoxBorderWidth.Name = "AscendantAnchorBoxBorderWidth";
            AscendantAnchorBoxBorderWidth.Size = new Size(49, 23);
            AscendantAnchorBoxBorderWidth.TabIndex = 61;
            AscendantAnchorBoxBorderWidth.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // AnchorBoxBorderWidth
            // 
            AnchorBoxBorderWidth.Location = new Point(282, 96);
            AnchorBoxBorderWidth.Margin = new Padding(4, 3, 4, 3);
            AnchorBoxBorderWidth.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            AnchorBoxBorderWidth.Name = "AnchorBoxBorderWidth";
            AnchorBoxBorderWidth.Size = new Size(49, 23);
            AnchorBoxBorderWidth.TabIndex = 60;
            AnchorBoxBorderWidth.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // SelectionBoxBorderWidth
            // 
            SelectionBoxBorderWidth.Location = new Point(282, 63);
            SelectionBoxBorderWidth.Margin = new Padding(4, 3, 4, 3);
            SelectionBoxBorderWidth.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            SelectionBoxBorderWidth.Name = "SelectionBoxBorderWidth";
            SelectionBoxBorderWidth.Size = new Size(49, 23);
            SelectionBoxBorderWidth.TabIndex = 59;
            SelectionBoxBorderWidth.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.BackColor = Color.Transparent;
            label5.Location = new Point(280, 25);
            label5.Margin = new Padding(4, 0, 4, 0);
            label5.Name = "label5";
            label5.Size = new Size(80, 15);
            label5.TabIndex = 58;
            label5.Text = "Border Width:";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.BackColor = Color.Transparent;
            label7.Location = new Point(170, 25);
            label7.Margin = new Padding(4, 0, 4, 0);
            label7.Name = "label7";
            label7.Size = new Size(39, 15);
            label7.TabIndex = 57;
            label7.Text = "Color:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.Transparent;
            label4.Location = new Point(27, 130);
            label4.Margin = new Padding(4, 0, 4, 0);
            label4.Name = "label4";
            label4.Size = new Size(130, 15);
            label4.TabIndex = 56;
            label4.Text = "Ascendant Anchor Box:";
            // 
            // panel2
            // 
            panel2.BackColor = Color.White;
            panel2.Controls.Add(TableBoxColor);
            panel2.Controls.Add(AscendantAnchorBoxColor);
            panel2.Controls.Add(SelectionBoxColor);
            panel2.Controls.Add(AnchorBoxColor);
            panel2.Location = new Point(174, 51);
            panel2.Margin = new Padding(4, 3, 4, 3);
            panel2.Name = "panel2";
            panel2.Size = new Size(74, 142);
            panel2.TabIndex = 54;
            // 
            // TableBoxColor
            // 
            TableBoxColor.BackColor = Color.White;
            TableBoxColor.FlatStyle = FlatStyle.Flat;
            TableBoxColor.ForeColor = Color.Maroon;
            TableBoxColor.Location = new Point(7, 106);
            TableBoxColor.Margin = new Padding(4, 3, 4, 3);
            TableBoxColor.Name = "TableBoxColor";
            TableBoxColor.Size = new Size(57, 25);
            TableBoxColor.TabIndex = 58;
            TableBoxColor.Text = "...";
            TableBoxColor.UseVisualStyleBackColor = false;
            TableBoxColor.Click += TableBoxColor_Click;
            // 
            // AscendantAnchorBoxColor
            // 
            AscendantAnchorBoxColor.BackColor = Color.White;
            AscendantAnchorBoxColor.FlatStyle = FlatStyle.Flat;
            AscendantAnchorBoxColor.ForeColor = Color.Maroon;
            AscendantAnchorBoxColor.Location = new Point(7, 73);
            AscendantAnchorBoxColor.Margin = new Padding(4, 3, 4, 3);
            AscendantAnchorBoxColor.Name = "AscendantAnchorBoxColor";
            AscendantAnchorBoxColor.Size = new Size(57, 25);
            AscendantAnchorBoxColor.TabIndex = 57;
            AscendantAnchorBoxColor.Text = "...";
            AscendantAnchorBoxColor.UseVisualStyleBackColor = false;
            AscendantAnchorBoxColor.Click += AnchorSecondaryBoxColor_Click;
            // 
            // SelectionBoxColor
            // 
            SelectionBoxColor.BackColor = Color.White;
            SelectionBoxColor.FlatStyle = FlatStyle.Flat;
            SelectionBoxColor.ForeColor = Color.Maroon;
            SelectionBoxColor.Location = new Point(7, 9);
            SelectionBoxColor.Margin = new Padding(4, 3, 4, 3);
            SelectionBoxColor.Name = "SelectionBoxColor";
            SelectionBoxColor.Size = new Size(57, 25);
            SelectionBoxColor.TabIndex = 56;
            SelectionBoxColor.Text = "...";
            SelectionBoxColor.UseVisualStyleBackColor = false;
            SelectionBoxColor.Click += SelectionBoxColor_Click;
            // 
            // AnchorBoxColor
            // 
            AnchorBoxColor.BackColor = Color.White;
            AnchorBoxColor.FlatStyle = FlatStyle.Flat;
            AnchorBoxColor.ForeColor = Color.Maroon;
            AnchorBoxColor.Location = new Point(7, 40);
            AnchorBoxColor.Margin = new Padding(4, 3, 4, 3);
            AnchorBoxColor.Name = "AnchorBoxColor";
            AnchorBoxColor.Size = new Size(57, 25);
            AnchorBoxColor.TabIndex = 55;
            AnchorBoxColor.Text = "...";
            AnchorBoxColor.UseVisualStyleBackColor = false;
            AnchorBoxColor.Click += AnchorMasterBoxColor_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Location = new Point(28, 98);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(110, 15);
            label1.TabIndex = 52;
            label1.Text = "Master Anchor Box:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.Transparent;
            label3.Location = new Point(28, 66);
            label3.Margin = new Padding(4, 0, 4, 0);
            label3.Name = "label3";
            label3.Size = new Size(80, 15);
            label3.TabIndex = 51;
            label3.Text = "Selection Box:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(9, 56);
            label2.Margin = new Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new Size(186, 15);
            label2.TabIndex = 55;
            label2.Text = "Coordinate Deviation Margin (px):";
            // 
            // CoordinateDeviationMargin
            // 
            CoordinateDeviationMargin.DecimalPlaces = 3;
            CoordinateDeviationMargin.Location = new Point(245, 54);
            CoordinateDeviationMargin.Margin = new Padding(4, 3, 4, 3);
            CoordinateDeviationMargin.Maximum = new decimal(new int[] { 10, 0, 0, 0 });
            CoordinateDeviationMargin.Minimum = new decimal(new int[] { 1, 0, 0, 262144 });
            CoordinateDeviationMargin.Name = "CoordinateDeviationMargin";
            CoordinateDeviationMargin.Size = new Size(80, 23);
            CoordinateDeviationMargin.TabIndex = 56;
            CoordinateDeviationMargin.Value = new decimal(new int[] { 1, 0, 0, 196608 });
            // 
            // tabControl1
            // 
            tabControl1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            tabControl1.Controls.Add(tabPage1);
            tabControl1.Controls.Add(tabPage2);
            tabControl1.Controls.Add(tabPage3);
            tabControl1.Location = new Point(14, 14);
            tabControl1.Margin = new Padding(4, 3, 4, 3);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(470, 400);
            tabControl1.TabIndex = 61;
            // 
            // tabPage1
            // 
            tabPage1.Controls.Add(TextLineSeparatorWidth);
            tabPage1.Controls.Add(panel2);
            tabPage1.Controls.Add(label9);
            tabPage1.Controls.Add(label3);
            tabPage1.Controls.Add(TableBoxBorderWidth);
            tabPage1.Controls.Add(label1);
            tabPage1.Controls.Add(label6);
            tabPage1.Controls.Add(label4);
            tabPage1.Controls.Add(AscendantAnchorBoxBorderWidth);
            tabPage1.Controls.Add(label7);
            tabPage1.Controls.Add(AnchorBoxBorderWidth);
            tabPage1.Controls.Add(label5);
            tabPage1.Controls.Add(SelectionBoxBorderWidth);
            tabPage1.Location = new Point(4, 24);
            tabPage1.Margin = new Padding(4, 3, 4, 3);
            tabPage1.Name = "tabPage1";
            tabPage1.Padding = new Padding(4, 3, 4, 3);
            tabPage1.Size = new Size(399, 302);
            tabPage1.TabIndex = 0;
            tabPage1.Text = "Appearance";
            tabPage1.UseVisualStyleBackColor = true;
            // 
            // tabPage2
            // 
            tabPage2.Controls.Add(OcrConfig);
            tabPage2.Controls.Add(label11);
            tabPage2.Controls.Add(label2);
            tabPage2.Controls.Add(CoordinateDeviationMargin);
            tabPage2.Controls.Add(PdfPageImageResolution);
            tabPage2.Controls.Add(label8);
            tabPage2.Location = new Point(4, 24);
            tabPage2.Margin = new Padding(4, 3, 4, 3);
            tabPage2.Name = "tabPage2";
            tabPage2.Padding = new Padding(4, 3, 4, 3);
            tabPage2.Size = new Size(462, 372);
            tabPage2.TabIndex = 1;
            tabPage2.Text = "Image Processing";
            tabPage2.UseVisualStyleBackColor = true;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(9, 88);
            label11.Margin = new Padding(4, 0, 4, 0);
            label11.Name = "label11";
            label11.Size = new Size(199, 15);
            label11.TabIndex = 57;
            label11.Text = "OCR Config (edited in the host app):";
            // 
            // tabPage3
            // 
            tabPage3.Controls.Add(InitialSearchRectangleMargin);
            tabPage3.Controls.Add(label10);
            tabPage3.Location = new Point(4, 24);
            tabPage3.Margin = new Padding(4, 3, 4, 3);
            tabPage3.Name = "tabPage3";
            tabPage3.Padding = new Padding(4, 3, 4, 3);
            tabPage3.Size = new Size(399, 302);
            tabPage3.TabIndex = 2;
            tabPage3.Text = "Anchors";
            tabPage3.UseVisualStyleBackColor = true;
            // 
            // InitialSearchRectangleMargin
            // 
            InitialSearchRectangleMargin.Location = new Point(241, 44);
            InitialSearchRectangleMargin.Margin = new Padding(4, 3, 4, 3);
            InitialSearchRectangleMargin.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            InitialSearchRectangleMargin.Name = "InitialSearchRectangleMargin";
            InitialSearchRectangleMargin.Size = new Size(80, 23);
            InitialSearchRectangleMargin.TabIndex = 60;
            InitialSearchRectangleMargin.Value = new decimal(new int[] { 1, 0, 0, 196608 });
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(31, 46);
            label10.Margin = new Padding(4, 0, 4, 0);
            label10.Name = "label10";
            label10.Size = new Size(173, 15);
            label10.TabIndex = 59;
            label10.Text = "Initial Search Rectangle Margin:";
            // 
            // OcrConfig
            // 
            OcrConfig.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            OcrConfig.Location = new Point(9, 106);
            OcrConfig.Name = "OcrConfig";
            OcrConfig.Size = new Size(446, 260);
            OcrConfig.TabIndex = 59;
            OcrConfig.Text = "";
            // 
            // SettingsForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(498, 457);
            Controls.Add(tabControl1);
            Controls.Add(flowLayoutPanel1);
            Margin = new Padding(4, 3, 4, 3);
            Name = "SettingsForm";
            Text = "SettingsForm";
            ((System.ComponentModel.ISupportInitialize)PdfPageImageResolution).EndInit();
            flowLayoutPanel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)TextLineSeparatorWidth).EndInit();
            ((System.ComponentModel.ISupportInitialize)TableBoxBorderWidth).EndInit();
            ((System.ComponentModel.ISupportInitialize)AscendantAnchorBoxBorderWidth).EndInit();
            ((System.ComponentModel.ISupportInitialize)AnchorBoxBorderWidth).EndInit();
            ((System.ComponentModel.ISupportInitialize)SelectionBoxBorderWidth).EndInit();
            panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)CoordinateDeviationMargin).EndInit();
            tabControl1.ResumeLayout(false);
            tabPage1.ResumeLayout(false);
            tabPage1.PerformLayout();
            tabPage2.ResumeLayout(false);
            tabPage2.PerformLayout();
            tabPage3.ResumeLayout(false);
            tabPage3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)InitialSearchRectangleMargin).EndInit();
            ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.NumericUpDown PdfPageImageResolution;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Button bReset;
        private System.Windows.Forms.Button bSave;
        private System.Windows.Forms.Button bCancel;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanel1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.NumericUpDown CoordinateDeviationMargin;
        private System.Windows.Forms.Button About;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button SelectionBoxColor;
        private System.Windows.Forms.Button AnchorBoxColor;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button AscendantAnchorBoxColor;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.NumericUpDown SelectionBoxBorderWidth;
        private System.Windows.Forms.NumericUpDown AscendantAnchorBoxBorderWidth;
        private System.Windows.Forms.NumericUpDown AnchorBoxBorderWidth;
        private System.Windows.Forms.NumericUpDown TableBoxBorderWidth;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Button TableBoxColor;
        private System.Windows.Forms.NumericUpDown TextLineSeparatorWidth;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.TabPage tabPage3;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.NumericUpDown InitialSearchRectangleMargin;
        private System.Windows.Forms.Label label10;
        private RichTextBox OcrConfig;
    }
}