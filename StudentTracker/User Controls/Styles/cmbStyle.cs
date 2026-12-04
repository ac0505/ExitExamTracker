using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace ExitExamTracker.User_Controls.Styles
{
    internal static class cmbStyle
    {
        private static readonly ConditionalWeakTable<ComboBox, Func<object?, bool>> _itemEnabledPredicates = new();

        public static void Apply(ComboBox cmb, Color backColor, bool showBorder = false, Func<object?, bool>? isItemEnabled = null)
        {
            if (cmb == null) return;

            cmb.DropDownStyle = ComboBoxStyle.DropDownList;
            cmb.FlatStyle = FlatStyle.Flat;
            cmb.BackColor = backColor;
            cmb.ForeColor = Color.White;
            cmb.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            cmb.DrawMode = DrawMode.OwnerDrawFixed;
            cmb.ItemHeight = 24;
            cmb.Cursor = Cursors.Hand;

            if (isItemEnabled != null)
            {
                _itemEnabledPredicates.AddOrUpdate(cmb, isItemEnabled);
            }

            cmb.DrawItem -= Cmb_DrawItem;
            cmb.DrawItem += Cmb_DrawItem;

            cmb.DropDown -= Cmb_DropDown;
            cmb.DropDown += Cmb_DropDown;

            void UpdateClipRegion()
            {
                // Clip off the outer 2px native Win32 border so no native box/outline can ever show
                if (cmb.Width > 4 && cmb.Height > 4)
                {
                    cmb.Region = new Region(new Rectangle(2, 2, cmb.Width - 4, cmb.Height - 4));
                }
            }

            void AttachPaintHook()
            {
                UpdateClipRegion();
                if (cmb.IsHandleCreated && NativeWindow.FromHandle(cmb.Handle) == null)
                {
                    new ComboBoxPaintHook(cmb, backColor, showBorder);
                }
            }

            cmb.SizeChanged += (s, e) => UpdateClipRegion();
            cmb.HandleCreated += (s, e) => AttachPaintHook();

            if (cmb.IsHandleCreated)
            {
                AttachPaintHook();
            }
        }

        private static void Cmb_DrawItem(object? sender, DrawItemEventArgs e)
        {
            if (sender is not ComboBox cmb || e.Index < 0) return;

            bool isEnabled = true;
            if (_itemEnabledPredicates.TryGetValue(cmb, out var pred))
            {
                isEnabled = pred(cmb.Items[e.Index]);
            }

            bool isEditBox = (e.State & DrawItemState.ComboBoxEdit) == DrawItemState.ComboBoxEdit;
            bool isSelected = isEnabled && !isEditBox && (e.State & DrawItemState.Selected) == DrawItemState.Selected;

            Color bg = isSelected ? Color.FromArgb(73, 82, 90) : cmb.BackColor;
            Color fg = isEnabled ? Color.White : Color.FromArgb(110, 110, 110);

            using (SolidBrush bgBrush = new SolidBrush(bg))
            {
                e.Graphics.FillRectangle(bgBrush, e.Bounds);
            }

            string text = cmb.GetItemText(cmb.Items[e.Index]) ?? string.Empty;
            Rectangle textRect = new Rectangle(e.Bounds.X + 8, e.Bounds.Y, Math.Max(0, e.Bounds.Width - 16), e.Bounds.Height);
            TextRenderer.DrawText(
                e.Graphics,
                text,
                cmb.Font,
                textRect,
                fg,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis
            );
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct COMBOBOXINFO
        {
            public int cbSize;
            public RECT_NATIVE rcItem;
            public RECT_NATIVE rcButton;
            public int stateButton;
            public IntPtr hwndCombo;
            public IntPtr hwndItem;
            public IntPtr hwndList;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct RECT_NATIVE
        {
            public int Left;
            public int Top;
            public int Right;
            public int Bottom;
        }

        [DllImport("user32.dll")]
        private static extern bool GetComboBoxInfo(IntPtr hwndCombo, ref COMBOBOXINFO pcbi);

        [DllImport("user32.dll", CharSet = CharSet.Auto)]
        private static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, IntPtr lParam);

        private static void Cmb_DropDown(object? sender, EventArgs e)
        {
            if (sender is not ComboBox cmb || !cmb.IsHandleCreated) return;
            if (!_itemEnabledPredicates.TryGetValue(cmb, out _)) return;

            var cbi = new COMBOBOXINFO { cbSize = Marshal.SizeOf<COMBOBOXINFO>() };
            if (GetComboBoxInfo(cmb.Handle, ref cbi) && cbi.hwndList != IntPtr.Zero)
            {
                if (NativeWindow.FromHandle(cbi.hwndList) == null)
                {
                    new ComboListHook(cmb, cbi.hwndList);
                }
            }
        }

        private sealed class ComboListHook : NativeWindow
        {
            private const int WM_LBUTTONDOWN = 0x0201;
            private const int WM_LBUTTONUP = 0x0202;
            private const int WM_NCDESTROY = 0x0082;
            private const int LB_ITEMFROMPOINT = 0x01A9;

            private readonly ComboBox _cmb;

            public ComboListHook(ComboBox cmb, IntPtr hwndList)
            {
                _cmb = cmb;
                AssignHandle(hwndList);
            }

            protected override void WndProc(ref Message m)
            {
                if (m.Msg == WM_LBUTTONDOWN || m.Msg == WM_LBUTTONUP)
                {
                    int res = unchecked((int)SendMessage(Handle, LB_ITEMFROMPOINT, IntPtr.Zero, m.LParam).ToInt64());
                    int index = res & 0xFFFF;
                    bool outside = (res >> 16) != 0;

                    if (!outside && index >= 0 && index < _cmb.Items.Count &&
                        _itemEnabledPredicates.TryGetValue(_cmb, out var pred) &&
                        !pred(_cmb.Items[index]))
                    {
                        // Swallow click on inactive item so it cannot be clicked
                        return;
                    }
                }

                if (m.Msg == WM_NCDESTROY)
                {
                    ReleaseHandle();
                }

                base.WndProc(ref m);
            }
        }

        private sealed class ComboBoxPaintHook : NativeWindow
        {
            private const int WM_SETFOCUS = 0x0007;
            private const int WM_KILLFOCUS = 0x0008;
            private const int WM_PAINT = 0x000F;
            private const int WM_ERASEBKGND = 0x0014;
            private const int WM_NCDESTROY = 0x0082;
            private const int WM_NCPAINT = 0x0085;
            private const int WM_MOUSEMOVE = 0x0200;
            private const int WM_LBUTTONDOWN = 0x0201;
            private const int WM_LBUTTONUP = 0x0202;
            private const int WM_CAPTURECHANGED = 0x0215;
            private const int WM_MOUSELEAVE = 0x02A3;
            private const int WM_PRINTCLIENT = 0x0318;

            [StructLayout(LayoutKind.Sequential)]
            private struct PAINTSTRUCT
            {
                public IntPtr hdc;
                public bool fErase;
                public RECT rcPaint;
                public bool fRestore;
                public bool fIncUpdate;
                [MarshalAs(UnmanagedType.ByValArray, SizeConst = 32)]
                public byte[] rgbReserved;
            }

            [StructLayout(LayoutKind.Sequential)]
            private struct RECT
            {
                public int Left;
                public int Top;
                public int Right;
                public int Bottom;
            }

            [DllImport("user32.dll")]
            private static extern IntPtr BeginPaint(IntPtr hWnd, out PAINTSTRUCT lpPaint);

            [DllImport("user32.dll")]
            private static extern bool EndPaint(IntPtr hWnd, ref PAINTSTRUCT lpPaint);

            [DllImport("user32.dll")]
            private static extern IntPtr GetWindowDC(IntPtr hWnd);

            [DllImport("user32.dll")]
            private static extern int ReleaseDC(IntPtr hWnd, IntPtr hDC);

            private readonly ComboBox _cmb;
            private readonly Color _backColor;
            private readonly bool _showBorder;

            public ComboBoxPaintHook(ComboBox cmb, Color backColor, bool showBorder)
            {
                _cmb = cmb;
                _backColor = backColor;
                _showBorder = showBorder;
                AssignHandle(cmb.Handle);
            }

            private void DrawBorderlessCombo(Graphics g)
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;

                Color bg = _showBorder ? _backColor : (_cmb.Parent?.BackColor ?? _backColor);
                Rectangle rect = new Rectangle(0, 0, _cmb.Width, _cmb.Height);

                using (SolidBrush bgBrush = new SolidBrush(bg))
                {
                    g.FillRectangle(bgBrush, rect);
                }

                if (_showBorder)
                {
                    using (Pen borderPen = new Pen(Color.FromArgb(64, 64, 64), 1f))
                    {
                        g.DrawRectangle(borderPen, 2, 2, Math.Max(0, _cmb.Width - 5), Math.Max(0, _cmb.Height - 5));
                    }
                }

                // Draw white text
                string displayText = _cmb.SelectedIndex >= 0
                    ? (_cmb.GetItemText(_cmb.Items[_cmb.SelectedIndex]) ?? string.Empty)
                    : _cmb.Text;

                int arrowCenterX = _cmb.Width - 11;
                int arrowCenterY = _cmb.Height / 2;

                Rectangle textRect = _showBorder
                    ? new Rectangle(10, 0, Math.Max(0, arrowCenterX - 18), _cmb.Height)
                    : new Rectangle(2, 0, Math.Max(0, arrowCenterX - 11), _cmb.Height);

                TextFormatFlags flags = (_showBorder ? TextFormatFlags.Left : TextFormatFlags.Right)
                    | TextFormatFlags.VerticalCenter
                    | TextFormatFlags.EndEllipsis;

                TextRenderer.DrawText(
                    g,
                    displayText,
                    _cmb.Font,
                    textRect,
                    Color.White,
                    flags
                );

                // 3. Draw white downward chevron arrow
                Point[] arrowPoints =
                {
                    new Point(arrowCenterX - 4, arrowCenterY - 2),
                    new Point(arrowCenterX, arrowCenterY + 2),
                    new Point(arrowCenterX + 4, arrowCenterY - 2)
                };

                using (Pen arrowPen = new Pen(Color.White, 1.75F))
                {
                    arrowPen.StartCap = LineCap.Round;
                    arrowPen.EndCap = LineCap.Round;
                    arrowPen.LineJoin = LineJoin.Round;
                    g.DrawLines(arrowPen, arrowPoints);
                }
            }

            private void PaintDirect()
            {
                if (Handle == IntPtr.Zero || _cmb.IsDisposed) return;

                IntPtr hdc = GetWindowDC(Handle);
                if (hdc == IntPtr.Zero) return;

                try
                {
                    using Graphics g = Graphics.FromHdc(hdc);
                    DrawBorderlessCombo(g);
                }
                finally
                {
                    ReleaseDC(Handle, hdc);
                }
            }

            protected override void WndProc(ref Message m)
            {
                if (m.Msg == WM_ERASEBKGND)
                {
                    m.Result = new IntPtr(1);
                    return;
                }

                if (m.Msg == WM_NCPAINT)
                {
                    PaintDirect();
                    return;
                }

                if (m.Msg == WM_PAINT)
                {
                    PAINTSTRUCT ps = default;
                    IntPtr hdc = BeginPaint(Handle, out ps);
                    try
                    {
                        using Graphics g = Graphics.FromHdc(hdc);
                        DrawBorderlessCombo(g);
                    }
                    finally
                    {
                        EndPaint(Handle, ref ps);
                    }
                    return;
                }

                if (m.Msg == WM_PRINTCLIENT && m.WParam != IntPtr.Zero)
                {
                    using Graphics g = Graphics.FromHdc(m.WParam);
                    DrawBorderlessCombo(g);
                    return;
                }

                if (m.Msg == WM_NCDESTROY)
                {
                    ReleaseHandle();
                }

                base.WndProc(ref m);

                // Overwrite any direct GetDC border/button painting performed by ComCtl32 on hover, click, or focus
                if (m.Msg == WM_MOUSEMOVE ||
                    m.Msg == WM_MOUSELEAVE ||
                    m.Msg == WM_LBUTTONDOWN ||
                    m.Msg == WM_LBUTTONUP ||
                    m.Msg == WM_SETFOCUS ||
                    m.Msg == WM_KILLFOCUS ||
                    m.Msg == WM_CAPTURECHANGED)
                {
                    PaintDirect();
                }
            }
        }
    }
}
