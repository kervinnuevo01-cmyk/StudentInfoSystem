#nullable disable
using System.Drawing;
using System.Windows.Forms;

namespace StudentInfoSystem
{
    partial class LoginForm
    {
        private System.ComponentModel.IContainer components = null;
        private Panel pnlBand;
        private PictureBox picLogo;
        private Label lblTitle;
        private Label lblSubtitle;
        private SectionBox grpUserLogin;
        private Label lblUsername;
        private TextBox txtUsername;
        private Label lblPassword;
        private TextBox txtPassword;
        private CheckBox chkShowPassword;
        private Button btnLogin;
        private Button btnExit;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            pnlBand = new Panel();
            picLogo = new PictureBox();
            lblTitle = new Label();
            lblSubtitle = new Label();
            grpUserLogin = new SectionBox();
            lblUsername = new Label();
            txtUsername = new TextBox();
            lblPassword = new Label();
            txtPassword = new TextBox();
            chkShowPassword = new CheckBox();
            btnLogin = new Button();
            btnExit = new Button();
            pnlBand.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picLogo).BeginInit();
            grpUserLogin.SuspendLayout();
            SuspendLayout();
            // 
            // pnlBand
            // 
            pnlBand.BackColor = Color.FromArgb(0, 105, 92);
            pnlBand.Controls.Add(picLogo);
            pnlBand.Controls.Add(lblTitle);
            pnlBand.Controls.Add(lblSubtitle);
            pnlBand.Dock = DockStyle.Top;
            pnlBand.Location = new Point(0, 0);
            pnlBand.Name = "pnlBand";
            pnlBand.Size = new Size(460, 130);
            pnlBand.TabIndex = 4;
            // 
            // picLogo
            // 
            picLogo.Image = Properties.Resources.edp;
            picLogo.Location = new Point(28, 38);
            picLogo.Name = "picLogo";
            picLogo.Size = new Size(48, 48);
            picLogo.SizeMode = PictureBoxSizeMode.Zoom;
            picLogo.TabIndex = 0;
            picLogo.TabStop = false;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(88, 22);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(287, 74);
            lblTitle.TabIndex = 1;
            lblTitle.Text = "Student Information\r\nManagement System";
            // 
            // lblSubtitle
            // 
            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = new Font("Segoe UI", 9.5F);
            lblSubtitle.ForeColor = Color.FromArgb(200, 230, 225);
            lblSubtitle.Location = new Point(90, 94);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(140, 21);
            lblSubtitle.TabIndex = 2;
            lblSubtitle.Text = "Sign in to continue";
            // 
            // grpUserLogin
            // 
            grpUserLogin.BackColor = Color.White;
            grpUserLogin.Controls.Add(lblUsername);
            grpUserLogin.Controls.Add(txtUsername);
            grpUserLogin.Controls.Add(lblPassword);
            grpUserLogin.Controls.Add(txtPassword);
            grpUserLogin.Controls.Add(chkShowPassword);
            grpUserLogin.Location = new Point(30, 150);
            grpUserLogin.Name = "grpUserLogin";
            grpUserLogin.Size = new Size(400, 170);
            grpUserLogin.TabIndex = 0;
            grpUserLogin.Title = "User Login";
            // 
            // lblUsername
            // 
            lblUsername.Location = new Point(15, 49);
            lblUsername.Name = "lblUsername";
            lblUsername.Size = new Size(90, 20);
            lblUsername.TabIndex = 0;
            lblUsername.Text = "Username:";
            // 
            // txtUsername
            // 
            txtUsername.BorderStyle = BorderStyle.FixedSingle;
            txtUsername.Location = new Point(110, 46);
            txtUsername.MaxLength = 255;
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new Size(270, 29);
            txtUsername.TabIndex = 1;
            // 
            // lblPassword
            // 
            lblPassword.Location = new Point(15, 89);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(90, 20);
            lblPassword.TabIndex = 2;
            lblPassword.Text = "Password:";
            // 
            // txtPassword
            // 
            txtPassword.BorderStyle = BorderStyle.FixedSingle;
            txtPassword.Location = new Point(110, 86);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(270, 29);
            txtPassword.TabIndex = 3;
            txtPassword.UseSystemPasswordChar = true;
            // 
            // chkShowPassword
            // 
            chkShowPassword.AutoSize = true;
            chkShowPassword.Location = new Point(110, 124);
            chkShowPassword.Name = "chkShowPassword";
            chkShowPassword.Size = new Size(142, 25);
            chkShowPassword.TabIndex = 4;
            chkShowPassword.Text = "Show password";
            chkShowPassword.CheckedChanged += chkShowPassword_CheckedChanged;
            // 
            // btnLogin
            // 
            btnLogin.Location = new Point(110, 340);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(130, 36);
            btnLogin.TabIndex = 1;
            btnLogin.Text = "Login";
            btnLogin.Click += btnLogin_Click;
            // 
            // btnExit
            // 
            btnExit.Location = new Point(250, 340);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(130, 36);
            btnExit.TabIndex = 2;
            btnExit.Text = "Exit";
            btnExit.Click += btnExit_Click;
            // 
            // LoginForm
            // 
            AcceptButton = btnLogin;
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(241, 245, 245);
            ClientSize = new Size(460, 415);
            Controls.Add(grpUserLogin);
            Controls.Add(btnLogin);
            Controls.Add(btnExit);
            Controls.Add(pnlBand);
            Font = new Font("Segoe UI", 9.5F);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "LoginForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Login - Student Information Management System";
            pnlBand.ResumeLayout(false);
            pnlBand.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picLogo).EndInit();
            grpUserLogin.ResumeLayout(false);
            grpUserLogin.PerformLayout();
            ResumeLayout(false);
        }
    }
}
