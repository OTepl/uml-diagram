namespace Projekt01
{
    partial class FormExport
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
            TextBoxPath = new TextBox();
            PathChoose = new Button();
            JSONCheckBox = new CheckBox();
            JPGCheckBox = new CheckBox();
            CSCheckBox = new CheckBox();
            CancelButton = new Button();
            SaveButton = new Button();
            SuspendLayout();
            // 
            // TextBoxPath
            // 
            TextBoxPath.Location = new Point(29, 34);
            TextBoxPath.Name = "TextBoxPath";
            TextBoxPath.Size = new Size(318, 23);
            TextBoxPath.TabIndex = 0;
            // 
            // PathChoose
            // 
            PathChoose.Location = new Point(386, 34);
            PathChoose.Name = "PathChoose";
            PathChoose.Size = new Size(113, 23);
            PathChoose.TabIndex = 1;
            PathChoose.Text = "...";
            PathChoose.UseVisualStyleBackColor = true;
            PathChoose.Click += PathChoose_Click;
            // 
            // JSONCheckBox
            // 
            JSONCheckBox.AutoSize = true;
            JSONCheckBox.Location = new Point(29, 92);
            JSONCheckBox.Name = "JSONCheckBox";
            JSONCheckBox.Size = new Size(54, 19);
            JSONCheckBox.TabIndex = 2;
            JSONCheckBox.Text = "JSON";
            JSONCheckBox.UseVisualStyleBackColor = true;
            // 
            // JPGCheckBox
            // 
            JPGCheckBox.AutoSize = true;
            JPGCheckBox.Location = new Point(29, 131);
            JPGCheckBox.Name = "JPGCheckBox";
            JPGCheckBox.Size = new Size(45, 19);
            JPGCheckBox.TabIndex = 3;
            JPGCheckBox.Text = "JPG";
            JPGCheckBox.UseVisualStyleBackColor = true;
            // 
            // CSCheckBox
            // 
            CSCheckBox.AutoSize = true;
            CSCheckBox.Location = new Point(29, 169);
            CSCheckBox.Name = "CSCheckBox";
            CSCheckBox.Size = new Size(40, 19);
            CSCheckBox.TabIndex = 4;
            CSCheckBox.Text = "CS";
            CSCheckBox.UseVisualStyleBackColor = true;
            // 
            // CancelButton
            // 
            CancelButton.Location = new Point(29, 245);
            CancelButton.Name = "CancelButton";
            CancelButton.Size = new Size(113, 53);
            CancelButton.TabIndex = 5;
            CancelButton.Text = "Cancel";
            CancelButton.UseVisualStyleBackColor = true;
            CancelButton.Click += CancelButton_Click;
            // 
            // SaveButton
            // 
            SaveButton.Location = new Point(386, 245);
            SaveButton.Name = "SaveButton";
            SaveButton.Size = new Size(113, 53);
            SaveButton.TabIndex = 6;
            SaveButton.Text = "Save";
            SaveButton.UseVisualStyleBackColor = true;
            SaveButton.Click += SaveButton_Click;
            // 
            // FormExport
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(545, 325);
            Controls.Add(SaveButton);
            Controls.Add(CancelButton);
            Controls.Add(CSCheckBox);
            Controls.Add(JPGCheckBox);
            Controls.Add(JSONCheckBox);
            Controls.Add(PathChoose);
            Controls.Add(TextBoxPath);
            Name = "FormExport";
            Text = "FormExport";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox TextBoxPath;
        private Button PathChoose;
        private CheckBox JSONCheckBox;
        private CheckBox JPGCheckBox;
        private CheckBox CSCheckBox;
        private Button CancelButton;
        private Button SaveButton;
    }
}