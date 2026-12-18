#nullable disable
using System.Drawing;
using System.Windows.Forms;

namespace StudentInfoSystem
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;
        private PictureBox picLogo;
        private Label lblTitle;
        private Label lblMainMenu;
        private Label lblWelcome;
        private Panel pnlSummary;
        private Panel pnlTotal;
        private Label lblTotalStudents;
        private Label lblCapTotal;
        private Panel pnlRegular;
        private Label lblRegular;
        private Label lblCapRegular;
        private Panel pnlGraduated;
        private Label lblGraduated;
        private Label lblCapGraduated;
        private CardButton btnRecords;
        private CardButton btnUsers;
        private CardButton btnAuditLog;
        private CardButton btnLogout;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            picLogo = new PictureBox();
            lblTitle = new Label();
            lblMainMenu = new Label();
            lblWelcome = new Label();
            pnlSummary = new Panel();
            pnlTotal = new Panel();
            lblTotalStudents = new Label();
            lblCapTotal = new Label();
            pnlRegular = new Panel();
            lblRegular = new Label();
            lblCapRegular = new Label();
            pnlGraduated = new Panel();
            lblGraduated = new Label();
            lblCapGraduated = new Label();
            btnRecords = new CardButton();
            btnUsers = new CardButton();
            btnAuditLog = new CardButton();
            btnLogout = new CardButton();
            ((System.ComponentModel.ISupportInitialize)picLogo).BeginInit();
            pnlTotal.SuspendLayout();
            pnlRegular.SuspendLayout();
            pnlGraduated.SuspendLayout();
            SuspendLayout();
            // 
            // picLogo
            // 
            picLogo.Image = Properties.Resources.edp;
            picLogo.Location = new Point(20, 12);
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
            lblTitle.ForeColor = Color.FromArgb(0, 77, 64);
            lblTitle.Location = new Point(78, 10);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(556, 37);
            lblTitle.TabIndex = 1;
            lblTitle.Text = "Student Information Management System";
            // 
            // lblMainMenu
            // 
            lblMainMenu.AutoSize = true;
            lblMainMenu.Font = new Font("Segoe UI", 9.5F);
            lblMainMenu.ForeColor = Color.FromArgb(110, 117, 125);
            lblMainMenu.Location = new Point(80, 44);
            lblMainMenu.Name = "lblMainMenu";
            lblMainMenu.Size = new Size(89, 21);
            lblMainMenu.TabIndex = 2;
            lblMainMenu.Text = "Main Menu";
            // 
            // lblWelcome
            // 
            lblWelcome.AutoSize = true;
            lblWelcome.Font = new Font("Segoe UI Semibold", 10F);
            lblWelcome.ForeColor = Color.FromArgb(33, 37, 41);
            lblWelcome.Location = new Point(24, 83);
            lblWelcome.Name = "lblWelcome";
            lblWelcome.Size = new Size(81, 23);
            lblWelcome.TabIndex = 3;
            lblWelcome.Text = "Welcome";
            // 
            // pnlSummary
            // 
            pnlSummary.Location = new Point(0, 0);
            pnlSummary.Name = "pnlSummary";
            pnlSummary.Size = new Size(0, 0);
            pnlSummary.TabIndex = 0;
            pnlSummary.Visible = false;
            // 
            // pnlTotal
            // 
            pnlTotal.BackColor = Color.White;
            pnlTotal.BorderStyle = BorderStyle.FixedSingle;
            pnlTotal.Controls.Add(lblTotalStudents);
            pnlTotal.Controls.Add(lblCapTotal);
            pnlTotal.Location = new Point(20, 116);
            pnlTotal.Name = "pnlTotal";
            pnlTotal.Size = new Size(280, 110);
            pnlTotal.TabIndex = 4;
            // 
            // lblTotalStudents
            // 
            lblTotalStudents.AutoSize = true;
            lblTotalStudents.Font = new Font("Segoe UI", 26F, FontStyle.Bold);
            lblTotalStudents.ForeColor = Color.FromArgb(0, 105, 92);
            lblTotalStudents.Location = new Point(18, 14);
            lblTotalStudents.Name = "lblTotalStudents";
            lblTotalStudents.Size = new Size(50, 60);
            lblTotalStudents.TabIndex = 0;
            lblTotalStudents.Text = "0";
            // 
            // lblCapTotal
            // 
            lblCapTotal.AutoSize = true;
            lblCapTotal.ForeColor = Color.FromArgb(110, 117, 125);
            lblCapTotal.Location = new Point(20, 72);
            lblCapTotal.Name = "lblCapTotal";
            lblCapTotal.Size = new Size(106, 21);
            lblCapTotal.TabIndex = 1;
            lblCapTotal.Text = "Total Students";
            // 
            // pnlRegular
            // 
            pnlRegular.BackColor = Color.White;
            pnlRegular.BorderStyle = BorderStyle.FixedSingle;
            pnlRegular.Controls.Add(lblRegular);
            pnlRegular.Controls.Add(lblCapRegular);
            pnlRegular.Location = new Point(310, 116);
            pnlRegular.Name = "pnlRegular";
            pnlRegular.Size = new Size(280, 110);
            pnlRegular.TabIndex = 5;
            // 
            // lblRegular
            // 
            lblRegular.AutoSize = true;
            lblRegular.Font = new Font("Segoe UI", 26F, FontStyle.Bold);
            lblRegular.ForeColor = Color.FromArgb(0, 105, 92);
            lblRegular.Location = new Point(18, 14);
            lblRegular.Name = "lblRegular";
            lblRegular.Size = new Size(50, 60);
            lblRegular.TabIndex = 0;
            lblRegular.Text = "0";
            // 
            // lblCapRegular
            // 
            lblCapRegular.AutoSize = true;
            lblCapRegular.ForeColor = Color.FromArgb(110, 117, 125);
            lblCapRegular.Location = new Point(20, 72);
            lblCapRegular.Name = "lblCapRegular";
            lblCapRegular.Size = new Size(128, 21);
            lblCapRegular.TabIndex = 1;
            lblCapRegular.Text = "Regular Students";
            // 
            // pnlGraduated
            // 
            pnlGraduated.BackColor = Color.White;
            pnlGraduated.BorderStyle = BorderStyle.FixedSingle;
            pnlGraduated.Controls.Add(lblGraduated);
            pnlGraduated.Controls.Add(lblCapGraduated);
            pnlGraduated.Location = new Point(596, 116);
            pnlGraduated.Name = "pnlGraduated";
            pnlGraduated.Size = new Size(280, 110);
            pnlGraduated.TabIndex = 6;
            // 
            // lblGraduated
            // 
            lblGraduated.AutoSize = true;
            lblGraduated.Font = new Font("Segoe UI", 26F, FontStyle.Bold);
            lblGraduated.ForeColor = Color.FromArgb(0, 105, 92);
            lblGraduated.Location = new Point(18, 14);
            lblGraduated.Name = "lblGraduated";
            lblGraduated.Size = new Size(50, 60);
            lblGraduated.TabIndex = 0;
            lblGraduated.Text = "0";
            // 
            // lblCapGraduated
            // 
            lblCapGraduated.AutoSize = true;
            lblCapGraduated.ForeColor = Color.FromArgb(110, 117, 125);
            lblCapGraduated.Location = new Point(20, 72);
            lblCapGraduated.Name = "lblCapGraduated";
            lblCapGraduated.Size = new Size(147, 21);
            lblCapGraduated.TabIndex = 1;
            lblCapGraduated.Text = "Graduated Students";
            // 
            // btnRecords
            // 
            btnRecords.BackColor = Color.White;
            btnRecords.Glyph = "\uE8F1";
            btnRecords.Location = new Point(20, 262);
            btnRecords.Name = "btnRecords";
            btnRecords.Size = new Size(280, 130);
            btnRecords.Subtitle = "Add, search, update, and scan student records";
            btnRecords.TabIndex = 7;
            btnRecords.Title = "Student Records";
            btnRecords.Click += btnRecords_Click;
            // 
            // btnUsers
            // 
            btnUsers.BackColor = Color.White;
            btnUsers.Glyph = "\uE77B";
            btnUsers.Location = new Point(310, 262);
            btnUsers.Name = "btnUsers";
            btnUsers.Size = new Size(280, 130);
            btnUsers.Subtitle = "Manage accounts and assign roles (Super Admin)";
            btnUsers.TabIndex = 8;
            btnUsers.Title = "Users";
            btnUsers.Click += btnUsers_Click;
            // 
            // btnAuditLog
            // 
            btnAuditLog.BackColor = Color.White;
            btnAuditLog.Glyph = "\uE81C";
            btnAuditLog.Location = new Point(596, 262);
            btnAuditLog.Name = "btnAuditLog";
            btnAuditLog.Size = new Size(280, 130);
            btnAuditLog.Subtitle = "View login, scan, and record activity logs";
            btnAuditLog.TabIndex = 9;
            btnAuditLog.Title = "Audit Log";
            btnAuditLog.Click += btnAuditLog_Click;
            // 
            // btnLogout
            // 
            btnLogout.BackColor = Color.White;
            btnLogout.Glyph = "\uE7E8";
            btnLogout.Location = new Point(20, 408);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(280, 130);
            btnLogout.Subtitle = "Sign out and return to the login screen";
            btnLogout.TabIndex = 10;
            btnLogout.Title = "Logout";
            btnLogout.Click += btnLogout_Click;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(241, 245, 245);
            ClientSize = new Size(900, 560);
            Controls.Add(picLogo);
            Controls.Add(lblTitle);
            Controls.Add(lblMainMenu);
            Controls.Add(lblWelcome);
            Controls.Add(pnlTotal);
            Controls.Add(pnlRegular);
            Controls.Add(pnlGraduated);
            Controls.Add(btnRecords);
            Controls.Add(btnUsers);
            Controls.Add(btnAuditLog);
            Controls.Add(btnLogout);
            Font = new Font("Segoe UI", 9.5F);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Main Menu - Student Information Management System";
            Load += MainForm_Load;
            ((System.ComponentModel.ISupportInitialize)picLogo).EndInit();
            pnlTotal.ResumeLayout(false);
            pnlTotal.PerformLayout();
            pnlRegular.ResumeLayout(false);
            pnlRegular.PerformLayout();
            pnlGraduated.ResumeLayout(false);
            pnlGraduated.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
