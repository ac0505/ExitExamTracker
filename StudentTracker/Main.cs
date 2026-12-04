using ExitExamTracker;
using ExitExamTracker.User_Controls.Styles;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace StudentTracker
{
    public partial class Main : Form
    {
        private string _filterTerm = string.Empty;
        private string _filterYear = string.Empty;
        private string _filterCourseCode = string.Empty;
        private bool _wasUploadedDataActive = false;

        private void addUserControl(UserControl userControl)
        {
            userControl.Dock = DockStyle.Fill;
            pnlContainer.Controls.Clear();
            pnlContainer.Controls.Add(userControl);
            userControl.BringToFront();
        }

        [DllImport("dwmapi.dll")]
        private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref int attrValue, int attrSize);

        [DllImport("user32.dll")]
        private static extern int GetWindowLong(IntPtr hWnd, int nIndex);

        [DllImport("user32.dll")]
        private static extern int SetWindowLong(IntPtr hWnd, int nIndex, int dwNewLong);

        [DllImport("user32.dll", CharSet = CharSet.Auto)]
        private static extern IntPtr SendMessage(IntPtr hWnd, uint Msg, IntPtr wParam, IntPtr lParam);

        [DllImport("user32.dll")]
        private static extern bool SetWindowPos(IntPtr hWnd, IntPtr hWndInsertAfter, int X, int Y, int cx, int cy, uint uFlags);

        private const int GWL_EXSTYLE = -20;
        private const int WS_EX_DLGMODALFRAME = 0x0001;
        private const uint WM_SETICON = 0x0080;
        private static readonly IntPtr ICON_SMALL = IntPtr.Zero;
        private static readonly IntPtr ICON_BIG = new IntPtr(1);
        private const uint SWP_NOSIZE = 0x0001;
        private const uint SWP_NOMOVE = 0x0002;
        private const uint SWP_NOZORDER = 0x0004;
        private const uint SWP_FRAMECHANGED = 0x0020;

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);

            // 20 = DWMWA_USE_IMMERSIVE_DARK_MODE
            int useDark = 1;
            DwmSetWindowAttribute(this.Handle, 20, ref useDark, sizeof(int));
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            HideTitleBarIcon();
            UpdateFilterLabel();
        }

        private void HideTitleBarIcon()
        {
            // Keep ShowIcon = true so the custom application icon still appears on the taskbar
            this.ShowIcon = true;

            // Add WS_EX_DLGMODALFRAME to remove the top-left title bar icon
            int exStyle = GetWindowLong(this.Handle, GWL_EXSTYLE);
            SetWindowLong(this.Handle, GWL_EXSTYLE, exStyle | WS_EX_DLGMODALFRAME);

            // Clear the small title bar icon while preserving the large taskbar icon
            SendMessage(this.Handle, WM_SETICON, ICON_SMALL, IntPtr.Zero);
            if (this.Icon != null)
            {
                SendMessage(this.Handle, WM_SETICON, ICON_BIG, this.Icon.Handle);
            }

            // Force non-client frame refresh so the change applies immediately
            SetWindowPos(
                this.Handle,
                IntPtr.Zero,
                0, 0, 0, 0,
                SWP_NOMOVE | SWP_NOSIZE | SWP_NOZORDER | SWP_FRAMECHANGED
            );
        }

        Students students = new Students();
        Exams exams = new Exams();

        public Main()
        {
            InitializeComponent();
            InitializeNavFilters();
            students.StudentsDataChanged += Students_StudentsDataChanged;
            if (students.HasUploadedData)
            {
                _wasUploadedDataActive = true;
                exams.SyncFromStudents(students.GetExamSummaries());
            }
            addUserControl(students);

            navBtnStyle.Initialize(
                new List<Button> { btnStudents, btnExams },
                btnStudents
            );
        }

        private void InitializeNavFilters()
        {
            lblFilterData.MouseEnter += (s, e) => lblFilterData.ForeColor = Color.White;
            lblFilterData.MouseLeave += (s, e) => lblFilterData.ForeColor = Color.FromArgb(194, 194, 194);
            pnlNavBar.SizeChanged += (s, e) => CenterFilterLabel();
            UpdateFilterLabel();
        }

        private void UpdateFilterLabel()
        {
            var parts = new List<string>();
            parts.Add(string.IsNullOrEmpty(_filterTerm) ? "All Terms" : _filterTerm);
            parts.Add(string.IsNullOrEmpty(_filterYear) ? "All School Years" : _filterYear);

            if (!string.IsNullOrEmpty(_filterCourseCode))
            {
                parts.Add(_filterCourseCode.ToUpperInvariant());
            }

            lblFilterData.Text = string.Join("  •  ", parts);
            CenterFilterLabel();
        }

        private void CenterFilterLabel()
        {
            int centeredX = (pnlNavBar.ClientSize.Width - lblFilterData.Width) / 2;
            int minLeft = btnExams.Right + 16;
            lblFilterData.Location = new Point(Math.Max(minLeft, centeredX), lblFilterData.Location.Y);
        }

        private HashSet<string> GetAvailableTermsForYear(string schoolYear)
        {
            HashSet<string> studentTerms = students.GetAvailableTerms(schoolYear);
            if (students.HasUploadedData || studentTerms.Count > 0)
            {
                return studentTerms;
            }

            // Before any upload, allow terms present in Exams sample data
            return exams.GetAvailableTerms(schoolYear);
        }

        private bool CourseCodeExistsForFilter(string term, string schoolYear, string courseCode)
        {
            if (students.HasUploadedData)
            {
                return students.CourseCodeExists(term, schoolYear, courseCode);
            }

            return students.CourseCodeExists(term, schoolYear, courseCode) ||
                   exams.CourseCodeExists(term, schoolYear, courseCode);
        }

        private void lblFilter_Click(object? sender, EventArgs e)
        {
            List<string> availableYears = students.GetAvailableSchoolYears();

            using (Form overlay = new Form())
            {
                overlay.StartPosition = FormStartPosition.Manual;
                overlay.FormBorderStyle = FormBorderStyle.None;
                overlay.Opacity = 0.50d;
                overlay.BackColor = Color.Black;
                overlay.Location = this.PointToScreen(Point.Empty);
                overlay.Size = this.ClientSize;
                overlay.ShowInTaskbar = false;
                overlay.Show(this);

                using (Filter filterForm = new Filter(
                    availableYears,
                    GetAvailableTermsForYear,
                    CourseCodeExistsForFilter,
                    _filterTerm,
                    _filterYear,
                    _filterCourseCode))
                {
                    filterForm.StartPosition = FormStartPosition.CenterParent;
                    if (filterForm.ShowDialog(overlay) == DialogResult.OK)
                    {
                        _filterTerm = filterForm.SelectedTerm;
                        _filterYear = filterForm.SelectedSchoolYear;
                        _filterCourseCode = filterForm.SelectedCourseCode;

                        UpdateFilterLabel();
                        ApplyNavigationFilters();
                    }
                }
            }
        }

        private void Students_StudentsDataChanged(object? sender, EventArgs e)
        {
            if (students.HasUploadedData)
            {
                _wasUploadedDataActive = true;
                exams.SyncFromStudents(students.GetExamSummaries());
            }
            else if (_wasUploadedDataActive)
            {
                _wasUploadedDataActive = false;
                exams.ClearData();
            }

            // Reset selected year/term if it no longer exists in the dataset
            var availableYears = students.GetAvailableSchoolYears();
            if (!string.IsNullOrEmpty(_filterYear) && !availableYears.Contains(_filterYear, StringComparer.OrdinalIgnoreCase))
            {
                _filterYear = string.Empty;
            }

            var availableTerms = GetAvailableTermsForYear(_filterYear);
            if (!string.IsNullOrEmpty(_filterTerm) && !availableTerms.Contains(_filterTerm))
            {
                _filterTerm = string.Empty;
            }

            UpdateFilterLabel();
            ApplyNavigationFilters();
        }

        private void ApplyNavigationFilters()
        {
            students.ApplyFilter(_filterTerm, _filterYear, _filterCourseCode);
            exams.ApplyFilter(_filterTerm, _filterYear, _filterCourseCode);
        }

        private void btnStudents_Click(object sender, EventArgs e)
        {
            addUserControl(students);
        }

        private void btnExams_Click(object sender, EventArgs e)
        {
            addUserControl(exams);
        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {

        }
    }
}
