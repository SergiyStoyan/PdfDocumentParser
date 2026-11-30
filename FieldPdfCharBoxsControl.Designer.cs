namespace Cliver.PdfDocumentParser
{
    partial class FieldPdfCharBoxsControl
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
            Value = new RichTextBox();
            SpecialTextAutoInsertSpace = new CheckBox();
            panel1 = new Panel();
            ColumnOfTable = new ComboBox();
            label1 = new Label();
            label4 = new Label();
            textAutoInsertSpaceIgnoreSourceSpaces = new CheckBox();
            textAutoInsertSpaceRepresentative = new TextBox();
            label15 = new Label();
            textAutoInsertSpace_Threshold = new NumericUpDown();
            label12 = new Label();
            gSpacing = new GroupBox();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)textAutoInsertSpace_Threshold).BeginInit();
            gSpacing.SuspendLayout();
            SuspendLayout();
            // 
            // Value
            // 
            Value.Dock = DockStyle.Fill;
            Value.Location = new Point(0, 105);
            Value.Margin = new Padding(4, 3, 4, 3);
            Value.Name = "Value";
            Value.Size = new Size(288, 219);
            Value.TabIndex = 2;
            Value.Text = "";
            // 
            // SpecialTextAutoInsertSpace
            // 
            SpecialTextAutoInsertSpace.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            SpecialTextAutoInsertSpace.Appearance = Appearance.Button;
            SpecialTextAutoInsertSpace.AutoSize = true;
            SpecialTextAutoInsertSpace.Location = new Point(226, 1);
            SpecialTextAutoInsertSpace.Margin = new Padding(4, 3, 4, 3);
            SpecialTextAutoInsertSpace.Name = "SpecialTextAutoInsertSpace";
            SpecialTextAutoInsertSpace.Size = new Size(59, 25);
            SpecialTextAutoInsertSpace.TabIndex = 6;
            SpecialTextAutoInsertSpace.Text = "Spacing";
            SpecialTextAutoInsertSpace.UseVisualStyleBackColor = true;
            // 
            // panel1
            // 
            panel1.Controls.Add(ColumnOfTable);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(SpecialTextAutoInsertSpace);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Margin = new Padding(4, 3, 4, 3);
            panel1.Name = "panel1";
            panel1.Size = new Size(288, 33);
            panel1.TabIndex = 8;
            // 
            // ColumnOfTable
            // 
            ColumnOfTable.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            ColumnOfTable.DropDownStyle = ComboBoxStyle.DropDownList;
            ColumnOfTable.FormattingEnabled = true;
            ColumnOfTable.Location = new Point(105, 2);
            ColumnOfTable.Margin = new Padding(4, 3, 4, 3);
            ColumnOfTable.MinimumSize = new Size(34, 0);
            ColumnOfTable.Name = "ColumnOfTable";
            ColumnOfTable.Size = new Size(107, 23);
            ColumnOfTable.TabIndex = 72;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(4, 8);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(97, 15);
            label1.TabIndex = 73;
            label1.Text = "Column Of Field:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(93, 22);
            label4.Margin = new Padding(4, 0, 4, 0);
            label4.Name = "label4";
            label4.Size = new Size(122, 15);
            label4.TabIndex = 74;
            label4.Text = "Ignore Source Spaces:";
            // 
            // textAutoInsertSpaceIgnoreSourceSpaces
            // 
            textAutoInsertSpaceIgnoreSourceSpaces.AutoSize = true;
            textAutoInsertSpaceIgnoreSourceSpaces.Location = new Point(236, 21);
            textAutoInsertSpaceIgnoreSourceSpaces.Margin = new Padding(4, 3, 4, 3);
            textAutoInsertSpaceIgnoreSourceSpaces.Name = "textAutoInsertSpaceIgnoreSourceSpaces";
            textAutoInsertSpaceIgnoreSourceSpaces.Size = new Size(15, 14);
            textAutoInsertSpaceIgnoreSourceSpaces.TabIndex = 73;
            textAutoInsertSpaceIgnoreSourceSpaces.UseVisualStyleBackColor = true;
            // 
            // textAutoInsertSpaceRepresentative
            // 
            textAutoInsertSpaceRepresentative.Location = new Point(192, 43);
            textAutoInsertSpaceRepresentative.Margin = new Padding(4, 3, 4, 3);
            textAutoInsertSpaceRepresentative.Name = "textAutoInsertSpaceRepresentative";
            textAutoInsertSpaceRepresentative.Size = new Size(60, 23);
            textAutoInsertSpaceRepresentative.TabIndex = 71;
            // 
            // label15
            // 
            label15.AutoSize = true;
            label15.Location = new Point(93, 47);
            label15.Margin = new Padding(4, 0, 4, 0);
            label15.Name = "label15";
            label15.Size = new Size(63, 15);
            label15.TabIndex = 70;
            label15.Text = "Substitute:";
            // 
            // textAutoInsertSpace_Threshold
            // 
            textAutoInsertSpace_Threshold.DecimalPlaces = 1;
            textAutoInsertSpace_Threshold.Increment = new decimal(new int[] { 1, 0, 0, 65536 });
            textAutoInsertSpace_Threshold.Location = new Point(16, 43);
            textAutoInsertSpace_Threshold.Margin = new Padding(4, 3, 4, 3);
            textAutoInsertSpace_Threshold.Name = "textAutoInsertSpace_Threshold";
            textAutoInsertSpace_Threshold.Size = new Size(61, 23);
            textAutoInsertSpace_Threshold.TabIndex = 68;
            textAutoInsertSpace_Threshold.Value = new decimal(new int[] { 6, 0, 0, 0 });
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Location = new Point(13, 22);
            label12.Margin = new Padding(4, 0, 4, 0);
            label12.Name = "label12";
            label12.Size = new Size(63, 15);
            label12.TabIndex = 69;
            label12.Text = "Threshold:";
            // 
            // gSpacing
            // 
            gSpacing.Controls.Add(textAutoInsertSpace_Threshold);
            gSpacing.Controls.Add(label4);
            gSpacing.Controls.Add(label12);
            gSpacing.Controls.Add(textAutoInsertSpaceIgnoreSourceSpaces);
            gSpacing.Controls.Add(label15);
            gSpacing.Controls.Add(textAutoInsertSpaceRepresentative);
            gSpacing.Dock = DockStyle.Top;
            gSpacing.Location = new Point(0, 33);
            gSpacing.Margin = new Padding(4, 3, 4, 3);
            gSpacing.Name = "gSpacing";
            gSpacing.Padding = new Padding(4, 3, 4, 3);
            gSpacing.Size = new Size(288, 72);
            gSpacing.TabIndex = 75;
            gSpacing.TabStop = false;
            gSpacing.Text = "Auto-Insert Space";
            // 
            // FieldPdfCharBoxsControl
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(Value);
            Controls.Add(gSpacing);
            Controls.Add(panel1);
            Margin = new Padding(5, 3, 5, 3);
            MinimumSize = new Size(233, 115);
            Name = "FieldPdfCharBoxsControl";
            Size = new Size(288, 324);
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)textAutoInsertSpace_Threshold).EndInit();
            gSpacing.ResumeLayout(false);
            gSpacing.PerformLayout();
            ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.RichTextBox Value;
        private System.Windows.Forms.CheckBox SpecialTextAutoInsertSpace;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.CheckBox textAutoInsertSpaceIgnoreSourceSpaces;
        private System.Windows.Forms.TextBox textAutoInsertSpaceRepresentative;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.NumericUpDown textAutoInsertSpace_Threshold;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.ComboBox ColumnOfTable;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.GroupBox gSpacing;
    }
}
