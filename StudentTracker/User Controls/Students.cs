using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Text.Json;
using System.Windows.Forms;
using ClosedXML.Excel;
using ExitExamTracker.User_Controls.Styles;

namespace ExitExamTracker
{
    public partial class Students : UserControl
    {
        private string _searchQuery = string.Empty;
        private string _selectedTerm = string.Empty;
        private string _selectedYear = string.Empty;
        private string _selectedCourseCode = string.Empty;
        private bool _hasUploadedData = false;

        private ToolStripDropDown? _rowContextMenu;
        private int _rightClickedRowIndex = -1;

        public event EventHandler? StudentsDataChanged;
        public bool HasUploadedData => _hasUploadedData;

        private static readonly string DataFilePath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "StudentTracker",
            "students_data.json"
        );

        private sealed class PersistedStudentsState
        {
            public bool HasUploadedData { get; set; }
            public List<StudentRecord> Records { get; set; } = new();
        }

        public Students()
        {
            InitializeComponent();
            SetupDgvStudents();
            InitializeRowContextMenu();

            if (!LoadPersistedData())
            {
                LoadSampleData();
            }

            // textbox styles
            txtboxStyle.Apply(txtSearch, "Search by name, username, student ID...");
        }

        private void Students_Load(object? sender, EventArgs e)
        {
            SetupDgvStudents();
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

        private void FilterStudents(string query)
        {
            _searchQuery = query;
            ApplyFilters();
        }

        private void ApplyFilters()
        {
            dgvStudents.CurrentCell = null;

            string cleanQuery = _searchQuery.Trim();
            string[] terms = string.IsNullOrWhiteSpace(cleanQuery)
                ? Array.Empty<string>()
                : cleanQuery.Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

            foreach (DataGridViewRow row in dgvStudents.Rows)
            {
                if (row.IsNewRow) continue;

                // 1. Term and School Year filter
                StudentRowMeta? meta = row.Tag as StudentRowMeta;
                if (!string.IsNullOrEmpty(_selectedTerm))
                {
                    string rowTerm = meta?.Term ?? string.Empty;
                    if (!rowTerm.Equals(_selectedTerm, StringComparison.OrdinalIgnoreCase))
                    {
                        row.Visible = false;
                        continue;
                    }
                }

                if (!string.IsNullOrEmpty(_selectedYear))
                {
                    string rowYear = meta?.SchoolYear ?? string.Empty;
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

            dgvStudents.ClearSelection();
            dgvStudents.CurrentCell = null;
            dgvStudents.Invalidate();
        }

        public bool CourseCodeExists(string? term, string? schoolYear, string courseCode)
        {
            if (string.IsNullOrWhiteSpace(courseCode)) return true;

            foreach (DataGridViewRow row in dgvStudents.Rows)
            {
                if (!MatchesScope(row, term ?? string.Empty, schoolYear ?? string.Empty)) continue;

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
            foreach (DataGridViewRow row in dgvStudents.Rows)
            {
                if (row.IsNewRow) continue;
                if (row.Tag is not StudentRowMeta meta) continue;
                if (string.IsNullOrWhiteSpace(meta.Term)) continue;

                if (!string.IsNullOrWhiteSpace(schoolYear) &&
                    !meta.SchoolYear.Equals(schoolYear, StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                terms.Add(meta.Term);
            }
            return terms;
        }

        public List<string> GetAvailableSchoolYears()
        {
            if (!_hasUploadedData) return new List<string>();

            return dgvStudents.Rows
                .Cast<DataGridViewRow>()
                .Where(r => !r.IsNewRow)
                .Select(r => (r.Tag as StudentRowMeta)?.SchoolYear ?? string.Empty)
                .Where(y => !string.IsNullOrWhiteSpace(y))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .OrderBy(y => y, StringComparer.OrdinalIgnoreCase)
                .ToList();
        }

        public List<ExamSummaryItem> GetExamSummaries()
        {
            var groups = new Dictionary<(string CourseCode, string Term, string Year), (int Total, int Passed, int Completion)>();

            foreach (DataGridViewRow row in dgvStudents.Rows)
            {
                if (row.IsNewRow) continue;

                string courseCode = row.Cells["CourseCode"].Value?.ToString()?.Trim() ?? string.Empty;
                if (string.IsNullOrWhiteSpace(courseCode)) continue;

                string overall = row.Cells["Overall"].Value?.ToString()?.Trim() ?? string.Empty;
                StudentRowMeta? meta = row.Tag as StudentRowMeta;
                string term = string.IsNullOrWhiteSpace(meta?.Term) ? "-" : meta!.Term;
                string year = string.IsNullOrWhiteSpace(meta?.SchoolYear) ? "-" : meta!.SchoolYear;

                var key = (courseCode.ToUpperInvariant(), term, year);
                if (!groups.TryGetValue(key, out var counts))
                {
                    counts = (0, 0, 0);
                }

                counts.Total++;
                if (overall.Equals("P", StringComparison.OrdinalIgnoreCase))
                {
                    counts.Passed++;
                }
                else
                {
                    counts.Completion++;
                }

                groups[key] = counts;
            }

            return groups
                .Select(kvp => new ExamSummaryItem
                {
                    CourseCode = kvp.Key.CourseCode,
                    TotalStudents = kvp.Value.Total,
                    Passed = kvp.Value.Passed,
                    Completion = kvp.Value.Completion,
                    Term = kvp.Key.Term,
                    AcademicYear = kvp.Key.Year
                })
                .OrderBy(x => x.AcademicYear)
                .ThenBy(x => x.Term)
                .ThenBy(x => x.CourseCode)
                .ToList();
        }

        private void InitializeRowContextMenu()
        {
            Button btnEditRow = new Button
            {
                Text = "Edit",
                BackColor = Color.FromArgb(32, 32, 32),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                Size = new Size(92, 32),
                Cursor = Cursors.Hand,
                Margin = Padding.Empty
            };
            btnEditRow.FlatAppearance.BorderColor = Color.FromArgb(72, 76, 82);
            btnEditRow.FlatAppearance.BorderSize = 1;
            btnEditRow.FlatAppearance.MouseOverBackColor = Color.FromArgb(73, 82, 90);
            btnEditRow.Click += (s, e) =>
            {
                _rowContextMenu?.Close();
                OpenEditGradeDialog(_rightClickedRowIndex);
            };

            ToolStripControlHost host = new ToolStripControlHost(btnEditRow)
            {
                Margin = Padding.Empty,
                Padding = Padding.Empty,
                AutoSize = false,
                Size = btnEditRow.Size
            };

            _rowContextMenu = new ToolStripDropDown
            {
                Padding = Padding.Empty,
                Margin = Padding.Empty,
                AutoSize = true,
                DropShadowEnabled = true
            };
            _rowContextMenu.Items.Add(host);
        }

        private void OpenEditGradeDialog(int rowIndex)
        {
            if (rowIndex < 0 || rowIndex >= dgvStudents.Rows.Count) return;
            DataGridViewRow row = dgvStudents.Rows[rowIndex];
            if (row.IsNewRow) return;

            Form? mainForm = (this.TopLevelControl as Form) ?? this.FindForm();
            if (mainForm == null) return;

            string lastName = row.Cells["LastName"].Value?.ToString() ?? string.Empty;
            string firstName = row.Cells["FirstName"].Value?.ToString() ?? string.Empty;
            string fullName = string.IsNullOrWhiteSpace(lastName) ? firstName : $"{lastName}, {firstName}";
            string studentId = row.Cells["StudentID"].Value?.ToString() ?? string.Empty;
            string courseCode = row.Cells["CourseCode"].Value?.ToString() ?? string.Empty;
            string att1 = row.Cells["Attempt1"].Value?.ToString() ?? "-/100";
            string att2 = row.Cells["Attempt2"].Value?.ToString() ?? "-/100";
            string att3 = row.Cells["Attempt3"].Value?.ToString() ?? "-/100";

            using (Form overlay = new Form())
            {
                overlay.StartPosition = FormStartPosition.Manual;
                overlay.FormBorderStyle = FormBorderStyle.None;
                overlay.Opacity = 0.50d;
                overlay.BackColor = Color.Black;
                overlay.Location = mainForm.PointToScreen(Point.Empty);
                overlay.Size = mainForm.ClientSize;
                overlay.ShowInTaskbar = false;
                overlay.Show(mainForm);

                using (EditGrade editForm = new EditGrade(fullName, studentId, courseCode, att1, att2, att3))
                {
                    editForm.StartPosition = FormStartPosition.CenterParent;
                    if (editForm.ShowDialog(overlay) == DialogResult.OK)
                    {
                        row.Cells["Attempt1"].Value = editForm.Attempt1;
                        row.Cells["Attempt2"].Value = editForm.Attempt2;
                        row.Cells["Attempt3"].Value = editForm.Attempt3;
                        row.Cells["Overall"].Value = DgvStyle.CalculateOverallStatus(
                            editForm.Attempt1,
                            editForm.Attempt2,
                            editForm.Attempt3
                        );

                        ApplyFilters();
                        NotifyDataChanged();
                    }
                }
            }
        }

        private void SetupDgvStudents()
        {
            DgvStyle.ApplyTheme(dgvStudents);
            InitializeColumns();

            dgvStudents.CellValueChanged -= dgvStudents_CellValueChanged;
            dgvStudents.CellValueChanged += dgvStudents_CellValueChanged;

            dgvStudents.CellMouseDown -= dgvStudents_CellMouseDown;
            dgvStudents.CellMouseDown += dgvStudents_CellMouseDown;
        }

        private void dgvStudents_CellMouseDown(object? sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right && e.RowIndex >= 0)
            {
                dgvStudents.ClearSelection();
                dgvStudents.Rows[e.RowIndex].Selected = true;
                _rightClickedRowIndex = e.RowIndex;
                _rowContextMenu?.Show(Cursor.Position);
            }
        }

        private void dgvStudents_CellValueChanged(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;

            string colName = dgvStudents.Columns[e.ColumnIndex].Name;
            if (colName.StartsWith("Attempt", StringComparison.OrdinalIgnoreCase))
            {
                UpdateOverallForRow(e.RowIndex);
            }
        }

        public void UpdateOverallForRow(int rowIndex)
        {
            if (rowIndex < 0 || rowIndex >= dgvStudents.Rows.Count) return;
            var row = dgvStudents.Rows[rowIndex];
            if (row.IsNewRow) return;

            if (dgvStudents.Columns.Contains("Attempt1") &&
                dgvStudents.Columns.Contains("Attempt2") &&
                dgvStudents.Columns.Contains("Attempt3") &&
                dgvStudents.Columns.Contains("Overall"))
            {
                var att1 = row.Cells["Attempt1"].Value;
                var att2 = row.Cells["Attempt2"].Value;
                var att3 = row.Cells["Attempt3"].Value;

                string status = DgvStyle.CalculateOverallStatus(att1, att2, att3);
                row.Cells["Overall"].Value = status;
            }
        }

        private void InitializeColumns()
        {
            if (dgvStudents.Columns.Count == 0)
            {
                dgvStudents.Columns.Add("LastName", "Last Name");
                dgvStudents.Columns.Add("FirstName", "First Name");
                dgvStudents.Columns.Add("Username", "Username");
                dgvStudents.Columns.Add("StudentID", "Student ID #");
                dgvStudents.Columns.Add("CourseCode", "Course Code");
                dgvStudents.Columns.Add("Attempt1", "Attempt 1");
                dgvStudents.Columns.Add("Attempt2", "Attempt 2");
                dgvStudents.Columns.Add("Attempt3", "Attempt 3");
                dgvStudents.Columns.Add("Overall", "Overall");
            }

            ApplyColumnWeights();
        }

        private void ApplyColumnWeights()
        {
            void SetWeight(string name, float weight)
            {
                if (dgvStudents.Columns.Contains(name))
                {
                    var col = dgvStudents.Columns[name];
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

            DgvStyle.AutoAlignColumns(dgvStudents);
        }

        private void SavePersistedData()
        {
            try
            {
                string? dir = Path.GetDirectoryName(DataFilePath);
                if (!string.IsNullOrEmpty(dir))
                {
                    Directory.CreateDirectory(dir);
                }

                var state = new PersistedStudentsState
                {
                    HasUploadedData = _hasUploadedData
                };

                foreach (DataGridViewRow row in dgvStudents.Rows)
                {
                    if (row.IsNewRow) continue;
                    var meta = row.Tag as StudentRowMeta;
                    state.Records.Add(new StudentRecord
                    {
                        LastName = row.Cells["LastName"].Value?.ToString() ?? string.Empty,
                        FirstName = row.Cells["FirstName"].Value?.ToString() ?? string.Empty,
                        Username = row.Cells["Username"].Value?.ToString() ?? string.Empty,
                        StudentID = row.Cells["StudentID"].Value?.ToString() ?? string.Empty,
                        CourseCode = row.Cells["CourseCode"].Value?.ToString() ?? string.Empty,
                        Attempt1 = row.Cells["Attempt1"].Value?.ToString() ?? "-/100",
                        Attempt2 = row.Cells["Attempt2"].Value?.ToString() ?? "-/100",
                        Attempt3 = row.Cells["Attempt3"].Value?.ToString() ?? "-/100",
                        Overall = row.Cells["Overall"].Value?.ToString() ?? "C",
                        Term = meta?.Term ?? string.Empty,
                        SchoolYear = meta?.SchoolYear ?? string.Empty
                    });
                }

                string json = JsonSerializer.Serialize(state);
                File.WriteAllText(DataFilePath, json, Encoding.UTF8);
            }
            catch
            {
                // Ignore disk write errors to avoid crashing UI
            }
        }

        private bool LoadPersistedData()
        {
            try
            {
                if (!File.Exists(DataFilePath)) return false;

                string json = File.ReadAllText(DataFilePath, Encoding.UTF8);
                var state = JsonSerializer.Deserialize<PersistedStudentsState>(json);
                if (state == null) return false;

                InitializeColumns();
                dgvStudents.Rows.Clear();

                foreach (var rec in state.Records)
                {
                    string overall = DgvStyle.CalculateOverallStatus(rec.Attempt1, rec.Attempt2, rec.Attempt3);
                    int idx = dgvStudents.Rows.Add(
                        rec.LastName,
                        rec.FirstName,
                        rec.Username,
                        rec.StudentID,
                        rec.CourseCode,
                        rec.Attempt1,
                        rec.Attempt2,
                        rec.Attempt3,
                        overall
                    );
                    dgvStudents.Rows[idx].Tag = new StudentRowMeta
                    {
                        Term = rec.Term,
                        SchoolYear = rec.SchoolYear
                    };
                }

                _hasUploadedData = state.HasUploadedData;
                dgvStudents.ClearSelection();
                dgvStudents.CurrentCell = null;
                DgvStyle.AutoAlignColumns(dgvStudents);
                return true;
            }
            catch
            {
                return false;
            }
        }

        private void NotifyDataChanged()
        {
            SavePersistedData();
            StudentsDataChanged?.Invoke(this, EventArgs.Empty);
        }

        public void LoadSampleData()
        {
            if (dgvStudents.Rows.Count == 0 && dgvStudents.Columns.Count >= 9)
            {
                dgvStudents.Rows.Add("Caunga", "Andrea Cassandra", "accaunga", "2023130123", "MATH800E", "40/100", "50/100", "70/100", "P");
                dgvStudents.Rows.Add("Caunga", "Andrea Cassandra", "accaunga", "2023130123", "CPE803E", "40/100", "-/100", "-/100", "C");
                dgvStudents.ClearSelection();
            }
        }

        private static bool MatchesScope(DataGridViewRow row, string term, string schoolYear)
        {
            if (row.IsNewRow) return false;
            StudentRowMeta? meta = row.Tag as StudentRowMeta;

            if (!string.IsNullOrEmpty(term))
            {
                string rowTerm = meta?.Term ?? string.Empty;
                if (!rowTerm.Equals(term, StringComparison.OrdinalIgnoreCase))
                    return false;
            }

            if (!string.IsNullOrEmpty(schoolYear))
            {
                string rowYear = meta?.SchoolYear ?? string.Empty;
                if (!rowYear.Equals(schoolYear, StringComparison.OrdinalIgnoreCase))
                    return false;
            }

            return true;
        }

        private void btnClearData_Click(object sender, EventArgs e)
        {
            Form? mainForm = (this.TopLevelControl as Form) ?? this.FindForm();
            if (mainForm == null) return;

            var yearsInGrid = dgvStudents.Rows
                .Cast<DataGridViewRow>()
                .Where(r => !r.IsNewRow)
                .Select(r => (r.Tag as StudentRowMeta)?.SchoolYear ?? string.Empty)
                .Where(y => !string.IsNullOrWhiteSpace(y))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .OrderBy(y => y, StringComparer.OrdinalIgnoreCase)
                .ToList();

            int CountMatching(string term, string year) =>
                dgvStudents.Rows.Cast<DataGridViewRow>().Count(r => MatchesScope(r, term, year));

            using (Form overlay = new Form())
            {
                overlay.StartPosition = FormStartPosition.Manual;
                overlay.FormBorderStyle = FormBorderStyle.None;
                overlay.Opacity = 0.50d;
                overlay.BackColor = Color.Black;
                overlay.Location = mainForm.PointToScreen(Point.Empty);
                overlay.Size = mainForm.ClientSize;
                overlay.ShowInTaskbar = false;
                overlay.Show(mainForm);

                using (frmClearData clearDataForm = new frmClearData(yearsInGrid, CountMatching))
                {
                    clearDataForm.StartPosition = FormStartPosition.CenterParent;
                    if (clearDataForm.ShowDialog(overlay) == DialogResult.OK)
                    {
                        string termToDelete = clearDataForm.SelectedTerm;
                        string yearToDelete = clearDataForm.SelectedSchoolYear;

                        for (int i = dgvStudents.Rows.Count - 1; i >= 0; i--)
                        {
                            if (MatchesScope(dgvStudents.Rows[i], termToDelete, yearToDelete))
                            {
                                dgvStudents.Rows.RemoveAt(i);
                            }
                        }

                        _hasUploadedData = dgvStudents.Rows
                            .Cast<DataGridViewRow>()
                            .Any(r => !r.IsNewRow && !string.IsNullOrWhiteSpace((r.Tag as StudentRowMeta)?.SchoolYear));

                        ApplyFilters();
                        NotifyDataChanged();
                    }
                }
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            Form? mainForm = (this.TopLevelControl as Form) ?? this.FindForm();
            if (mainForm == null) return;

            using (Form overlay = new Form())
            {
                overlay.StartPosition = FormStartPosition.Manual;
                overlay.FormBorderStyle = FormBorderStyle.None;
                overlay.Opacity = 0.50d;
                overlay.BackColor = Color.Black;
                overlay.Location = mainForm.PointToScreen(Point.Empty);
                overlay.Size = mainForm.ClientSize;
                overlay.ShowInTaskbar = false;
                overlay.Show(mainForm);

                using (AddStudent addStudentForm = new AddStudent())
                {
                    addStudentForm.StartPosition = FormStartPosition.CenterParent;

                    if (addStudentForm.ShowDialog(overlay) == DialogResult.OK)
                    {
                        InitializeColumns();

                        if (addStudentForm.ImportedStudents.Count > 0)
                        {
                            foreach (var rec in addStudentForm.ImportedStudents)
                            {
                                int newIdx = dgvStudents.Rows.Add(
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
                                dgvStudents.Rows[newIdx].Tag = new StudentRowMeta
                                {
                                    Term = !string.IsNullOrWhiteSpace(rec.Term) ? rec.Term : _selectedTerm,
                                    SchoolYear = !string.IsNullOrWhiteSpace(rec.SchoolYear) ? rec.SchoolYear : _selectedYear
                                };
                            }

                            if (addStudentForm.ImportedStudents.Any(r => !string.IsNullOrWhiteSpace(r.SchoolYear)))
                            {
                                _hasUploadedData = true;
                            }
                        }
                        else
                        {
                            int newIdx = dgvStudents.Rows.Add(
                                addStudentForm.LastName,
                                addStudentForm.FirstName,
                                addStudentForm.Username,
                                addStudentForm.StudentID,
                                addStudentForm.CourseCode,
                                addStudentForm.Attempt1,
                                addStudentForm.Attempt2,
                                addStudentForm.Attempt3,
                                addStudentForm.Overall
                            );
                            dgvStudents.Rows[newIdx].Tag = new StudentRowMeta
                            {
                                Term = !string.IsNullOrWhiteSpace(addStudentForm.ImportedTerm) ? addStudentForm.ImportedTerm : _selectedTerm,
                                SchoolYear = !string.IsNullOrWhiteSpace(addStudentForm.ImportedSchoolYear) ? addStudentForm.ImportedSchoolYear : _selectedYear
                            };

                            if (!string.IsNullOrWhiteSpace(addStudentForm.ImportedSchoolYear))
                            {
                                _hasUploadedData = true;
                            }
                        }

                        dgvStudents.ClearSelection();
                        dgvStudents.CurrentCell = null;
                        DgvStyle.AutoAlignColumns(dgvStudents);
                        ApplyFilters();
                        NotifyDataChanged();
                    }
                }
            }
        }

        #region Upload & Export Implementation

        private void btnUpload_Click(object? sender, EventArgs e)
        {
            using OpenFileDialog ofd = new OpenFileDialog
            {
                Title = "Upload Student Data",
                Filter = "Supported Files (*.xlsx;*.csv)|*.xlsx;*.csv|Excel Worksheets (*.xlsx)|*.xlsx|CSV Files (*.csv)|*.csv|All Files (*.*)|*.*",
                Multiselect = false
            };

            if (ofd.ShowDialog() != DialogResult.OK) return;

            try
            {
                List<StudentRecord> records = StudentImportHelper.ReadRecordsFromFile(ofd.FileName);

                if (records.Count == 0)
                {
                    MessageBox.Show("The selected file is empty.", "Upload Data", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                // Check if existing records are present
                bool replaceExisting = true;
                if (dgvStudents.Rows.Count > 0)
                {
                    DialogResult choice = MessageBox.Show(
                        "Do you want to replace existing records with the uploaded data?\n\n• Click 'Yes' to replace existing records.\n• Click 'No' to append to existing records.",
                        "Upload Student Data",
                        MessageBoxButtons.YesNoCancel,
                        MessageBoxIcon.Question
                    );

                    if (choice == DialogResult.Cancel) return;
                    replaceExisting = (choice == DialogResult.Yes);
                }

                int importedCount = ImportRecordsToDgv(records, replaceExisting);
                MessageBox.Show($"Successfully loaded {importedCount} student record(s).", "Upload Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred while uploading file:\n{ex.Message}", "Upload Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private int ImportRowsToDgv(List<List<string>> rawRows, bool replaceExisting)
        {
            List<StudentRecord> records = StudentImportHelper.ParseRows(rawRows);
            return ImportRecordsToDgv(records, replaceExisting);
        }

        private int ImportRecordsToDgv(List<StudentRecord> records, bool replaceExisting)
        {
            if (records.Count == 0) return 0;

            InitializeColumns();

            if (replaceExisting)
            {
                dgvStudents.Rows.Clear();
            }

            foreach (var rec in records)
            {
                int rowIdx = dgvStudents.Rows.Add(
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
                dgvStudents.Rows[rowIdx].Tag = new StudentRowMeta
                {
                    Term = rec.Term,
                    SchoolYear = rec.SchoolYear
                };
            }

            _hasUploadedData = true;
            dgvStudents.ClearSelection();
            dgvStudents.CurrentCell = null;
            DgvStyle.AutoAlignColumns(dgvStudents);
            ApplyFilters();
            NotifyDataChanged();
            return records.Count;
        }

        private void btnExport_Click(object? sender, EventArgs e)
        {
            if (dgvStudents.Rows.Count == 0)
            {
                MessageBox.Show("No data available to export.", "Export Data", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using SaveFileDialog sfd = new SaveFileDialog
            {
                Title = "Export Student Data",
                Filter = "Excel Workbook (*.xlsx)|*.xlsx|CSV (Comma delimited) (*.csv)|*.csv",
                FilterIndex = 1,
                DefaultExt = "xlsx",
                AddExtension = true,
                FileName = $"Students_{DateTime.Now:yyyyMMdd_HHmmss}"
            };

            if (sfd.ShowDialog() != DialogResult.OK) return;

            try
            {
                string filePath = sfd.FileName;
                string ext = Path.GetExtension(filePath).ToLowerInvariant();

                if (ext == ".xlsx")
                {
                    ExportToXlsx(filePath);
                }
                else
                {
                    ExportToCsv(filePath);
                }

                MessageBox.Show($"Data exported successfully to:\n{Path.GetFileName(filePath)}", "Export Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred while exporting:\n{ex.Message}", "Export Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ExportToXlsx(string filePath)
        {
            using var workbook = new XLWorkbook();
            var worksheet = workbook.Worksheets.Add("Students");

            // Write Headers
            int colIdx = 1;
            foreach (DataGridViewColumn col in dgvStudents.Columns)
            {
                if (!col.Visible) continue;
                var cell = worksheet.Cell(1, colIdx);
                cell.Value = col.HeaderText;
                cell.Style.Font.Bold = true;
                cell.Style.Font.FontName = "Segoe UI";
                cell.Style.Font.FontSize = 10;
                cell.Style.Fill.BackgroundColor = XLColor.FromHtml("#F7F7F8");
                cell.Style.Border.BottomBorder = XLBorderStyleValues.Medium;
                cell.Style.Border.BottomBorderColor = XLColor.FromHtml("#282828");
                cell.Style.Alignment.Horizontal = col.DefaultCellStyle.Alignment == DataGridViewContentAlignment.MiddleCenter
                    ? XLAlignmentHorizontalValues.Center
                    : XLAlignmentHorizontalValues.Left;
                colIdx++;
            }

            // Write Rows
            int rowIdx = 2;
            foreach (DataGridViewRow row in dgvStudents.Rows)
            {
                if (row.IsNewRow || !row.Visible) continue;

                colIdx = 1;
                foreach (DataGridViewColumn col in dgvStudents.Columns)
                {
                    if (!col.Visible) continue;
                    var cell = worksheet.Cell(rowIdx, colIdx);
                    string val = row.Cells[col.Index].Value?.ToString() ?? string.Empty;
                    cell.Value = val;
                    cell.Style.Font.FontName = "Segoe UI";
                    cell.Style.Font.FontSize = 9.5;
                    cell.Style.Alignment.Horizontal = col.DefaultCellStyle.Alignment == DataGridViewContentAlignment.MiddleCenter
                        ? XLAlignmentHorizontalValues.Center
                        : XLAlignmentHorizontalValues.Left;

                    // Apply status color styling in Excel
                    if (col.Name.Equals("Overall", StringComparison.OrdinalIgnoreCase) ||
                        col.HeaderText.Equals("Overall", StringComparison.OrdinalIgnoreCase))
                    {
                        cell.Style.Font.Bold = true;
                        if (val.Equals("P", StringComparison.OrdinalIgnoreCase) || val.Contains("PASS", StringComparison.OrdinalIgnoreCase))
                            cell.Style.Font.FontColor = XLColor.FromHtml("#34C759");
                        else if (val.Equals("C", StringComparison.OrdinalIgnoreCase) || val.Contains("COMPLET", StringComparison.OrdinalIgnoreCase) || val.Contains("PEND", StringComparison.OrdinalIgnoreCase))
                            cell.Style.Font.FontColor = XLColor.FromHtml("#FFB800");
                        else if (val.Contains("FAIL", StringComparison.OrdinalIgnoreCase))
                            cell.Style.Font.FontColor = XLColor.FromHtml("#EB5757");
                    }

                    colIdx++;
                }
                rowIdx++;
            }

            worksheet.Columns().AdjustToContents();
            workbook.SaveAs(filePath);
        }

        private void ExportToCsv(string filePath)
        {
            using var writer = new StreamWriter(filePath, false, Encoding.UTF8);

            var headers = new List<string>();
            foreach (DataGridViewColumn col in dgvStudents.Columns)
            {
                if (!col.Visible) continue;
                headers.Add(EscapeCsvField(col.HeaderText));
            }
            writer.WriteLine(string.Join(",", headers));

            foreach (DataGridViewRow row in dgvStudents.Rows)
            {
                if (row.IsNewRow || !row.Visible) continue;

                var values = new List<string>();
                foreach (DataGridViewColumn col in dgvStudents.Columns)
                {
                    if (!col.Visible) continue;
                    string val = row.Cells[col.Index].Value?.ToString() ?? string.Empty;
                    values.Add(EscapeCsvField(val));
                }
                writer.WriteLine(string.Join(",", values));
            }
        }

        private static string EscapeCsvField(string field)
        {
            if (string.IsNullOrEmpty(field)) return "";
            if (field.Contains(",") || field.Contains("\"") || field.Contains("\n") || field.Contains("\r"))
            {
                return "\"" + field.Replace("\"", "\"\"") + "\"";
            }
            return field;
        }

        #endregion
    }
}