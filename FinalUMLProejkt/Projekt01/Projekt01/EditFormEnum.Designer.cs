namespace Projekt01
{
    partial class EditFormEnum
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
            textBox1 = new TextBox();
            Option = new Label();
            dataGridViewEnum = new DataGridView();
            AddButton = new Button();
            EditButton = new Button();
            DeleteButton = new Button();
            CancelButton = new Button();
            DeleteClassButton = new Button();
            OKButton = new Button();
            TypeClass = new ComboBox();
            label12 = new Label();
            label11 = new Label();
            NameClass = new TextBox();
            label5 = new Label();
            AbstractChoose = new CheckBox();
            ((System.ComponentModel.ISupportInitialize)dataGridViewEnum).BeginInit();
            SuspendLayout();
            // 
            // textBox1
            // 
            textBox1.Location = new Point(65, 176);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(190, 23);
            textBox1.TabIndex = 0;
            // 
            // Option
            // 
            Option.AutoSize = true;
            Option.Location = new Point(21, 179);
            Option.Name = "Option";
            Option.Size = new Size(44, 15);
            Option.TabIndex = 1;
            Option.Text = "Option";
            // 
            // dataGridViewEnum
            // 
            dataGridViewEnum.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewEnum.Location = new Point(295, 39);
            dataGridViewEnum.Name = "dataGridViewEnum";
            dataGridViewEnum.Size = new Size(447, 341);
            dataGridViewEnum.TabIndex = 2;
            // 
            // AddButton
            // 
            AddButton.Location = new Point(130, 205);
            AddButton.Name = "AddButton";
            AddButton.Size = new Size(51, 25);
            AddButton.TabIndex = 3;
            AddButton.Text = "Add";
            AddButton.UseVisualStyleBackColor = true;
            // 
            // EditButton
            // 
            EditButton.Location = new Point(204, 205);
            EditButton.Name = "EditButton";
            EditButton.Size = new Size(51, 25);
            EditButton.TabIndex = 4;
            EditButton.Text = "Edit";
            EditButton.UseVisualStyleBackColor = true;
            // 
            // DeleteButton
            // 
            DeleteButton.Location = new Point(65, 205);
            DeleteButton.Name = "DeleteButton";
            DeleteButton.Size = new Size(51, 25);
            DeleteButton.TabIndex = 5;
            DeleteButton.Text = "Delete";
            DeleteButton.UseVisualStyleBackColor = true;
            // 
            // CancelButton
            // 
            CancelButton.Location = new Point(95, 390);
            CancelButton.Name = "CancelButton";
            CancelButton.Size = new Size(77, 43);
            CancelButton.TabIndex = 6;
            CancelButton.Text = "Cancel";
            CancelButton.UseVisualStyleBackColor = true;
            // 
            // DeleteClassButton
            // 
            DeleteClassButton.Location = new Point(12, 390);
            DeleteClassButton.Name = "DeleteClassButton";
            DeleteClassButton.Size = new Size(77, 43);
            DeleteClassButton.TabIndex = 7;
            DeleteClassButton.Text = "Delete";
            DeleteClassButton.UseVisualStyleBackColor = true;
            // 
            // OKButton
            // 
            OKButton.Location = new Point(178, 390);
            OKButton.Name = "OKButton";
            OKButton.Size = new Size(77, 43);
            OKButton.TabIndex = 8;
            OKButton.Text = "Ok";
            OKButton.UseVisualStyleBackColor = true;
            // 
            // TypeClass
            // 
            TypeClass.FormattingEnabled = true;
            TypeClass.Location = new Point(105, 95);
            TypeClass.Name = "TypeClass";
            TypeClass.Size = new Size(126, 23);
            TypeClass.TabIndex = 33;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Location = new Point(21, 102);
            label12.Name = "label12";
            label12.Size = new Size(32, 15);
            label12.TabIndex = 32;
            label12.Text = "Type";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(21, 39);
            label11.Name = "label11";
            label11.Size = new Size(37, 15);
            label11.TabIndex = 31;
            label11.Text = "Class:";
            // 
            // NameClass
            // 
            NameClass.Location = new Point(105, 66);
            NameClass.Name = "NameClass";
            NameClass.Size = new Size(126, 23);
            NameClass.TabIndex = 30;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(21, 66);
            label5.Name = "label5";
            label5.Size = new Size(39, 15);
            label5.TabIndex = 29;
            label5.Text = "Name";
            // 
            // AbstractChoose
            // 
            AbstractChoose.AutoSize = true;
            AbstractChoose.Location = new Point(105, 124);
            AbstractChoose.Name = "AbstractChoose";
            AbstractChoose.Size = new Size(115, 19);
            AbstractChoose.TabIndex = 28;
            AbstractChoose.Text = "Abstract YES/NO";
            AbstractChoose.UseVisualStyleBackColor = true;
            // 
            // EditFormEnum
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(TypeClass);
            Controls.Add(label12);
            Controls.Add(label11);
            Controls.Add(NameClass);
            Controls.Add(label5);
            Controls.Add(AbstractChoose);
            Controls.Add(OKButton);
            Controls.Add(DeleteClassButton);
            Controls.Add(CancelButton);
            Controls.Add(DeleteButton);
            Controls.Add(EditButton);
            Controls.Add(AddButton);
            Controls.Add(dataGridViewEnum);
            Controls.Add(Option);
            Controls.Add(textBox1);
            Name = "EditFormEnum";
            Text = "EditFormEnum";
            ((System.ComponentModel.ISupportInitialize)dataGridViewEnum).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox textBox1;
        private Label Option;
        private DataGridView dataGridViewEnum;
        private Button AddButton;
        private Button EditButton;
        private Button DeleteButton;
        private Button CancelButton;
        private Button DeleteClassButton;
        private Button OKButton;
        private ComboBox TypeClass;
        private Label label12;
        private Label label11;
        private TextBox NameClass;
        private Label label5;
        private CheckBox AbstractChoose;
    }
}