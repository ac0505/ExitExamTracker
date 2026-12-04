namespace ExitExamTracker
{
    partial class Students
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
            btnExport = new Button();
            btnUpload = new Button();
            btnAdd = new Button();
            dgvStudents = new DataGridView();
            btnClearData = new Button();
            txtSearch = new TextBox();
            ((System.ComponentModel.ISupportInitialize)dgvStudents).BeginInit();
            SuspendLayout();
            // 
            // btnExport
            // 
            btnExport.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnExport.BackColor = Color.FromArgb(32, 32, 32);
            btnExport.FlatAppearance.BorderSize = 0;
            btnExport.FlatStyle = FlatStyle.Flat;
            btnExport.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnExport.ForeColor = Color.White;
            btnExport.Location = new Point(1107, 28);
            btnExport.Name = "btnExport";
            btnExport.Size = new Size(117, 32);
            btnExport.TabIndex = 15;
            btnExport.Text = "Export Data";
            btnExport.UseVisualStyleBackColor = false;
            btnExport.Click += btnExport_Click;
            // 
            // btnUpload
            // 
            btnUpload.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnUpload.BackColor = Color.FromArgb(32, 32, 32);
            btnUpload.FlatAppearance.BorderSize = 0;
            btnUpload.FlatStyle = FlatStyle.Flat;
            btnUpload.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnUpload.ForeColor = Color.White;
            btnUpload.Location = new Point(984, 28);
            btnUpload.Name = "btnUpload";
            btnUpload.Size = new Size(117, 32);
            btnUpload.TabIndex = 14;
            btnUpload.Text = "Upload Data";
            btnUpload.UseVisualStyleBackColor = false;
            btnUpload.Click += btnUpload_Click;
            // 
            // btnAdd
            // 
            btnAdd.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnAdd.BackColor = Color.FromArgb(32, 32, 32);
            btnAdd.FlatAppearance.BorderSize = 0;
            btnAdd.FlatStyle = FlatStyle.Flat;
            btnAdd.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAdd.ForeColor = Color.White;
            btnAdd.ImageAlign = ContentAlignment.MiddleLeft;
            btnAdd.Location = new Point(861, 28);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(117, 32);
            btnAdd.TabIndex = 13;
            btnAdd.Text = "Add Student";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += btnAdd_Click;
            // 
            // dgvStudents
            // 
            dgvStudents.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvStudents.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvStudents.Location = new Point(37, 85);
            dgvStudents.Name = "dgvStudents";
            dgvStudents.Size = new Size(1187, 537);
            dgvStudents.TabIndex = 12;
            // 
            // btnClearData
            // 
            btnClearData.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnClearData.BackColor = Color.FromArgb(181, 0, 0);
            btnClearData.FlatAppearance.BorderSize = 0;
            btnClearData.FlatStyle = FlatStyle.Flat;
            btnClearData.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnClearData.ForeColor = Color.White;
            btnClearData.ImageAlign = ContentAlignment.MiddleLeft;
            btnClearData.Location = new Point(1107, 641);
            btnClearData.Name = "btnClearData";
            btnClearData.Size = new Size(117, 32);
            btnClearData.TabIndex = 18;
            btnClearData.Text = "CLEAR DATA";
            btnClearData.UseVisualStyleBackColor = false;
            btnClearData.Click += btnClearData_Click;
            // 
            // txtSearch
            // 
            txtSearch.BackColor = Color.FromArgb(48, 48, 48);
            txtSearch.BorderStyle = BorderStyle.FixedSingle;
            txtSearch.Font = new Font("Segoe UI", 12F);
            txtSearch.Location = new Point(47, 31);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(300, 29);
            txtSearch.TabIndex = 19;
            txtSearch.TextChanged += txtSearch_TextChanged;
            // 
            // Students
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(48, 48, 48);
            Controls.Add(txtSearch);
            Controls.Add(btnClearData);
            Controls.Add(btnExport);
            Controls.Add(btnUpload);
            Controls.Add(btnAdd);
            Controls.Add(dgvStudents);
            Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            Name = "Students";
            Size = new Size(1260, 705);
            Load += Students_Load;
            ((System.ComponentModel.ISupportInitialize)dgvStudents).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Button btnExport;
        private Button btnUpload;
        private Button btnAdd;
        private DataGridView dgvStudents;
        private Button btnClearData;
        private TextBox txtSearch;
    }
}
