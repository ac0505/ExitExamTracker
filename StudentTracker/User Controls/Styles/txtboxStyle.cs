using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace ExitExamTracker.User_Controls.Styles
{
    internal static class txtboxStyle
    {
        private sealed class ErrorState
        {
            public string? ErrorMessage;
            public Label? ErrorLabel;
        }

        private static readonly ConditionalWeakTable<TextBox, ErrorState> _errorStates = new();

        // Colors requested
        private static readonly Color BackgroundColor = Color.FromArgb(48, 48, 48); // #303030
        private static readonly Color BorderColor = Color.FromArgb(64, 64, 64);     // #404040
        private static readonly Color ErrorBorderColor = Color.FromArgb(220, 60, 60);
        private static readonly Color TextColor = Color.White;
        private const float SearchFontSize = 9.5f;
        private const int HorizontalPadding = 10;
        private const int VerticalPadding = 8;

        // Win32 API to remove the default 3D/Single border so we can draw our own
        [DllImport("user32.dll", SetLastError = true)]
        private static extern int GetWindowLong(IntPtr hWnd, int nIndex);
        [DllImport("user32.dll")]
        private static extern int SetWindowLong(IntPtr hWnd, int nIndex, int dwNewLong);
        private const int GWL_EXSTYLE = -20;
        private const int WS_EX_CLIENTEDGE = 0x00000200;

        /// <summary>
        /// Applies the requested dark, 10px border-radius, #404040 border style to a TextBox.
        /// </summary>
        public static void Apply(TextBox textBox, string placeholderText = "")
        {
            if (textBox == null) return;

            // 1. Remove standard OS borders entirely
            textBox.BorderStyle = BorderStyle.None;
            int exStyle = GetWindowLong(textBox.Handle, GWL_EXSTYLE);
            SetWindowLong(textBox.Handle, GWL_EXSTYLE, exStyle & ~WS_EX_CLIENTEDGE);

            // 2. Set Font, Colors & Alignment
            textBox.Font = new Font("Segoe UI", SearchFontSize, FontStyle.Regular);
            textBox.BackColor = BackgroundColor;
            textBox.ForeColor = TextColor;
            textBox.Multiline = false;

            // 3. Native PlaceholderText (keeps TextBox.Text empty so TextChanged filtering isn't falsely triggered)
            if (!string.IsNullOrEmpty(placeholderText))
            {
                textBox.PlaceholderText = placeholderText;
            }

            // 4. Draw Rounded Border & Background via Parent Control
            if (textBox.Parent != null)
            {
                textBox.Parent.Paint += (sender, paintEventArgs) =>
                {
                    // Expand the boundaries to create clean padding around the text box
                    Rectangle bounds = new Rectangle(
                        textBox.Location.X - HorizontalPadding,
                        textBox.Location.Y - VerticalPadding,
                        textBox.Width + (HorizontalPadding * 2),
                        textBox.Height + (VerticalPadding * 2)
                    );

                    paintEventArgs.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

                    // Fill rounded background
                    using (GraphicsPath path = GetRoundedRectanglePath(bounds, 10))
                    {
                        using (SolidBrush brush = new SolidBrush(BackgroundColor))
                        {
                            paintEventArgs.Graphics.FillPath(brush, path);
                        }

                        // Draw border (#404040 normally, red when validation error is active)
                        Color activeBorder = _errorStates.TryGetValue(textBox, out var err) && !string.IsNullOrEmpty(err.ErrorMessage)
                            ? ErrorBorderColor
                            : BorderColor;

                        using (Pen pen = new Pen(activeBorder, 1f))
                        {
                            paintEventArgs.Graphics.DrawPath(pen, path);
                        }
                    }
                };

                textBox.TextChanged += (s, e) =>
                {
                    if (_errorStates.TryGetValue(textBox, out var err) && !string.IsNullOrEmpty(err.ErrorMessage))
                    {
                        SetError(textBox, null);
                    }
                };
                textBox.LocationChanged += (s, e) => textBox.Parent?.Invalidate();
                textBox.SizeChanged += (s, e) => textBox.Parent?.Invalidate();

                // Request parent redraw on startup or size changes
                textBox.Parent.Invalidate();
            }
        }

        public static void SetError(TextBox textBox, string? errorMessage)
        {
            if (textBox == null) return;

            ErrorState state = _errorStates.GetOrCreateValue(textBox);
            state.ErrorMessage = string.IsNullOrWhiteSpace(errorMessage) ? null : errorMessage.Trim();

            if (textBox.Parent != null)
            {
                if (state.ErrorLabel == null)
                {
                    state.ErrorLabel = new Label
                    {
                        AutoSize = true,
                        Font = new Font("Segoe UI", 7.5F, FontStyle.Regular),
                        ForeColor = ErrorBorderColor,
                        BackColor = Color.Transparent,
                        Visible = false
                    };
                    textBox.Parent.Controls.Add(state.ErrorLabel);
                    state.ErrorLabel.BringToFront();
                }

                if (!string.IsNullOrEmpty(state.ErrorMessage))
                {
                    state.ErrorLabel.Text = state.ErrorMessage;
                    state.ErrorLabel.Location = new Point(
                        textBox.Location.X - HorizontalPadding + 2,
                        textBox.Bottom + VerticalPadding + 2
                    );
                    state.ErrorLabel.Visible = true;
                }
                else
                {
                    state.ErrorLabel.Visible = false;
                }

                textBox.Parent.Invalidate();
            }
        }

        // Helper to generate the 10px rounded path
        private static GraphicsPath GetRoundedRectanglePath(Rectangle bounds, int radius)
        {
            GraphicsPath path = new GraphicsPath();
            int diameter = radius * 2;

            // Keep sizes valid
            if (diameter > bounds.Width) diameter = bounds.Width;
            if (diameter > bounds.Height) diameter = bounds.Height;

            Rectangle arc = new Rectangle(bounds.Location, new Size(diameter, diameter));

            // Top-Left Arc
            path.AddArc(arc, 180, 90);

            // Top-Right Arc
            arc.X = bounds.Right - diameter;
            path.AddArc(arc, 270, 90);

            // Bottom-Right Arc
            arc.Y = bounds.Bottom - diameter;
            path.AddArc(arc, 0, 90);

            // Bottom-Left Arc
            arc.X = bounds.Left;
            path.AddArc(arc, 90, 90);

            path.CloseFigure();
            return path;
        }
    }
}