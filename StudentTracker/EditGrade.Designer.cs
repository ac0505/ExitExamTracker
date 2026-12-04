namespace ExitExamTracker
{
    partial class EditGrade
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblTitle = new Label();
            lblStudentInfo = new Label();
            txtAttempt1 = new TextBox();
            txtAttempt2 = new TextBox();
            txtAttempt3 = new TextBox();
            lblOverallLabel = new Label();
            lblOverallValue = new Label();
            btnSave = new Button();
            btnCancel = new Button();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(28, 22);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(134, 30);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "EDIT GRADE";
            // 
            // lblStudentInfo
            // 
            lblStudentInfo.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblStudentInfo.ForeColor = Color.FromArgb(194, 194, 194);
            lblStudentInfo.Location = new Point(30, 58);
            lblStudentInfo.Name = "lblStudentInfo";
            lblStudentInfo.Size = new Size(380, 24);
            lblStudentInfo.TabIndex = 1;
            lblStudentInfo.Text = "Student Name  •  ID  •  Course";
            // 
            // txtAttempt1
            // 
            txtAttempt1.BackColor = Color.White;
            txtAttempt1.BorderStyle = BorderStyle.None;
            txtAttempt1.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtAttempt1.Location = new Point(39, 106);
            txtAttempt1.Name = "txtAttempt1";
            txtAttempt1.Size = new Size(100, 20);
            txtAttempt1.TabIndex = 3;
            // 
            // txtAttempt2
            // 
            txtAttempt2.BackColor = Color.White;
            txtAttempt2.BorderStyle = BorderStyle.None;
            txtAttempt2.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtAttempt2.Location = new Point(170, 106);
            txtAttempt2.Name = "txtAttempt2";
            txtAttempt2.Size = new Size(100, 20);
            txtAttempt2.TabIndex = 5;
            // 
            // txtAttempt3
            // 
            txtAttempt3.BackColor = Color.White;
            txtAttempt3.BorderStyle = BorderStyle.None;
            txtAttempt3.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtAttempt3.Location = new Point(303, 106);
            txtAttempt3.Name = "txtAttempt3";
            txtAttempt3.Size = new Size(100, 20);
            txtAttempt3.TabIndex = 7;
            // 
            // lblOverallLabel
            // 
            lblOverallLabel.AutoSize = true;
            lblOverallLabel.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblOverallLabel.ForeColor = Color.White;
            lblOverallLabel.Location = new Point(39, 159);
            lblOverallLabel.Name = "lblOverallLabel";
            lblOverallLabel.Size = new Size(61, 21);
            lblOverallLabel.TabIndex = 8;
            lblOverallLabel.Text = "Overall";
            // 
            // lblOverallValue
            // 
            lblOverallValue.AutoSize = true;
            lblOverallValue.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            lblOverallValue.ForeColor = Color.FromArgb(255, 185, 0);
            lblOverallValue.Location = new Point(119, 159);
            lblOverallValue.Name = "lblOverallValue";
            lblOverallValue.Size = new Size(20, 21);
            lblOverallValue.TabIndex = 9;
            lblOverallValue.Text = "C";
            // 
            // btnSave
            // 
            btnSave.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnSave.BackColor = Color.FromArgb(32, 32, 32);
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSave.ForeColor = Color.White;
            btnSave.Location = new Point(318, 195);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(85, 32);
            btnSave.TabIndex = 10;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;
            // 
            // btnCancel
            // 
            btnCancel.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnCancel.BackColor = Color.FromArgb(48, 48, 48);
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCancel.ForeColor = Color.White;
            btnCancel.Location = new Point(224, 195);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(85, 32);
            btnCancel.TabIndex = 11;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Click += btnCancel_Click;
            // 
            // EditGrade
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(48, 48, 48);
            ClientSize = new Size(436, 254);
            ControlBox = false;
            Controls.Add(btnCancel);
            Controls.Add(btnSave);
            Controls.Add(lblOverallValue);
            Controls.Add(lblOverallLabel);
            Controls.Add(txtAttempt3);
            Controls.Add(txtAttempt2);
            Controls.Add(txtAttempt1);
            Controls.Add(lblStudentInfo);
            Controls.Add(lblTitle);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Name = "EditGrade";
            StartPosition = FormStartPosition.CenterParent;
            ResumeLayout(false);
            PerformLayout();
        }

        private Label lblTitle;
        private Label lblStudentInfo;
        private TextBox txtAttempt1;
        private TextBox txtAttempt2;
        private TextBox txtAttempt3;
        private Label lblOverallLabel;
        private Label lblOverallValue;
        private Button btnSave;
        private Button btnCancel;
    }
}
