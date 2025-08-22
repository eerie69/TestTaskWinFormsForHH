namespace TestTaskWinFormsForHH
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
            dgvPersons = new DataGridView();
            panelTop = new Panel();
            txtLastName = new TextBox();
            cbStatus = new ComboBox();
            cbDep = new ComboBox();
            cbPost = new ComboBox();
            btnClear = new Button();
            btnApply = new Button();
            tabControl1 = new TabControl();
            tabPage1 = new TabPage();
            tabPage2 = new TabPage();
            dgvStats = new DataGridView();
            panel1 = new Panel();
            dtTo = new DateTimePicker();
            label2 = new Label();
            label1 = new Label();
            rbUneploy = new RadioButton();
            btnBuild = new Button();
            rbEmploy = new RadioButton();
            dtFrom = new DateTimePicker();
            cbStatusStat = new ComboBox();
            ((System.ComponentModel.ISupportInitialize)dgvPersons).BeginInit();
            panelTop.SuspendLayout();
            tabControl1.SuspendLayout();
            tabPage1.SuspendLayout();
            tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvStats).BeginInit();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // dgvPersons
            // 
            dgvPersons.AllowUserToAddRows = false;
            dgvPersons.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvPersons.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPersons.Dock = DockStyle.Fill;
            dgvPersons.Location = new Point(3, 56);
            dgvPersons.Name = "dgvPersons";
            dgvPersons.ReadOnly = true;
            dgvPersons.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPersons.Size = new Size(786, 363);
            dgvPersons.TabIndex = 0;
            dgvPersons.ColumnHeaderMouseClick += dgvPersons_ColumnHeaderMouseClick;
            // 
            // panelTop
            // 
            panelTop.Controls.Add(txtLastName);
            panelTop.Controls.Add(cbStatus);
            panelTop.Controls.Add(cbDep);
            panelTop.Controls.Add(cbPost);
            panelTop.Controls.Add(btnClear);
            panelTop.Controls.Add(btnApply);
            panelTop.Dock = DockStyle.Top;
            panelTop.Location = new Point(3, 3);
            panelTop.Name = "panelTop";
            panelTop.Size = new Size(786, 53);
            panelTop.TabIndex = 1;
            // 
            // txtLastName
            // 
            txtLastName.Location = new Point(12, 16);
            txtLastName.Name = "txtLastName";
            txtLastName.Size = new Size(199, 23);
            txtLastName.TabIndex = 7;
            txtLastName.TextAlign = HorizontalAlignment.Center;
            // 
            // cbStatus
            // 
            cbStatus.FormattingEnabled = true;
            cbStatus.Location = new Point(217, 16);
            cbStatus.Name = "cbStatus";
            cbStatus.Size = new Size(70, 23);
            cbStatus.TabIndex = 6;
            // 
            // cbDep
            // 
            cbDep.FormattingEnabled = true;
            cbDep.Location = new Point(293, 16);
            cbDep.Name = "cbDep";
            cbDep.Size = new Size(95, 23);
            cbDep.TabIndex = 5;
            // 
            // cbPost
            // 
            cbPost.FormattingEnabled = true;
            cbPost.Location = new Point(394, 16);
            cbPost.Name = "cbPost";
            cbPost.Size = new Size(92, 23);
            cbPost.TabIndex = 4;
            // 
            // btnClear
            // 
            btnClear.Location = new Point(663, 14);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(108, 28);
            btnClear.TabIndex = 3;
            btnClear.Text = "Сброс";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            // 
            // btnApply
            // 
            btnApply.Location = new Point(501, 14);
            btnApply.Name = "btnApply";
            btnApply.Size = new Size(147, 28);
            btnApply.TabIndex = 2;
            btnApply.Text = "Применить фильтр";
            btnApply.UseVisualStyleBackColor = true;
            btnApply.Click += btnApply_Click;
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(tabPage1);
            tabControl1.Controls.Add(tabPage2);
            tabControl1.Dock = DockStyle.Fill;
            tabControl1.Location = new Point(0, 0);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(800, 450);
            tabControl1.TabIndex = 2;
            // 
            // tabPage1
            // 
            tabPage1.Controls.Add(dgvPersons);
            tabPage1.Controls.Add(panelTop);
            tabPage1.Location = new Point(4, 24);
            tabPage1.Name = "tabPage1";
            tabPage1.Padding = new Padding(3);
            tabPage1.Size = new Size(792, 422);
            tabPage1.TabIndex = 0;
            tabPage1.Text = "Сотрудники";
            tabPage1.UseVisualStyleBackColor = true;
            // 
            // tabPage2
            // 
            tabPage2.Controls.Add(dgvStats);
            tabPage2.Controls.Add(panel1);
            tabPage2.Location = new Point(4, 24);
            tabPage2.Name = "tabPage2";
            tabPage2.Padding = new Padding(3);
            tabPage2.Size = new Size(792, 422);
            tabPage2.TabIndex = 1;
            tabPage2.Text = "Статистика";
            tabPage2.UseVisualStyleBackColor = true;
            // 
            // dgvStats
            // 
            dgvStats.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvStats.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvStats.Dock = DockStyle.Fill;
            dgvStats.Location = new Point(3, 77);
            dgvStats.Name = "dgvStats";
            dgvStats.Size = new Size(786, 342);
            dgvStats.TabIndex = 1;
            // 
            // panel1
            // 
            panel1.Controls.Add(dtTo);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(rbUneploy);
            panel1.Controls.Add(btnBuild);
            panel1.Controls.Add(rbEmploy);
            panel1.Controls.Add(dtFrom);
            panel1.Controls.Add(cbStatusStat);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(3, 3);
            panel1.Name = "panel1";
            panel1.Size = new Size(786, 74);
            panel1.TabIndex = 0;
            // 
            // dtTo
            // 
            dtTo.Location = new Point(294, 43);
            dtTo.Name = "dtTo";
            dtTo.Size = new Size(200, 23);
            dtTo.TabIndex = 7;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(262, 47);
            label2.Name = "label2";
            label2.Size = new Size(26, 15);
            label2.TabIndex = 6;
            label2.Text = "По:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(270, 17);
            label1.Name = "label1";
            label1.Size = new Size(18, 15);
            label1.TabIndex = 5;
            label1.Text = "С:";
            // 
            // rbUneploy
            // 
            rbUneploy.AutoSize = true;
            rbUneploy.Location = new Point(552, 40);
            rbUneploy.Name = "rbUneploy";
            rbUneploy.Size = new Size(74, 19);
            rbUneploy.TabIndex = 4;
            rbUneploy.Text = "Уволены";
            rbUneploy.UseVisualStyleBackColor = true;
            // 
            // btnBuild
            // 
            btnBuild.Location = new Point(648, 13);
            btnBuild.Name = "btnBuild";
            btnBuild.Size = new Size(114, 49);
            btnBuild.TabIndex = 3;
            btnBuild.Text = "Построить";
            btnBuild.UseVisualStyleBackColor = true;
            btnBuild.Click += btnBuild_Click;
            // 
            // rbEmploy
            // 
            rbEmploy.AutoSize = true;
            rbEmploy.Checked = true;
            rbEmploy.Location = new Point(552, 15);
            rbEmploy.Name = "rbEmploy";
            rbEmploy.Size = new Size(75, 19);
            rbEmploy.TabIndex = 2;
            rbEmploy.TabStop = true;
            rbEmploy.Text = "Приняты";
            rbEmploy.UseVisualStyleBackColor = true;
            // 
            // dtFrom
            // 
            dtFrom.Location = new Point(294, 15);
            dtFrom.Name = "dtFrom";
            dtFrom.Size = new Size(200, 23);
            dtFrom.TabIndex = 1;
            // 
            // cbStatusStat
            // 
            cbStatusStat.FormattingEnabled = true;
            cbStatusStat.Location = new Point(15, 19);
            cbStatusStat.Name = "cbStatusStat";
            cbStatusStat.Size = new Size(187, 23);
            cbStatusStat.TabIndex = 0;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(tabControl1);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dgvPersons).EndInit();
            panelTop.ResumeLayout(false);
            panelTop.PerformLayout();
            tabControl1.ResumeLayout(false);
            tabPage1.ResumeLayout(false);
            tabPage2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvStats).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dgvPersons;
        private Panel panelTop;
        private Button btnClear;
        private Button btnApply;
        private ComboBox cbStatus;
        private ComboBox cbDep;
        private ComboBox cbPost;
        private TextBox txtLastName;
        private TabControl tabControl1;
        private TabPage tabPage1;
        private TabPage tabPage2;
        private Panel panel1;
        private RadioButton rbEmploy;
        private DateTimePicker dtFrom;
        private ComboBox cbStatusStat;
        private Button btnBuild;
        private DataGridView dgvStats;
        private RadioButton rbUneploy;
        private Label label2;
        private Label label1;
        private DateTimePicker dtTo;
    }
}
