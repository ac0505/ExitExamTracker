namespace ExitExamTracker
{
    partial class Filter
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
            cmbYear = new ComboBox();
            lblYear = new Label();
            cmbTerm = new ComboBox();
            lblTerm = new Label();
            txtCourseCode = new TextBox();
            label2 = new Label();
            btnCancel = new Button();
            btnSave = new Button();
            SuspendLayout();
            // 
            // cmbYear
            // 
            cmbYear.FormattingEnabled = true;
            cmbYear.Location = new Point(21, 131);
            cmbYear.Name = "cmbYear";
            cmbYear.Size = new Size(197, 23);
            cmbYear.TabIndex = 9;
            // 
            // lblYear
            // 
            lblYear.AutoSize = true;
            lblYear.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            lblYear.ForeColor = Color.Silver;
            lblYear.Location = new Point(21, 109);
            lblYear.Name = "lblYear";
            lblYear.Size = new Size(78, 17);
            lblYear.TabIndex = 8;
            lblYear.Text = "School Year";
            // 
            // cmbTerm
            // 
            cmbTerm.FormattingEnabled = true;
            cmbTerm.Location = new Point(257, 131);
            cmbTerm.Name = "cmbTerm";
            cmbTerm.Size = new Size(195, 23);
            cmbTerm.TabIndex = 7;
            // 
            // lblTerm
            // 
            lblTerm.AutoSize = true;
            lblTerm.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            lblTerm.ForeColor = Color.Silver;
            lblTerm.Location = new Point(257, 109);
            lblTerm.Name = "lblTerm";
            lblTerm.Size = new Size(38, 17);
            lblTerm.TabIndex = 6;
            lblTerm.Text = "Term";
            // 
            // txtCourseCode
            // 
            txtCourseCode.BackColor = Color.White;
            txtCourseCode.BorderStyle = BorderStyle.None;
            txtCourseCode.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtCourseCode.Location = new Point(37, 68);
            txtCourseCode.Name = "txtCourseCode";
            txtCourseCode.Size = new Size(197, 20);
            txtCourseCode.TabIndex = 11;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.White;
            label2.Location = new Point(21, 17);
            label2.Name = "label2";
            label2.Size = new Size(139, 30);
            label2.TabIndex = 12;
            label2.Text = "FILTER DATA";
            // 
            // btnCancel
            // 
            btnCancel.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnCancel.BackColor = Color.FromArgb(48, 48, 48);
            btnCancel.FlatAppearance.BorderColor = Color.FromArgb(64, 64, 64);
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnCancel.ForeColor = Color.White;
            btnCancel.Location = new Point(270, 183);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(85, 32);
            btnCancel.TabIndex = 18;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Click += btnCancel_Click;
            // 
            // btnSave
            // 
            btnSave.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnSave.BackColor = Color.FromArgb(32, 32, 32);
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnSave.ForeColor = Color.White;
            btnSave.Location = new Point(361, 183);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(91, 32);
            btnSave.TabIndex = 17;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;
            // 
            // Filter
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(48, 48, 48);
            ClientSize = new Size(473, 236);
            ControlBox = false;
            Controls.Add(btnCancel);
            Controls.Add(btnSave);
            Controls.Add(label2);
            Controls.Add(txtCourseCode);
            Controls.Add(cmbYear);
            Controls.Add(lblYear);
            Controls.Add(cmbTerm);
            Controls.Add(lblTerm);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Name = "Filter";
            StartPosition = FormStartPosition.CenterScreen;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox cmbYear;
        private Label lblYear;
        private ComboBox cmbTerm;
        private Label lblTerm;
        private TextBox txtCourseCode;
        private Label label2;
        private Button btnCancel;
        private Button btnSave;
    }
}