namespace ExitExamTracker
{
    partial class AddStudent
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
            txtlName = new TextBox();
            txtfName = new TextBox();
            txtuName = new TextBox();
            txtStudentID = new TextBox();
            txtCourseCode = new TextBox();
            btnAdd = new Button();
            btnCancel = new Button();
            txtAttempt2 = new TextBox();
            txtAttempt1 = new TextBox();
            txtAttempt3 = new TextBox();
            button1 = new Button();
            label10 = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold);
            label1.ForeColor = Color.White;
            label1.Location = new Point(33, 25);
            label1.Name = "label1";
            label1.Size = new Size(158, 30);
            label1.TabIndex = 0;
            label1.Text = "ADD STUDENT";
            // 
            // txtlName
            // 
            txtlName.BackColor = Color.White;
            txtlName.BorderStyle = BorderStyle.None;
            txtlName.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtlName.Location = new Point(47, 80);
            txtlName.Name = "txtlName";
            txtlName.Size = new Size(189, 20);
            txtlName.TabIndex = 2;
            // 
            // txtfName
            // 
            txtfName.BackColor = Color.White;
            txtfName.BorderStyle = BorderStyle.None;
            txtfName.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtfName.Location = new Point(47, 125);
            txtfName.Name = "txtfName";
            txtfName.Size = new Size(189, 20);
            txtfName.TabIndex = 4;
            // 
            // txtuName
            // 
            txtuName.BackColor = Color.White;
            txtuName.BorderStyle = BorderStyle.None;
            txtuName.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtuName.Location = new Point(47, 171);
            txtuName.Name = "txtuName";
            txtuName.Size = new Size(189, 20);
            txtuName.TabIndex = 6;
            // 
            // txtStudentID
            // 
            txtStudentID.BackColor = Color.White;
            txtStudentID.BorderStyle = BorderStyle.None;
            txtStudentID.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtStudentID.Location = new Point(47, 216);
            txtStudentID.Name = "txtStudentID";
            txtStudentID.Size = new Size(189, 20);
            txtStudentID.TabIndex = 8;
            // 
            // txtCourseCode
            // 
            txtCourseCode.BackColor = Color.White;
            txtCourseCode.BorderStyle = BorderStyle.None;
            txtCourseCode.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtCourseCode.Location = new Point(47, 261);
            txtCourseCode.Name = "txtCourseCode";
            txtCourseCode.Size = new Size(189, 20);
            txtCourseCode.TabIndex = 10;
            // 
            // btnAdd
            // 
            btnAdd.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnAdd.BackColor = Color.FromArgb(32, 32, 32);
            btnAdd.FlatAppearance.BorderSize = 0;
            btnAdd.FlatStyle = FlatStyle.Flat;
            btnAdd.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAdd.ForeColor = Color.White;
            btnAdd.ImageAlign = ContentAlignment.MiddleLeft;
            btnAdd.Location = new Point(316, 387);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(83, 32);
            btnAdd.TabIndex = 14;
            btnAdd.Text = "Add";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += btnSave_Click;
            // 
            // btnCancel
            // 
            btnCancel.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnCancel.BackColor = Color.FromArgb(48, 48, 48);
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCancel.ForeColor = Color.White;
            btnCancel.Location = new Point(216, 387);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(87, 32);
            btnCancel.TabIndex = 15;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Click += btnCancel_Click;
            // 
            // txtAttempt2
            // 
            txtAttempt2.BackColor = Color.White;
            txtAttempt2.BorderStyle = BorderStyle.None;
            txtAttempt2.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtAttempt2.Location = new Point(300, 125);
            txtAttempt2.Name = "txtAttempt2";
            txtAttempt2.Size = new Size(92, 20);
            txtAttempt2.TabIndex = 19;
            // 
            // txtAttempt1
            // 
            txtAttempt1.BackColor = Color.White;
            txtAttempt1.BorderStyle = BorderStyle.None;
            txtAttempt1.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtAttempt1.Location = new Point(300, 80);
            txtAttempt1.Name = "txtAttempt1";
            txtAttempt1.Size = new Size(92, 20);
            txtAttempt1.TabIndex = 17;
            // 
            // txtAttempt3
            // 
            txtAttempt3.BackColor = Color.White;
            txtAttempt3.BorderStyle = BorderStyle.None;
            txtAttempt3.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtAttempt3.Location = new Point(300, 171);
            txtAttempt3.Name = "txtAttempt3";
            txtAttempt3.Size = new Size(92, 20);
            txtAttempt3.TabIndex = 21;
            // 
            // button1
            // 
            button1.BackColor = Color.FromArgb(32, 32, 32);
            button1.FlatAppearance.BorderSize = 0;
            button1.FlatStyle = FlatStyle.Flat;
            button1.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button1.ForeColor = Color.White;
            button1.ImageAlign = ContentAlignment.MiddleLeft;
            button1.Location = new Point(38, 304);
            button1.Name = "button1";
            button1.Size = new Size(101, 32);
            button1.TabIndex = 22;
            button1.Text = "Upload File";
            button1.UseVisualStyleBackColor = false;
            button1.Click += btnUploadFile_Click;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI", 9F, FontStyle.Italic, GraphicsUnit.Point, 0);
            label10.ForeColor = Color.White;
            label10.Location = new Point(38, 344);
            label10.Name = "label10";
            label10.Size = new Size(226, 15);
            label10.TabIndex = 23;
            label10.Text = "Upload excel file to add multiple students.";
            label10.TextAlign = ContentAlignment.MiddleRight;
            // 
            // AddStudent
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(48, 48, 48);
            ClientSize = new Size(442, 449);
            ControlBox = false;
            Controls.Add(label10);
            Controls.Add(button1);
            Controls.Add(txtAttempt3);
            Controls.Add(txtAttempt2);
            Controls.Add(txtAttempt1);
            Controls.Add(btnCancel);
            Controls.Add(btnAdd);
            Controls.Add(txtCourseCode);
            Controls.Add(txtStudentID);
            Controls.Add(txtuName);
            Controls.Add(txtfName);
            Controls.Add(txtlName);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Name = "AddStudent";
            StartPosition = FormStartPosition.CenterScreen;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtlName;
        private TextBox txtfName;
        private TextBox txtuName;
        private TextBox txtStudentID;
        private TextBox txtCourseCode;
        private Button btnAdd;
        private TextBox txtAttempt2;
        private TextBox txtAttempt1;
        private TextBox txtAttempt3;
        private Button button1;
        private Label label10;
        private Button btnCancel;
    }
}