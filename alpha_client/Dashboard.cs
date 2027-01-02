using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Runtime.InteropServices;

namespace alpha_client
{
    public partial class Dashboard : Form
    {
        int state = 1;
        public Dashboard()
        {
            this.MinimumSize = new Size(600, 300);
            InitializeComponent();
            change(1);
            lbl_user.Text = "User: " + appSettings.username;
        }
        private void LoadControl(UserControl control)
        {
            control.Dock = DockStyle.Fill;
            main_panel.Controls.Clear();
            main_panel.Controls.Add(control);
        }
        private void change(int state)
        {
            switch (state)
            {
                case 1:
                    btn_home.BackgroundImage = Properties.Resources.home_selected;
                    btn_create_job.BackgroundImage = Properties.Resources.create_job_normal;
                    btn_look_up_job.BackgroundImage = Properties.Resources.lookup_job_normal;
                    btn_customer_info.BackgroundImage = Properties.Resources.customers_normal;
                    btn_inventory.BackgroundImage = Properties.Resources.inventory_normal;
                    LoadControl(new DashboardControl());
                    break;
                case 2:
                    btn_home.BackgroundImage = Properties.Resources.home_normal;
                    btn_create_job.BackgroundImage = Properties.Resources.create_job_selected;
                    btn_look_up_job.BackgroundImage = Properties.Resources.lookup_job_normal;
                    btn_customer_info.BackgroundImage = Properties.Resources.customers_normal;
                    btn_inventory.BackgroundImage = Properties.Resources.inventory_normal;
                    LoadControl(new CreateControl());
                    break;
                case 3:
                    btn_home.BackgroundImage = Properties.Resources.home_normal;
                    btn_create_job.BackgroundImage = Properties.Resources.create_job_normal;
                    btn_look_up_job.BackgroundImage = Properties.Resources.lookup_job_selected;
                    btn_customer_info.BackgroundImage = Properties.Resources.customers_normal;
                    btn_inventory.BackgroundImage = Properties.Resources.inventory_normal;
                    LoadControl(new LookupControl());
                    break;
                case 4:
                    btn_home.BackgroundImage = Properties.Resources.home_normal;
                    btn_create_job.BackgroundImage = Properties.Resources.create_job_normal;
                    btn_look_up_job.BackgroundImage = Properties.Resources.lookup_job_normal;
                    btn_customer_info.BackgroundImage = Properties.Resources.customers_selected;
                    btn_inventory.BackgroundImage = Properties.Resources.inventory_normal;
                    LoadControl(new CustomerControl());
                    break;
                case 5:
                    btn_home.BackgroundImage = Properties.Resources.home_normal;
                    btn_create_job.BackgroundImage = Properties.Resources.create_job_normal;
                    btn_look_up_job.BackgroundImage = Properties.Resources.lookup_job_normal;
                    btn_customer_info.BackgroundImage = Properties.Resources.customers_normal;
                    btn_inventory.BackgroundImage = Properties.Resources.inventory_selected;
                    LoadControl(new InventoryControlcs());
                    break;
            }
        }
        private void btn_minimise_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }
        private void btn_maximise_Click(object sender, EventArgs e)
        {
            if (this.WindowState == FormWindowState.Maximized)
            {
                this.WindowState = FormWindowState.Normal;
                btn_maximise.Text = "□";
            }
            else
            {
                this.MaximizedBounds = Screen.FromControl(this).WorkingArea;
                this.WindowState = FormWindowState.Maximized;
                btn_maximise.Text = "❐";
            }

        }
        private void btn_close_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        protected override void WndProc(ref Message m)
        {
            const int WM_NCHITTEST = 0x84;

            const int HTLEFT = 10;
            const int HTRIGHT = 11;
            const int HTTOP = 12;
            const int HTTOPLEFT = 13;
            const int HTTOPRIGHT = 14;
            const int HTBOTTOM = 15;
            const int HTBOTTOMLEFT = 16;
            const int HTBOTTOMRIGHT = 17;

            const int resizeBorder = 8;

            base.WndProc(ref m);

            if (m.Msg == WM_NCHITTEST)
            {
                if (WindowState == FormWindowState.Maximized)
                    return;

                Point cursor = PointToClient(
                    new Point(
                        (short)(m.LParam.ToInt64() & 0xFFFF),
                        (short)((m.LParam.ToInt64() >> 16) & 0xFFFF)
                    )
                );

                bool left = cursor.X <= resizeBorder;
                bool right = cursor.X >= ClientSize.Width - resizeBorder;
                bool top = cursor.Y <= resizeBorder;
                bool bottom = cursor.Y >= ClientSize.Height - resizeBorder;

                if (top && left)
                    m.Result = (IntPtr)HTTOPLEFT;
                else if (top && right)
                    m.Result = (IntPtr)HTTOPRIGHT;
                else if (bottom && left)
                    m.Result = (IntPtr)HTBOTTOMLEFT;
                else if (bottom && right)
                    m.Result = (IntPtr)HTBOTTOMRIGHT;
                else if (left)
                    m.Result = (IntPtr)HTLEFT;
                else if (right)
                    m.Result = (IntPtr)HTRIGHT;
                else if (top)
                    m.Result = (IntPtr)HTTOP;
                else if (bottom)
                    m.Result = (IntPtr)HTBOTTOM;
            }
        }
        [DllImport("user32.dll")]
        public static extern bool ReleaseCapture();

        [DllImport("user32.dll")]
        public static extern IntPtr SendMessage(
            IntPtr hWnd,
            int Msg,
            IntPtr wParam,
            IntPtr lParam
        );

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel1_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                ReleaseCapture();

                SendMessage(
                    this.Handle,
                    0xA1,
                    (IntPtr)0x2,
                    IntPtr.Zero
                );
            }
        }

        private void btn_create_job_Click(object sender, EventArgs e)
        {
            state = 2;
            change(state);
        }

        private void btn_home_Click(object sender, EventArgs e)
        {
            state = 1;
            change(state);
        }

        private void btn_look_up_job_Click(object sender, EventArgs e)
        {
            state = 3;
            change(state);
        }

        private void btn_customer_info_Click(object sender, EventArgs e)
        {
            state = 4;
            change(state);
        }

        private void btn_inventory_Click(object sender, EventArgs e)
        {
            state = 5;
            change(state);
        }
    }
}
