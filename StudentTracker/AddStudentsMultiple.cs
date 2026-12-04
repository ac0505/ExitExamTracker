using System;
using System.Collections.Generic;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace ExitExamTracker
{
    public partial class AddStudentsMultiple : Form
    {
        public List<StudentRecord> Records { get; }

        [DllImport("dwmapi.dll")]
        private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref int attrValue, int attrSize);

        public AddStudentsMultiple() : this(new List<StudentRecord>())
        {
        }

        public AddStudentsMultiple(List<StudentRecord> records)
        {
            Records = records ?? new List<StudentRecord>();
            InitializeComponent();
            SetupGrid();
            PopulateGrid();
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            int useDark = 1;
            DwmSetWindowAttribute(this.Handle, 20, ref useDark, sizeof(int));
        }

        private void SetupGrid()
        {
            DgvStyle.ApplyTheme(dgvAddStudent);

            if (dgvAddStudent.Columns.Count == 0)
            {
                dgvAddStudent.Columns.Add("LastName", "Last Name");
                dgvAddStudent.Columns.Add("FirstName", "First Name");
                dgvAddStudent.Columns.Add("Username", "Username");
                dgvAddStudent.Columns.Add("StudentID", "Student ID #");
                dgvAddStudent.Columns.Add("CourseCode", "Course Code");
                dgvAddStudent.Columns.Add("Attempt1", "Attempt 1");
                dgvAddStudent.Columns.Add("Attempt2", "Attempt 2");
                dgvAddStudent.Columns.Add("Attempt3", "Attempt 3");
                dgvAddStudent.Columns.Add("Overall", "Overall");
            }

            void SetWeight(string name, float weight)
            {
                if (dgvAddStudent.Columns.Contains(name))
                {
                    var col = dgvAddStudent.Columns[name];
                    if (col != null) col.FillWeight = weight;
                }
            }

            SetWeight("LastName", 14);
            SetWeight("FirstName", 18);
            SetWeight("Username", 12);
            SetWeight("StudentID", 12);
            SetWeight("CourseCode", 11);
            SetWeight("Attempt1", 10);
            SetWeight("Attempt2", 10);
            SetWeight("Attempt3", 10);
            SetWeight("Overall", 11);

            DgvStyle.AutoAlignColumns(dgvAddStudent);
        }

        private void PopulateGrid()
        {
            dgvAddStudent.Rows.Clear();

            foreach (var rec in Records)
            {
                int rowIdx = dgvAddStudent.Rows.Add(
                    rec.LastName,
                    rec.FirstName,
                    rec.Username,
                    rec.StudentID,
                    rec.CourseCode,
                    rec.Attempt1,
                    rec.Attempt2,
                    rec.Attempt3,
                    rec.Overall
                );
                dgvAddStudent.Rows[rowIdx].Tag = new StudentRowMeta
                {
                    Term = rec.Term,
                    SchoolYear = rec.SchoolYear
                };
            }

            lblSubtitle.Text = $"{Records.Count} student record(s) ready to be added";
            dgvAddStudent.ClearSelection();
            dgvAddStudent.CurrentCell = null;
        }

        private void btnAdd_Click(object? sender, EventArgs e)
        {
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnCancel_Click(object? sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
