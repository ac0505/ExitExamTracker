using System;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace ExitExamTracker
{
    public static class DgvStyle
    {
        private sealed class HoverState
        {
            public int HoveredRowIndex = -1;
        }

        private static readonly ConditionalWeakTable<DataGridView, HoverState> _hoverStates = new();

        public static void ApplyTheme(DataGridView dgv)
        {
            if (dgv == null) return;

            // Enable double buffering to eliminate grid flickering
            typeof(DataGridView).InvokeMember(
                "DoubleBuffered",
                BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.SetProperty,
                null,
                dgv,
                new object[] { true }
            );

            // General Grid Settings & Clean Background
            dgv.BackgroundColor = Color.FromArgb(48, 48, 48);
            dgv.BorderStyle = BorderStyle.None;
            dgv.CellBorderStyle = DataGridViewCellBorderStyle.None; // None here so extra lines don't draw in empty area
            dgv.GridColor = Color.FromArgb(32, 32, 32);
            dgv.EnableHeadersVisualStyles = false;
            dgv.AllowUserToAddRows = false;
            dgv.AllowUserToDeleteRows = false;
            dgv.AllowUserToResizeRows = false;
            dgv.RowHeadersVisible = false;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.MultiSelect = false;
            dgv.ReadOnly = true;

            // Column Header Styling
            dgv.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = Color.FromArgb(48, 48, 48),
                ForeColor = Color.White,
                SelectionBackColor = Color.FromArgb(48, 48, 48),
                SelectionForeColor = Color.White,
                Font = new Font("Segoe UI", 9.75F, FontStyle.Bold),
                Alignment = DataGridViewContentAlignment.MiddleLeft,
                Padding = new Padding(10, 0, 10, 0)
            };
            dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgv.ColumnHeadersHeight = 36;

            // Row & Cell Default Styling
            dgv.DefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = Color.FromArgb(48, 48, 48),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Regular),
                SelectionBackColor = Color.FromArgb(64, 64, 64),
                SelectionForeColor = Color.White,
                Alignment = DataGridViewContentAlignment.MiddleLeft,
                Padding = new Padding(10, 0, 10, 0)
            };
            dgv.RowTemplate.Height = 35;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            // Wire shared custom rendering handlers
            dgv.Paint -= Dgv_Paint;
            dgv.Paint += Dgv_Paint;

            dgv.CellPainting -= Dgv_CellPainting;
            dgv.CellPainting += Dgv_CellPainting;

            dgv.CellFormatting -= Dgv_CellFormatting;
            dgv.CellFormatting += Dgv_CellFormatting;

            dgv.DataBindingComplete -= Dgv_DataBindingComplete;
            dgv.DataBindingComplete += Dgv_DataBindingComplete;

            dgv.RowsAdded -= Dgv_RowsChanged;
            dgv.RowsAdded += Dgv_RowsChanged;

            dgv.RowsRemoved -= Dgv_RowsRemoved;
            dgv.RowsRemoved += Dgv_RowsRemoved;

            dgv.MouseMove -= Dgv_MouseMove;
            dgv.MouseMove += Dgv_MouseMove;

            dgv.MouseLeave -= Dgv_MouseLeave;
            dgv.MouseLeave += Dgv_MouseLeave;

            dgv.HandleCreated -= Dgv_HandleCreated;
            dgv.HandleCreated += Dgv_HandleCreated;

            dgv.VisibleChanged -= Dgv_VisibleChanged;
            dgv.VisibleChanged += Dgv_VisibleChanged;

            // Perform initial alignment pass and clear any default row selection
            AutoAlignColumns(dgv);
            ClearSelectionDeferred(dgv);
        }

        private static void ClearSelectionDeferred(DataGridView dgv)
        {
            if (dgv.IsHandleCreated && !dgv.IsDisposed)
            {
                dgv.BeginInvoke(new Action(() =>
                {
                    if (!dgv.IsDisposed)
                    {
                        dgv.ClearSelection();
                        dgv.CurrentCell = null;
                    }
                }));
            }
            else
            {
                dgv.ClearSelection();
                dgv.CurrentCell = null;
            }
        }

        private static void Dgv_HandleCreated(object? sender, EventArgs e)
        {
            if (sender is DataGridView dgv)
            {
                ClearSelectionDeferred(dgv);
            }
        }

        private static void Dgv_VisibleChanged(object? sender, EventArgs e)
        {
            if (sender is DataGridView dgv && dgv.Visible)
            {
                ClearSelectionDeferred(dgv);
            }
        }

        private static void UpdateHoverRow(DataGridView dgv, int newRowIndex)
        {
            HoverState state = _hoverStates.GetOrCreateValue(dgv);
            if (state.HoveredRowIndex == newRowIndex) return;

            int oldRowIndex = state.HoveredRowIndex;
            state.HoveredRowIndex = newRowIndex;

            if (oldRowIndex >= 0 && oldRowIndex < dgv.Rows.Count)
            {
                dgv.InvalidateRow(oldRowIndex);
            }
            if (newRowIndex >= 0 && newRowIndex < dgv.Rows.Count)
            {
                dgv.InvalidateRow(newRowIndex);
            }
        }

        private static void Dgv_MouseMove(object? sender, MouseEventArgs e)
        {
            if (sender is not DataGridView dgv) return;
            var hit = dgv.HitTest(e.X, e.Y);
            int rowIndex = hit.Type == DataGridViewHitTestType.Cell ? hit.RowIndex : -1;
            UpdateHoverRow(dgv, rowIndex);
        }

        private static void Dgv_MouseLeave(object? sender, EventArgs e)
        {
            if (sender is DataGridView dgv)
            {
                UpdateHoverRow(dgv, -1);
            }
        }

        private static void Dgv_RowsChanged(object? sender, DataGridViewRowsAddedEventArgs e)
        {
            if (sender is DataGridView dgv) dgv.Invalidate();
        }

        private static void Dgv_RowsRemoved(object? sender, DataGridViewRowsRemovedEventArgs e)
        {
            if (sender is DataGridView dgv) dgv.Invalidate();
        }

        public static void AutoAlignColumns(DataGridView dgv)
        {
            foreach (DataGridViewColumn col in dgv.Columns)
            {
                string colName = col.Name ?? string.Empty;
                string headerText = col.HeaderText ?? string.Empty;

                bool isAttemptCol = colName.StartsWith("Attempt", StringComparison.OrdinalIgnoreCase)
                                    || headerText.StartsWith("Attempt", StringComparison.OrdinalIgnoreCase);

                bool isOverallCol = colName.Equals("Overall", StringComparison.OrdinalIgnoreCase)
                                    || headerText.Equals("Overall", StringComparison.OrdinalIgnoreCase)
                                    || colName.Contains("Overall", StringComparison.OrdinalIgnoreCase)
                                    || headerText.Contains("Overall", StringComparison.OrdinalIgnoreCase);

                bool isCenterCol = isAttemptCol || isOverallCol;

                if (isCenterCol)
                {
                    col.SortMode = DataGridViewColumnSortMode.NotSortable;
                    col.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
                    col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                }
                else
                {
                    col.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleLeft;
                    col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
                }
            }
        }

        private static void Dgv_Paint(object? sender, PaintEventArgs e)
        {
            if (sender is not DataGridView dgv || !dgv.ColumnHeadersVisible) return;

            int headerHeight = dgv.ColumnHeadersHeight;

            // 1. Dark solid border directly under column headers
            using (Pen headerBottomPen = new Pen(Color.FromArgb(32, 32, 32), 3))
            {
                e.Graphics.DrawLine(headerBottomPen, 0, headerHeight - 1, dgv.ClientSize.Width, headerHeight - 1);
            }

            // 2. Check if any data rows are present and visible
            bool hasData = false;
            foreach (DataGridViewRow row in dgv.Rows)
            {
                if (!row.IsNewRow && row.Visible)
                {
                    hasData = true;
                    break;
                }
            }

            // If no data is available, display "No data found." on a clean background
            if (!hasData)
            {
                int contentHeight = dgv.ClientSize.Height - headerHeight;
                if (contentHeight > 0)
                {
                    using (SolidBrush bgBrush = new SolidBrush(Color.FromArgb(48, 48, 48)))
                    {
                        e.Graphics.FillRectangle(bgBrush, 0, headerHeight, dgv.ClientSize.Width, contentHeight);
                    }

                    using (Font font = new Font("Segoe UI", 14F, FontStyle.Regular))
                    using (SolidBrush textBrush = new SolidBrush(Color.FromArgb(120, 120, 120)))
                    using (StringFormat sf = new StringFormat
                    {
                        Alignment = StringAlignment.Center,
                        LineAlignment = StringAlignment.Center
                    })
                    {
                        Rectangle textRect = new Rectangle(0, headerHeight, dgv.ClientSize.Width, contentHeight);
                        e.Graphics.DrawString("No data found.", font, textBrush, textRect, sf);
                    }
                }
            }
        }

        private static void Dgv_CellPainting(object? sender, DataGridViewCellPaintingEventArgs e)
        {
            if (sender is not DataGridView dgv || e.Graphics == null) return;

            // Keep column header colors unchanged even when a row/cell is selected
            if (e.RowIndex == -1 && e.CellStyle != null)
            {
                e.CellStyle.SelectionBackColor = dgv.ColumnHeadersDefaultCellStyle.BackColor;
                e.CellStyle.SelectionForeColor = dgv.ColumnHeadersDefaultCellStyle.ForeColor;
                return;
            }

            // Paint custom row gridlines only for populated rows
            if (e.RowIndex >= 0)
            {
                DataGridViewPaintParts paintParts = e.PaintParts;

                // Remove Windows dotted focus rectangle around selected cells
                if ((paintParts & DataGridViewPaintParts.Focus) != 0)
                {
                    paintParts &= ~DataGridViewPaintParts.Focus;
                }

                e.Paint(e.ClipBounds, paintParts);

                // Draw a light horizontal gridline at the bottom of populated row cells only
                using (Pen pen = new Pen(dgv.GridColor, 1))
                {
                    e.Graphics.DrawLine(pen, e.CellBounds.Left, e.CellBounds.Bottom - 1, e.CellBounds.Right, e.CellBounds.Bottom - 1);
                }

                e.Handled = true;
            }
        }

        private static void Dgv_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (sender is not DataGridView dgv || e.RowIndex < 0 || e.ColumnIndex < 0) return;

            // Apply selection background color when cursor hovers over this row
            if (_hoverStates.TryGetValue(dgv, out HoverState? hoverState) &&
                hoverState.HoveredRowIndex == e.RowIndex &&
                e.CellStyle != null)
            {
                e.CellStyle.BackColor = dgv.DefaultCellStyle.SelectionBackColor;
            }

            if (e.Value == null) return;

            string colName = dgv.Columns[e.ColumnIndex].Name;
            string? headerText = dgv.Columns[e.ColumnIndex].HeaderText;

            // Target status columns ("Overall" or "Status")
            if (colName.Equals("Overall", StringComparison.OrdinalIgnoreCase) ||
                colName.Equals("Status", StringComparison.OrdinalIgnoreCase) ||
                (headerText != null && (headerText.Equals("Overall", StringComparison.OrdinalIgnoreCase) ||
                                         headerText.Equals("Status", StringComparison.OrdinalIgnoreCase))))
            {
                string status = e.Value.ToString()?.Trim().ToUpperInvariant() ?? string.Empty;

                e.CellStyle!.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);

                if (status == "P")
                {
                    Color green = Color.FromArgb(52, 199, 89);
                    e.CellStyle.ForeColor = green;
                    e.CellStyle.SelectionForeColor = green;
                }
                else if (status == "C")
                {
                    Color amber = Color.FromArgb(255, 185, 0);
                    e.CellStyle.ForeColor = amber;
                    e.CellStyle.SelectionForeColor = amber;
                }
                else if (status.Contains("FAIL"))
                {
                    Color red = Color.FromArgb(235, 87, 87);
                    e.CellStyle.ForeColor = red;
                    e.CellStyle.SelectionForeColor = red;
                }
            }
        }

        private static void Dgv_DataBindingComplete(object? sender, DataGridViewBindingCompleteEventArgs e)
        {
            if (sender is DataGridView dgv)
            {
                AutoAlignColumns(dgv);
                dgv.ClearSelection();
                dgv.CurrentCell = null;
            }
        }

        /// <summary>
        /// Parses an attempt score from text (supports "80", "80/100", "80%", etc.).
        /// Returns false if empty, "-", or invalid.
        /// </summary>
        public static bool TryParseScore(object? val, out double score)
        {
            score = 0;
            if (val == null) return false;
            string text = val.ToString()?.Trim() ?? string.Empty;
            if (string.IsNullOrEmpty(text) || text == "-" || text.StartsWith("-/")) return false;

            if (text.Contains('/'))
            {
                string[] parts = text.Split('/');
                if (parts.Length > 0 && double.TryParse(parts[0].Trim(), out score))
                {
                    return true;
                }
                return false;
            }

            text = text.Replace("%", "").Trim();
            return double.TryParse(text, out score);
        }

        /// <summary>
        /// Evaluates overall status: if either attempt has a score of 70 and above,
        /// it is marked as "P". Otherwise, it is marked as "C".
        /// </summary>
        public static string CalculateOverallStatus(object? attempt1, object? attempt2, object? attempt3)
        {
            if (TryParseScore(attempt1, out double s1) && s1 >= 70.0) return "P";
            if (TryParseScore(attempt2, out double s2) && s2 >= 70.0) return "P";
            if (TryParseScore(attempt3, out double s3) && s3 >= 70.0) return "P";

            return "C";
        }

        /// <summary>
        /// Reformats a school year value into "S.Y. YYYY-YYYY".
        /// Returns empty string if no valid school year is detected.
        /// </summary>
        public static string FormatSchoolYear(string? raw)
        {
            if (string.IsNullOrWhiteSpace(raw)) return string.Empty;
            string trimmed = raw.Trim();

            var rangeMatch = Regex.Match(trimmed, @"(\d{4})\s*[-–/]\s*(\d{4})");
            if (rangeMatch.Success)
            {
                return $"S.Y. {rangeMatch.Groups[1].Value}-{rangeMatch.Groups[2].Value}";
            }

            var compactMatch = Regex.Match(trimmed, @"^(\d{4})(\d{4})$");
            if (compactMatch.Success)
            {
                return $"S.Y. {compactMatch.Groups[1].Value}-{compactMatch.Groups[2].Value}";
            }

            var singleMatch = Regex.Match(trimmed, @"\b(20\d{2}|19\d{2})\b");
            if (singleMatch.Success && int.TryParse(singleMatch.Groups[1].Value, out int startYear))
            {
                return $"S.Y. {startYear}-{startYear + 1}";
            }

            return string.Empty;
        }

        /// <summary>
        /// Normalizes term text into "1st Term", "2nd Term", or "3rd Term".
        /// Returns empty string if unrecognized.
        /// </summary>
        public static string FormatTerm(string? raw)
        {
            if (string.IsNullOrWhiteSpace(raw)) return string.Empty;
            string clean = new string(raw.Where(char.IsLetterOrDigit).ToArray()).ToLowerInvariant();

            if (clean == "1" || clean.StartsWith("1st") || clean.Contains("first")) return "1st Term";
            if (clean == "2" || clean.StartsWith("2nd") || clean.Contains("second")) return "2nd Term";
            if (clean == "3" || clean.StartsWith("3rd") || clean.Contains("third")) return "3rd Term";

            return raw.Trim();
        }
    }
}