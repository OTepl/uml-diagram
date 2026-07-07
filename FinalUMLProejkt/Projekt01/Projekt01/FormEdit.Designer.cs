namespace Projekt01
{
    partial class FormEdit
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
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            NameAttributes = new TextBox();
            TypeAttributes = new ComboBox();
            DataTypeAttributes = new ComboBox();
            AbstractChoose = new CheckBox();
            DeleteAttributes = new Button();
            AddAttributes = new Button();
            NameClass = new TextBox();
            label5 = new Label();
            EditAttributes = new Button();
            EditOperations = new Button();
            AddOperations = new Button();
            deleteOperations = new Button();
            DataTypeOperations = new ComboBox();
            TypeOperations = new ComboBox();
            NameOperations = new TextBox();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            label9 = new Label();
            label10 = new Label();
            label11 = new Label();
            TypeClass = new ComboBox();
            label12 = new Label();
            label13 = new Label();
            dataGridViewOperations = new DataGridView();
            dataGridViewAttributes = new DataGridView();
            OKButton = new Button();
            CancelButton = new Button();
            DeleteClassButton = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridViewOperations).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewAttributes).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(35, 188);
            label1.Name = "label1";
            label1.Size = new Size(0, 15);
            label1.TabIndex = 0;
            label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(22, 181);
            label2.Name = "label2";
            label2.Size = new Size(31, 15);
            label2.TabIndex = 1;
            label2.Text = "Type";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(22, 224);
            label3.Name = "label3";
            label3.Size = new Size(39, 15);
            label3.TabIndex = 2;
            label3.Text = "Name";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(22, 266);
            label4.Name = "label4";
            label4.Size = new Size(58, 15);
            label4.TabIndex = 3;
            label4.Text = "Data Type";
            // 
            // NameAttributes
            // 
            NameAttributes.Location = new Point(106, 221);
            NameAttributes.Name = "NameAttributes";
            NameAttributes.Size = new Size(126, 23);
            NameAttributes.TabIndex = 4;
            NameAttributes.TextChanged += NameAttributes_TextChanged;
            // 
            // TypeAttributes
            // 
            TypeAttributes.FormattingEnabled = true;
            TypeAttributes.Location = new Point(106, 181);
            TypeAttributes.Name = "TypeAttributes";
            TypeAttributes.Size = new Size(126, 23);
            TypeAttributes.TabIndex = 5;
            TypeAttributes.SelectedIndexChanged += TypeAttributes_SelectedIndexChanged;
            // 
            // DataTypeAttributes
            // 
            DataTypeAttributes.FormattingEnabled = true;
            DataTypeAttributes.Location = new Point(106, 263);
            DataTypeAttributes.Name = "DataTypeAttributes";
            DataTypeAttributes.Size = new Size(126, 23);
            DataTypeAttributes.TabIndex = 6;
            DataTypeAttributes.SelectedIndexChanged += DataTypeAttributes_SelectedIndexChanged;
            // 
            // AbstractChoose
            // 
            AbstractChoose.AutoSize = true;
            AbstractChoose.Location = new Point(106, 107);
            AbstractChoose.Name = "AbstractChoose";
            AbstractChoose.Size = new Size(115, 19);
            AbstractChoose.TabIndex = 7;
            AbstractChoose.Text = "Abstract YES/NO";
            AbstractChoose.UseVisualStyleBackColor = true;
            AbstractChoose.CheckedChanged += AbstractChoose_CheckedChanged;
            // 
            // DeleteAttributes
            // 
            DeleteAttributes.Location = new Point(22, 295);
            DeleteAttributes.Name = "DeleteAttributes";
            DeleteAttributes.Size = new Size(53, 30);
            DeleteAttributes.TabIndex = 8;
            DeleteAttributes.Text = "Delete";
            DeleteAttributes.UseVisualStyleBackColor = true;
            DeleteAttributes.Click += button1_Click;
            // 
            // AddAttributes
            // 
            AddAttributes.Location = new Point(97, 295);
            AddAttributes.Name = "AddAttributes";
            AddAttributes.Size = new Size(53, 30);
            AddAttributes.TabIndex = 9;
            AddAttributes.Text = "Add";
            AddAttributes.UseVisualStyleBackColor = true;
            AddAttributes.Click += AddAttributes_Click;
            // 
            // NameClass
            // 
            NameClass.Location = new Point(106, 49);
            NameClass.Name = "NameClass";
            NameClass.Size = new Size(126, 23);
            NameClass.TabIndex = 11;
            NameClass.TextChanged += NameClass_TextChanged;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(22, 49);
            label5.Name = "label5";
            label5.Size = new Size(39, 15);
            label5.TabIndex = 10;
            label5.Text = "Name";
            // 
            // EditAttributes
            // 
            EditAttributes.Location = new Point(179, 295);
            EditAttributes.Name = "EditAttributes";
            EditAttributes.Size = new Size(53, 30);
            EditAttributes.TabIndex = 12;
            EditAttributes.Text = "Edit";
            EditAttributes.UseVisualStyleBackColor = true;
            EditAttributes.Click += EditAttributes_Click;
            // 
            // EditOperations
            // 
            EditOperations.Location = new Point(179, 506);
            EditOperations.Name = "EditOperations";
            EditOperations.Size = new Size(53, 30);
            EditOperations.TabIndex = 21;
            EditOperations.Text = "Edit";
            EditOperations.UseVisualStyleBackColor = true;
            EditOperations.Click += EditOperations_Click;
            // 
            // AddOperations
            // 
            AddOperations.Location = new Point(97, 506);
            AddOperations.Name = "AddOperations";
            AddOperations.Size = new Size(53, 30);
            AddOperations.TabIndex = 20;
            AddOperations.Text = "Add";
            AddOperations.UseVisualStyleBackColor = true;
            AddOperations.Click += AddOperations_Click;
            // 
            // deleteOperations
            // 
            deleteOperations.Location = new Point(22, 506);
            deleteOperations.Name = "deleteOperations";
            deleteOperations.Size = new Size(53, 30);
            deleteOperations.TabIndex = 19;
            deleteOperations.Text = "Delete";
            deleteOperations.UseVisualStyleBackColor = true;
            deleteOperations.Click += deleteOperations_Click;
            // 
            // DataTypeOperations
            // 
            DataTypeOperations.FormattingEnabled = true;
            DataTypeOperations.Location = new Point(106, 474);
            DataTypeOperations.Name = "DataTypeOperations";
            DataTypeOperations.Size = new Size(126, 23);
            DataTypeOperations.TabIndex = 18;
            DataTypeOperations.SelectedIndexChanged += DataTypeOperations_SelectedIndexChanged;
            // 
            // TypeOperations
            // 
            TypeOperations.FormattingEnabled = true;
            TypeOperations.Location = new Point(106, 392);
            TypeOperations.Name = "TypeOperations";
            TypeOperations.Size = new Size(126, 23);
            TypeOperations.TabIndex = 17;
            TypeOperations.SelectedIndexChanged += TypeOperations_SelectedIndexChanged;
            // 
            // NameOperations
            // 
            NameOperations.Location = new Point(106, 432);
            NameOperations.Name = "NameOperations";
            NameOperations.Size = new Size(126, 23);
            NameOperations.TabIndex = 16;
            NameOperations.TextChanged += NameOperations_TextChanged;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(22, 477);
            label6.Name = "label6";
            label6.Size = new Size(58, 15);
            label6.TabIndex = 15;
            label6.Text = "Data Type";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(22, 435);
            label7.Name = "label7";
            label7.Size = new Size(39, 15);
            label7.TabIndex = 14;
            label7.Text = "Name";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(22, 392);
            label8.Name = "label8";
            label8.Size = new Size(31, 15);
            label8.TabIndex = 13;
            label8.Text = "Type";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(22, 361);
            label9.Name = "label9";
            label9.Size = new Size(68, 15);
            label9.TabIndex = 22;
            label9.Text = "Operations:";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(22, 151);
            label10.Name = "label10";
            label10.Size = new Size(62, 15);
            label10.TabIndex = 23;
            label10.Text = "Attributes:";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(22, 22);
            label11.Name = "label11";
            label11.Size = new Size(37, 15);
            label11.TabIndex = 24;
            label11.Text = "Class:";
            // 
            // TypeClass
            // 
            TypeClass.FormattingEnabled = true;
            TypeClass.Location = new Point(106, 78);
            TypeClass.Name = "TypeClass";
            TypeClass.Size = new Size(126, 23);
            TypeClass.TabIndex = 27;
            TypeClass.SelectedIndexChanged += TypeClass_SelectedIndexChanged;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Location = new Point(22, 85);
            label12.Name = "label12";
            label12.Size = new Size(31, 15);
            label12.TabIndex = 26;
            label12.Text = "Type";
            label12.Click += label12_Click;
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Location = new Point(29, 103);
            label13.Name = "label13";
            label13.Size = new Size(0, 15);
            label13.TabIndex = 25;
            // 
            // dataGridViewOperations
            // 
            dataGridViewOperations.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewOperations.Location = new Point(319, 321);
            dataGridViewOperations.Name = "dataGridViewOperations";
            dataGridViewOperations.Size = new Size(622, 285);
            dataGridViewOperations.TabIndex = 28;
            dataGridViewOperations.CellContentClick += dataGridViewOperations_CellContentClick;
            // 
            // dataGridViewAttributes
            // 
            dataGridViewAttributes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewAttributes.Location = new Point(319, 12);
            dataGridViewAttributes.Name = "dataGridViewAttributes";
            dataGridViewAttributes.Size = new Size(622, 285);
            dataGridViewAttributes.TabIndex = 29;
            dataGridViewAttributes.CellContentClick += dataGridViewAttributes_CellContentClick;
            // 
            // OKButton
            // 
            OKButton.Location = new Point(202, 565);
            OKButton.Name = "OKButton";
            OKButton.Size = new Size(84, 37);
            OKButton.TabIndex = 30;
            OKButton.Text = "OK";
            OKButton.UseVisualStyleBackColor = true;
            OKButton.Click += OKButton_Click;
            // 
            // CancelButton
            // 
            CancelButton.Location = new Point(112, 565);
            CancelButton.Name = "CancelButton";
            CancelButton.Size = new Size(84, 37);
            CancelButton.TabIndex = 31;
            CancelButton.Text = "Cancel";
            CancelButton.UseVisualStyleBackColor = true;
            CancelButton.Click += CancelButton_Click;
            // 
            // DeleteClassButton
            // 
            DeleteClassButton.Location = new Point(22, 565);
            DeleteClassButton.Name = "DeleteClassButton";
            DeleteClassButton.Size = new Size(84, 37);
            DeleteClassButton.TabIndex = 32;
            DeleteClassButton.Text = "Delete";
            DeleteClassButton.UseVisualStyleBackColor = true;
            DeleteClassButton.Click += DeleteClassButton_Click;
            // 
            // FormEdit
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(970, 626);
            Controls.Add(DeleteClassButton);
            Controls.Add(CancelButton);
            Controls.Add(OKButton);
            Controls.Add(dataGridViewAttributes);
            Controls.Add(dataGridViewOperations);
            Controls.Add(TypeClass);
            Controls.Add(label12);
            Controls.Add(label13);
            Controls.Add(label11);
            Controls.Add(label10);
            Controls.Add(label9);
            Controls.Add(EditOperations);
            Controls.Add(AddOperations);
            Controls.Add(deleteOperations);
            Controls.Add(DataTypeOperations);
            Controls.Add(TypeOperations);
            Controls.Add(NameOperations);
            Controls.Add(label6);
            Controls.Add(label7);
            Controls.Add(label8);
            Controls.Add(EditAttributes);
            Controls.Add(NameClass);
            Controls.Add(label5);
            Controls.Add(AddAttributes);
            Controls.Add(DeleteAttributes);
            Controls.Add(AbstractChoose);
            Controls.Add(DataTypeAttributes);
            Controls.Add(TypeAttributes);
            Controls.Add(NameAttributes);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "FormEdit";
            Text = "FormEdit";
            ((System.ComponentModel.ISupportInitialize)dataGridViewOperations).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewAttributes).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private TextBox NameAttributes;
        private ComboBox TypeAttributes;
        private ComboBox DataTypeAttributes;
        private CheckBox AbstractChoose;
        private Button DeleteAttributes;
        private Button AddAttributes;
        private TextBox NameClass;
        private Label label5;
        private Button EditAttributes;
        private Button EditOperations;
        private Button AddOperations;
        private Button deleteOperations;
        private ComboBox DataTypeOperations;
        private ComboBox TypeOperations;
        private TextBox NameOperations;
        private Label label6;
        private Label label7;
        private Label label8;
        private Label label9;
        private Label label10;
        private Label label11;
        private ComboBox TypeClass;
        private Label label12;
        private Label label13;
        private DataGridView dataGridViewOperations;
        private DataGridView dataGridViewAttributes;
        private Button OKButton;
        private Button CancelButton;
        private Button DeleteClassButton;
    }
}