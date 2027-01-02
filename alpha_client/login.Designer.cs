namespace alpha_client
{
    partial class login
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
            tb_username = new TextBox();
            submit = new Button();
            tb_password = new TextBox();
            panel1 = new Panel();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // tb_username
            // 
            tb_username.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            tb_username.BackColor = Color.FromArgb(42, 45, 52);
            tb_username.BorderStyle = BorderStyle.FixedSingle;
            tb_username.Font = new Font("Segoe UI", 11F);
            tb_username.ForeColor = Color.White;
            tb_username.Location = new Point(101, 194);
            tb_username.Name = "tb_username";
            tb_username.PlaceholderText = "Username";
            tb_username.Size = new Size(267, 37);
            tb_username.TabIndex = 1;
            // 
            // submit
            // 
            submit.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            submit.BackColor = Color.FromArgb(37, 99, 235);
            submit.FlatAppearance.BorderSize = 0;
            submit.FlatStyle = FlatStyle.Flat;
            submit.ForeColor = SystemColors.Control;
            submit.Location = new Point(101, 306);
            submit.Name = "submit";
            submit.Size = new Size(157, 47);
            submit.TabIndex = 3;
            submit.Text = "Go";
            submit.UseVisualStyleBackColor = false;
            submit.Click += submit_Click;
            // 
            // tb_password
            // 
            tb_password.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            tb_password.BackColor = Color.FromArgb(42, 45, 52);
            tb_password.BorderStyle = BorderStyle.FixedSingle;
            tb_password.Font = new Font("Segoe UI", 11F);
            tb_password.ForeColor = Color.White;
            tb_password.Location = new Point(101, 250);
            tb_password.Name = "tb_password";
            tb_password.PlaceholderText = "Password";
            tb_password.Size = new Size(267, 37);
            tb_password.TabIndex = 2;
            tb_password.UseSystemPasswordChar = true;
            // 
            // panel1
            // 
            panel1.BackColor = Color.Transparent;
            panel1.Controls.Add(tb_username);
            panel1.Controls.Add(submit);
            panel1.Controls.Add(tb_password);
            panel1.Dock = DockStyle.Left;
            panel1.Location = new Point(4, 36);
            panel1.Name = "panel1";
            panel1.Size = new Size(396, 560);
            panel1.TabIndex = 5;
            // 
            // login
            // 
            AcceptButton = submit;
            AutoScaleDimensions = new SizeF(11F, 28F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.DimGray;
            BackgroundImage = Properties.Resources.alpha_login;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1000, 600);
            Controls.Add(panel1);
            Font = new Font("Segoe UI", 10F);
            Margin = new Padding(3, 4, 3, 4);
            MaximizeBox = false;
            Name = "login";
            Load += Form1_Load;
            Controls.SetChildIndex(panel1, 0);
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TextBox tb_username;
        private System.Windows.Forms.Button submit;
        private System.Windows.Forms.TextBox tb_password;
        private Panel panel1;
    }
}

