using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace ExitExamTracker.User_Controls.Styles
{
    internal class navBtnStyle
    {
        // Styling configurations
        private static readonly Color SelectedTextColor = Color.White;
        private static readonly Color DefaultTextColor = Color.FromArgb(170, 175, 180); // Subdued off-white/gray
        private static readonly Color HoverBgColor = Color.FromArgb(50, 50, 50);      // Subtle hover feedback
        private static readonly Color ActiveBorderColor = Color.White;
        private const int BorderThickness = 2   ; // Thickness of the bottom border

        // Keeps track of the active button
        private static Button? _currentActiveButton;

        /// <s  ummary>
        /// Registers navigation buttons and automatically handles visual states (Clicks & Borders).
        /// </summary>
        public static void Initialize(IEnumerable<Button> buttons, Button defaultSelected)
        {
            foreach (var btn in buttons)
            {
                // Ensure the base properties are flat & visually uniform
                btn.FlatStyle = FlatStyle.Flat;
                btn.FlatAppearance.BorderSize = 0;
                btn.FlatAppearance.MouseDownBackColor = Color.Transparent;
                btn.FlatAppearance.MouseOverBackColor = HoverBgColor;
                btn.BackColor = Color.Transparent; // Set to parent background
                btn.ForeColor = DefaultTextColor;
                btn.Cursor = Cursors.Hand;

                // Hook up the paint handler to dynamically draw the thick white bottom border
                btn.Paint -= Button_Paint;
                btn.Paint += Button_Paint;

                // Handle Hover transitions
                btn.MouseEnter += (s, e) => { if (btn != _currentActiveButton) btn.ForeColor = SelectedTextColor; };
                btn.MouseLeave += (s, e) => { if (btn != _currentActiveButton) btn.ForeColor = DefaultTextColor; };

                // Set Click registration to trigger visual updates
                btn.Click += (s, e) =>
                {
                    SetActive(btn);
                };
            }

            // Select the initial starting button on load
            SetActive(defaultSelected);
        }

        private static void SetActive(Button targetButton)
        {
            if (_currentActiveButton == targetButton) return;

            var oldActive = _currentActiveButton;
            _currentActiveButton = targetButton;

            // Revert previous button styling
            if (oldActive != null)
            {
                oldActive.ForeColor = DefaultTextColor;
                oldActive.Font = new Font(oldActive.Font, FontStyle.Regular);
                oldActive.Invalidate(); // Redraws to remove bottom border
            }

            // Apply selected button styling
            if (_currentActiveButton != null)
            {
                _currentActiveButton.ForeColor = SelectedTextColor;
                _currentActiveButton.Font = new Font(_currentActiveButton.Font, FontStyle.Bold);
                _currentActiveButton.Invalidate(); // Redraws to paint bottom border
            }
        }

        private static void Button_Paint(object? sender, PaintEventArgs e)
        {
            if (sender is not Button btn) return;

            // Paint custom border only if the button is currently active
            if (btn == _currentActiveButton)
            {
                using (var brush = new SolidBrush(ActiveBorderColor))
                {
                    // Draw at the very bottom edge of the button
                    e.Graphics.FillRectangle(
                        brush,
                        0,
                        btn.Height - BorderThickness,
                        btn.Width,
                        BorderThickness
                    );
                }
            }
        }
    }
}