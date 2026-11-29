namespace LinearAlgebra_DescriptiveStats
{
    partial class Form1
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
            this.tabControlMain = new System.Windows.Forms.TabControl();
            this.tabPageLinearAlgebra = new System.Windows.Forms.TabPage();
            this.label3 = new System.Windows.Forms.Label();
            this.groupBox4 = new System.Windows.Forms.GroupBox();
            this.groupBox5 = new System.Windows.Forms.GroupBox();
            this.labelMatrixA = new System.Windows.Forms.Label();
            this.labelMatrixARows = new System.Windows.Forms.Label();
            this.numericMatrixARows = new System.Windows.Forms.NumericUpDown();
            this.labelMatrixACols = new System.Windows.Forms.Label();
            this.numericMatrixAColumns = new System.Windows.Forms.NumericUpDown();
            this.dataGridViewMatrixA = new System.Windows.Forms.DataGridView();
            this.labelMatrixB = new System.Windows.Forms.Label();
            this.labelMatrixBRows = new System.Windows.Forms.Label();
            this.numericMatrixBRows = new System.Windows.Forms.NumericUpDown();
            this.labelMatrixBCols = new System.Windows.Forms.Label();
            this.numericMatrixBColumns = new System.Windows.Forms.NumericUpDown();
            this.dataGridViewMatrixB = new System.Windows.Forms.DataGridView();
            this.buttonMatrixFillRandom = new System.Windows.Forms.Button();
            this.groupBox7 = new System.Windows.Forms.GroupBox();
            this.buttonMatrixAdd = new System.Windows.Forms.Button();
            this.buttonMatrixSubtract = new System.Windows.Forms.Button();
            this.buttonMatrixMultiplyElementWise = new System.Windows.Forms.Button();
            this.buttonMatrixDivide = new System.Windows.Forms.Button();
            this.groupBox6 = new System.Windows.Forms.GroupBox();
            this.radioButtonApplyToA = new System.Windows.Forms.RadioButton();
            this.radioButtonApplyToB = new System.Windows.Forms.RadioButton();
            this.buttonMatrixProduct = new System.Windows.Forms.Button();
            this.buttonMatrixTranspose = new System.Windows.Forms.Button();
            this.buttonMatrixIsSquare = new System.Windows.Forms.Button();
            this.buttonMatrixIdentity = new System.Windows.Forms.Button();
            this.buttonMatrixZero = new System.Windows.Forms.Button();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.label1 = new System.Windows.Forms.Label();
            this.textBoxVectorA = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.buttonVectorExample = new System.Windows.Forms.Button();
            this.textBoxVectorB = new System.Windows.Forms.TextBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.buttonVectorDotProduct = new System.Windows.Forms.Button();
            this.groupBoxElementWise = new System.Windows.Forms.GroupBox();
            this.buttonVectorAdd = new System.Windows.Forms.Button();
            this.buttonVectorSubtract = new System.Windows.Forms.Button();
            this.buttonVectorDivide = new System.Windows.Forms.Button();
            this.buttonVectorMultiply = new System.Windows.Forms.Button();
            this.textBoxResult = new System.Windows.Forms.TextBox();
            this.buttonVectorClear = new System.Windows.Forms.Button();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.tabControlMain.SuspendLayout();
            this.tabPageLinearAlgebra.SuspendLayout();
            this.groupBox4.SuspendLayout();
            this.groupBox5.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericMatrixARows)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericMatrixAColumns)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewMatrixA)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericMatrixBRows)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericMatrixBColumns)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewMatrixB)).BeginInit();
            this.groupBox7.SuspendLayout();
            this.groupBox6.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.groupBoxElementWise.SuspendLayout();
            this.SuspendLayout();
            // 
            // tabControlMain
            // 
            this.tabControlMain.Controls.Add(this.tabPageLinearAlgebra);
            this.tabControlMain.Controls.Add(this.tabPage2);
            this.tabControlMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControlMain.Location = new System.Drawing.Point(0, 0);
            this.tabControlMain.Name = "tabControlMain";
            this.tabControlMain.SelectedIndex = 0;
            this.tabControlMain.Size = new System.Drawing.Size(1047, 811);
            this.tabControlMain.TabIndex = 0;
            // 
            // tabPageLinearAlgebra
            // 
            this.tabPageLinearAlgebra.Controls.Add(this.label3);
            this.tabPageLinearAlgebra.Controls.Add(this.groupBox4);
            this.tabPageLinearAlgebra.Controls.Add(this.groupBox3);
            this.tabPageLinearAlgebra.Controls.Add(this.textBoxResult);
            this.tabPageLinearAlgebra.Controls.Add(this.buttonVectorClear);
            this.tabPageLinearAlgebra.Location = new System.Drawing.Point(4, 25);
            this.tabPageLinearAlgebra.Name = "tabPageLinearAlgebra";
            this.tabPageLinearAlgebra.Padding = new System.Windows.Forms.Padding(3);
            this.tabPageLinearAlgebra.Size = new System.Drawing.Size(1039, 782);
            this.tabPageLinearAlgebra.TabIndex = 0;
            this.tabPageLinearAlgebra.Text = "Linear Algebra";
            this.tabPageLinearAlgebra.UseVisualStyleBackColor = true;
            // 
            // label3
            // 
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(22, 490);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(144, 22);
            this.label3.TabIndex = 13;
            this.label3.Text = "Output Panel";
            // 
            // groupBox4
            // 
            this.groupBox4.BackColor = System.Drawing.SystemColors.HighlightText;
            this.groupBox4.Controls.Add(this.groupBox5);
            this.groupBox4.Controls.Add(this.groupBox7);
            this.groupBox4.Controls.Add(this.groupBox6);
            this.groupBox4.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox4.Location = new System.Drawing.Point(288, 13);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Size = new System.Drawing.Size(734, 462);
            this.groupBox4.TabIndex = 16;
            this.groupBox4.TabStop = false;
            this.groupBox4.Text = "   2D — Matrices ";
            // 
            // groupBox5
            // 
            this.groupBox5.BackColor = System.Drawing.SystemColors.InactiveCaption;
            this.groupBox5.Controls.Add(this.labelMatrixA);
            this.groupBox5.Controls.Add(this.labelMatrixARows);
            this.groupBox5.Controls.Add(this.numericMatrixARows);
            this.groupBox5.Controls.Add(this.labelMatrixACols);
            this.groupBox5.Controls.Add(this.numericMatrixAColumns);
            this.groupBox5.Controls.Add(this.dataGridViewMatrixA);
            this.groupBox5.Controls.Add(this.labelMatrixB);
            this.groupBox5.Controls.Add(this.labelMatrixBRows);
            this.groupBox5.Controls.Add(this.numericMatrixBRows);
            this.groupBox5.Controls.Add(this.labelMatrixBCols);
            this.groupBox5.Controls.Add(this.numericMatrixBColumns);
            this.groupBox5.Controls.Add(this.dataGridViewMatrixB);
            this.groupBox5.Controls.Add(this.buttonMatrixFillRandom);
            this.groupBox5.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox5.Location = new System.Drawing.Point(6, 27);
            this.groupBox5.Name = "groupBox5";
            this.groupBox5.Size = new System.Drawing.Size(416, 418);
            this.groupBox5.TabIndex = 13;
            this.groupBox5.TabStop = false;
            this.groupBox5.Text = "Input Matrices";
            // 
            // labelMatrixA
            // 
            this.labelMatrixA.AutoSize = true;
            this.labelMatrixA.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelMatrixA.Location = new System.Drawing.Point(6, 35);
            this.labelMatrixA.Name = "labelMatrixA";
            this.labelMatrixA.Size = new System.Drawing.Size(92, 25);
            this.labelMatrixA.TabIndex = 0;
            this.labelMatrixA.Text = "Matrix A";
            // 
            // labelMatrixARows
            // 
            this.labelMatrixARows.AutoSize = true;
            this.labelMatrixARows.Location = new System.Drawing.Point(271, 63);
            this.labelMatrixARows.Name = "labelMatrixARows";
            this.labelMatrixARows.Size = new System.Drawing.Size(55, 22);
            this.labelMatrixARows.TabIndex = 1;
            this.labelMatrixARows.Text = "Rows";
            // 
            // numericMatrixARows
            // 
            this.numericMatrixARows.Location = new System.Drawing.Point(341, 63);
            this.numericMatrixARows.Maximum = new decimal(new int[] {
            5,
            0,
            0,
            0});
            this.numericMatrixARows.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numericMatrixARows.Name = "numericMatrixARows";
            this.numericMatrixARows.Size = new System.Drawing.Size(50, 28);
            this.numericMatrixARows.TabIndex = 2;
            this.numericMatrixARows.Value = new decimal(new int[] {
            2,
            0,
            0,
            0});
            this.numericMatrixARows.ValueChanged += new System.EventHandler(this.numericMatrixARows_ValueChanged);
            // 
            // labelMatrixACols
            // 
            this.labelMatrixACols.AutoSize = true;
            this.labelMatrixACols.Location = new System.Drawing.Point(271, 99);
            this.labelMatrixACols.Name = "labelMatrixACols";
            this.labelMatrixACols.Size = new System.Drawing.Size(46, 22);
            this.labelMatrixACols.TabIndex = 3;
            this.labelMatrixACols.Text = "Cols";
            // 
            // numericMatrixAColumns
            // 
            this.numericMatrixAColumns.Location = new System.Drawing.Point(341, 97);
            this.numericMatrixAColumns.Maximum = new decimal(new int[] {
            5,
            0,
            0,
            0});
            this.numericMatrixAColumns.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numericMatrixAColumns.Name = "numericMatrixAColumns";
            this.numericMatrixAColumns.Size = new System.Drawing.Size(50, 28);
            this.numericMatrixAColumns.TabIndex = 4;
            this.numericMatrixAColumns.Value = new decimal(new int[] {
            2,
            0,
            0,
            0});
            this.numericMatrixAColumns.ValueChanged += new System.EventHandler(this.numericMatrixAColumns_ValueChanged);
            // 
            // dataGridViewMatrixA
            // 
            this.dataGridViewMatrixA.AllowUserToAddRows = false;
            this.dataGridViewMatrixA.AllowUserToDeleteRows = false;
            this.dataGridViewMatrixA.AllowUserToResizeColumns = false;
            this.dataGridViewMatrixA.AllowUserToResizeRows = false;
            this.dataGridViewMatrixA.BackgroundColor = System.Drawing.SystemColors.Window;
            this.dataGridViewMatrixA.ColumnHeadersHeight = 29;
            this.dataGridViewMatrixA.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dataGridViewMatrixA.ColumnHeadersVisible = false;
            this.dataGridViewMatrixA.Location = new System.Drawing.Point(8, 63);
            this.dataGridViewMatrixA.Name = "dataGridViewMatrixA";
            this.dataGridViewMatrixA.RowHeadersVisible = false;
            this.dataGridViewMatrixA.RowHeadersWidth = 51;
            this.dataGridViewMatrixA.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            this.dataGridViewMatrixA.Size = new System.Drawing.Size(251, 126);
            this.dataGridViewMatrixA.TabIndex = 5;
            // 
            // labelMatrixB
            // 
            this.labelMatrixB.AutoSize = true;
            this.labelMatrixB.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelMatrixB.Location = new System.Drawing.Point(6, 215);
            this.labelMatrixB.Name = "labelMatrixB";
            this.labelMatrixB.Size = new System.Drawing.Size(91, 25);
            this.labelMatrixB.TabIndex = 6;
            this.labelMatrixB.Text = "Matrix B";
            // 
            // labelMatrixBRows
            // 
            this.labelMatrixBRows.AutoSize = true;
            this.labelMatrixBRows.Location = new System.Drawing.Point(271, 243);
            this.labelMatrixBRows.Name = "labelMatrixBRows";
            this.labelMatrixBRows.Size = new System.Drawing.Size(55, 22);
            this.labelMatrixBRows.TabIndex = 7;
            this.labelMatrixBRows.Text = "Rows";
            // 
            // numericMatrixBRows
            // 
            this.numericMatrixBRows.Location = new System.Drawing.Point(341, 237);
            this.numericMatrixBRows.Maximum = new decimal(new int[] {
            5,
            0,
            0,
            0});
            this.numericMatrixBRows.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numericMatrixBRows.Name = "numericMatrixBRows";
            this.numericMatrixBRows.Size = new System.Drawing.Size(50, 28);
            this.numericMatrixBRows.TabIndex = 8;
            this.numericMatrixBRows.Value = new decimal(new int[] {
            2,
            0,
            0,
            0});
            this.numericMatrixBRows.ValueChanged += new System.EventHandler(this.numericMatrixBRows_ValueChanged);
            // 
            // labelMatrixBCols
            // 
            this.labelMatrixBCols.AutoSize = true;
            this.labelMatrixBCols.Location = new System.Drawing.Point(271, 273);
            this.labelMatrixBCols.Name = "labelMatrixBCols";
            this.labelMatrixBCols.Size = new System.Drawing.Size(46, 22);
            this.labelMatrixBCols.TabIndex = 9;
            this.labelMatrixBCols.Text = "Cols";
            // 
            // numericMatrixBColumns
            // 
            this.numericMatrixBColumns.Location = new System.Drawing.Point(341, 271);
            this.numericMatrixBColumns.Maximum = new decimal(new int[] {
            5,
            0,
            0,
            0});
            this.numericMatrixBColumns.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numericMatrixBColumns.Name = "numericMatrixBColumns";
            this.numericMatrixBColumns.Size = new System.Drawing.Size(50, 28);
            this.numericMatrixBColumns.TabIndex = 10;
            this.numericMatrixBColumns.Value = new decimal(new int[] {
            2,
            0,
            0,
            0});
            this.numericMatrixBColumns.ValueChanged += new System.EventHandler(this.numericMatrixBColumns_ValueChanged);
            // 
            // dataGridViewMatrixB
            // 
            this.dataGridViewMatrixB.AllowUserToAddRows = false;
            this.dataGridViewMatrixB.AllowUserToDeleteRows = false;
            this.dataGridViewMatrixB.AllowUserToResizeColumns = false;
            this.dataGridViewMatrixB.AllowUserToResizeRows = false;
            this.dataGridViewMatrixB.BackgroundColor = System.Drawing.SystemColors.Window;
            this.dataGridViewMatrixB.ColumnHeadersHeight = 29;
            this.dataGridViewMatrixB.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dataGridViewMatrixB.ColumnHeadersVisible = false;
            this.dataGridViewMatrixB.Location = new System.Drawing.Point(6, 243);
            this.dataGridViewMatrixB.Name = "dataGridViewMatrixB";
            this.dataGridViewMatrixB.RowHeadersVisible = false;
            this.dataGridViewMatrixB.RowHeadersWidth = 51;
            this.dataGridViewMatrixB.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            this.dataGridViewMatrixB.Size = new System.Drawing.Size(251, 126);
            this.dataGridViewMatrixB.TabIndex = 11;
            // 
            // buttonMatrixFillRandom
            // 
            this.buttonMatrixFillRandom.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonMatrixFillRandom.Location = new System.Drawing.Point(8, 375);
            this.buttonMatrixFillRandom.Name = "buttonMatrixFillRandom";
            this.buttonMatrixFillRandom.Size = new System.Drawing.Size(251, 35);
            this.buttonMatrixFillRandom.TabIndex = 12;
            this.buttonMatrixFillRandom.Text = "Fill Random Numbers";
            this.buttonMatrixFillRandom.UseVisualStyleBackColor = true;
            this.buttonMatrixFillRandom.Click += new System.EventHandler(this.buttonMatrixFillRandom_Click);
            // 
            // groupBox7
            // 
            this.groupBox7.BackColor = System.Drawing.SystemColors.InactiveCaption;
            this.groupBox7.Controls.Add(this.buttonMatrixAdd);
            this.groupBox7.Controls.Add(this.buttonMatrixSubtract);
            this.groupBox7.Controls.Add(this.buttonMatrixMultiplyElementWise);
            this.groupBox7.Controls.Add(this.buttonMatrixDivide);
            this.groupBox7.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox7.Location = new System.Drawing.Point(434, 27);
            this.groupBox7.Name = "groupBox7";
            this.groupBox7.Size = new System.Drawing.Size(279, 138);
            this.groupBox7.TabIndex = 12;
            this.groupBox7.TabStop = false;
            this.groupBox7.Text = "Element-wise Operations";
            // 
            // buttonMatrixAdd
            // 
            this.buttonMatrixAdd.Location = new System.Drawing.Point(10, 38);
            this.buttonMatrixAdd.Name = "buttonMatrixAdd";
            this.buttonMatrixAdd.Size = new System.Drawing.Size(116, 39);
            this.buttonMatrixAdd.TabIndex = 5;
            this.buttonMatrixAdd.Text = "A + B";
            this.buttonMatrixAdd.UseVisualStyleBackColor = true;
            this.buttonMatrixAdd.Click += new System.EventHandler(this.buttonMatrixAdd_Click);
            // 
            // buttonMatrixSubtract
            // 
            this.buttonMatrixSubtract.Location = new System.Drawing.Point(132, 38);
            this.buttonMatrixSubtract.Name = "buttonMatrixSubtract";
            this.buttonMatrixSubtract.Size = new System.Drawing.Size(116, 39);
            this.buttonMatrixSubtract.TabIndex = 6;
            this.buttonMatrixSubtract.Text = "A - B";
            this.buttonMatrixSubtract.UseVisualStyleBackColor = true;
            this.buttonMatrixSubtract.Click += new System.EventHandler(this.buttonMatrixSubtract_Click);
            // 
            // buttonMatrixMultiplyElementWise
            // 
            this.buttonMatrixMultiplyElementWise.Location = new System.Drawing.Point(10, 84);
            this.buttonMatrixMultiplyElementWise.Name = "buttonMatrixMultiplyElementWise";
            this.buttonMatrixMultiplyElementWise.Size = new System.Drawing.Size(116, 39);
            this.buttonMatrixMultiplyElementWise.TabIndex = 7;
            this.buttonMatrixMultiplyElementWise.Text = "A * B";
            this.buttonMatrixMultiplyElementWise.UseVisualStyleBackColor = true;
            this.buttonMatrixMultiplyElementWise.Click += new System.EventHandler(this.buttonMatrixMultiplyElementWise_Click);
            // 
            // buttonMatrixDivide
            // 
            this.buttonMatrixDivide.Location = new System.Drawing.Point(132, 83);
            this.buttonMatrixDivide.Name = "buttonMatrixDivide";
            this.buttonMatrixDivide.Size = new System.Drawing.Size(116, 39);
            this.buttonMatrixDivide.TabIndex = 8;
            this.buttonMatrixDivide.Text = "A / B";
            this.buttonMatrixDivide.UseVisualStyleBackColor = true;
            this.buttonMatrixDivide.Click += new System.EventHandler(this.buttonMatrixDivide_Click);
            // 
            // groupBox6
            // 
            this.groupBox6.BackColor = System.Drawing.SystemColors.InactiveCaption;
            this.groupBox6.Controls.Add(this.radioButtonApplyToA);
            this.groupBox6.Controls.Add(this.radioButtonApplyToB);
            this.groupBox6.Controls.Add(this.buttonMatrixProduct);
            this.groupBox6.Controls.Add(this.buttonMatrixTranspose);
            this.groupBox6.Controls.Add(this.buttonMatrixIsSquare);
            this.groupBox6.Controls.Add(this.buttonMatrixIdentity);
            this.groupBox6.Controls.Add(this.buttonMatrixZero);
            this.groupBox6.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox6.Location = new System.Drawing.Point(428, 181);
            this.groupBox6.Name = "groupBox6";
            this.groupBox6.Size = new System.Drawing.Size(285, 264);
            this.groupBox6.TabIndex = 14;
            this.groupBox6.TabStop = false;
            this.groupBox6.Text = "Matrix Product & Single Matrix";
            // 
            // radioButtonApplyToA
            // 
            this.radioButtonApplyToA.AutoSize = true;
            this.radioButtonApplyToA.Checked = true;
            this.radioButtonApplyToA.Location = new System.Drawing.Point(12, 38);
            this.radioButtonApplyToA.Name = "radioButtonApplyToA";
            this.radioButtonApplyToA.Size = new System.Drawing.Size(106, 24);
            this.radioButtonApplyToA.TabIndex = 14;
            this.radioButtonApplyToA.TabStop = true;
            this.radioButtonApplyToA.Text = "Apply to A";
            this.radioButtonApplyToA.UseVisualStyleBackColor = true;
            // 
            // radioButtonApplyToB
            // 
            this.radioButtonApplyToB.AutoSize = true;
            this.radioButtonApplyToB.Location = new System.Drawing.Point(138, 38);
            this.radioButtonApplyToB.Name = "radioButtonApplyToB";
            this.radioButtonApplyToB.Size = new System.Drawing.Size(107, 24);
            this.radioButtonApplyToB.TabIndex = 15;
            this.radioButtonApplyToB.Text = "Apply to B";
            this.radioButtonApplyToB.UseVisualStyleBackColor = true;
            // 
            // buttonMatrixProduct
            // 
            this.buttonMatrixProduct.Location = new System.Drawing.Point(11, 76);
            this.buttonMatrixProduct.Name = "buttonMatrixProduct";
            this.buttonMatrixProduct.Size = new System.Drawing.Size(243, 32);
            this.buttonMatrixProduct.TabIndex = 9;
            this.buttonMatrixProduct.Text = "A × B";
            this.buttonMatrixProduct.UseVisualStyleBackColor = true;
            this.buttonMatrixProduct.Click += new System.EventHandler(this.buttonMatrixProduct_Click);
            // 
            // buttonMatrixTranspose
            // 
            this.buttonMatrixTranspose.Location = new System.Drawing.Point(11, 113);
            this.buttonMatrixTranspose.Name = "buttonMatrixTranspose";
            this.buttonMatrixTranspose.Size = new System.Drawing.Size(243, 32);
            this.buttonMatrixTranspose.TabIndex = 10;
            this.buttonMatrixTranspose.Text = "Transpose (ᵀ)";
            this.buttonMatrixTranspose.UseVisualStyleBackColor = true;
            this.buttonMatrixTranspose.Click += new System.EventHandler(this.buttonMatrixTranspose_Click);
            // 
            // buttonMatrixIsSquare
            // 
            this.buttonMatrixIsSquare.Location = new System.Drawing.Point(11, 150);
            this.buttonMatrixIsSquare.Name = "buttonMatrixIsSquare";
            this.buttonMatrixIsSquare.Size = new System.Drawing.Size(243, 32);
            this.buttonMatrixIsSquare.TabIndex = 11;
            this.buttonMatrixIsSquare.Text = "Is Square?";
            this.buttonMatrixIsSquare.UseVisualStyleBackColor = true;
            this.buttonMatrixIsSquare.Click += new System.EventHandler(this.buttonMatrixIsSquare_Click);
            // 
            // buttonMatrixIdentity
            // 
            this.buttonMatrixIdentity.Location = new System.Drawing.Point(11, 187);
            this.buttonMatrixIdentity.Name = "buttonMatrixIdentity";
            this.buttonMatrixIdentity.Size = new System.Drawing.Size(243, 32);
            this.buttonMatrixIdentity.TabIndex = 12;
            this.buttonMatrixIdentity.Text = "Identity (Birim)";
            this.buttonMatrixIdentity.UseVisualStyleBackColor = true;
            this.buttonMatrixIdentity.Click += new System.EventHandler(this.buttonMatrixIdentity_Click);
            // 
            // buttonMatrixZero
            // 
            this.buttonMatrixZero.Location = new System.Drawing.Point(11, 224);
            this.buttonMatrixZero.Name = "buttonMatrixZero";
            this.buttonMatrixZero.Size = new System.Drawing.Size(243, 32);
            this.buttonMatrixZero.TabIndex = 13;
            this.buttonMatrixZero.Text = "Zero (Sıfır)";
            this.buttonMatrixZero.UseVisualStyleBackColor = true;
            this.buttonMatrixZero.Click += new System.EventHandler(this.buttonMatrixZero_Click);
            // 
            // groupBox3
            // 
            this.groupBox3.BackColor = System.Drawing.SystemColors.HighlightText;
            this.groupBox3.Controls.Add(this.groupBox1);
            this.groupBox3.Controls.Add(this.groupBox2);
            this.groupBox3.Controls.Add(this.groupBoxElementWise);
            this.groupBox3.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox3.Location = new System.Drawing.Point(8, 13);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(274, 462);
            this.groupBox3.TabIndex = 15;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "  1D — Vectors";
            // 
            // groupBox1
            // 
            this.groupBox1.BackColor = System.Drawing.SystemColors.InactiveCaption;
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.textBoxVectorA);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.buttonVectorExample);
            this.groupBox1.Controls.Add(this.textBoxVectorB);
            this.groupBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.Location = new System.Drawing.Point(6, 27);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(259, 138);
            this.groupBox1.TabIndex = 13;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Input Vectors";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(6, 24);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(103, 25);
            this.label1.TabIndex = 0;
            this.label1.Text = "Vector A:";
            // 
            // textBoxVectorA
            // 
            this.textBoxVectorA.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBoxVectorA.Location = new System.Drawing.Point(136, 24);
            this.textBoxVectorA.Multiline = true;
            this.textBoxVectorA.Name = "textBoxVectorA";
            this.textBoxVectorA.Size = new System.Drawing.Size(103, 25);
            this.textBoxVectorA.TabIndex = 2;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(7, 59);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(102, 25);
            this.label2.TabIndex = 3;
            this.label2.Text = "Vector B:";
            // 
            // buttonVectorExample
            // 
            this.buttonVectorExample.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonVectorExample.Location = new System.Drawing.Point(12, 94);
            this.buttonVectorExample.Name = "buttonVectorExample";
            this.buttonVectorExample.Size = new System.Drawing.Size(226, 38);
            this.buttonVectorExample.TabIndex = 11;
            this.buttonVectorExample.Text = "Load Example";
            this.buttonVectorExample.UseVisualStyleBackColor = true;
            this.buttonVectorExample.Click += new System.EventHandler(this.buttonVectorExample_Click);
            // 
            // textBoxVectorB
            // 
            this.textBoxVectorB.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBoxVectorB.Location = new System.Drawing.Point(136, 59);
            this.textBoxVectorB.Multiline = true;
            this.textBoxVectorB.Name = "textBoxVectorB";
            this.textBoxVectorB.Size = new System.Drawing.Size(102, 25);
            this.textBoxVectorB.TabIndex = 4;
            // 
            // groupBox2
            // 
            this.groupBox2.BackColor = System.Drawing.SystemColors.InactiveCaption;
            this.groupBox2.Controls.Add(this.buttonVectorDotProduct);
            this.groupBox2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox2.Location = new System.Drawing.Point(6, 318);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(259, 126);
            this.groupBox2.TabIndex = 14;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Scalar Operation";
            // 
            // buttonVectorDotProduct
            // 
            this.buttonVectorDotProduct.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonVectorDotProduct.Location = new System.Drawing.Point(6, 72);
            this.buttonVectorDotProduct.Name = "buttonVectorDotProduct";
            this.buttonVectorDotProduct.Size = new System.Drawing.Size(242, 39);
            this.buttonVectorDotProduct.TabIndex = 9;
            this.buttonVectorDotProduct.Text = "A · B (Dot)";
            this.buttonVectorDotProduct.UseVisualStyleBackColor = true;
            this.buttonVectorDotProduct.Click += new System.EventHandler(this.buttonVectorDotProduct_Click);
            // 
            // groupBoxElementWise
            // 
            this.groupBoxElementWise.BackColor = System.Drawing.SystemColors.InactiveCaption;
            this.groupBoxElementWise.Controls.Add(this.buttonVectorAdd);
            this.groupBoxElementWise.Controls.Add(this.buttonVectorSubtract);
            this.groupBoxElementWise.Controls.Add(this.buttonVectorDivide);
            this.groupBoxElementWise.Controls.Add(this.buttonVectorMultiply);
            this.groupBoxElementWise.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBoxElementWise.Location = new System.Drawing.Point(6, 171);
            this.groupBoxElementWise.Name = "groupBoxElementWise";
            this.groupBoxElementWise.Size = new System.Drawing.Size(259, 138);
            this.groupBoxElementWise.TabIndex = 12;
            this.groupBoxElementWise.TabStop = false;
            this.groupBoxElementWise.Text = "Element-wise Operations ";
            // 
            // buttonVectorAdd
            // 
            this.buttonVectorAdd.Location = new System.Drawing.Point(10, 38);
            this.buttonVectorAdd.Name = "buttonVectorAdd";
            this.buttonVectorAdd.Size = new System.Drawing.Size(116, 39);
            this.buttonVectorAdd.TabIndex = 5;
            this.buttonVectorAdd.Text = "A + B";
            this.buttonVectorAdd.UseVisualStyleBackColor = true;
            this.buttonVectorAdd.Click += new System.EventHandler(this.buttonVectorAdd_Click);
            // 
            // buttonVectorSubtract
            // 
            this.buttonVectorSubtract.Location = new System.Drawing.Point(132, 38);
            this.buttonVectorSubtract.Name = "buttonVectorSubtract";
            this.buttonVectorSubtract.Size = new System.Drawing.Size(116, 39);
            this.buttonVectorSubtract.TabIndex = 6;
            this.buttonVectorSubtract.Text = "A - B";
            this.buttonVectorSubtract.UseVisualStyleBackColor = true;
            this.buttonVectorSubtract.Click += new System.EventHandler(this.buttonVectorSubtract_Click);
            // 
            // buttonVectorDivide
            // 
            this.buttonVectorDivide.Location = new System.Drawing.Point(132, 83);
            this.buttonVectorDivide.Name = "buttonVectorDivide";
            this.buttonVectorDivide.Size = new System.Drawing.Size(116, 39);
            this.buttonVectorDivide.TabIndex = 8;
            this.buttonVectorDivide.Text = "A / B";
            this.buttonVectorDivide.UseVisualStyleBackColor = true;
            this.buttonVectorDivide.Click += new System.EventHandler(this.buttonVectorDivide_Click);
            // 
            // buttonVectorMultiply
            // 
            this.buttonVectorMultiply.Location = new System.Drawing.Point(10, 84);
            this.buttonVectorMultiply.Name = "buttonVectorMultiply";
            this.buttonVectorMultiply.Size = new System.Drawing.Size(116, 39);
            this.buttonVectorMultiply.TabIndex = 7;
            this.buttonVectorMultiply.Text = "A * B";
            this.buttonVectorMultiply.UseVisualStyleBackColor = true;
            this.buttonVectorMultiply.Click += new System.EventHandler(this.buttonVectorMultiply_Click);
            // 
            // textBoxResult
            // 
            this.textBoxResult.BackColor = System.Drawing.SystemColors.Info;
            this.textBoxResult.Font = new System.Drawing.Font("Consolas", 10F);
            this.textBoxResult.Location = new System.Drawing.Point(8, 526);
            this.textBoxResult.Multiline = true;
            this.textBoxResult.Name = "textBoxResult";
            this.textBoxResult.ReadOnly = true;
            this.textBoxResult.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.textBoxResult.Size = new System.Drawing.Size(1014, 244);
            this.textBoxResult.TabIndex = 13;
            // 
            // buttonVectorClear
            // 
            this.buttonVectorClear.BackColor = System.Drawing.SystemColors.MenuHighlight;
            this.buttonVectorClear.FlatAppearance.BorderSize = 5;
            this.buttonVectorClear.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.buttonVectorClear.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonVectorClear.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.buttonVectorClear.Location = new System.Drawing.Point(878, 481);
            this.buttonVectorClear.Name = "buttonVectorClear";
            this.buttonVectorClear.Size = new System.Drawing.Size(144, 39);
            this.buttonVectorClear.TabIndex = 10;
            this.buttonVectorClear.Text = "Clear";
            this.buttonVectorClear.UseVisualStyleBackColor = false;
            this.buttonVectorClear.Click += new System.EventHandler(this.buttonVectorClear_Click);
            // 
            // tabPage2
            // 
            this.tabPage2.Location = new System.Drawing.Point(4, 25);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(1203, 769);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "tabPage2";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1047, 811);
            this.Controls.Add(this.tabControlMain);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.tabControlMain.ResumeLayout(false);
            this.tabPageLinearAlgebra.ResumeLayout(false);
            this.tabPageLinearAlgebra.PerformLayout();
            this.groupBox4.ResumeLayout(false);
            this.groupBox5.ResumeLayout(false);
            this.groupBox5.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericMatrixARows)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericMatrixAColumns)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewMatrixA)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericMatrixBRows)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericMatrixBColumns)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewMatrixB)).EndInit();
            this.groupBox7.ResumeLayout(false);
            this.groupBox6.ResumeLayout(false);
            this.groupBox6.PerformLayout();
            this.groupBox3.ResumeLayout(false);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBoxElementWise.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tabControlMain;
        private System.Windows.Forms.TabPage tabPageLinearAlgebra;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.Button buttonVectorExample;
        private System.Windows.Forms.Button buttonVectorClear;
        private System.Windows.Forms.Button buttonVectorDotProduct;
        private System.Windows.Forms.Button buttonVectorDivide;
        private System.Windows.Forms.Button buttonVectorMultiply;
        private System.Windows.Forms.Button buttonVectorSubtract;
        private System.Windows.Forms.Button buttonVectorAdd;
        private System.Windows.Forms.TextBox textBoxVectorB;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox textBoxVectorA;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.GroupBox groupBoxElementWise;
        private System.Windows.Forms.TextBox textBoxResult;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.GroupBox groupBox4;
        private System.Windows.Forms.GroupBox groupBox5;
        private System.Windows.Forms.GroupBox groupBox6;
        private System.Windows.Forms.GroupBox groupBox7;
        private System.Windows.Forms.Label labelMatrixA;
        private System.Windows.Forms.Label labelMatrixARows;
        private System.Windows.Forms.NumericUpDown numericMatrixARows;
        private System.Windows.Forms.Label labelMatrixACols;
        private System.Windows.Forms.NumericUpDown numericMatrixAColumns;
        private System.Windows.Forms.DataGridView dataGridViewMatrixA;
        private System.Windows.Forms.Label labelMatrixB;
        private System.Windows.Forms.Label labelMatrixBRows;
        private System.Windows.Forms.NumericUpDown numericMatrixBRows;
        private System.Windows.Forms.Label labelMatrixBCols;
        private System.Windows.Forms.NumericUpDown numericMatrixBColumns;
        private System.Windows.Forms.DataGridView dataGridViewMatrixB;
        private System.Windows.Forms.Button buttonMatrixFillRandom;
        private System.Windows.Forms.Button buttonMatrixAdd;
        private System.Windows.Forms.Button buttonMatrixSubtract;
        private System.Windows.Forms.Button buttonMatrixMultiplyElementWise;
        private System.Windows.Forms.Button buttonMatrixDivide;
        private System.Windows.Forms.Button buttonMatrixProduct;
        private System.Windows.Forms.Button buttonMatrixTranspose;
        private System.Windows.Forms.Button buttonMatrixIsSquare;
        private System.Windows.Forms.Button buttonMatrixIdentity;
        private System.Windows.Forms.Button buttonMatrixZero;
        private System.Windows.Forms.RadioButton radioButtonApplyToA;
        private System.Windows.Forms.RadioButton radioButtonApplyToB;
        private System.Windows.Forms.Label label3;
    }
}
