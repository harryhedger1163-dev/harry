using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace alpha_client   // change to your project's namespace
{
    // Inherit from this instead of Form to get a dark, custom border
    public class DarkForm : Form
    {
        // Change these to restyle the border
        static readonly Color BorderColor = ColorTranslator.FromHtml("#1D4ED8");
        static readonly Color BarColor = Color.Transparent;
        const int BorderSize = 4;

        readonly Panel titleBar = new Panel { Dock = DockStyle.Top, Height = 36, BackColor = BarColor };
        readonly Label titleLabel = new Label { Dock = DockStyle.Fill, ForeColor = Color.White, TextAlign = ContentAlignment.MiddleLeft, Padding = new Padding(0, 0, 0, 0) };
        readonly Button maxButton;

        [DllImport("user32.dll")]
        static extern bool ReleaseCapture();

        [DllImport("user32.dll")]
        static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, IntPtr lParam);

        public DarkForm()
        {
            FormBorderStyle = FormBorderStyle.None;
            BackColor = BorderColor;              // shows through the padding as the border
            Padding = new Padding(BorderSize, 0, BorderSize, BorderSize);

            var minButton = BarButton("\u2014", Color.FromArgb(40, 60, 100));
            maxButton = BarButton("\u25A1", Color.FromArgb(40, 60, 100));
            var closeButton = BarButton("\u2715", Color.FromArgb(196, 43, 28));

            minButton.Click += (sender, e) => WindowState = FormWindowState.Minimized;
            maxButton.Click += (sender, e) => ToggleMaximise();
            closeButton.Click += (sender, e) => Close();

            titleBar.Controls.Add(titleLabel);
            titleBar.Controls.Add(minButton);
            titleBar.Controls.Add(maxButton);
            titleBar.Controls.Add(closeButton);
            titleLabel.MouseDown += DragWindow;
            Controls.Add(titleBar);
        }

        static Button BarButton(string symbol, Color hover)
        {
            var button = new Button
            {
                Text = symbol,
                Dock = DockStyle.Right,
                Width = 46,
                TabStop = false,
                FlatStyle = FlatStyle.Flat,
                ForeColor = Color.White,
                BackColor = BarColor,
                Font = new Font("Segoe UI Symbol", 10)
            };
            button.FlatAppearance.BorderSize = 0;
            button.FlatAppearance.MouseOverBackColor = hover;
            return button;
        }

        void DragWindow(object sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left) return;

            if (e.Clicks == 2)
            {
                ToggleMaximise();
            }
            else if (WindowState != FormWindowState.Maximized)
            {
                ReleaseCapture();
                SendMessage(Handle, 0xA1, (IntPtr)2, IntPtr.Zero);   // act like a title bar drag
            }
        }

        void ToggleMaximise()
        {
            if (!MaximizeBox) return;

            if (WindowState == FormWindowState.Maximized)
            {
                WindowState = FormWindowState.Normal;
            }
            else
            {
                // Stop a borderless window covering the taskbar
                var screen = Screen.FromHandle(Handle);
                var area = screen.WorkingArea;
                area.Offset(-screen.Bounds.X, -screen.Bounds.Y);
                MaximizedBounds = area;
                WindowState = FormWindowState.Maximized;
            }
        }

        protected override void OnLoad(EventArgs e)
        {
            titleBar.SendToBack();   // dock the title bar first, so it spans the full width
            maxButton.Visible = MaximizeBox;
            base.OnLoad(e);
        }

        protected override void OnTextChanged(EventArgs e)
        {
            base.OnTextChanged(e);
            titleLabel.Text = Text;
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            Padding = WindowState == FormWindowState.Maximized
    ? Padding.Empty
    : new Padding(BorderSize, 0, BorderSize, BorderSize);
        }

        protected override CreateParams CreateParams
        {
            get
            {
                var cp = base.CreateParams;
                cp.Style |= 0x20000;   // lets a taskbar click minimise the window
                return cp;
            }
        }

        // Resizing by dragging the border
        protected override void WndProc(ref Message m)
        {
            base.WndProc(ref m);

            const int WM_NCHITTEST = 0x84;
            if (m.Msg != WM_NCHITTEST || (int)m.Result != 1 || WindowState == FormWindowState.Maximized)
                return;

            long lp = m.LParam.ToInt64();
            var p = PointToClient(new Point(unchecked((short)lp), unchecked((short)(lp >> 16))));
            bool left = p.X < BorderSize, right = p.X >= ClientSize.Width - BorderSize;
            bool top = p.Y < BorderSize, bottom = p.Y >= ClientSize.Height - BorderSize;

            int hit = 0;
            if (top && left) hit = 13;
            else if (top && right) hit = 14;
            else if (bottom && left) hit = 16;
            else if (bottom && right) hit = 17;
            else if (left) hit = 10;
            else if (right) hit = 11;
            else if (top) hit = 12;
            else if (bottom) hit = 15;

            if (hit != 0) m.Result = (IntPtr)hit;
        }
    }
}