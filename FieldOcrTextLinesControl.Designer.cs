namespace Cliver.PdfDocumentParser
{
    partial class FieldOcrTextLinesControl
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            gOcr = new GroupBox();
            bOcrConfig = new Button();
            AdjustLineBorders = new CheckBox();
            ColumnCellFromCellImage = new CheckBox();
            SingleFieldFromFieldImage = new CheckBox();
            SpecialOcrSettings = new CheckBox();
            ColumnOfTable = new ComboBox();
            label1 = new Label();
            Value = new RichTextBox();
            panel1 = new Panel();
            gOcr.SuspendLayout();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // gOcr
            // 
            gOcr.Controls.Add(bOcrConfig);
            gOcr.Controls.Add(AdjustLineBorders);
            gOcr.Controls.Add(ColumnCellFromCellImage);
            gOcr.Controls.Add(SingleFieldFromFieldImage);
            gOcr.Dock = DockStyle.Top;
            gOcr.Location = new Point(0, 33);
            gOcr.Margin = new Padding(4, 3, 4, 3);
            gOcr.Name = "gOcr";
            gOcr.Padding = new Padding(4, 3, 4, 3);
            gOcr.Size = new Size(312, 66);
            gOcr.TabIndex = 17;
            gOcr.TabStop = false;
            gOcr.Text = "OCR";
            // 
            // bOcrConfig
            // 
            bOcrConfig.Location = new Point(193, 38);
            bOcrConfig.Name = "bOcrConfig";
            bOcrConfig.Size = new Size(88, 23);
            bOcrConfig.TabIndex = 145;
            bOcrConfig.Text = "OCR Config";
            bOcrConfig.UseVisualStyleBackColor = true;
            // 
            // AdjustLineBorders
            // 
            AdjustLineBorders.AutoSize = true;
            AdjustLineBorders.Location = new Point(168, 22);
            AdjustLineBorders.Margin = new Padding(0);
            AdjustLineBorders.Name = "AdjustLineBorders";
            AdjustLineBorders.Size = new Size(128, 19);
            AdjustLineBorders.TabIndex = 143;
            AdjustLineBorders.Text = "Adjust Line Borders";
            AdjustLineBorders.UseVisualStyleBackColor = true;
            // 
            // ColumnCellFromCellImage
            // 
            ColumnCellFromCellImage.AutoSize = true;
            ColumnCellFromCellImage.Location = new Point(11, 41);
            ColumnCellFromCellImage.Margin = new Padding(4, 3, 4, 3);
            ColumnCellFromCellImage.Name = "ColumnCellFromCellImage";
            ColumnCellFromCellImage.Size = new Size(159, 19);
            ColumnCellFromCellImage.TabIndex = 106;
            ColumnCellFromCellImage.Text = "Column Cell By Its Image";
            ColumnCellFromCellImage.UseVisualStyleBackColor = true;
            // 
            // SingleFieldFromFieldImage
            // 
            SingleFieldFromFieldImage.AutoSize = true;
            SingleFieldFromFieldImage.Location = new Point(11, 22);
            SingleFieldFromFieldImage.Margin = new Padding(4, 3, 4, 3);
            SingleFieldFromFieldImage.Name = "SingleFieldFromFieldImage";
            SingleFieldFromFieldImage.Size = new Size(153, 19);
            SingleFieldFromFieldImage.TabIndex = 105;
            SingleFieldFromFieldImage.Text = "Single Field By Its Image";
            SingleFieldFromFieldImage.UseVisualStyleBackColor = true;
            // 
            // SpecialOcrSettings
            // 
            SpecialOcrSettings.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            SpecialOcrSettings.Appearance = Appearance.Button;
            SpecialOcrSettings.AutoSize = true;
            SpecialOcrSettings.Location = new Point(267, 2);
            SpecialOcrSettings.Margin = new Padding(4, 3, 4, 3);
            SpecialOcrSettings.Name = "SpecialOcrSettings";
            SpecialOcrSettings.Size = new Size(41, 25);
            SpecialOcrSettings.TabIndex = 6;
            SpecialOcrSettings.Text = "OCR";
            SpecialOcrSettings.UseVisualStyleBackColor = true;
            // 
            // ColumnOfTable
            // 
            ColumnOfTable.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            ColumnOfTable.DropDownStyle = ComboBoxStyle.DropDownList;
            ColumnOfTable.FormattingEnabled = true;
            ColumnOfTable.Location = new Point(100, 3);
            ColumnOfTable.Margin = new Padding(4, 3, 4, 3);
            ColumnOfTable.MinimumSize = new Size(34, 0);
            ColumnOfTable.Name = "ColumnOfTable";
            ColumnOfTable.Size = new Size(161, 23);
            ColumnOfTable.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(4, 7);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(97, 15);
            label1.TabIndex = 3;
            label1.Text = "Column Of Field:";
            // 
            // Value
            // 
            Value.Dock = DockStyle.Fill;
            Value.Location = new Point(0, 33);
            Value.Margin = new Padding(4, 3, 4, 3);
            Value.Name = "Value";
            Value.Size = new Size(312, 291);
            Value.TabIndex = 18;
            Value.Text = "";
            Value.WordWrap = false;
            // 
            // panel1
            // 
            panel1.Controls.Add(SpecialOcrSettings);
            panel1.Controls.Add(ColumnOfTable);
            panel1.Controls.Add(label1);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Margin = new Padding(4, 3, 4, 3);
            panel1.Name = "panel1";
            panel1.Size = new Size(312, 33);
            panel1.TabIndex = 16;
            // 
            // FieldOcrTextLinesControl
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(gOcr);
            Controls.Add(Value);
            Controls.Add(panel1);
            Margin = new Padding(5, 3, 5, 3);
            MinimumSize = new Size(233, 115);
            Name = "FieldOcrTextLinesControl";
            Size = new Size(312, 324);
            gOcr.ResumeLayout(false);
            gOcr.PerformLayout();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);

        }

        #endregion

        private GroupBox gOcr;
        private Button bOcrConfig;
        private CheckBox AdjustLineBorders;
        private CheckBox ColumnCellFromCellImage;
        private CheckBox SingleFieldFromFieldImage;
        private CheckBox SpecialOcrSettings;
        private ComboBox ColumnOfTable;
        private Label label1;
        private RichTextBox Value;
        private Panel panel1;
    }
}
