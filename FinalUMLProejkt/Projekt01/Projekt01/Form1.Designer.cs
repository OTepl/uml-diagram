namespace Projekt01
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            pictureBox1 = new PictureBox();
            AddClass = new Button();
            EnumerationClassButton = new Button();
            InterfaceClassButton = new Button();
            PrimitiveClassButton = new Button();
            AssociationLine = new Button();
            AggregationLine = new Button();
            CompositionLine = new Button();
            GeneraliziationLine = new Button();
            RealizationLine = new Button();
            DependencyLine = new Button();
            ImportButton = new Button();
            ExportButton = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            pictureBox1.BackgroundImageLayout = ImageLayout.Center;
            pictureBox1.BorderStyle = BorderStyle.FixedSingle;
            pictureBox1.Location = new Point(183, 21);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(605, 401);
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            pictureBox1.Click += pictureBox1_Click;
            pictureBox1.Paint += pictureBox1_Paint;
            pictureBox1.MouseDown += pictureBox1_MouseDown;
            pictureBox1.MouseMove += pictureBox1_MouseMove;
            pictureBox1.MouseUp += pictureBox1_MouseUp;
            // 
            // AddClass
            // 
            AddClass.Image = Properties.Resources.Snímek_obrazovky_16_9_2025_111247_cdn_v17_3_visual_paradigm_com;
            AddClass.Location = new Point(12, 21);
            AddClass.Name = "AddClass";
            AddClass.Size = new Size(47, 56);
            AddClass.TabIndex = 1;
            AddClass.UseVisualStyleBackColor = true;
            AddClass.Click += AddClass_Click;
            // 
            // EnumerationClassButton
            // 
            EnumerationClassButton.Image = Properties.Resources.ClassEnumeration1;
            EnumerationClassButton.Location = new Point(65, 21);
            EnumerationClassButton.Name = "EnumerationClassButton";
            EnumerationClassButton.Size = new Size(47, 56);
            EnumerationClassButton.TabIndex = 2;
            EnumerationClassButton.UseVisualStyleBackColor = true;
            EnumerationClassButton.Click += EnumerationClassButton_Click;
            // 
            // InterfaceClassButton
            // 
            InterfaceClassButton.Image = Properties.Resources.ClassInterface1;
            InterfaceClassButton.Location = new Point(118, 21);
            InterfaceClassButton.Name = "InterfaceClassButton";
            InterfaceClassButton.Size = new Size(47, 56);
            InterfaceClassButton.TabIndex = 3;
            InterfaceClassButton.UseVisualStyleBackColor = true;
            InterfaceClassButton.Click += InterfaceClassButton_Click;
            // 
            // PrimitiveClassButton
            // 
            PrimitiveClassButton.Image = Properties.Resources.ClassPrimitive1;
            PrimitiveClassButton.Location = new Point(12, 83);
            PrimitiveClassButton.Name = "PrimitiveClassButton";
            PrimitiveClassButton.Size = new Size(47, 56);
            PrimitiveClassButton.TabIndex = 4;
            PrimitiveClassButton.UseVisualStyleBackColor = true;
            PrimitiveClassButton.Click += PrimitiveClassButton_Click;
            // 
            // AssociationLine
            // 
            AssociationLine.Location = new Point(12, 156);
            AssociationLine.Name = "AssociationLine";
            AssociationLine.Size = new Size(153, 24);
            AssociationLine.TabIndex = 5;
            AssociationLine.Text = "association";
            AssociationLine.UseVisualStyleBackColor = true;
            AssociationLine.Click += AssociationLine_Click;
            // 
            // AggregationLine
            // 
            AggregationLine.Location = new Point(12, 186);
            AggregationLine.Name = "AggregationLine";
            AggregationLine.Size = new Size(153, 23);
            AggregationLine.TabIndex = 6;
            AggregationLine.Text = "aggregation";
            AggregationLine.UseVisualStyleBackColor = true;
            AggregationLine.Click += AggregationLine_Click;
            // 
            // CompositionLine
            // 
            CompositionLine.Location = new Point(12, 215);
            CompositionLine.Name = "CompositionLine";
            CompositionLine.Size = new Size(153, 23);
            CompositionLine.TabIndex = 7;
            CompositionLine.Text = "Composition";
            CompositionLine.UseVisualStyleBackColor = true;
            CompositionLine.Click += CompositionLine_Click;
            // 
            // GeneraliziationLine
            // 
            GeneraliziationLine.Location = new Point(12, 244);
            GeneraliziationLine.Name = "GeneraliziationLine";
            GeneraliziationLine.Size = new Size(153, 23);
            GeneraliziationLine.TabIndex = 8;
            GeneraliziationLine.Text = "Generaliziation";
            GeneraliziationLine.UseVisualStyleBackColor = true;
            GeneraliziationLine.Click += GeneraliziationLine_Click;
            // 
            // RealizationLine
            // 
            RealizationLine.Location = new Point(12, 273);
            RealizationLine.Name = "RealizationLine";
            RealizationLine.Size = new Size(153, 23);
            RealizationLine.TabIndex = 9;
            RealizationLine.Text = "Realization";
            RealizationLine.UseVisualStyleBackColor = true;
            RealizationLine.Click += RealizationLine_Click;
            // 
            // DependencyLine
            // 
            DependencyLine.Location = new Point(12, 302);
            DependencyLine.Name = "DependencyLine";
            DependencyLine.Size = new Size(153, 23);
            DependencyLine.TabIndex = 10;
            DependencyLine.Text = "Dependency";
            DependencyLine.UseVisualStyleBackColor = true;
            DependencyLine.Click += DependencyLine_Click;
            // 
            // ImportButton
            // 
            ImportButton.Location = new Point(12, 361);
            ImportButton.Name = "ImportButton";
            ImportButton.Size = new Size(55, 39);
            ImportButton.TabIndex = 11;
            ImportButton.Text = "Import";
            ImportButton.UseVisualStyleBackColor = true;
            ImportButton.Click += ImportButton_Click;
            // 
            // ExportButton
            // 
            ExportButton.Location = new Point(110, 361);
            ExportButton.Name = "ExportButton";
            ExportButton.Size = new Size(55, 39);
            ExportButton.TabIndex = 12;
            ExportButton.Text = "Export";
            ExportButton.UseVisualStyleBackColor = true;
            ExportButton.Click += ExportButton_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(ExportButton);
            Controls.Add(ImportButton);
            Controls.Add(DependencyLine);
            Controls.Add(RealizationLine);
            Controls.Add(GeneraliziationLine);
            Controls.Add(CompositionLine);
            Controls.Add(AggregationLine);
            Controls.Add(AssociationLine);
            Controls.Add(PrimitiveClassButton);
            Controls.Add(InterfaceClassButton);
            Controls.Add(EnumerationClassButton);
            Controls.Add(AddClass);
            Controls.Add(pictureBox1);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private PictureBox pictureBox1;
        private Button AddClass;
        private Button EnumerationClassButton;
        private Button InterfaceClassButton;
        private Button PrimitiveClassButton;
        private Button AssociationLine;
        private Button AggregationLine;
        private Button CompositionLine;
        private Button GeneraliziationLine;
        private Button RealizationLine;
        private Button DependencyLine;
        private Button ImportButton;
        private Button ExportButton;
    }
}
