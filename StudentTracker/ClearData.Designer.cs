namespace ExitExamTracker
{
    partial class frmClearData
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmClearData));
            label1 = new Label();
            label2 = new Label();
            lblTerm = new Label();
            cmbTerm = new ComboBox();
            lblYear = new Label();
            cmbYear = new ComboBox();
            txtConfirmation = new TextBox();
            btnCancel = new Button();
            btnConfirm = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semilight", 10.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.White;
            label1.Location = new Point(28, 58);
            label1.Name = "label1";
            label1.Size = new Size(394, 19);
            label1.TabIndex = 0;
            label1.Text = "Select the term and school year to clear. This cannot be undone.";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.White;
            label2.Location = new Point(28, 20);
            label2.Name = "label2";
            label2.Size = new Size(138, 30);
            label2.TabIndex = 1;
            label2.Text = "CLEAR DATA";
            // 
            // lblTerm
            // 
            lblTerm.AutoSize = true;
            lblTerm.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            lblTerm.ForeColor = Color.Silver;
            lblTerm.Location = new Point(28, 92);
            lblTerm.Name = "lblTerm";
            lblTerm.Size = new Size(38, 17);
            lblTerm.TabIndex = 2;
            lblTerm.Text = "Term";
            // 
            // cmbTerm
            // 
            cmbTerm.FormattingEnabled = true;
            cmbTerm.Location = new Point(28, 114);
            cmbTerm.Name = "cmbTerm";
            cmbTerm.Size = new Size(195, 23);
            cmbTerm.TabIndex = 3;
            // 
            // lblYear
            // 
            lblYear.AutoSize = true;
            lblYear.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            lblYear.ForeColor = Color.Silver;
            lblYear.Location = new Point(242, 92);
            lblYear.Name = "lblYear";
            lblYear.Size = new Size(78, 17);
            lblYear.TabIndex = 4;
            lblYear.Text = "School Year";
            // 
            // cmbYear
            // 
            cmbYear.FormattingEnabled = true;
            cmbYear.Location = new Point(242, 114);
            cmbYear.Name = "cmbYear";
            cmbYear.Size = new Size(197, 23);
            cmbYear.TabIndex = 5;
            // 
            // txtConfirmation
            // 
            txtConfirmation.BackColor = Color.WhiteSmoke;
            txtConfirmation.BorderStyle = BorderStyle.None;
            txtConfirmation.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtConfirmation.Location = new Point(38, 174);
            txtConfirmation.Name = "txtConfirmation";
            txtConfirmation.Size = new Size(234, 20);
            txtConfirmation.TabIndex = 6;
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
            btnCancel.Location = new Point(258, 226);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(85, 32);
            btnCancel.TabIndex = 16;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Click += btnCancel_Click;
            // 
            // btnConfirm
            // 
            btnConfirm.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnConfirm.BackColor = Color.FromArgb(32, 32, 32);
            btnConfirm.FlatAppearance.BorderSize = 0;
            btnConfirm.FlatStyle = FlatStyle.Flat;
            btnConfirm.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnConfirm.ForeColor = Color.White;
            btnConfirm.Location = new Point(349, 226);
            btnConfirm.Name = "btnConfirm";
            btnConfirm.Size = new Size(91, 32);
            btnConfirm.TabIndex = 15;
            btnConfirm.Text = "Confirm";
            btnConfirm.UseVisualStyleBackColor = false;
            btnConfirm.Click += btnConfirm_Click;
            // 
            // frmClearData
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(48, 48, 48);
            ClientSize = new Size(473, 278);
            ControlBox = false;
            Controls.Add(btnCancel);
            Controls.Add(btnConfirm);
            Controls.Add(txtConfirmation);
            Controls.Add(cmbYear);
            Controls.Add(lblYear);
            Controls.Add(cmbTerm);
            Controls.Add(lblTerm);
            Controls.Add(label2);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            MaximumSize = new Size(488, 317);
            Name = "frmClearData";
            StartPosition = FormStartPosition.CenterScreen;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label lblTerm;
        private ComboBox cmbTerm;
        private Label lblYear;
        private ComboBox cmbYear;
        private TextBox txtConfirmation;
        private Button btnCancel;
        private Button btnConfirm;
    }
}
