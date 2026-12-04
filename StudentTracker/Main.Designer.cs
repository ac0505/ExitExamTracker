namespace StudentTracker
{
    partial class Main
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Main));
            btnStudents = new Button();
            btnExams = new Button();
            pnlNavBar = new Panel();
            lblFilterData = new Label();
            textBox1 = new TextBox();
            pnlContainer = new Panel();
            pnlNavBar.SuspendLayout();
            SuspendLayout();
            // 
            // btnStudents
            // 
            btnStudents.FlatAppearance.BorderSize = 0;
            btnStudents.FlatStyle = FlatStyle.Flat;
            btnStudents.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnStudents.ForeColor = Color.White;
            btnStudents.Location = new Point(0, 1);
            btnStudents.Name = "btnStudents";
            btnStudents.Size = new Size(155, 42);
            btnStudents.TabIndex = 2;
            btnStudents.Text = "Students";
            btnStudents.UseVisualStyleBackColor = true;
            btnStudents.Click += btnStudents_Click;
            // 
            // btnExams
            // 
            btnExams.FlatAppearance.BorderSize = 0;
            btnExams.FlatStyle = FlatStyle.Flat;
            btnExams.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnExams.ForeColor = Color.White;
            btnExams.Location = new Point(161, 1);
            btnExams.Name = "btnExams";
            btnExams.Size = new Size(155, 42);
            btnExams.TabIndex = 3;
            btnExams.Text = "Exams";
            btnExams.UseVisualStyleBackColor = true;
            btnExams.Click += btnExams_Click;
            // 
            // pnlNavBar
            // 
            pnlNavBar.BackColor = Color.FromArgb(32, 32, 32);
            pnlNavBar.Controls.Add(lblFilterData);
            pnlNavBar.Controls.Add(btnExams);
            pnlNavBar.Controls.Add(btnStudents);
            pnlNavBar.Dock = DockStyle.Top;
            pnlNavBar.Location = new Point(0, 0);
            pnlNavBar.Name = "pnlNavBar";
            pnlNavBar.Size = new Size(1260, 45);
            pnlNavBar.TabIndex = 2;
            // 
            // lblFilterData
            // 
            lblFilterData.AutoSize = true;
            lblFilterData.Cursor = Cursors.Hand;
            lblFilterData.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblFilterData.ForeColor = Color.FromArgb(194, 194, 194);
            lblFilterData.Location = new Point(492, 14);
            lblFilterData.Name = "lblFilterData";
            lblFilterData.Size = new Size(277, 17);
            lblFilterData.TabIndex = 0;
            lblFilterData.Text = "All Terms  •  All School Years  •  Course Code";
            lblFilterData.Click += lblFilter_Click;
            // 
            // textBox1
            // 
            textBox1.BorderStyle = BorderStyle.None;
            textBox1.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textBox1.ForeColor = Color.Black;
            textBox1.Location = new Point(80, 132);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(209, 20);
            textBox1.TabIndex = 4;
            // 
            // pnlContainer
            // 
            pnlContainer.BackColor = Color.FromArgb(48, 48, 48);
            pnlContainer.Dock = DockStyle.Fill;
            pnlContainer.Location = new Point(0, 45);
            pnlContainer.Name = "pnlContainer";
            pnlContainer.Size = new Size(1260, 705);
            pnlContainer.TabIndex = 5;
            // 
            // Main
            // 
            AllowDrop = true;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(32, 36, 39);
            ClientSize = new Size(1260, 750);
            Controls.Add(pnlContainer);
            Controls.Add(textBox1);
            Controls.Add(pnlNavBar);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Icon = (Icon)resources.GetObject("$this.Icon"); 
            Name = "Main";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "CEA Exit Exam Tracker";
            pnlNavBar.ResumeLayout(false);
            pnlNavBar.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Button btnStudents;
        private Button btnExams;
        private Panel pnlNavBar;
        private TextBox textBox1;
        private Panel pnlContainer;
        private Label lblFilterData;
    }
}
