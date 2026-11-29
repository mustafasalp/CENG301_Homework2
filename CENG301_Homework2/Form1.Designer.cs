using CENG301_Homework2;
using System.Data;

namespace CENG301_Homework2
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            btnLoad = new Button();
            cmbX = new ComboBox();
            cmbY = new ComboBox();
            lblCount = new Label();
            lblFileName = new Label();
            btnRun = new Button();
            tabControl1 = new TabControl();
            tabPage1 = new TabPage();
            dgvData = new ReaLTaiizor.Controls.PoisonDataGridView();
            tabPage2 = new TabPage();
            tableLayoutPanel1 = new TableLayoutPanel();
            plotClustered = new PlotPanel();
            plotOriginal = new PlotPanel();
            cmbAlgorithm = new ComboBox();
            cmbMetric = new ComboBox();
            nudK = new NumericUpDown();
            chkScale = new CheckBox();
            chkShowEdges = new CheckBox();
            lblStats = new Label();
            btnSavePng = new Button();
            btnBenchmark = new Button();
            tabControl1.SuspendLayout();
            tabPage1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvData).BeginInit();
            tabPage2.SuspendLayout();
            tableLayoutPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudK).BeginInit();
            SuspendLayout();
            // 
            // btnLoad
            // 
            btnLoad.Location = new Point(12, 12);
            btnLoad.Name = "btnLoad";
            btnLoad.Size = new Size(168, 70);
            btnLoad.TabIndex = 5;
            btnLoad.Text = "Upload File";
            // 
            // cmbX
            // 
            cmbX.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbX.FormattingEnabled = true;
            cmbX.Location = new Point(12, 160);
            cmbX.Name = "cmbX";
            cmbX.Size = new Size(168, 28);
            cmbX.TabIndex = 2;
            // 
            // cmbY
            // 
            cmbY.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbY.FormattingEnabled = true;
            cmbY.Location = new Point(12, 207);
            cmbY.Name = "cmbY";
            cmbY.Size = new Size(168, 28);
            cmbY.TabIndex = 3;
            cmbY.SelectedIndexChanged += comboBox2_SelectedIndexChanged;
            // 
            // lblCount
            // 
            lblCount.AutoSize = true;
            lblCount.Font = new Font("Segoe UI", 10F);
            lblCount.Location = new Point(12, 108);
            lblCount.Name = "lblCount";
            lblCount.Size = new Size(57, 23);
            lblCount.TabIndex = 4;
            lblCount.Text = "Count";
            // 
            // lblFileName
            // 
            lblFileName.AutoSize = true;
            lblFileName.Font = new Font("Segoe UI", 10F);
            lblFileName.Location = new Point(27, 672);
            lblFileName.Name = "lblFileName";
            lblFileName.Size = new Size(81, 23);
            lblFileName.TabIndex = 6;
            lblFileName.Text = "FileName";
            // 
            // btnRun
            // 
            btnRun.Location = new Point(12, 496);
            btnRun.Name = "btnRun";
            btnRun.Size = new Size(168, 71);
            btnRun.TabIndex = 8;
            btnRun.Text = "Run";
            btnRun.UseVisualStyleBackColor = true;
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(tabPage1);
            tabControl1.Controls.Add(tabPage2);
            tabControl1.Location = new Point(204, 12);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(835, 545);
            tabControl1.TabIndex = 11;
            // 
            // tabPage1
            // 
            tabPage1.Controls.Add(dgvData);
            tabPage1.Location = new Point(4, 29);
            tabPage1.Name = "tabPage1";
            tabPage1.Padding = new Padding(3);
            tabPage1.Size = new Size(827, 512);
            tabPage1.TabIndex = 0;
            tabPage1.Text = "Veri Tablosu";
            tabPage1.UseVisualStyleBackColor = true;
            // 
            // dgvData
            // 
            dgvData.AllowUserToResizeRows = false;
            dgvData.BackgroundColor = Color.FromArgb(255, 255, 255);
            dgvData.BorderStyle = BorderStyle.None;
            dgvData.CellBorderStyle = DataGridViewCellBorderStyle.None;
            dgvData.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(0, 174, 219);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Pixel);
            dataGridViewCellStyle1.ForeColor = Color.FromArgb(255, 255, 255);
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(0, 198, 247);
            dataGridViewCellStyle1.SelectionForeColor = Color.FromArgb(17, 17, 17);
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvData.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvData.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(255, 255, 255);
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Pixel);
            dataGridViewCellStyle2.ForeColor = Color.FromArgb(136, 136, 136);
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(0, 198, 247);
            dataGridViewCellStyle2.SelectionForeColor = Color.FromArgb(17, 17, 17);
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dgvData.DefaultCellStyle = dataGridViewCellStyle2;
            dgvData.Dock = DockStyle.Fill;
            dgvData.EnableHeadersVisualStyles = false;
            dgvData.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Pixel);
            dgvData.GridColor = Color.FromArgb(255, 255, 255);
            dgvData.Location = new Point(3, 3);
            dgvData.Name = "dgvData";
            dgvData.RowHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.FromArgb(0, 174, 219);
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Pixel);
            dataGridViewCellStyle3.ForeColor = Color.FromArgb(255, 255, 255);
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(0, 198, 247);
            dataGridViewCellStyle3.SelectionForeColor = Color.FromArgb(17, 17, 17);
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.True;
            dgvData.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            dgvData.RowHeadersWidth = 51;
            dgvData.RowHeadersWidthSizeMode = DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            dgvData.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvData.Size = new Size(821, 506);
            dgvData.TabIndex = 8;
            // 
            // tabPage2
            // 
            tabPage2.Controls.Add(tableLayoutPanel1);
            tabPage2.Location = new Point(4, 29);
            tabPage2.Name = "tabPage2";
            tabPage2.Padding = new Padding(3);
            tabPage2.Size = new Size(827, 512);
            tabPage2.TabIndex = 1;
            tabPage2.Text = "Görselleştirme";
            tabPage2.UseVisualStyleBackColor = true;
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 2;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.Controls.Add(plotClustered, 1, 0);
            tableLayoutPanel1.Controls.Add(plotOriginal, 0, 0);
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Location = new Point(3, 3);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 1;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.Size = new Size(821, 506);
            tableLayoutPanel1.TabIndex = 11;
            tableLayoutPanel1.Paint += tableLayoutPanel1_Paint;
            // 
            // plotClustered
            // 
            plotClustered.BackColor = Color.White;
            plotClustered.Dock = DockStyle.Fill;
            plotClustered.Location = new Point(413, 3);
            plotClustered.Name = "plotClustered";
            plotClustered.Size = new Size(405, 500);
            plotClustered.TabIndex = 13;
            plotClustered.Title = "Clustered";
            // 
            // plotOriginal
            // 
            plotOriginal.BackColor = Color.White;
            plotOriginal.Dock = DockStyle.Fill;
            plotOriginal.Location = new Point(3, 3);
            plotOriginal.Name = "plotOriginal";
            plotOriginal.Size = new Size(404, 500);
            plotOriginal.TabIndex = 10;
            plotOriginal.Title = "Original";
            // 
            // cmbAlgorithm
            // 
            cmbAlgorithm.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbAlgorithm.FormattingEnabled = true;
            cmbAlgorithm.Location = new Point(12, 256);
            cmbAlgorithm.Name = "cmbAlgorithm";
            cmbAlgorithm.Size = new Size(168, 28);
            cmbAlgorithm.TabIndex = 12;
            cmbAlgorithm.Tag = "Algorithm";
            // 
            // cmbMetric
            // 
            cmbMetric.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbMetric.FormattingEnabled = true;
            cmbMetric.Location = new Point(12, 300);
            cmbMetric.Name = "cmbMetric";
            cmbMetric.Size = new Size(168, 28);
            cmbMetric.TabIndex = 13;
            cmbMetric.Tag = "Metric";
            // 
            // nudK
            // 
            nudK.Location = new Point(12, 443);
            nudK.Name = "nudK";
            nudK.Size = new Size(120, 27);
            nudK.TabIndex = 18;
            // 
            // chkScale
            // 
            chkScale.AutoSize = true;
            chkScale.Location = new Point(12, 358);
            chkScale.Name = "chkScale";
            chkScale.Size = new Size(80, 24);
            chkScale.TabIndex = 15;
            chkScale.Text = "Ölçekle";
            chkScale.UseVisualStyleBackColor = true;
            // 
            // chkShowEdges
            // 
            chkShowEdges.AutoSize = true;
            chkShowEdges.Location = new Point(12, 395);
            chkShowEdges.Name = "chkShowEdges";
            chkShowEdges.Size = new Size(136, 24);
            chkShowEdges.TabIndex = 16;
            chkShowEdges.Text = "Kenarları göster";
            chkShowEdges.UseVisualStyleBackColor = true;
            // 
            // lblStats
            // 
            lblStats.AutoSize = true;
            lblStats.Font = new Font("Segoe UI", 13F);
            lblStats.Location = new Point(211, 581);
            lblStats.Name = "lblStats";
            lblStats.Size = new Size(70, 30);
            lblStats.TabIndex = 17;
            lblStats.Text = "Status";
            // 
            // btnSavePng
            // 
            btnSavePng.Location = new Point(679, 649);
            btnSavePng.Name = "btnSavePng";
            btnSavePng.Size = new Size(168, 71);
            btnSavePng.TabIndex = 20;
            btnSavePng.Text = "Grafikleri PNG Kaydet";
            btnSavePng.UseVisualStyleBackColor = true;
            btnSavePng.Click += btnSavePng_Click;
            // 
            // btnBenchmark
            // 
            btnBenchmark.Location = new Point(864, 649);
            btnBenchmark.Name = "btnBenchmark";
            btnBenchmark.Size = new Size(168, 71);
            btnBenchmark.TabIndex = 21;
            btnBenchmark.Text = "Deneyleri Çalıştır";
            btnBenchmark.UseVisualStyleBackColor = true;
            btnBenchmark.Click += btnBenchmark_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1051, 732);
            Controls.Add(btnBenchmark);
            Controls.Add(btnSavePng);
            Controls.Add(lblStats);
            Controls.Add(chkShowEdges);
            Controls.Add(chkScale);
            Controls.Add(nudK);
            Controls.Add(cmbMetric);
            Controls.Add(cmbAlgorithm);
            Controls.Add(tabControl1);
            Controls.Add(btnRun);
            Controls.Add(lblFileName);
            Controls.Add(lblCount);
            Controls.Add(cmbY);
            Controls.Add(cmbX);
            Controls.Add(btnLoad);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Name = "Form1";
            Text = "Greedy Clustering Studio";
            tabControl1.ResumeLayout(false);
            tabPage1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvData).EndInit();
            tabPage2.ResumeLayout(false);
            tableLayoutPanel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)nudK).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnLoad;
        private ComboBox cmbX;
        private ComboBox cmbY;
        private Label lblCount;
        private Label lblFileName;
        private Button btnRun;
        private TabControl tabControl1;
        private TabPage tabPage1;
        private TabPage tabPage2;
        private ReaLTaiizor.Controls.PoisonDataGridView dgvData;
        private TableLayoutPanel tableLayoutPanel1;
        private PlotPanel plotOriginal;
        private PlotPanel plotClustered;
        private ComboBox cmbAlgorithm;
        private ComboBox cmbMetric;
        private NumericUpDown nudK;
        private CheckBox chkScale;
        private CheckBox chkShowEdges;
        private Label lblStats;
        private Button btnSavePng;
        private Button btnBenchmark;
    }
}
