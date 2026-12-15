namespace Cliver.PdfDocumentParser
{
    partial class ScanTemplateForm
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
            bApply = new Button();
            defaultBitmapPreprocessorClassDefinitions = new ComboBox();
            bAddClassDefinition = new Button();
            button1 = new Button();
            bitmapPreprocessorClassDefinition = new ICSharpCode.TextEditor.TextEditorControlEx();
            DeskewBlockMaxHeight = new NumericUpDown();
            PageRotation = new ComboBox();
            label14 = new Label();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            ScalingAnchor = new ComboBox();
            DeskewBlockMinGap = new NumericUpDown();
            label4 = new Label();
            gDeskew = new GroupBox();
            label11 = new Label();
            DeskewMarginColor = new Button();
            DeskewContourMaxCount = new NumericUpDown();
            DeskewAngleMaxDeviation = new NumericUpDown();
            label8 = new Label();
            label9 = new Label();
            label5 = new Label();
            label6 = new Label();
            DeskewColumnOfBlocks = new RadioButton();
            DeskewSingleBlock = new RadioButton();
            DeskewStructuringElementX = new NumericUpDown();
            DeskewStructuringElementY = new NumericUpDown();
            label7 = new Label();
            label10 = new Label();
            Deskew = new CheckBox();
            label12 = new Label();
            CvImageScalePyramidStep = new NumericUpDown();
            label13 = new Label();
            flowLayoutPanel2 = new FlowLayoutPanel();
            flowLayoutPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)DeskewBlockMaxHeight).BeginInit();
            ((System.ComponentModel.ISupportInitialize)DeskewBlockMinGap).BeginInit();
            gDeskew.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)DeskewContourMaxCount).BeginInit();
            ((System.ComponentModel.ISupportInitialize)DeskewAngleMaxDeviation).BeginInit();
            ((System.ComponentModel.ISupportInitialize)DeskewStructuringElementX).BeginInit();
            ((System.ComponentModel.ISupportInitialize)DeskewStructuringElementY).BeginInit();
            ((System.ComponentModel.ISupportInitialize)CvImageScalePyramidStep).BeginInit();
            flowLayoutPanel2.SuspendLayout();
            SuspendLayout();
            // 
            // bCancel
            // 
            bCancel.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            bCancel.Location = new Point(774, 3);
            bCancel.Margin = new Padding(4, 3, 4, 3);
            bCancel.Name = "bCancel";
            bCancel.Size = new Size(88, 27);
            bCancel.TabIndex = 50;
            bCancel.Text = "Close";
            bCancel.UseVisualStyleBackColor = true;
            bCancel.Click += bCancel_Click;
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.Controls.Add(bCancel);
            flowLayoutPanel1.Controls.Add(bApply);
            flowLayoutPanel1.Controls.Add(defaultBitmapPreprocessorClassDefinitions);
            flowLayoutPanel1.Controls.Add(bAddClassDefinition);
            flowLayoutPanel1.Controls.Add(button1);
            flowLayoutPanel1.Dock = DockStyle.Bottom;
            flowLayoutPanel1.FlowDirection = FlowDirection.RightToLeft;
            flowLayoutPanel1.Location = new Point(0, 372);
            flowLayoutPanel1.Margin = new Padding(4, 3, 4, 3);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Size = new Size(866, 36);
            flowLayoutPanel1.TabIndex = 60;
            // 
            // bApply
            // 
            bApply.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            bApply.Location = new Point(678, 3);
            bApply.Margin = new Padding(4, 3, 4, 3);
            bApply.Name = "bApply";
            bApply.Size = new Size(88, 27);
            bApply.TabIndex = 51;
            bApply.Text = "Apply";
            bApply.UseVisualStyleBackColor = true;
            bApply.Click += bApply_Click;
            // 
            // defaultBitmapPreprocessorClassDefinitions
            // 
            defaultBitmapPreprocessorClassDefinitions.DropDownStyle = ComboBoxStyle.DropDownList;
            defaultBitmapPreprocessorClassDefinitions.Enabled = false;
            defaultBitmapPreprocessorClassDefinitions.FormattingEnabled = true;
            defaultBitmapPreprocessorClassDefinitions.Location = new Point(413, 3);
            defaultBitmapPreprocessorClassDefinitions.Margin = new Padding(4, 3, 4, 3);
            defaultBitmapPreprocessorClassDefinitions.Name = "defaultBitmapPreprocessorClassDefinitions";
            defaultBitmapPreprocessorClassDefinitions.Size = new Size(257, 23);
            defaultBitmapPreprocessorClassDefinitions.TabIndex = 85;
            // 
            // bAddClassDefinition
            // 
            bAddClassDefinition.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            bAddClassDefinition.Enabled = false;
            bAddClassDefinition.Location = new Point(365, 3);
            bAddClassDefinition.Margin = new Padding(4, 3, 4, 3);
            bAddClassDefinition.Name = "bAddClassDefinition";
            bAddClassDefinition.Size = new Size(40, 27);
            bAddClassDefinition.TabIndex = 53;
            bAddClassDefinition.Text = "+";
            bAddClassDefinition.UseVisualStyleBackColor = true;
            // 
            // button1
            // 
            button1.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            button1.Enabled = false;
            button1.Location = new Point(317, 3);
            button1.Margin = new Padding(4, 3, 4, 3);
            button1.Name = "button1";
            button1.Size = new Size(40, 27);
            button1.TabIndex = 86;
            button1.Text = "-";
            button1.UseVisualStyleBackColor = true;
            // 
            // bitmapPreprocessorClassDefinition
            // 
            bitmapPreprocessorClassDefinition.Dock = DockStyle.Fill;
            bitmapPreprocessorClassDefinition.FoldingStrategy = "C#";
            bitmapPreprocessorClassDefinition.Font = new Font("Courier New", 10F);
            bitmapPreprocessorClassDefinition.Location = new Point(0, 124);
            bitmapPreprocessorClassDefinition.Margin = new Padding(1);
            bitmapPreprocessorClassDefinition.Name = "bitmapPreprocessorClassDefinition";
            bitmapPreprocessorClassDefinition.ShowVRuler = false;
            bitmapPreprocessorClassDefinition.Size = new Size(866, 248);
            bitmapPreprocessorClassDefinition.SyntaxHighlighting = "C#";
            bitmapPreprocessorClassDefinition.TabIndex = 78;
            // 
            // DeskewBlockMaxHeight
            // 
            DeskewBlockMaxHeight.Location = new Point(695, 15);
            DeskewBlockMaxHeight.Margin = new Padding(4, 3, 4, 3);
            DeskewBlockMaxHeight.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            DeskewBlockMaxHeight.Minimum = new decimal(new int[] { 100, 0, 0, 0 });
            DeskewBlockMaxHeight.Name = "DeskewBlockMaxHeight";
            DeskewBlockMaxHeight.Size = new Size(66, 23);
            DeskewBlockMaxHeight.TabIndex = 83;
            DeskewBlockMaxHeight.Value = new decimal(new int[] { 1000, 0, 0, 0 });
            // 
            // PageRotation
            // 
            PageRotation.DropDownStyle = ComboBoxStyle.DropDownList;
            PageRotation.FormattingEnabled = true;
            PageRotation.Items.AddRange(new object[] { "Auto", "↻ 0°", "↻ 90°", "↻ 180°", "↺ 90°" });
            PageRotation.Location = new Point(99, 9);
            PageRotation.Margin = new Padding(4, 9, 4, 3);
            PageRotation.Name = "PageRotation";
            PageRotation.Size = new Size(69, 23);
            PageRotation.TabIndex = 80;
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.Location = new Point(583, 18);
            label14.Margin = new Padding(4, 0, 4, 0);
            label14.Name = "label14";
            label14.Size = new Size(103, 15);
            label14.TabIndex = 82;
            label14.Text = "Block Max Height:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(13, 9);
            label1.Margin = new Padding(13, 9, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(78, 15);
            label1.TabIndex = 79;
            label1.Text = "Rotate Pages:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(185, 9);
            label2.Margin = new Padding(13, 9, 4, 0);
            label2.Name = "label2";
            label2.Size = new Size(95, 15);
            label2.TabIndex = 87;
            label2.Text = "Scale By Anchor:";
            // 
            // label3
            // 
            label3.Dock = DockStyle.Top;
            label3.Location = new Point(0, 109);
            label3.Margin = new Padding(13, 0, 4, 0);
            label3.Name = "label3";
            label3.Size = new Size(866, 15);
            label3.TabIndex = 88;
            label3.Text = "Preprocessing Code:";
            // 
            // ScalingAnchor
            // 
            ScalingAnchor.DropDownStyle = ComboBoxStyle.DropDownList;
            ScalingAnchor.FormattingEnabled = true;
            ScalingAnchor.Items.AddRange(new object[] { "", "↻ 90°", "↻ 180°", "↺ 90°", "Auto" });
            ScalingAnchor.Location = new Point(288, 9);
            ScalingAnchor.Margin = new Padding(4, 9, 4, 3);
            ScalingAnchor.Name = "ScalingAnchor";
            ScalingAnchor.Size = new Size(51, 23);
            ScalingAnchor.TabIndex = 89;
            // 
            // DeskewBlockMinGap
            // 
            DeskewBlockMinGap.Location = new Point(695, 39);
            DeskewBlockMinGap.Margin = new Padding(4, 3, 4, 3);
            DeskewBlockMinGap.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            DeskewBlockMinGap.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            DeskewBlockMinGap.Name = "DeskewBlockMinGap";
            DeskewBlockMinGap.Size = new Size(66, 23);
            DeskewBlockMinGap.TabIndex = 96;
            DeskewBlockMinGap.Value = new decimal(new int[] { 30, 0, 0, 0 });
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(583, 44);
            label4.Margin = new Padding(4, 0, 4, 0);
            label4.Name = "label4";
            label4.Size = new Size(87, 15);
            label4.TabIndex = 95;
            label4.Text = "Block Min Gap:";
            // 
            // gDeskew
            // 
            gDeskew.Controls.Add(label11);
            gDeskew.Controls.Add(DeskewMarginColor);
            gDeskew.Controls.Add(DeskewContourMaxCount);
            gDeskew.Controls.Add(DeskewAngleMaxDeviation);
            gDeskew.Controls.Add(label8);
            gDeskew.Controls.Add(label9);
            gDeskew.Controls.Add(label5);
            gDeskew.Controls.Add(label6);
            gDeskew.Controls.Add(DeskewColumnOfBlocks);
            gDeskew.Controls.Add(DeskewSingleBlock);
            gDeskew.Controls.Add(DeskewStructuringElementX);
            gDeskew.Controls.Add(DeskewStructuringElementY);
            gDeskew.Controls.Add(label7);
            gDeskew.Controls.Add(label10);
            gDeskew.Controls.Add(DeskewBlockMaxHeight);
            gDeskew.Controls.Add(DeskewBlockMinGap);
            gDeskew.Controls.Add(label4);
            gDeskew.Controls.Add(label14);
            gDeskew.Dock = DockStyle.Top;
            gDeskew.Location = new Point(0, 40);
            gDeskew.Margin = new Padding(4, 3, 4, 3);
            gDeskew.Name = "gDeskew";
            gDeskew.Padding = new Padding(4, 3, 4, 3);
            gDeskew.Size = new Size(866, 69);
            gDeskew.TabIndex = 99;
            gDeskew.TabStop = false;
            gDeskew.Text = "- deskew -";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.BackColor = SystemColors.Control;
            label11.Location = new Point(779, 18);
            label11.Margin = new Padding(4, 0, 4, 0);
            label11.Name = "label11";
            label11.Size = new Size(80, 15);
            label11.TabIndex = 113;
            label11.Text = "Margin Color:";
            // 
            // DeskewMarginColor
            // 
            DeskewMarginColor.BackColor = Color.LightGreen;
            DeskewMarginColor.FlatStyle = FlatStyle.Flat;
            DeskewMarginColor.ForeColor = SystemColors.Control;
            DeskewMarginColor.Location = new Point(782, 43);
            DeskewMarginColor.Margin = new Padding(4, 3, 4, 3);
            DeskewMarginColor.Name = "DeskewMarginColor";
            DeskewMarginColor.Size = new Size(71, 21);
            DeskewMarginColor.TabIndex = 114;
            DeskewMarginColor.UseVisualStyleBackColor = false;
            DeskewMarginColor.Click += DeskewMarginColor_Click;
            // 
            // DeskewContourMaxCount
            // 
            DeskewContourMaxCount.Location = new Point(345, 15);
            DeskewContourMaxCount.Margin = new Padding(4, 3, 4, 3);
            DeskewContourMaxCount.Maximum = new decimal(new int[] { 999, 0, 0, 0 });
            DeskewContourMaxCount.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            DeskewContourMaxCount.Name = "DeskewContourMaxCount";
            DeskewContourMaxCount.Size = new Size(66, 23);
            DeskewContourMaxCount.TabIndex = 110;
            DeskewContourMaxCount.Value = new decimal(new int[] { 10, 0, 0, 0 });
            // 
            // DeskewAngleMaxDeviation
            // 
            DeskewAngleMaxDeviation.DecimalPlaces = 3;
            DeskewAngleMaxDeviation.Increment = new decimal(new int[] { 1, 0, 0, 131072 });
            DeskewAngleMaxDeviation.Location = new Point(345, 39);
            DeskewAngleMaxDeviation.Margin = new Padding(4, 3, 4, 3);
            DeskewAngleMaxDeviation.Maximum = new decimal(new int[] { 45, 0, 0, 0 });
            DeskewAngleMaxDeviation.Name = "DeskewAngleMaxDeviation";
            DeskewAngleMaxDeviation.Size = new Size(66, 23);
            DeskewAngleMaxDeviation.TabIndex = 112;
            DeskewAngleMaxDeviation.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(214, 43);
            label8.Margin = new Padding(4, 0, 4, 0);
            label8.Name = "label8";
            label8.Size = new Size(119, 15);
            label8.TabIndex = 111;
            label8.Text = "Angle Max Deviation:";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(214, 17);
            label9.Margin = new Padding(4, 0, 4, 0);
            label9.Name = "label9";
            label9.Size = new Size(115, 15);
            label9.TabIndex = 109;
            label9.Text = "Contour Max Count:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(460, 44);
            label5.Margin = new Padding(4, 0, 4, 0);
            label5.Name = "label5";
            label5.Size = new Size(103, 15);
            label5.TabIndex = 100;
            label5.Text = "Column Of Blocks";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(460, 18);
            label6.Margin = new Padding(4, 0, 4, 0);
            label6.Name = "label6";
            label6.Size = new Size(71, 15);
            label6.TabIndex = 101;
            label6.Text = "Single Block";
            // 
            // DeskewColumnOfBlocks
            // 
            DeskewColumnOfBlocks.AutoSize = true;
            DeskewColumnOfBlocks.Location = new Point(441, 44);
            DeskewColumnOfBlocks.Margin = new Padding(4, 3, 4, 3);
            DeskewColumnOfBlocks.Name = "DeskewColumnOfBlocks";
            DeskewColumnOfBlocks.Size = new Size(14, 13);
            DeskewColumnOfBlocks.TabIndex = 104;
            DeskewColumnOfBlocks.UseVisualStyleBackColor = true;
            // 
            // DeskewSingleBlock
            // 
            DeskewSingleBlock.AutoSize = true;
            DeskewSingleBlock.Checked = true;
            DeskewSingleBlock.Location = new Point(441, 17);
            DeskewSingleBlock.Margin = new Padding(4, 3, 4, 3);
            DeskewSingleBlock.Name = "DeskewSingleBlock";
            DeskewSingleBlock.Size = new Size(14, 13);
            DeskewSingleBlock.TabIndex = 103;
            DeskewSingleBlock.TabStop = true;
            DeskewSingleBlock.UseVisualStyleBackColor = true;
            // 
            // DeskewStructuringElementX
            // 
            DeskewStructuringElementX.Location = new Point(152, 15);
            DeskewStructuringElementX.Margin = new Padding(4, 3, 4, 3);
            DeskewStructuringElementX.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            DeskewStructuringElementX.Name = "DeskewStructuringElementX";
            DeskewStructuringElementX.Size = new Size(41, 23);
            DeskewStructuringElementX.TabIndex = 101;
            DeskewStructuringElementX.Value = new decimal(new int[] { 30, 0, 0, 0 });
            // 
            // DeskewStructuringElementY
            // 
            DeskewStructuringElementY.Location = new Point(152, 39);
            DeskewStructuringElementY.Margin = new Padding(4, 3, 4, 3);
            DeskewStructuringElementY.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            DeskewStructuringElementY.Name = "DeskewStructuringElementY";
            DeskewStructuringElementY.Size = new Size(41, 23);
            DeskewStructuringElementY.TabIndex = 100;
            DeskewStructuringElementY.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(15, 44);
            label7.Margin = new Padding(4, 0, 4, 0);
            label7.Name = "label7";
            label7.Size = new Size(125, 15);
            label7.TabIndex = 99;
            label7.Text = "Structuring Element Y:";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(15, 18);
            label10.Margin = new Padding(4, 0, 4, 0);
            label10.Name = "label10";
            label10.Size = new Size(125, 15);
            label10.TabIndex = 97;
            label10.Text = "Structuring Element X:";
            // 
            // Deskew
            // 
            Deskew.AutoSize = true;
            Deskew.CheckAlign = ContentAlignment.MiddleRight;
            Deskew.Location = new Point(666, 9);
            Deskew.Margin = new Padding(4, 9, 4, 3);
            Deskew.Name = "Deskew";
            Deskew.Size = new Size(15, 14);
            Deskew.TabIndex = 102;
            Deskew.UseVisualStyleBackColor = true;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Location = new Point(561, 9);
            label12.Margin = new Padding(13, 9, 4, 0);
            label12.Name = "label12";
            label12.Size = new Size(97, 15);
            label12.TabIndex = 103;
            label12.Text = "OpenCV Deskew:";
            // 
            // CvImageScalePyramidStep
            // 
            CvImageScalePyramidStep.Location = new Point(494, 9);
            CvImageScalePyramidStep.Margin = new Padding(4, 9, 4, 3);
            CvImageScalePyramidStep.Name = "CvImageScalePyramidStep";
            CvImageScalePyramidStep.Size = new Size(50, 23);
            CvImageScalePyramidStep.TabIndex = 107;
            CvImageScalePyramidStep.Value = new decimal(new int[] { 2, 0, 0, 0 });
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Location = new Point(356, 9);
            label13.Margin = new Padding(13, 9, 4, 0);
            label13.Name = "label13";
            label13.Size = new Size(130, 15);
            label13.TabIndex = 106;
            label13.Text = "CvImage Pyramid Step:";
            // 
            // flowLayoutPanel2
            // 
            flowLayoutPanel2.Controls.Add(label1);
            flowLayoutPanel2.Controls.Add(PageRotation);
            flowLayoutPanel2.Controls.Add(label2);
            flowLayoutPanel2.Controls.Add(ScalingAnchor);
            flowLayoutPanel2.Controls.Add(label13);
            flowLayoutPanel2.Controls.Add(CvImageScalePyramidStep);
            flowLayoutPanel2.Controls.Add(label12);
            flowLayoutPanel2.Controls.Add(Deskew);
            flowLayoutPanel2.Dock = DockStyle.Top;
            flowLayoutPanel2.Location = new Point(0, 0);
            flowLayoutPanel2.Margin = new Padding(1);
            flowLayoutPanel2.Name = "flowLayoutPanel2";
            flowLayoutPanel2.Size = new Size(866, 40);
            flowLayoutPanel2.TabIndex = 102;
            // 
            // ScanTemplateForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(866, 408);
            Controls.Add(bitmapPreprocessorClassDefinition);
            Controls.Add(label3);
            Controls.Add(gDeskew);
            Controls.Add(flowLayoutPanel2);
            Controls.Add(flowLayoutPanel1);
            Margin = new Padding(4, 3, 4, 3);
            Name = "ScanTemplateForm";
            Text = "Scanned Document Settings";
            flowLayoutPanel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)DeskewBlockMaxHeight).EndInit();
            ((System.ComponentModel.ISupportInitialize)DeskewBlockMinGap).EndInit();
            gDeskew.ResumeLayout(false);
            gDeskew.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)DeskewContourMaxCount).EndInit();
            ((System.ComponentModel.ISupportInitialize)DeskewAngleMaxDeviation).EndInit();
            ((System.ComponentModel.ISupportInitialize)DeskewStructuringElementX).EndInit();
            ((System.ComponentModel.ISupportInitialize)DeskewStructuringElementY).EndInit();
            ((System.ComponentModel.ISupportInitialize)CvImageScalePyramidStep).EndInit();
            flowLayoutPanel2.ResumeLayout(false);
            flowLayoutPanel2.PerformLayout();
            ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Button bCancel;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanel1;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button bApply;
        private ICSharpCode.TextEditor.TextEditorControlEx bitmapPreprocessorClassDefinition;
        private System.Windows.Forms.NumericUpDown DeskewBlockMaxHeight;
        private System.Windows.Forms.ComboBox PageRotation;
        private System.Windows.Forms.Button bAddClassDefinition;
        private System.Windows.Forms.ComboBox defaultBitmapPreprocessorClassDefinitions;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ComboBox ScalingAnchor;
        private System.Windows.Forms.NumericUpDown DeskewBlockMinGap;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.GroupBox gDeskew;
        private System.Windows.Forms.NumericUpDown DeskewStructuringElementY;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.NumericUpDown DeskewStructuringElementX;
        private System.Windows.Forms.CheckBox Deskew;
        private System.Windows.Forms.RadioButton DeskewSingleBlock;
        private System.Windows.Forms.RadioButton DeskewColumnOfBlocks;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.NumericUpDown DeskewContourMaxCount;
        private System.Windows.Forms.NumericUpDown DeskewAngleMaxDeviation;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Button DeskewMarginColor;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.NumericUpDown CvImageScalePyramidStep;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanel2;
        private System.Windows.Forms.Button button1;
    }
}