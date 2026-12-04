using ExitExamTracker.User_Controls.Styles;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace ExitExamTracker
{
    public partial class frmClearData : Form
    {
        private const string PlaceholderText = "Type DELETE to confirm";
        private const string AllTermsOption = "All Terms";
        private const string AllYearsOption = "All School Years";

        private readonly Func<string, string, int>? _countMatchingRows;

        public string SelectedTerm
        {
            get
            {
                string val = cmbTerm.SelectedItem?.ToString() ?? AllTermsOption;
                return val == AllTermsOption ? string.Empty : val;
            }
        }

        public string SelectedSchoolYear
        {
            get
            {
                string val = cmbYear.SelectedItem?.ToString() ?? AllYearsOption;
                return val == AllYearsOption ? string.Empty : val;
            }
        }

        public frmClearData() : this(Array.Empty<string>(), null)
        {
        }

        public frmClearData(IEnumerable<string> availableSchoolYears, Func<string, string, int>? countMatchingRows)
        {
            _countMatchingRows = countMatchingRows;
            InitializeComponent();

            // Style combo boxes to match dark form with subtle border
            cmbStyle.Apply(cmbTerm, Color.FromArgb(48, 48, 48), showBorder: true);
            cmbStyle.Apply(cmbYear, Color.FromArgb(48, 48, 48), showBorder: true);

            cmbTerm.Items.AddRange(new object[]
            {
                AllTermsOption,
                "1st Term",
                "2nd Term",
                "3rd Term"
            });
            cmbTerm.SelectedIndex = 0;

            cmbYear.Items.Add(AllYearsOption);
            foreach (string year in availableSchoolYears.Distinct(StringComparer.OrdinalIgnoreCase))
            {
                if (!string.IsNullOrWhiteSpace(year))
                {
                    cmbYear.Items.Add(year);
                }
            }
            cmbYear.SelectedIndex = 0;

            // Apply initial placeholder and prevent auto-tab focus on open
            txtboxStyle.Apply(txtConfirmation, PlaceholderText);
            txtConfirmation.TabStop = false;

            // Wire up focus/unfocus events
            this.Shown += (s, e) => this.ActiveControl = null;
            txtConfirmation.Enter += TxtConfirmation_Enter;

            // Clicking the form or any non-textbox control removes focus
            WireUnfocusClick(this);
        }

        [DllImport("dwmapi.dll")]
        private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref int attrValue, int attrSize);

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);

            // 20 = DWMWA_USE_IMMERSIVE_DARK_MODE
            int useDark = 1;
            DwmSetWindowAttribute(this.Handle, 20, ref useDark, sizeof(int));
        }

        private void WireUnfocusClick(Control parent)
        {
            parent.MouseDown += (s, e) =>
            {
                if (s is not ButtonBase && s != txtConfirmation && s != cmbTerm && s != cmbYear)
                {
                    this.ActiveControl = null;
                }
            };

            foreach (Control child in parent.Controls)
            {
                if (child is not ButtonBase && child != txtConfirmation && child != cmbTerm && child != cmbYear)
                {
                    WireUnfocusClick(child);
                }
            }
        }

        private void TxtConfirmation_Enter(object? sender, EventArgs e)
        {
            txtConfirmation.TabStop = true;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void btnConfirm_Click(object sender, EventArgs e)
        {
            if (!txtConfirmation.Text.Trim().Equals("DELETE", StringComparison.Ordinal))
            {
                MessageBox.Show("Please type DELETE (exact uppercase) to confirm.", "Confirmation Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string termDisplay = string.IsNullOrEmpty(SelectedTerm) ? AllTermsOption : SelectedTerm;
            string yearDisplay = string.IsNullOrEmpty(SelectedSchoolYear) ? AllYearsOption : SelectedSchoolYear;

            int matchCount = _countMatchingRows?.Invoke(SelectedTerm, SelectedSchoolYear) ?? 0;
            if (_countMatchingRows != null && matchCount == 0)
            {
                MessageBox.Show(
                    $"No student records found for {termDisplay} ({yearDisplay}).",
                    "No Matching Data",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
                return;
            }

            string countText = _countMatchingRows != null ? $"{matchCount} student record(s)" : "the selected student records";
            DialogResult confirmResult = MessageBox.Show(
                $"Are you sure you want to permanently delete {countText} for {termDisplay}, {yearDisplay}?\n\nThis action cannot be undone.",
                "Confirm Data Deletion",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (confirmResult == DialogResult.Yes)
            {
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
        }
    }
}
