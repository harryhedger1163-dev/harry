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
            this.tb_username = new TextBox();
            this.submit = new Button();
            tb_password = new TextBox();
            SuspendLayout();
            // 
            // tb_username
            // 
            this.tb_username.BackColor = Color.FromArgb(42, 45, 52);
            this.tb_username.BorderStyle = BorderStyle.FixedSingle;
            this.tb_username.Font = new Font("Segoe UI", 11F);
            this.tb_username.ForeColor = Color.White;
            this.tb_username.Location = new Point(109, 247);
            this.tb_username.Name = "tb_username";
            this.tb_username.PlaceholderText = "Username";
            this.tb_username.Size = new Size(262, 37);
            this.tb_username.TabIndex = 1;
            // 
            // submit
            // 
            this.submit.BackColor = Color.FromArgb(37, 99, 235);
            this.submit.FlatAppearance.BorderSize = 0;
            this.submit.FlatStyle = FlatStyle.Flat;
            this.submit.ForeColor = SystemColors.Control;
            this.submit.Location = new Point(109, 365);
            this.submit.Name = "submit";
            this.submit.Size = new Size(129, 47);
            this.submit.TabIndex = 3;
            this.submit.Text = "Go";
            this.submit.UseVisualStyleBackColor = false;
            // 
            // tb_password
            // 
            tb_password.BackColor = Color.FromArgb(42, 45, 52);
            tb_password.BorderStyle = BorderStyle.FixedSingle;
            tb_password.Font = new Font("Segoe UI", 11F);
            tb_password.ForeColor = Color.White;
            tb_password.Location = new Point(109, 306);
            tb_password.Name = "tb_password";
            tb_password.PlaceholderText = "Password";
            tb_password.Size = new Size(262, 37);
            tb_password.TabIndex = 4;
            tb_password.UseSystemPasswordChar = true;
            // 
            // login
            // 
            AutoScaleDimensions = new SizeF(11F, 28F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.DimGray;
            BackgroundImage = Properties.Resources.alpha_login;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1075, 631);
            Controls.Add(tb_password);
            Controls.Add(this.submit);
            Controls.Add(this.tb_username);
            Font = new Font("Segoe UI", 10F);
            Margin = new Padding(3, 4, 3, 4);
            Name = "login";
            Load += Form1_Load;
            Controls.SetChildIndex(this.tb_username, 0);
            Controls.SetChildIndex(this.submit, 0);
            Controls.SetChildIndex(tb_password, 0);
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox tb_username;
        private System.Windows.Forms.Button submit;
        private System.Windows.Forms.TextBox tb_password;
    }
}

