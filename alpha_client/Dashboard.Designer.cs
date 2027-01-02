namespace alpha_client
{
    partial class Dashboard
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Dashboard));
            panel1 = new Panel();
            windowButtonsPanel = new FlowLayoutPanel();
            btn_minimise = new Button();
            btn_maximise = new Button();
            btn_close = new Button();
            label1 = new Label();
            pictureBox1 = new PictureBox();
            sidePanel = new Panel();
            lbl_user = new Label();
            navigationPanel = new FlowLayoutPanel();
            btn_home = new Button();
            btn_create_job = new Button();
            btn_look_up_job = new Button();
            btn_customer_info = new Button();
            btn_inventory = new Button();
            main_panel = new Panel();
            panel1.SuspendLayout();
            windowButtonsPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            sidePanel.SuspendLayout();
            navigationPanel.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panel1.BackColor = Color.FromArgb(27, 34, 50);
            panel1.Controls.Add(windowButtonsPanel);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(pictureBox1);
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(1175, 45);
            panel1.TabIndex = 0;
            panel1.Paint += panel1_Paint;
            panel1.MouseDown += panel1_MouseDown;
            // 
            // windowButtonsPanel
            // 
            windowButtonsPanel.Controls.Add(btn_minimise);
            windowButtonsPanel.Controls.Add(btn_maximise);
            windowButtonsPanel.Controls.Add(btn_close);
            windowButtonsPanel.Dock = DockStyle.Right;
            windowButtonsPanel.Location = new Point(1040, 0);
            windowButtonsPanel.Margin = new Padding(0);
            windowButtonsPanel.Name = "windowButtonsPanel";
            windowButtonsPanel.Size = new Size(135, 45);
            windowButtonsPanel.TabIndex = 2;
            windowButtonsPanel.WrapContents = false;
            // 
            // btn_minimise
            // 
            btn_minimise.FlatAppearance.BorderSize = 0;
            btn_minimise.FlatStyle = FlatStyle.Flat;
            btn_minimise.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btn_minimise.ForeColor = Color.FromArgb(232, 237, 245);
            btn_minimise.Location = new Point(0, 0);
            btn_minimise.Margin = new Padding(0);
            btn_minimise.Name = "btn_minimise";
            btn_minimise.Size = new Size(45, 45);
            btn_minimise.TabIndex = 0;
            btn_minimise.Text = "−";
            btn_minimise.UseVisualStyleBackColor = true;
            btn_minimise.Click += btn_minimise_Click;
            // 
            // btn_maximise
            // 
            btn_maximise.FlatAppearance.BorderSize = 0;
            btn_maximise.FlatStyle = FlatStyle.Flat;
            btn_maximise.Font = new Font("Segoe UI", 12F);
            btn_maximise.ForeColor = Color.FromArgb(232, 237, 245);
            btn_maximise.Location = new Point(45, 0);
            btn_maximise.Margin = new Padding(0);
            btn_maximise.Name = "btn_maximise";
            btn_maximise.Size = new Size(45, 45);
            btn_maximise.TabIndex = 1;
            btn_maximise.Text = "□";
            btn_maximise.UseVisualStyleBackColor = true;
            btn_maximise.Click += btn_maximise_Click;
            // 
            // btn_close
            // 
            btn_close.FlatAppearance.BorderSize = 0;
            btn_close.FlatStyle = FlatStyle.Flat;
            btn_close.Font = new Font("Segoe UI", 12F);
            btn_close.ForeColor = Color.Red;
            btn_close.Location = new Point(90, 0);
            btn_close.Margin = new Padding(0);
            btn_close.Name = "btn_close";
            btn_close.Size = new Size(45, 45);
            btn_close.TabIndex = 2;
            btn_close.Text = "×";
            btn_close.UseVisualStyleBackColor = true;
            btn_close.Click += btn_close_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            label1.ForeColor = Color.White;
            label1.Location = new Point(55, 8);
            label1.Name = "label1";
            label1.Size = new Size(114, 28);
            label1.TabIndex = 1;
            label1.Text = "Dashboard";
            // 
            // pictureBox1
            // 
            pictureBox1.BackColor = Color.Transparent;
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(15, 8);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(30, 30);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // sidePanel
            // 
            sidePanel.BackColor = Color.FromArgb(21, 31, 48);
            sidePanel.Controls.Add(lbl_user);
            sidePanel.Controls.Add(navigationPanel);
            sidePanel.Dock = DockStyle.Left;
            sidePanel.Location = new Point(0, 0);
            sidePanel.Name = "sidePanel";
            sidePanel.Size = new Size(220, 712);
            sidePanel.TabIndex = 1;
            // 
            // lbl_user
            // 
            lbl_user.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lbl_user.AutoSize = true;
            lbl_user.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lbl_user.ForeColor = Color.White;
            lbl_user.Location = new Point(15, 652);
            lbl_user.Name = "lbl_user";
            lbl_user.Size = new Size(68, 30);
            lbl_user.TabIndex = 1;
            lbl_user.Text = "User: ";
            // 
            // navigationPanel
            // 
            navigationPanel.Controls.Add(btn_home);
            navigationPanel.Controls.Add(btn_create_job);
            navigationPanel.Controls.Add(btn_look_up_job);
            navigationPanel.Controls.Add(btn_customer_info);
            navigationPanel.Controls.Add(btn_inventory);
            navigationPanel.Dock = DockStyle.Top;
            navigationPanel.FlowDirection = FlowDirection.TopDown;
            navigationPanel.Location = new Point(0, 0);
            navigationPanel.Name = "navigationPanel";
            navigationPanel.Padding = new Padding(10, 80, 10, 0);
            navigationPanel.Size = new Size(220, 420);
            navigationPanel.TabIndex = 0;
            navigationPanel.WrapContents = false;
            // 
            // btn_home
            // 
            btn_home.BackgroundImage = Properties.Resources.home_selected;
            btn_home.BackgroundImageLayout = ImageLayout.Zoom;
            btn_home.FlatAppearance.BorderSize = 0;
            btn_home.FlatStyle = FlatStyle.Flat;
            btn_home.Font = new Font("Segoe UI", 11F);
            btn_home.ForeColor = Color.FromArgb(232, 237, 245);
            btn_home.ImageAlign = ContentAlignment.MiddleLeft;
            btn_home.Location = new Point(10, 84);
            btn_home.Margin = new Padding(0, 4, 0, 4);
            btn_home.Name = "btn_home";
            btn_home.Padding = new Padding(15, 0, 0, 0);
            btn_home.Size = new Size(200, 55);
            btn_home.TabIndex = 0;
            btn_home.TextAlign = ContentAlignment.MiddleLeft;
            btn_home.UseVisualStyleBackColor = true;
            btn_home.Click += btn_home_Click;
            // 
            // btn_create_job
            // 
            btn_create_job.BackgroundImage = Properties.Resources.create_job_normal;
            btn_create_job.BackgroundImageLayout = ImageLayout.Zoom;
            btn_create_job.FlatAppearance.BorderSize = 0;
            btn_create_job.FlatStyle = FlatStyle.Flat;
            btn_create_job.Font = new Font("Segoe UI", 11F);
            btn_create_job.ForeColor = Color.FromArgb(232, 237, 245);
            btn_create_job.Location = new Point(10, 147);
            btn_create_job.Margin = new Padding(0, 4, 0, 4);
            btn_create_job.Name = "btn_create_job";
            btn_create_job.Padding = new Padding(15, 0, 0, 0);
            btn_create_job.Size = new Size(200, 55);
            btn_create_job.TabIndex = 1;
            btn_create_job.TextAlign = ContentAlignment.MiddleLeft;
            btn_create_job.UseVisualStyleBackColor = true;
            btn_create_job.Click += btn_create_job_Click;
            // 
            // btn_look_up_job
            // 
            btn_look_up_job.BackgroundImage = Properties.Resources.lookup_job_normal;
            btn_look_up_job.BackgroundImageLayout = ImageLayout.Zoom;
            btn_look_up_job.FlatAppearance.BorderSize = 0;
            btn_look_up_job.FlatStyle = FlatStyle.Flat;
            btn_look_up_job.Font = new Font("Segoe UI", 11F);
            btn_look_up_job.ForeColor = Color.FromArgb(232, 237, 245);
            btn_look_up_job.Location = new Point(10, 210);
            btn_look_up_job.Margin = new Padding(0, 4, 0, 4);
            btn_look_up_job.Name = "btn_look_up_job";
            btn_look_up_job.Padding = new Padding(15, 0, 0, 0);
            btn_look_up_job.Size = new Size(200, 55);
            btn_look_up_job.TabIndex = 2;
            btn_look_up_job.TextAlign = ContentAlignment.MiddleLeft;
            btn_look_up_job.UseVisualStyleBackColor = true;
            btn_look_up_job.Click += btn_look_up_job_Click;
            // 
            // btn_customer_info
            // 
            btn_customer_info.BackgroundImage = Properties.Resources.customers_normal;
            btn_customer_info.BackgroundImageLayout = ImageLayout.Zoom;
            btn_customer_info.FlatAppearance.BorderSize = 0;
            btn_customer_info.FlatStyle = FlatStyle.Flat;
            btn_customer_info.Font = new Font("Segoe UI", 11F);
            btn_customer_info.ForeColor = Color.FromArgb(232, 237, 245);
            btn_customer_info.Location = new Point(10, 273);
            btn_customer_info.Margin = new Padding(0, 4, 0, 4);
            btn_customer_info.Name = "btn_customer_info";
            btn_customer_info.Padding = new Padding(15, 0, 0, 0);
            btn_customer_info.Size = new Size(200, 55);
            btn_customer_info.TabIndex = 3;
            btn_customer_info.TextAlign = ContentAlignment.MiddleLeft;
            btn_customer_info.UseVisualStyleBackColor = true;
            btn_customer_info.Click += btn_customer_info_Click;
            // 
            // btn_inventory
            // 
            btn_inventory.BackgroundImage = Properties.Resources.inventory_normal;
            btn_inventory.BackgroundImageLayout = ImageLayout.Zoom;
            btn_inventory.FlatAppearance.BorderSize = 0;
            btn_inventory.FlatStyle = FlatStyle.Flat;
            btn_inventory.Font = new Font("Segoe UI", 11F);
            btn_inventory.ForeColor = Color.FromArgb(232, 237, 245);
            btn_inventory.Location = new Point(10, 336);
            btn_inventory.Margin = new Padding(0, 4, 0, 4);
            btn_inventory.Name = "btn_inventory";
            btn_inventory.Padding = new Padding(15, 0, 0, 0);
            btn_inventory.Size = new Size(200, 55);
            btn_inventory.TabIndex = 4;
            btn_inventory.TextAlign = ContentAlignment.MiddleLeft;
            btn_inventory.UseVisualStyleBackColor = true;
            btn_inventory.Click += btn_inventory_Click;
            // 
            // main_panel
            // 
            main_panel.Dock = DockStyle.Fill;
            main_panel.Location = new Point(220, 0);
            main_panel.Name = "main_panel";
            main_panel.Padding = new Padding(15, 0, 0, 0);
            main_panel.Size = new Size(955, 712);
            main_panel.TabIndex = 2;
            // 
            // Dashboard
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(16, 23, 36);
            ClientSize = new Size(1175, 712);
            Controls.Add(panel1);
            Controls.Add(main_panel);
            Controls.Add(sidePanel);
            FormBorderStyle = FormBorderStyle.None;
            Name = "Dashboard";
            Text = "Dashboard";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            windowButtonsPanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            sidePanel.ResumeLayout(false);
            sidePanel.PerformLayout();
            navigationPanel.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private PictureBox pictureBox1;
        private Label label1;
        private FlowLayoutPanel windowButtonsPanel;
        private Button btn_minimise;
        private Button btn_maximise;
        private Button btn_close;
        private Panel sidePanel;
        private FlowLayoutPanel navigationPanel;
        private Button btn_home;
        private Button btn_create_job;
        private Button btn_look_up_job;
        private Button btn_customer_info;
        private Button btn_inventory;
        private Panel main_panel;
        private Label lbl_user;
    }
}