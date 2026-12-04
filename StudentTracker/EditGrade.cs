using System;
using System.Drawing;
using System.Windows.Forms;
using ExitExamTracker.User_Controls.Styles;

namespace ExitExamTracker
{
    public partial class EditGrade : Form
    {
        public string Attempt1 { get; private set; } = "-/100";
        public string Attempt2 { get; private set; } = "-/100";
        public string Attempt3 { get; private set; } = "-/100";
        public string Overall { get; private set; } = "C";

        public EditGrade(
            string studentName,
            string studentId,
            string courseCode,
            string attempt1,
            string attempt2,
            string attempt3)
        {
            InitializeComponent();

            lblStudentInfo.Text = $"{studentName}  •  {studentId}  •  {courseCode}";

            txtAttempt1.Text = ExtractEditableValue(attempt1);
            txtAttempt2.Text = ExtractEditableValue(attempt2);
            txtAttempt3.Text = ExtractEditableValue(attempt3);

            txtboxStyle.Apply(txtAttempt1, "Attempt 1");
            txtboxStyle.Apply(txtAttempt2, "Attempt 2");
            txtboxStyle.Apply(txtAttempt3, "Attempt 3");

            txtAttempt1.TextChanged += AttemptInput_TextChanged;
            txtAttempt2.TextChanged += AttemptInput_TextChanged;
            txtAttempt3.TextChanged += AttemptInput_TextChanged;

            MouseDown += NonTextBox_MouseDown;
            RegisterFocusResetHandlers(this);
            Shown += (_, _) => ActiveControl = null;

            UpdateOverallPreview();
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

        private static string ExtractEditableValue(string raw)
        {
            if (string.IsNullOrWhiteSpace(raw)) return string.Empty;
            string trimmed = raw.Trim();
            if (trimmed == "-" || trimmed.StartsWith("-/")) return string.Empty;
            if (trimmed.Contains('/'))
            {
                return trimmed.Split('/')[0].Trim();
            }
            return trimmed;
        }

        private void AttemptInput_TextChanged(object? sender, EventArgs e)
        {
            UpdateOverallPreview();
        }

        private void UpdateOverallPreview()
        {
            string status = DgvStyle.CalculateOverallStatus(
                txtAttempt1.Text,
                txtAttempt2.Text,
                txtAttempt3.Text
            );

            lblOverallValue.Text = status;
            lblOverallValue.ForeColor = status == "P"
                ? Color.FromArgb(52, 199, 89)
                : Color.FromArgb(255, 185, 0);
        }

        private static bool TryFormatAttempt(string input, string fieldName, out string formatted)
        {
            formatted = "-/100";
            string trimmed = input.Trim();

            if (string.IsNullOrEmpty(trimmed) || trimmed == "-" || trimmed.StartsWith("-/"))
            {
                return true;
            }

            string scorePart = trimmed.Contains('/')
                ? trimmed.Split('/')[0].Trim()
                : trimmed.Replace("%", "").Trim();

            if (!double.TryParse(scorePart, out double score) || score < 0 || score > 100)
            {
                MessageBox.Show(
                    $"Please enter a valid grade between 0 and 100 (or leave blank / '-') for {fieldName}.",
                    "Invalid Grade",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return false;
            }

            formatted = trimmed.Contains('/') ? trimmed : $"{scorePart}/100";
            return true;
        }

        private void btnSave_Click(object? sender, EventArgs e)
        {
            if (!TryFormatAttempt(txtAttempt1.Text, "Attempt 1", out string att1)) return;
            if (!TryFormatAttempt(txtAttempt2.Text, "Attempt 2", out string att2)) return;
            if (!TryFormatAttempt(txtAttempt3.Text, "Attempt 3", out string att3)) return;

            Attempt1 = att1;
            Attempt2 = att2;
            Attempt3 = att3;
            Overall = DgvStyle.CalculateOverallStatus(Attempt1, Attempt2, Attempt3);

            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnCancel_Click(object? sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
