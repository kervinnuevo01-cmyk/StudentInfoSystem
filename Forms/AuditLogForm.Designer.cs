#nullable disable
using System.Drawing;
using System.Windows.Forms;

namespace StudentInfoSystem
{
    partial class AuditLogForm
    {
        private System.ComponentModel.IContainer components = null;
        private PictureBox picIcon;
        private Label lblHeader;
        private SectionBox grpFilter;
        private Label lblSearch;
        private TextBox txtSearch;
        private Label lblAction;
        private ComboBox cboAction;
        private SectionBox grpActions;
        private Button btnSearch;
        private Button btnClear;
        private Button btnBack;
        private SectionBox grpLogs;
        private DataGridView dgvLogs;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            picIcon = new PictureBox();
            lblHeader = new Label();
            grpFilter = new SectionBox();
            lblSearch = new Label();
            txtSearch = new TextBox();
            lblAction = new Label();
            cboAction = new ComboBox();
            grpActions = new SectionBox();
            btnSearch = new Button();
            btnClear = new Button();
            btnBack = new Button();
            grpLogs = new SectionBox();
            dgvLogs = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)picIcon).BeginInit();
            grpFilter.SuspendLayout();
            grpActions.SuspendLayout();
            grpLogs.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvLogs).BeginInit();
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
            // lblHeader
            // 
            lblHeader.AutoSize = true;
            lblHeader.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblHeader.ForeColor = Color.FromArgb(0, 77, 64);
            lblHeader.Location = new Point(64, 10);
            lblHeader.Name = "lblHeader";
            lblHeader.Size = new Size(140, 37);
            lblHeader.TabIndex = 1;
            lblHeader.Text = "Audit Log";
            // 
            // grpFilter
            // 
            grpFilter.BackColor = Color.White;
            grpFilter.Controls.Add(lblSearch);
            grpFilter.Controls.Add(txtSearch);
            grpFilter.Controls.Add(lblAction);
            grpFilter.Controls.Add(cboAction);
            grpFilter.Location = new Point(20, 80);
            grpFilter.Name = "grpFilter";
            grpFilter.Size = new Size(940, 95);
            grpFilter.TabIndex = 2;
            grpFilter.Title = "Filter Logs";
            // 
            // lblSearch
            // 
            lblSearch.Location = new Point(15, 48);
            lblSearch.Name = "lblSearch";
            lblSearch.Size = new Size(140, 20);
            lblSearch.TabIndex = 0;
            lblSearch.Text = "User / Target / Info:";
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(160, 45);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(300, 29);
            txtSearch.TabIndex = 1;
            txtSearch.KeyDown += txtSearch_KeyDown;
            // 
            // lblAction
            // 
            lblAction.Location = new Point(485, 48);
            lblAction.Name = "lblAction";
            lblAction.Size = new Size(70, 20);
            lblAction.TabIndex = 2;
            lblAction.Text = "Action:";
            // 
            // cboAction
            // 
            cboAction.DropDownStyle = ComboBoxStyle.DropDownList;
            cboAction.Location = new Point(560, 45);
            cboAction.Name = "cboAction";
            cboAction.Size = new Size(210, 29);
            cboAction.TabIndex = 3;
            // 
            // grpActions
            // 
            grpActions.BackColor = Color.White;
            grpActions.Controls.Add(btnSearch);
            grpActions.Controls.Add(btnClear);
            grpActions.Controls.Add(btnBack);
            grpActions.Location = new Point(20, 190);
            grpActions.Name = "grpActions";
            grpActions.Size = new Size(940, 80);
            grpActions.TabIndex = 3;
            grpActions.Title = "Actions";
            // 
            // btnSearch
            // 
            btnSearch.Location = new Point(15, 36);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(130, 36);
            btnSearch.TabIndex = 0;
            btnSearch.Text = "Search";
            btnSearch.Click += btnSearch_Click;
            // 
            // btnClear
            // 
            btnClear.Location = new Point(165, 36);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(130, 36);
            btnClear.TabIndex = 1;
            btnClear.Text = "Refresh";
            btnClear.Click += btnClear_Click;
            // 
            // btnBack
            // 
            btnBack.Location = new Point(315, 36);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(130, 36);
            btnBack.TabIndex = 2;
            btnBack.Text = "Back";
            btnBack.Click += btnBack_Click;
            // 
            // grpLogs
            // 
            grpLogs.BackColor = Color.White;
            grpLogs.Controls.Add(dgvLogs);
            grpLogs.Location = new Point(20, 285);
            grpLogs.Name = "grpLogs";
            grpLogs.Size = new Size(940, 335);
            grpLogs.TabIndex = 4;
            grpLogs.Title = "Activity History";
            // 
            // dgvLogs
            // 
            dgvLogs.ColumnHeadersHeight = 29;
            dgvLogs.Location = new Point(15, 42);
            dgvLogs.Name = "dgvLogs";
            dgvLogs.RowHeadersWidth = 51;
            dgvLogs.Size = new Size(910, 280);
            dgvLogs.TabIndex = 0;
            // 
            // AuditLogForm
            // 
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(241, 245, 245);
            ClientSize = new Size(980, 640);
            Controls.Add(picIcon);
            Controls.Add(lblHeader);
            Controls.Add(grpFilter);
            Controls.Add(grpActions);
            Controls.Add(grpLogs);
            Font = new Font("Segoe UI", 9.5F);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "AuditLogForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Audit Log - Student Information Management System";
            Load += AuditLogForm_Load;
            ((System.ComponentModel.ISupportInitialize)picIcon).EndInit();
            grpFilter.ResumeLayout(false);
            grpFilter.PerformLayout();
            grpActions.ResumeLayout(false);
            grpLogs.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvLogs).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
