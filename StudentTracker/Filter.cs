using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using ExitExamTracker.User_Controls.Styles;

namespace ExitExamTracker
{
    public partial class Filter : Form
    {
        private const string AllTermsOption = "All Terms";
        private const string AllYearsOption = "All School Years";

        private readonly Func<string, HashSet<string>>? _getAvailableTermsForYear;
        private readonly Func<string, string, string, bool>? _courseCodeExists;
        private HashSet<string> _activeTerms = new(StringComparer.OrdinalIgnoreCase);
        private int _lastValidTermIndex = 0;
        private bool _updatingTerm = false;

        private string _savedTerm = string.Empty;
        private string _savedSchoolYear = string.Empty;
        private string _savedCourseCode = string.Empty;
        private bool _isSaved = false;

        public string SelectedTerm
        {
            get
            {
                if (_isSaved) return _savedTerm;
                string val = cmbTerm.SelectedItem?.ToString() ?? AllTermsOption;
                return val == AllTermsOption ? string.Empty : val;
            }
        }

        public string SelectedSchoolYear
        {
            get
            {
                if (_isSaved) return _savedSchoolYear;
                string val = cmbYear.SelectedItem?.ToString() ?? AllYearsOption;
                return val == AllYearsOption ? string.Empty : val;
            }
        }

        public string SelectedCourseCode => _isSaved ? _savedCourseCode : txtCourseCode.Text.Trim();

        [DllImport("dwmapi.dll")]
        private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref int attrValue, int attrSize);

        public Filter() : this(Array.Empty<string>(), null, null, string.Empty, string.Empty, string.Empty)
        {
        }

        public Filter(
            IEnumerable<string> availableYears,
            Func<string, HashSet<string>>? getAvailableTermsForYear,
            Func<string, string, string, bool>? courseCodeExists,
            string currentTerm,
            string currentYear,
            string currentCourseCode)
        {
            _getAvailableTermsForYear = getAvailableTermsForYear;
            _courseCodeExists = courseCodeExists;
            InitializeComponent();

            txtboxStyle.Apply(txtCourseCode, "Course Code");
            txtCourseCode.Text = currentCourseCode ?? string.Empty;

            cmbStyle.Apply(cmbYear, Color.FromArgb(48, 48, 48), showBorder: true);
            cmbStyle.Apply(cmbTerm, Color.FromArgb(48, 48, 48), showBorder: true, isItemEnabled: IsTermOptionEnabled);

            // Populate School Year options
            cmbYear.Items.Add(AllYearsOption);
            foreach (string yr in availableYears.Distinct(StringComparer.OrdinalIgnoreCase))
            {
                if (!string.IsNullOrWhiteSpace(yr))
                {
                    cmbYear.Items.Add(yr);
                }
            }

            if (!string.IsNullOrWhiteSpace(currentYear) && cmbYear.Items.Contains(currentYear))
            {
                cmbYear.SelectedItem = currentYear;
            }
            else
            {
                cmbYear.SelectedIndex = 0;
            }

            // Populate Term options
            cmbTerm.Items.AddRange(new object[]
            {
                AllTermsOption,
                "1st Term",
                "2nd Term",
                "3rd Term"
            });

            RefreshActiveTerms();

            if (!string.IsNullOrWhiteSpace(currentTerm) && cmbTerm.Items.Contains(currentTerm) && IsTermOptionEnabled(currentTerm))
            {
                cmbTerm.SelectedItem = currentTerm;
            }
            else
            {
                cmbTerm.SelectedIndex = 0;
            }
            _lastValidTermIndex = cmbTerm.SelectedIndex;

            cmbYear.SelectedIndexChanged += CmbYear_SelectedIndexChanged;
            cmbTerm.SelectedIndexChanged += CmbTerm_SelectedIndexChanged;

            MouseDown += NonInput_MouseDown;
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
                if (child is TextBox || child is ComboBox || child is ButtonBase) continue;
                child.MouseDown += NonInput_MouseDown;
                RegisterFocusResetHandlers(child);
            }
        }

        private void NonInput_MouseDown(object? sender, MouseEventArgs e)
        {
            ActiveControl = null;
        }

        private void RefreshActiveTerms()
        {
            string year = SelectedSchoolYear;
            if (_getAvailableTermsForYear != null)
            {
                _activeTerms = _getAvailableTermsForYear(year);
            }
            else
            {
                _activeTerms = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
                {
                    "1st Term", "2nd Term", "3rd Term"
                };
            }
        }

        public bool IsTermOptionEnabled(object? item)
        {
            string text = item?.ToString() ?? string.Empty;
            if (string.IsNullOrEmpty(text) || text == AllTermsOption) return true;
            return _activeTerms.Contains(text);
        }

        private void CmbYear_SelectedIndexChanged(object? sender, EventArgs e)
        {
            RefreshActiveTerms();

            if (cmbTerm.SelectedItem != null && !IsTermOptionEnabled(cmbTerm.SelectedItem))
            {
                _updatingTerm = true;
                cmbTerm.SelectedIndex = 0;
                _lastValidTermIndex = 0;
                _updatingTerm = false;
            }

            cmbTerm.Invalidate();
        }

        private void CmbTerm_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (_updatingTerm) return;

            if (!IsTermOptionEnabled(cmbTerm.SelectedItem))
            {
                _updatingTerm = true;
                cmbTerm.SelectedIndex = _lastValidTermIndex;
                _updatingTerm = false;
                return;
            }

            _lastValidTermIndex = cmbTerm.SelectedIndex;
        }

        private void btnSave_Click(object? sender, EventArgs e)
        {
            string termVal = cmbTerm.SelectedItem?.ToString() ?? AllTermsOption;
            string yearVal = cmbYear.SelectedItem?.ToString() ?? AllYearsOption;
            string term = termVal == AllTermsOption ? string.Empty : termVal;
            string year = yearVal == AllYearsOption ? string.Empty : yearVal;
            string courseCode = txtCourseCode.Text.Trim();

            if (!string.IsNullOrEmpty(courseCode) &&
                _courseCodeExists != null &&
                !_courseCodeExists(term, year, courseCode))
            {
                MessageBox.Show(
                    $"Course code \"{courseCode}\" does not exist. Please enter a valid course code and try again.",
                    "Course Code Not Found",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                txtCourseCode.Focus();
                txtCourseCode.SelectAll();
                return;
            }

            _savedTerm = term;
            _savedSchoolYear = year;
            _savedCourseCode = courseCode;
            _isSaved = true;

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
