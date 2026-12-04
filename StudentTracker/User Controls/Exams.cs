using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using ExitExamTracker.User_Controls.Styles;

namespace ExitExamTracker
{
    public partial class Exams : UserControl
    {
        private string _searchQuery = string.Empty;
        private string _selectedTerm = string.Empty;
        private string _selectedYear = string.Empty;
        private string _selectedCourseCode = string.Empty;

        public Exams()
        {
            InitializeComponent();
            SetupDgvExams();
            LoadSampleData();

            //textbox styles
            txtboxStyle.Apply(txtSearch, "Search by course code...");
        }

        private void Exams_Load(object? sender, EventArgs e)
        {
            SetupDgvExams();
        }

        private void txtSearch_TextChanged(object? sender, EventArgs e)
        {
            _searchQuery = txtSearch.Text.Trim();
            ApplyFilters();
        }

        public void ApplyFilter(string? term, string? schoolYear, string? courseCode = null)
        {
            _selectedTerm = term ?? string.Empty;
            _selectedYear = schoolYear ?? string.Empty;
            _selectedCourseCode = courseCode?.Trim() ?? string.Empty;
            ApplyFilters();
        }

        public bool CourseCodeExists(string? term, string? schoolYear, string courseCode)
        {
            if (string.IsNullOrWhiteSpace(courseCode)) return true;

            foreach (DataGridViewRow row in dgvExams.Rows)
            {
                if (row.IsNewRow) continue;

                if (!string.IsNullOrEmpty(term))
                {
                    string rowTerm = DgvStyle.FormatTerm(row.Cells["Term"].Value?.ToString());
                    if (!rowTerm.Equals(term, StringComparison.OrdinalIgnoreCase)) continue;
                }

                if (!string.IsNullOrEmpty(schoolYear))
                {
                    string rowYear = DgvStyle.FormatSchoolYear(row.Cells["AcademicYear"].Value?.ToString());
                    if (!rowYear.Equals(schoolYear, StringComparison.OrdinalIgnoreCase)) continue;
                }

                string rowCourse = row.Cells["CourseCode"].Value?.ToString()?.Trim() ?? string.Empty;
                if (rowCourse.Equals(courseCode.Trim(), StringComparison.Ordinal))
                {
                    return true;
                }
            }

            return false;
        }

        public HashSet<string> GetAvailableTerms(string? schoolYear = null)
        {
            var terms = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (DataGridViewRow row in dgvExams.Rows)
            {
                if (row.IsNewRow) continue;
                string rowTerm = DgvStyle.FormatTerm(row.Cells["Term"].Value?.ToString());
                if (string.IsNullOrWhiteSpace(rowTerm) || rowTerm == "-") continue;

                if (!string.IsNullOrWhiteSpace(schoolYear))
                {
                    string rowYear = DgvStyle.FormatSchoolYear(row.Cells["AcademicYear"].Value?.ToString());
                    if (!rowYear.Equals(schoolYear, StringComparison.OrdinalIgnoreCase))
                    {
                        continue;
                    }
                }

                terms.Add(rowTerm);
            }
            return terms;
        }

        private void FilterExams(string query)
        {
            _searchQuery = query;
            ApplyFilters();
        }

        private void ApplyFilters()
        {
            dgvExams.CurrentCell = null;

            string cleanQuery = _searchQuery.Trim();
            string[] terms = string.IsNullOrWhiteSpace(cleanQuery)
                ? Array.Empty<string>()
                : cleanQuery.Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

            foreach (DataGridViewRow row in dgvExams.Rows)
            {
                if (row.IsNewRow) continue;

                // 1. Term and School Year filter
                if (!string.IsNullOrEmpty(_selectedTerm))
                {
                    string rowTerm = DgvStyle.FormatTerm(row.Cells["Term"].Value?.ToString());
                    if (!rowTerm.Equals(_selectedTerm, StringComparison.OrdinalIgnoreCase))
                    {
                        row.Visible = false;
                        continue;
                    }
                }

                if (!string.IsNullOrEmpty(_selectedYear))
                {
                    string rowYear = DgvStyle.FormatSchoolYear(row.Cells["AcademicYear"].Value?.ToString());
                    if (!rowYear.Equals(_selectedYear, StringComparison.OrdinalIgnoreCase))
                    {
                        row.Visible = false;
                        continue;
                    }
                }

                if (!string.IsNullOrEmpty(_selectedCourseCode))
                {
                    string rowCourse = row.Cells["CourseCode"].Value?.ToString()?.Trim() ?? string.Empty;
                    if (!rowCourse.Equals(_selectedCourseCode, StringComparison.Ordinal))
                    {
                        row.Visible = false;
                        continue;
                    }
                }

                // 2. Index 0 prefix search filter
                if (terms.Length == 0)
                {
                    row.Visible = true;
                    continue;
                }

                bool rowMatches = row.Cells.Cast<DataGridViewCell>().Any(cell =>
                {
                    string val = cell.Value?.ToString()?.Trim() ?? string.Empty;
                    return val.StartsWith(cleanQuery, StringComparison.OrdinalIgnoreCase);
                })
                ||
                terms.All(term =>
                    row.Cells.Cast<DataGridViewCell>().Any(cell =>
                    {
                        string val = cell.Value?.ToString()?.Trim() ?? string.Empty;
                        if (string.IsNullOrEmpty(val)) return false;

                        // Check if the cell text starts with term at index 0
                        if (val.StartsWith(term, StringComparison.OrdinalIgnoreCase)) return true;

                        // Check if any individual word within the cell starts with term at index 0
                        string[] words = val.Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
                        return words.Any(w => w.StartsWith(term, StringComparison.OrdinalIgnoreCase));
                    })
                );

                row.Visible = rowMatches;
            }

            dgvExams.ClearSelection();
            dgvExams.CurrentCell = null;
            dgvExams.Invalidate();
        }

        public void SyncFromStudents(IEnumerable<ExamSummaryItem> summaries)
        {
            InitializeColumns();
            dgvExams.Rows.Clear();

            foreach (var item in summaries)
            {
                string formattedYear = string.IsNullOrWhiteSpace(item.AcademicYear) || item.AcademicYear == "-"
                    ? "-"
                    : DgvStyle.FormatSchoolYear(item.AcademicYear);

                if (string.IsNullOrWhiteSpace(formattedYear) && item.AcademicYear != "-")
                {
                    formattedYear = item.AcademicYear;
                }

                dgvExams.Rows.Add(
                    item.CourseCode,
                    item.TotalStudents.ToString(),
                    item.Passed.ToString(),
                    item.Completion.ToString(),
                    item.Term,
                    formattedYear
                );
            }

            dgvExams.ClearSelection();
            DgvStyle.AutoAlignColumns(dgvExams);
            ApplyFilters();
        }

        public void ClearData()
        {
            dgvExams.Rows.Clear();
            dgvExams.Invalidate();
        }

        private void SetupDgvExams()
        {
            // Apply the global visual theme from DgvStyle
            DgvStyle.ApplyTheme(dgvExams);

            // Control-specific column definitions
            InitializeColumns();
        }

        private void InitializeColumns()
        {
            if (dgvExams.Columns.Count == 0)
            {
                dgvExams.Columns.Add("CourseCode", "Course Code");
                dgvExams.Columns.Add("TotalStudents", "Total Students");
                dgvExams.Columns.Add("Passed", "Passed");
                dgvExams.Columns.Add("Completion", "Completion");
                dgvExams.Columns.Add("Term", "Term");
                dgvExams.Columns.Add("AcademicYear", "Academic Year");
            }

            ApplyColumnWeights();
        }

        private void ApplyColumnWeights()
        {
            void SetWeight(string name, float weight)
            {
                if (dgvExams.Columns.Contains(name))
                {
                    var col = dgvExams.Columns[name];
                    if (col != null) col.FillWeight = weight;
                }
            }

            SetWeight("CourseCode", 11);
            SetWeight("TotalStudents", 12);
            SetWeight("Passed", 12);
            SetWeight("Completion", 12);
            SetWeight("Term", 12);
            SetWeight("AcademicYear", 12);

            DgvStyle.AutoAlignColumns(dgvExams);
        }

        public void LoadSampleData()
        {
            if (dgvExams.Rows.Count == 0 && dgvExams.Columns.Count >= 6)
            {
                dgvExams.Rows.Add("MATH800E", "45", "30", "15", "1st Term", "S.Y. 2023-2024");
                dgvExams.Rows.Add("CPE803E", "38", "25", "13", "2nd Term", "S.Y. 2023-2024");
                dgvExams.Rows.Add("CS101", "50", "42", "8", "1st Term", "S.Y. 2023-2024");
                dgvExams.ClearSelection();
            }
        }
    }
}
