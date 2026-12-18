#nullable disable
using System.Drawing;
using System.Windows.Forms;

namespace StudentInfoSystem
{
    partial class UsersForm
    {
        private System.ComponentModel.IContainer components = null;
        private PictureBox picIcon;
        private Label lblUsers;
        private SectionBox grpUserInfo;
        private Label lblUsername;
        private TextBox txtUsername;
        private Label lblFullName;
        private TextBox txtFullName;
        private Label lblPassword;
        private TextBox txtPassword;
        private Label lblRole;
        private ComboBox cboRole;
        private Label lblPasswordHint;
        private SectionBox grpRecordActions;
        private Button btnAdd;
        private Button btnUpdate;
        private Button btnDelete;
        private Button btnClear;
        private Button btnBack;
        private SectionBox grpRecords;
        private DataGridView dgvUsers;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            picIcon = new PictureBox();
            lblUsers = new Label();
            grpUserInfo = new SectionBox();
            lblUsername = new Label();
            txtUsername = new TextBox();
            lblFullName = new Label();
            txtFullName = new TextBox();
            lblPassword = new Label();
            txtPassword = new TextBox();
            lblRole = new Label();
            cboRole = new ComboBox();
            lblPasswordHint = new Label();
            grpRecordActions = new SectionBox();
            btnAdd = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            btnClear = new Button();
            btnBack = new Button();
            grpRecords = new SectionBox();
            dgvUsers = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)picIcon).BeginInit();
            grpUserInfo.SuspendLayout();
            grpRecordActions.SuspendLayout();
            grpRecords.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvUsers).BeginInit();
            SuspendLayout();
            // 
            // picIcon
            // 
            picIcon.Location = new Point(20, 14);
            picIcon.Name = "picIcon";
            picIcon.Size = new Size(36, 36);
            picIcon.TabIndex = 0;
            picIcon.TabStop = false;
            // 
            // lblUsers
            // 
            lblUsers.AutoSize = true;
            lblUsers.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblUsers.ForeColor = Color.FromArgb(0, 77, 64);
            lblUsers.Location = new Point(64, 10);
            lblUsers.Name = "lblUsers";
            lblUsers.Size = new Size(199, 37);
            lblUsers.TabIndex = 1;
            lblUsers.Text = "User Accounts";
            // 
            // grpUserInfo
            // 
            grpUserInfo.BackColor = Color.White;
            grpUserInfo.Controls.Add(lblUsername);
            grpUserInfo.Controls.Add(txtUsername);
            grpUserInfo.Controls.Add(lblFullName);
            grpUserInfo.Controls.Add(txtFullName);
            grpUserInfo.Controls.Add(lblPassword);
            grpUserInfo.Controls.Add(txtPassword);
            grpUserInfo.Controls.Add(lblRole);
            grpUserInfo.Controls.Add(cboRole);
            grpUserInfo.Controls.Add(lblPasswordHint);
            grpUserInfo.Location = new Point(20, 80);
            grpUserInfo.Name = "grpUserInfo";
            grpUserInfo.Size = new Size(940, 160);
            grpUserInfo.TabIndex = 2;
            grpUserInfo.Title = "User Information";
            // 
            // lblUsername
            // 
            lblUsername.Location = new Point(15, 39);
            lblUsername.Name = "lblUsername";
            lblUsername.Size = new Size(120, 20);
            lblUsername.TabIndex = 0;
            lblUsername.Text = "Username:";
            // 
            // txtUsername
            // 
            txtUsername.Location = new Point(145, 36);
            txtUsername.MaxLength = 255;
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new Size(240, 29);
            txtUsername.TabIndex = 1;
            // 
            // lblFullName
            // 
            lblFullName.Location = new Point(15, 75);
            lblFullName.Name = "lblFullName";
            lblFullName.Size = new Size(120, 20);
            lblFullName.TabIndex = 2;
            lblFullName.Text = "Full Name:";
            // 
            // txtFullName
            // 
            txtFullName.Location = new Point(145, 72);
            txtFullName.Name = "txtFullName";
            txtFullName.Size = new Size(240, 29);
            txtFullName.TabIndex = 3;
            // 
            // lblPassword
            // 
            lblPassword.Location = new Point(15, 111);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(120, 20);
            lblPassword.TabIndex = 4;
            lblPassword.Text = "Password:";
            // 
            // txtPassword
            // 
            txtPassword.Location = new Point(145, 108);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(240, 29);
            txtPassword.TabIndex = 5;
            txtPassword.UseSystemPasswordChar = true;
            // 
            // lblRole
            // 
            lblRole.Location = new Point(405, 39);
            lblRole.Name = "lblRole";
            lblRole.Size = new Size(120, 20);
            lblRole.TabIndex = 6;
            lblRole.Text = "Role:";
            // 
            // cboRole
            // 
            cboRole.DropDownStyle = ComboBoxStyle.DropDownList;
            cboRole.Location = new Point(540, 36);
            cboRole.Name = "cboRole";
            cboRole.Size = new Size(210, 29);
            cboRole.TabIndex = 7;
            // 
            // lblPasswordHint
            // 
            lblPasswordHint.ForeColor = Color.FromArgb(110, 117, 125);
            lblPasswordHint.Location = new Point(405, 84);
            lblPasswordHint.Name = "lblPasswordHint";
            lblPasswordHint.Size = new Size(510, 88);
            lblPasswordHint.TabIndex = 8;
            lblPasswordHint.Text = "Roles: SA = Super Admin, A = Admin, U = User.\r\nPassword: at least 6 characters. Leave blank on update to keep the current password.";
            // 
            // grpRecordActions
            // 
            grpRecordActions.BackColor = Color.White;
            grpRecordActions.Controls.Add(btnAdd);
            grpRecordActions.Controls.Add(btnUpdate);
            grpRecordActions.Controls.Add(btnDelete);
            grpRecordActions.Controls.Add(btnClear);
            grpRecordActions.Controls.Add(btnBack);
            grpRecordActions.Location = new Point(20, 255);
            grpRecordActions.Name = "grpRecordActions";
            grpRecordActions.Size = new Size(940, 80);
            grpRecordActions.TabIndex = 3;
            grpRecordActions.Title = "Record Actions";
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(15, 36);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(130, 36);
            btnAdd.TabIndex = 0;
            btnAdd.Text = "Add";
            btnAdd.Click += btnAdd_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(165, 36);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(130, 36);
            btnUpdate.TabIndex = 1;
            btnUpdate.Text = "Update";
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(315, 36);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(130, 36);
            btnDelete.TabIndex = 2;
            btnDelete.Text = "Delete";
            btnDelete.Click += btnDelete_Click;
            // 
            // btnClear
            // 
            btnClear.Location = new Point(465, 36);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(130, 36);
            btnClear.TabIndex = 3;
            btnClear.Text = "Clear";
            btnClear.Click += btnClear_Click;
            // 
            // btnBack
            // 
            btnBack.Location = new Point(615, 36);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(130, 36);
            btnBack.TabIndex = 4;
            btnBack.Text = "Back";
            btnBack.Click += btnBack_Click;
            // 
            // grpRecords
            // 
            grpRecords.BackColor = Color.White;
            grpRecords.Controls.Add(dgvUsers);
            grpRecords.Location = new Point(20, 350);
            grpRecords.Name = "grpRecords";
            grpRecords.Size = new Size(940, 240);
            grpRecords.TabIndex = 4;
            grpRecords.Title = "User Accounts";
            // 
            // dgvUsers
            // 
            dgvUsers.ColumnHeadersHeight = 29;
            dgvUsers.Location = new Point(15, 42);
            dgvUsers.Name = "dgvUsers";
            dgvUsers.RowHeadersWidth = 51;
            dgvUsers.Size = new Size(910, 186);
            dgvUsers.TabIndex = 0;
            dgvUsers.CellClick += dgvUsers_CellClick;
            // 
            // UsersForm
            // 
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(241, 245, 245);
            ClientSize = new Size(980, 640);
            Controls.Add(picIcon);
            Controls.Add(lblUsers);
            Controls.Add(grpUserInfo);
            Controls.Add(grpRecordActions);
            Controls.Add(grpRecords);
            Font = new Font("Segoe UI", 9.5F);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "UsersForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "User Accounts - Student Information Management System";
            Load += UsersForm_Load;
            ((System.ComponentModel.ISupportInitialize)picIcon).EndInit();
            grpUserInfo.ResumeLayout(false);
            grpUserInfo.PerformLayout();
            grpRecordActions.ResumeLayout(false);
            grpRecords.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvUsers).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
