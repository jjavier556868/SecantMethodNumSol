namespace SecantMethodNumSolJavier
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            topPanel = new Panel();
            label5 = new Label();
            label1 = new Label();
            tableLayoutPanel1 = new TableLayoutPanel();
            tableLayoutPanel2 = new TableLayoutPanel();
            groupBox2 = new GroupBox();
            previewEQ = new Label();
            flowLayoutPanel1 = new FlowLayoutPanel();
            btnSolve = new Button();
            btnLoadSample = new Button();
            btnClear = new Button();
            btnExportCSV = new Button();
            btnCopyRoot = new Button();
            tableLayoutPanel3 = new TableLayoutPanel();
            groupBox1 = new GroupBox();
            txtBoxX2 = new TextBox();
            txtBoxX1 = new TextBox();
            txtBoxFX = new TextBox();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            groupBox5 = new GroupBox();
            checkBoxRound = new CheckBox();
            label9 = new Label();
            cBoxBasisErrorComp = new ComboBox();
            txtBoxDeciPlaces = new TextBox();
            comboBoxErrorChoice = new ComboBox();
            txtBoxEA = new TextBox();
            txtBoxK = new TextBox();
            label8 = new Label();
            label7 = new Label();
            label6 = new Label();
            labelTypeError = new Label();
            panel1 = new Panel();
            lblFXRoot = new Label();
            rootAtEALabel = new Label();
            splitContainer1 = new SplitContainer();
            groupBox3 = new GroupBox();
            outputTable = new DataGridView();
            groupBox4 = new GroupBox();
            panel2 = new Panel();
            graphingTable = new ScottPlot.WinForms.FormsPlot();
            topPanel.SuspendLayout();
            tableLayoutPanel1.SuspendLayout();
            tableLayoutPanel2.SuspendLayout();
            groupBox2.SuspendLayout();
            flowLayoutPanel1.SuspendLayout();
            tableLayoutPanel3.SuspendLayout();
            groupBox1.SuspendLayout();
            groupBox5.SuspendLayout();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitContainer1).BeginInit();
            splitContainer1.Panel1.SuspendLayout();
            splitContainer1.Panel2.SuspendLayout();
            splitContainer1.SuspendLayout();
            groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)outputTable).BeginInit();
            groupBox4.SuspendLayout();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // topPanel
            // 
            topPanel.BackColor = Color.DarkSlateBlue;
            topPanel.Controls.Add(label5);
            topPanel.Controls.Add(label1);
            topPanel.Dock = DockStyle.Top;
            topPanel.Location = new Point(0, 0);
            topPanel.Name = "topPanel";
            topPanel.Size = new Size(941, 54);
            topPanel.TabIndex = 0;
            // 
            // label5
            // 
            label5.Anchor = AnchorStyles.Left;
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.ForeColor = SystemColors.Control;
            label5.Location = new Point(459, 25);
            label5.Name = "label5";
            label5.Size = new Size(141, 17);
            label5.TabIndex = 1;
            label5.Text = "by John Paulo C. Javier";
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Left;
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Black", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.Control;
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(441, 37);
            label1.TabIndex = 0;
            label1.Text = "SECANT METHOD CALCULATOR";
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 2;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 473F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.Controls.Add(tableLayoutPanel2, 0, 0);
            tableLayoutPanel1.Controls.Add(splitContainer1, 1, 0);
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Location = new Point(0, 54);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 1;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.Size = new Size(941, 699);
            tableLayoutPanel1.TabIndex = 1;
            // 
            // tableLayoutPanel2
            // 
            tableLayoutPanel2.ColumnCount = 1;
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanel2.Controls.Add(groupBox2, 0, 1);
            tableLayoutPanel2.Controls.Add(flowLayoutPanel1, 0, 2);
            tableLayoutPanel2.Controls.Add(tableLayoutPanel3, 0, 0);
            tableLayoutPanel2.Controls.Add(panel1, 0, 3);
            tableLayoutPanel2.Dock = DockStyle.Fill;
            tableLayoutPanel2.Location = new Point(3, 3);
            tableLayoutPanel2.Name = "tableLayoutPanel2";
            tableLayoutPanel2.RowCount = 4;
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Absolute, 420F));
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Absolute, 94F));
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Absolute, 63F));
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel2.Size = new Size(467, 693);
            tableLayoutPanel2.TabIndex = 0;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(previewEQ);
            groupBox2.Dock = DockStyle.Fill;
            groupBox2.Font = new Font("Segoe UI Semibold", 14.25F, FontStyle.Bold);
            groupBox2.Location = new Point(3, 423);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(461, 88);
            groupBox2.TabIndex = 1;
            groupBox2.TabStop = false;
            groupBox2.Text = "Preview Eq.";
            // 
            // previewEQ
            // 
            previewEQ.AutoSize = true;
            previewEQ.Location = new Point(7, 41);
            previewEQ.Name = "previewEQ";
            previewEQ.Size = new Size(64, 25);
            previewEQ.TabIndex = 0;
            previewEQ.Text = "label9";
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.Controls.Add(btnSolve);
            flowLayoutPanel1.Controls.Add(btnLoadSample);
            flowLayoutPanel1.Controls.Add(btnClear);
            flowLayoutPanel1.Controls.Add(btnExportCSV);
            flowLayoutPanel1.Controls.Add(btnCopyRoot);
            flowLayoutPanel1.Dock = DockStyle.Fill;
            flowLayoutPanel1.Location = new Point(3, 517);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Size = new Size(461, 57);
            flowLayoutPanel1.TabIndex = 2;
            // 
            // btnSolve
            // 
            btnSolve.Font = new Font("Segoe UI", 12F);
            btnSolve.Location = new Point(3, 3);
            btnSolve.Name = "btnSolve";
            btnSolve.Size = new Size(68, 53);
            btnSolve.TabIndex = 10;
            btnSolve.Text = "Solve";
            btnSolve.UseVisualStyleBackColor = true;
            // 
            // btnLoadSample
            // 
            btnLoadSample.Font = new Font("Segoe UI", 12F);
            btnLoadSample.Location = new Point(77, 3);
            btnLoadSample.Name = "btnLoadSample";
            btnLoadSample.Size = new Size(103, 53);
            btnLoadSample.TabIndex = 11;
            btnLoadSample.Text = "Load Sample";
            btnLoadSample.UseVisualStyleBackColor = true;
            // 
            // btnClear
            // 
            btnClear.Font = new Font("Segoe UI", 12F);
            btnClear.Location = new Point(186, 3);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(76, 53);
            btnClear.TabIndex = 12;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = true;
            // 
            // btnExportCSV
            // 
            btnExportCSV.Font = new Font("Segoe UI", 12F);
            btnExportCSV.Location = new Point(268, 3);
            btnExportCSV.Name = "btnExportCSV";
            btnExportCSV.Size = new Size(79, 53);
            btnExportCSV.TabIndex = 13;
            btnExportCSV.Text = "Export CSV";
            btnExportCSV.UseVisualStyleBackColor = true;
            // 
            // btnCopyRoot
            // 
            btnCopyRoot.Font = new Font("Segoe UI", 12F);
            btnCopyRoot.Location = new Point(353, 3);
            btnCopyRoot.Name = "btnCopyRoot";
            btnCopyRoot.Size = new Size(99, 53);
            btnCopyRoot.TabIndex = 14;
            btnCopyRoot.Text = "Copy Root";
            btnCopyRoot.UseVisualStyleBackColor = true;
            // 
            // tableLayoutPanel3
            // 
            tableLayoutPanel3.ColumnCount = 1;
            tableLayoutPanel3.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel3.Controls.Add(groupBox1, 0, 0);
            tableLayoutPanel3.Controls.Add(groupBox5, 0, 1);
            tableLayoutPanel3.Dock = DockStyle.Fill;
            tableLayoutPanel3.Location = new Point(3, 3);
            tableLayoutPanel3.Name = "tableLayoutPanel3";
            tableLayoutPanel3.RowCount = 2;
            tableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.Percent, 38.83249F));
            tableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.Percent, 61.16751F));
            tableLayoutPanel3.Size = new Size(461, 414);
            tableLayoutPanel3.TabIndex = 3;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(txtBoxX2);
            groupBox1.Controls.Add(txtBoxX1);
            groupBox1.Controls.Add(txtBoxFX);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label2);
            groupBox1.Dock = DockStyle.Fill;
            groupBox1.Font = new Font("Segoe UI Semibold", 14.25F, FontStyle.Bold);
            groupBox1.Location = new Point(3, 3);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(455, 154);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Inputs";
            // 
            // txtBoxX2
            // 
            txtBoxX2.Font = new Font("Segoe UI Emoji", 11.25F);
            txtBoxX2.Location = new Point(66, 110);
            txtBoxX2.Name = "txtBoxX2";
            txtBoxX2.PlaceholderText = "Enter second initial guess here...";
            txtBoxX2.Size = new Size(383, 27);
            txtBoxX2.TabIndex = 3;
            // 
            // txtBoxX1
            // 
            txtBoxX1.Font = new Font("Segoe UI Emoji", 11.25F);
            txtBoxX1.Location = new Point(66, 71);
            txtBoxX1.Name = "txtBoxX1";
            txtBoxX1.PlaceholderText = "Enter first initial guess here...";
            txtBoxX1.Size = new Size(383, 27);
            txtBoxX1.TabIndex = 2;
            // 
            // txtBoxFX
            // 
            txtBoxFX.Font = new Font("Segoe UI Emoji", 11.25F);
            txtBoxFX.Location = new Point(66, 32);
            txtBoxFX.Name = "txtBoxFX";
            txtBoxFX.PlaceholderText = "Enter f(x) here...";
            txtBoxFX.Size = new Size(383, 27);
            txtBoxFX.TabIndex = 1;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(25, 114);
            label4.Name = "label4";
            label4.Size = new Size(35, 25);
            label4.TabIndex = 2;
            label4.Text = "x2:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(25, 72);
            label3.Name = "label3";
            label3.Size = new Size(35, 25);
            label3.TabIndex = 1;
            label3.Text = "x1:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(17, 34);
            label2.Name = "label2";
            label2.Size = new Size(43, 25);
            label2.TabIndex = 0;
            label2.Text = "f(x):";
            // 
            // groupBox5
            // 
            groupBox5.Controls.Add(checkBoxRound);
            groupBox5.Controls.Add(label9);
            groupBox5.Controls.Add(cBoxBasisErrorComp);
            groupBox5.Controls.Add(txtBoxDeciPlaces);
            groupBox5.Controls.Add(comboBoxErrorChoice);
            groupBox5.Controls.Add(txtBoxEA);
            groupBox5.Controls.Add(txtBoxK);
            groupBox5.Controls.Add(label8);
            groupBox5.Controls.Add(label7);
            groupBox5.Controls.Add(label6);
            groupBox5.Controls.Add(labelTypeError);
            groupBox5.Dock = DockStyle.Fill;
            groupBox5.Font = new Font("Segoe UI Semibold", 14.25F, FontStyle.Bold);
            groupBox5.Location = new Point(3, 163);
            groupBox5.Name = "groupBox5";
            groupBox5.Size = new Size(455, 248);
            groupBox5.TabIndex = 1;
            groupBox5.TabStop = false;
            groupBox5.Text = "Iteration Settings";
            // 
            // checkBoxRound
            // 
            checkBoxRound.AutoSize = true;
            checkBoxRound.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            checkBoxRound.Location = new Point(62, 182);
            checkBoxRound.Name = "checkBoxRound";
            checkBoxRound.Size = new Size(330, 25);
            checkBoxRound.TabIndex = 8;
            checkBoxRound.Text = "Use actual rounded value for next iteration?";
            checkBoxRound.UseVisualStyleBackColor = true;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label9.Location = new Point(28, 215);
            label9.Name = "label9";
            label9.Size = new Size(193, 21);
            label9.TabIndex = 13;
            label9.Text = "Basis for Computing Error:";
            // 
            // cBoxBasisErrorComp
            // 
            cBoxBasisErrorComp.DropDownStyle = ComboBoxStyle.DropDownList;
            cBoxBasisErrorComp.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cBoxBasisErrorComp.FormattingEnabled = true;
            cBoxBasisErrorComp.Location = new Point(230, 213);
            cBoxBasisErrorComp.Name = "cBoxBasisErrorComp";
            cBoxBasisErrorComp.Size = new Size(196, 28);
            cBoxBasisErrorComp.TabIndex = 9;
            // 
            // txtBoxDeciPlaces
            // 
            txtBoxDeciPlaces.Font = new Font("Segoe UI Emoji", 11.25F);
            txtBoxDeciPlaces.Location = new Point(69, 149);
            txtBoxDeciPlaces.Name = "txtBoxDeciPlaces";
            txtBoxDeciPlaces.PlaceholderText = "6 decimal places by default";
            txtBoxDeciPlaces.Size = new Size(380, 27);
            txtBoxDeciPlaces.TabIndex = 7;
            // 
            // comboBoxErrorChoice
            // 
            comboBoxErrorChoice.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxErrorChoice.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            comboBoxErrorChoice.FormattingEnabled = true;
            comboBoxErrorChoice.Location = new Point(69, 109);
            comboBoxErrorChoice.Name = "comboBoxErrorChoice";
            comboBoxErrorChoice.Size = new Size(379, 28);
            comboBoxErrorChoice.TabIndex = 6;
            // 
            // txtBoxEA
            // 
            txtBoxEA.Font = new Font("Segoe UI Emoji", 11.25F);
            txtBoxEA.Location = new Point(68, 38);
            txtBoxEA.Margin = new Padding(0);
            txtBoxEA.Name = "txtBoxEA";
            txtBoxEA.PlaceholderText = "Enter absolute error tolerance...";
            txtBoxEA.Size = new Size(380, 27);
            txtBoxEA.TabIndex = 4;
            // 
            // txtBoxK
            // 
            txtBoxK.Font = new Font("Segoe UI Emoji", 11.25F);
            txtBoxK.Location = new Point(68, 73);
            txtBoxK.Name = "txtBoxK";
            txtBoxK.PlaceholderText = "No. of iterations to display? (Optional)";
            txtBoxK.Size = new Size(380, 27);
            txtBoxK.TabIndex = 5;
            // 
            // label8
            // 
            label8.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label8.Location = new Point(3, 139);
            label8.Name = "label8";
            label8.Size = new Size(65, 44);
            label8.TabIndex = 10;
            label8.Text = "Decimal Places:";
            label8.TextAlign = ContentAlignment.MiddleRight;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label7.Location = new Point(21, 112);
            label7.Name = "label7";
            label7.Size = new Size(44, 20);
            label7.TabIndex = 9;
            label7.Text = "Error:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label6.Location = new Point(0, 76);
            label6.Name = "label6";
            label6.Size = new Size(68, 20);
            label6.TabIndex = 8;
            label6.Text = "Iteration:";
            // 
            // labelTypeError
            // 
            labelTypeError.AutoSize = true;
            labelTypeError.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelTypeError.Location = new Point(32, 37);
            labelTypeError.Name = "labelTypeError";
            labelTypeError.Size = new Size(36, 25);
            labelTypeError.TabIndex = 7;
            labelTypeError.Text = "Ea:";
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(64, 64, 64);
            panel1.Controls.Add(lblFXRoot);
            panel1.Controls.Add(rootAtEALabel);
            panel1.Dock = DockStyle.Fill;
            panel1.ForeColor = SystemColors.ControlText;
            panel1.Location = new Point(3, 580);
            panel1.Name = "panel1";
            panel1.Size = new Size(461, 110);
            panel1.TabIndex = 4;
            // 
            // lblFXRoot
            // 
            lblFXRoot.AutoSize = true;
            lblFXRoot.Font = new Font("Segoe UI", 26.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblFXRoot.ForeColor = SystemColors.ButtonHighlight;
            lblFXRoot.Location = new Point(7, 65);
            lblFXRoot.Name = "lblFXRoot";
            lblFXRoot.Size = new Size(149, 47);
            lblFXRoot.TabIndex = 2;
            lblFXRoot.Text = "0.00000";
            // 
            // rootAtEALabel
            // 
            rootAtEALabel.AutoSize = true;
            rootAtEALabel.Font = new Font("Segoe UI Light", 20.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            rootAtEALabel.ForeColor = SystemColors.ButtonHighlight;
            rootAtEALabel.Location = new Point(6, 17);
            rootAtEALabel.Name = "rootAtEALabel";
            rootAtEALabel.Size = new Size(233, 37);
            rootAtEALabel.TabIndex = 1;
            rootAtEALabel.Text = "Root at Ea <= __ is:";
            // 
            // splitContainer1
            // 
            splitContainer1.Dock = DockStyle.Fill;
            splitContainer1.Location = new Point(476, 3);
            splitContainer1.Name = "splitContainer1";
            splitContainer1.Orientation = Orientation.Horizontal;
            // 
            // splitContainer1.Panel1
            // 
            splitContainer1.Panel1.Controls.Add(groupBox3);
            splitContainer1.Panel1.Padding = new Padding(10);
            // 
            // splitContainer1.Panel2
            // 
            splitContainer1.Panel2.Controls.Add(groupBox4);
            splitContainer1.Panel2.Padding = new Padding(10);
            splitContainer1.Size = new Size(462, 693);
            splitContainer1.SplitterDistance = 295;
            splitContainer1.TabIndex = 1;
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(outputTable);
            groupBox3.Dock = DockStyle.Fill;
            groupBox3.Font = new Font("Segoe UI Semibold", 14.25F, FontStyle.Bold);
            groupBox3.Location = new Point(10, 10);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(442, 275);
            groupBox3.TabIndex = 0;
            groupBox3.TabStop = false;
            groupBox3.Text = "Output Table";
            // 
            // outputTable
            // 
            outputTable.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            outputTable.Dock = DockStyle.Fill;
            outputTable.Location = new Point(3, 29);
            outputTable.Name = "outputTable";
            outputTable.Size = new Size(436, 243);
            outputTable.TabIndex = 0;
            // 
            // groupBox4
            // 
            groupBox4.Controls.Add(panel2);
            groupBox4.Dock = DockStyle.Fill;
            groupBox4.Font = new Font("Segoe UI Semibold", 14.25F, FontStyle.Bold);
            groupBox4.Location = new Point(10, 10);
            groupBox4.Name = "groupBox4";
            groupBox4.Size = new Size(442, 374);
            groupBox4.TabIndex = 0;
            groupBox4.TabStop = false;
            groupBox4.Text = "Graph";
            // 
            // panel2
            // 
            panel2.Controls.Add(graphingTable);
            panel2.Dock = DockStyle.Fill;
            panel2.Location = new Point(3, 29);
            panel2.Name = "panel2";
            panel2.Size = new Size(436, 342);
            panel2.TabIndex = 0;
            // 
            // graphingTable
            // 
            graphingTable.Dock = DockStyle.Fill;
            graphingTable.Location = new Point(0, 0);
            graphingTable.Name = "graphingTable";
            graphingTable.Size = new Size(436, 342);
            graphingTable.TabIndex = 0;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(941, 753);
            Controls.Add(tableLayoutPanel1);
            Controls.Add(topPanel);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "Form1";
            Text = "Secant Calculator";
            topPanel.ResumeLayout(false);
            topPanel.PerformLayout();
            tableLayoutPanel1.ResumeLayout(false);
            tableLayoutPanel2.ResumeLayout(false);
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            flowLayoutPanel1.ResumeLayout(false);
            tableLayoutPanel3.ResumeLayout(false);
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox5.ResumeLayout(false);
            groupBox5.PerformLayout();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            splitContainer1.Panel1.ResumeLayout(false);
            splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainer1).EndInit();
            splitContainer1.ResumeLayout(false);
            groupBox3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)outputTable).EndInit();
            groupBox4.ResumeLayout(false);
            panel2.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel topPanel;
        private Label label1;
        private TableLayoutPanel tableLayoutPanel1;
        private TableLayoutPanel tableLayoutPanel2;
        private SplitContainer splitContainer1;
        private GroupBox groupBox2;
        private FlowLayoutPanel flowLayoutPanel1;
        private Button btnSolve;
        private Button btnLoadSample;
        private Button btnClear;
        private Button btnExportCSV;
        private GroupBox groupBox3;
        private GroupBox groupBox4;
        private TableLayoutPanel tableLayoutPanel3;
        private GroupBox groupBox1;
        private GroupBox groupBox5;
        private Label label4;
        private Label label3;
        private Label label2;
        private TextBox txtBoxFX;
        private TextBox txtBoxX2;
        private TextBox txtBoxX1;
        private Label labelTypeError;
        private Label label8;
        private Label label7;
        private Label label6;
        private TextBox txtBoxEA;
        private TextBox txtBoxK;
        private ComboBox comboBoxErrorChoice;
        private Label previewEQ;
        private Panel panel1;
        private Label lblFXRoot;
        private Label rootAtEALabel;
        private DataGridView outputTable;
        private TextBox txtBoxDeciPlaces;
        private Panel panel2;
        private ScottPlot.WinForms.FormsPlot graphingTable;
        private Button btnCopyRoot;
        private Label label9;
        private ComboBox cBoxBasisErrorComp;
        private CheckBox checkBoxRound;
        private Label label5;
    }
}
