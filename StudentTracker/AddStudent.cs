using System;
using System.Collections.Generic;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using ExitExamTracker.User_Controls.Styles;

namespace ExitExamTracker
{
    public partial class AddStudent : Form
    {
        public List<StudentRecord> ImportedStudents { get; private set; } = new List<StudentRecord>();
        public string ImportedTerm { get; private set; } = string.Empty;
        public string ImportedSchoolYear { get; private set; } = string.Empty;

        [DllImport("dwmapi.dll")]
        private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref int attrValue, int attrSize);

        public AddStudent()
        {
            InitializeComponent();

            btnCancel.DialogResult = DialogResult.Cancel;
            CancelButton = btnCancel;

            // textbox styles
            txtboxStyle.Apply(txtlName, "Last Name");
            txtboxStyle.Apply(txtfName, "First Name");
            txtboxStyle.Apply(txtuName, "Username");
            txtboxStyle.Apply(txtStudentID, "Student ID");
            txtboxStyle.Apply(txtCourseCode, "Course Code");

            txtboxStyle.Apply(txtAttempt1, "Attempt 1");
            txtboxStyle.Apply(txtAttempt2, "Attempt 2");
            txtboxStyle.Apply(txtAttempt3, "Attempt 3");

            MouseDown += NonTextBox_MouseDown;
            RegisterFocusResetHandlers(this);
            Shown += (_, _) => ActiveControl = null;
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            int useDark = 1;
            DwmSetWindowAttribute(this.Handle, 20, ref useDark, sizeof(int));
        }

        private void RegisterFocusResetHandlers(Control control)
        {
            foreach (Control child in control.Controls)
            {
                if (child is TextBox || child is ButtonBase) continue;

                child.MouseDown += NonTextBox_MouseDown;
                RegisterFocusResetHandlers(child);
            }
        }

        private void NonTextBox_MouseDown(object? sender, MouseEventArgs e)
        {
            ActiveControl = null;
        }

        public string LastName => txtlName.Text.Trim();
        public string FirstName => txtfName.Text.Trim();
        public string Username => txtuName.Text.Trim();
        public string StudentID => txtStudentID.Text.Trim();
        public string CourseCode => txtCourseCode.Text.Trim();
        public string Attempt1 => FormatAttempt(txtAttempt1.Text);
        public string Attempt2 => FormatAttempt(txtAttempt2.Text);
        public string Attempt3 => FormatAttempt(txtAttempt3.Text);
        public string Overall => DgvStyle.CalculateOverallStatus(Attempt1, Attempt2, Attempt3);

        private static string FormatAttempt(string text)
        {
            text = text.Trim();
            if (string.IsNullOrEmpty(text) || text == "-") return "-/100";
            if (text.Contains('/')) return text;
            if (double.TryParse(text, out _)) return $"{text}/100";
            return text;
        }

        private static string ExtractEditableScore(string formatted)
        {
            if (string.IsNullOrWhiteSpace(formatted) || formatted == "-" || formatted.StartsWith("-/"))
                return string.Empty;

            return formatted.Contains('/') ? formatted.Split('/')[0].Trim() : formatted.Trim();
        }

        private static bool IsValidAttemptInput(string text)
        {
            string trimmed = text.Trim();
            if (string.IsNullOrEmpty(trimmed) || trimmed == "-" || trimmed.StartsWith("-/"))
                return true;

            string scorePart = trimmed.Contains('/')
                ? trimmed.Split('/')[0].Trim()
                : trimmed.Replace("%", "").Trim();

            return double.TryParse(scorePart, out double score) && score >= 0 && score <= 100;
        }

        private void btnSave_Click(object? sender, EventArgs e)
        {
            bool hasError = false;

            bool ValidateRequired(TextBox tb)
            {
                if (string.IsNullOrWhiteSpace(tb.Text))
                {
                    txtboxStyle.SetError(tb, "This field is required.");
                    return false;
                }
                txtboxStyle.SetError(tb, null);
                return true;
            }

            bool ValidateAttempt(TextBox tb)
            {
                if (!IsValidAttemptInput(tb.Text))
                {
                    txtboxStyle.SetError(tb, "Enter 0-100 or '-'.");
                    return false;
                }
                txtboxStyle.SetError(tb, null);
                return true;
            }

            if (!ValidateRequired(txtlName)) hasError = true;
            if (!ValidateRequired(txtfName)) hasError = true;
            if (!ValidateRequired(txtuName)) hasError = true;
            if (!ValidateRequired(txtStudentID)) hasError = true;
            if (!ValidateRequired(txtCourseCode)) hasError = true;

            if (!ValidateAttempt(txtAttempt1)) hasError = true;
            if (!ValidateAttempt(txtAttempt2)) hasError = true;
            if (!ValidateAttempt(txtAttempt3)) hasError = true;

            if (hasError) return;

            ImportedStudents.Clear();
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnUploadFile_Click(object? sender, EventArgs e)
        {
            using OpenFileDialog ofd = new OpenFileDialog
            {
                Title = "Upload Student File",
                Filter = "Supported Files (*.xlsx;*.csv)|*.xlsx;*.csv|Excel Worksheets (*.xlsx)|*.xlsx|CSV Files (*.csv)|*.csv|All Files (*.*)|*.*",
                Multiselect = false
            };

            if (ofd.ShowDialog() != DialogResult.OK) return;

            try
            {
                List<StudentRecord> records = StudentImportHelper.ReadRecordsFromFile(ofd.FileName);

                if (records.Count == 0)
                {
                    MessageBox.Show("No student records found in the selected file.", "Upload File", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                if (records.Count == 1)
                {
                    // Single record: populate AddStudent fields directly
                    StudentRecord single = records[0];
                    txtlName.Text = single.LastName;
                    txtfName.Text = single.FirstName;
                    txtuName.Text = single.Username;
                    txtStudentID.Text = single.StudentID;
                    txtCourseCode.Text = single.CourseCode;
                    txtAttempt1.Text = ExtractEditableScore(single.Attempt1);
                    txtAttempt2.Text = ExtractEditableScore(single.Attempt2);
                    txtAttempt3.Text = ExtractEditableScore(single.Attempt3);
                    ImportedTerm = single.Term;
                    ImportedSchoolYear = single.SchoolYear;
                    return;
                }

                // Multiple records (> 1): open AddStudentsMultiple form
                using Form overlay = new Form
                {
                    StartPosition = FormStartPosition.Manual,
                    FormBorderStyle = FormBorderStyle.None,
                    Opacity = 0.50d,
                    BackColor = Color.Black,
                    Location = this.Location,
                    Size = this.Size,
                    ShowInTaskbar = false
                };
                overlay.Show(this);

                using AddStudentsMultiple multiForm = new AddStudentsMultiple(records)
                {
                    StartPosition = FormStartPosition.CenterParent
                };

                if (multiForm.ShowDialog(overlay) == DialogResult.OK)
                {
                    ImportedStudents = multiForm.Records;
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred while reading the file:\n{ex.Message}", "Upload Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
