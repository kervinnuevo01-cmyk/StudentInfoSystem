#nullable disable
using System.Drawing;
using System.Windows.Forms;

namespace StudentInfoSystem
{
    partial class StudentRecordsForm
    {
        private System.ComponentModel.IContainer components = null;
        private PictureBox picIcon;
        private Label lblHeader;
        private SectionBox grpScan;
        private Label lblScan;
        private TextBox txtScan;
        private SectionBox grpStudentInfo;
        private Label lblStudentNumber;
        private TextBox txtStudentNumber;
        private Label lblProgram;
        private ComboBox cmbProgram;
        private Label lblFullName;
        private TextBox txtFullName;
        private Label lblYearLevel;
        private ComboBox cmbYearLevel;
        private Label lblContactNumber;
        private TextBox txtContactNumber;
        private Label lblStatus;
        private ComboBox cmbStatus;
        private PictureBox picQR;
        private Label lblQR;
        private SectionBox grpRecordActions;
        private Button btnAdd;
        private Button btnUpdate;
        private Button btnDelete;
        private Button btnSearch;
        private Button btnClear;
        private Button btnBack;
        private SectionBox grpRecords;
        private DataGridView dgvStudents;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            picIcon = new PictureBox();
            lblHeader = new Label();
            grpScan = new SectionBox();
            lblScan = new Label();
            txtScan = new TextBox();
            grpStudentInfo = new SectionBox();
            lblStudentNumber = new Label();
            txtStudentNumber = new TextBox();
            lblProgram = new Label();
            cmbProgram = new ComboBox();
            lblFullName = new Label();
            txtFullName = new TextBox();
            lblYearLevel = new Label();
            cmbYearLevel = new ComboBox();
            lblContactNumber = new Label();
            txtContactNumber = new TextBox();
            lblStatus = new Label();
            cmbStatus = new ComboBox();
            picQR = new PictureBox();
            lblQR = new Label();
            grpRecordActions = new SectionBox();
            btnAdd = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            btnSearch = new Button();
            btnClear = new Button();
            btnBack = new Button();
            grpRecords = new SectionBox();
            dgvStudents = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)picIcon).BeginInit();
            grpScan.SuspendLayout();
            grpStudentInfo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picQR).BeginInit();
            grpRecordActions.SuspendLayout();
            grpRecords.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvStudents).BeginInit();
            SuspendLayout();
            // 
            // picIcon
            // 
            picIcon.Image = Properties.Resources.edp;
            picIcon.Location = new Point(20, 14);
            picIcon.Name = "picIcon";
            picIcon.Size = new Size(48, 48);
            picIcon.SizeMode = PictureBoxSizeMode.Zoom;
            picIcon.TabIndex = 0;
            picIcon.TabStop = false;
            // 
            // lblHeader
            // 
            lblHeader.AutoSize = true;
            lblHeader.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblHeader.ForeColor = Color.FromArgb(0, 77, 64);
            lblHeader.Location = new Point(78, 18);
            lblHeader.Name = "lblHeader";
            lblHeader.Size = new Size(226, 37);
            lblHeader.TabIndex = 1;
            lblHeader.Text = "Student Records";
            // 
            // grpScan
            // 
            grpScan.BackColor = Color.White;
            grpScan.Controls.Add(lblScan);
            grpScan.Controls.Add(txtScan);
            grpScan.Location = new Point(20, 80);
            grpScan.Name = "grpScan";
            grpScan.Size = new Size(940, 100);
            grpScan.TabIndex = 2;
            grpScan.Title = "QR Code Scanner";
            // 
            // lblScan
            // 
            lblScan.AutoSize = true;
            lblScan.Location = new Point(15, 40);
            lblScan.Name = "lblScan";
            lblScan.Size = new Size(452, 21);
            lblScan.TabIndex = 0;
            lblScan.Text = "Scan the QR code or type the Student Number, then press Enter.";
            // 
            // txtScan
            // 
            txtScan.Location = new Point(15, 62);
            txtScan.Name = "txtScan";
            txtScan.Size = new Size(500, 29);
            txtScan.TabIndex = 1;
            txtScan.KeyDown += txtScan_KeyDown;
            // 
            // grpStudentInfo
            // 
            grpStudentInfo.BackColor = Color.White;
            grpStudentInfo.Controls.Add(lblStudentNumber);
            grpStudentInfo.Controls.Add(txtStudentNumber);
            grpStudentInfo.Controls.Add(lblProgram);
            grpStudentInfo.Controls.Add(cmbProgram);
            grpStudentInfo.Controls.Add(lblFullName);
            grpStudentInfo.Controls.Add(txtFullName);
            grpStudentInfo.Controls.Add(lblYearLevel);
            grpStudentInfo.Controls.Add(cmbYearLevel);
            grpStudentInfo.Controls.Add(lblContactNumber);
            grpStudentInfo.Controls.Add(txtContactNumber);
            grpStudentInfo.Controls.Add(lblStatus);
            grpStudentInfo.Controls.Add(cmbStatus);
            grpStudentInfo.Controls.Add(picQR);
            grpStudentInfo.Controls.Add(lblQR);
            grpStudentInfo.Location = new Point(20, 195);
            grpStudentInfo.Name = "grpStudentInfo";
            grpStudentInfo.Size = new Size(940, 215);
            grpStudentInfo.TabIndex = 3;
            grpStudentInfo.Title = "Student Information";
            // 
            // lblStudentNumber
            // 
            lblStudentNumber.Location = new Point(15, 43);
            lblStudentNumber.Name = "lblStudentNumber";
            lblStudentNumber.Size = new Size(130, 20);
            lblStudentNumber.TabIndex = 0;
            lblStudentNumber.Text = "Student Number:";
            // 
            // txtStudentNumber
            // 
            txtStudentNumber.Location = new Point(145, 40);
            txtStudentNumber.MaxLength = 20;
            txtStudentNumber.Name = "txtStudentNumber";
            txtStudentNumber.Size = new Size(240, 29);
            txtStudentNumber.TabIndex = 1;
            txtStudentNumber.TextChanged += txtStudentNumber_TextChanged;
            // 
            // lblProgram
            // 
            lblProgram.Location = new Point(405, 43);
            lblProgram.Name = "lblProgram";
            lblProgram.Size = new Size(120, 20);
            lblProgram.TabIndex = 2;
            lblProgram.Text = "Program:";
            // 
            // cmbProgram
            // 
            cmbProgram.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbProgram.Location = new Point(540, 40);
            cmbProgram.Name = "cmbProgram";
            cmbProgram.Size = new Size(210, 29);
            cmbProgram.TabIndex = 3;
            // 
            // lblFullName
            // 
            lblFullName.Location = new Point(15, 83);
            lblFullName.Name = "lblFullName";
            lblFullName.Size = new Size(130, 20);
            lblFullName.TabIndex = 4;
            lblFullName.Text = "Full Name:";
            // 
            // txtFullName
            // 
            txtFullName.Location = new Point(145, 80);
            txtFullName.Name = "txtFullName";
            txtFullName.Size = new Size(240, 29);
            txtFullName.TabIndex = 5;
            // 
            // lblYearLevel
            // 
            lblYearLevel.Location = new Point(405, 83);
            lblYearLevel.Name = "lblYearLevel";
            lblYearLevel.Size = new Size(120, 20);
            lblYearLevel.TabIndex = 6;
            lblYearLevel.Text = "Year Level:";
            // 
            // cmbYearLevel
            // 
            cmbYearLevel.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbYearLevel.Location = new Point(540, 80);
            cmbYearLevel.Name = "cmbYearLevel";
            cmbYearLevel.Size = new Size(210, 29);
            cmbYearLevel.TabIndex = 7;
            // 
            // lblContactNumber
            // 
            lblContactNumber.Location = new Point(15, 123);
            lblContactNumber.Name = "lblContactNumber";
            lblContactNumber.Size = new Size(130, 20);
            lblContactNumber.TabIndex = 8;
            lblContactNumber.Text = "Contact Number:";
            // 
            // txtContactNumber
            // 
            txtContactNumber.Location = new Point(145, 120);
            txtContactNumber.MaxLength = 11;
            txtContactNumber.Name = "txtContactNumber";
            txtContactNumber.Size = new Size(240, 29);
            txtContactNumber.TabIndex = 9;
            // 
            // lblStatus
            // 
            lblStatus.Location = new Point(405, 123);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(130, 20);
            lblStatus.TabIndex = 10;
            lblStatus.Text = "Enrollment Status:";
            // 
            // cmbStatus
            // 
            cmbStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbStatus.Location = new Point(540, 120);
            cmbStatus.Name = "cmbStatus";
            cmbStatus.Size = new Size(210, 29);
            cmbStatus.TabIndex = 11;
            // 
            // picQR
            // 
            picQR.BorderStyle = BorderStyle.FixedSingle;
            picQR.Location = new Point(790, 40);
            picQR.Name = "picQR";
            picQR.Size = new Size(130, 130);
            picQR.SizeMode = PictureBoxSizeMode.Zoom;
            picQR.TabIndex = 12;
            picQR.TabStop = false;
            // 
            // lblQR
            // 
            lblQR.Location = new Point(790, 175);
            lblQR.Name = "lblQR";
            lblQR.Size = new Size(130, 20);
            lblQR.TabIndex = 13;
            lblQR.Text = "QR preview";
            lblQR.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // grpRecordActions
            // 
            grpRecordActions.BackColor = Color.White;
            grpRecordActions.Controls.Add(btnAdd);
            grpRecordActions.Controls.Add(btnUpdate);
            grpRecordActions.Controls.Add(btnDelete);
            grpRecordActions.Controls.Add(btnSearch);
            grpRecordActions.Controls.Add(btnClear);
            grpRecordActions.Controls.Add(btnBack);
            grpRecordActions.Location = new Point(20, 425);
            grpRecordActions.Name = "grpRecordActions";
            grpRecordActions.Size = new Size(940, 80);
            grpRecordActions.TabIndex = 4;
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
            // btnSearch
            // 
            btnSearch.Location = new Point(465, 36);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(130, 36);
            btnSearch.TabIndex = 3;
            btnSearch.Text = "Search";
            btnSearch.Click += btnSearch_Click;
            // 
            // btnClear
            // 
            btnClear.Location = new Point(615, 36);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(130, 36);
            btnClear.TabIndex = 4;
            btnClear.Text = "Clear";
            btnClear.Click += btnClear_Click;
            // 
            // btnBack
            // 
            btnBack.Location = new Point(765, 36);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(130, 36);
            btnBack.TabIndex = 5;
            btnBack.Text = "Back";
            btnBack.Click += btnBack_Click;
            // 
            // grpRecords
            // 
            grpRecords.BackColor = Color.White;
            grpRecords.Controls.Add(dgvStudents);
            grpRecords.Location = new Point(20, 520);
            grpRecords.Name = "grpRecords";
            grpRecords.Size = new Size(940, 230);
            grpRecords.TabIndex = 5;
            grpRecords.Title = "Student Records";
            // 
            // dgvStudents
            // 
            dgvStudents.ColumnHeadersHeight = 29;
            dgvStudents.Location = new Point(15, 42);
            dgvStudents.Name = "dgvStudents";
            dgvStudents.RowHeadersWidth = 51;
            dgvStudents.Size = new Size(910, 180);
            dgvStudents.TabIndex = 0;
            dgvStudents.CellClick += dgvStudents_CellClick;
            // 
            // StudentRecordsForm
            // 
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(241, 245, 245);
            ClientSize = new Size(980, 770);
            Controls.Add(picIcon);
            Controls.Add(lblHeader);
            Controls.Add(grpScan);
            Controls.Add(grpStudentInfo);
            Controls.Add(grpRecordActions);
            Controls.Add(grpRecords);
            Font = new Font("Segoe UI", 9.5F);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "StudentRecordsForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Student Records - Student Information Management System";
            Load += StudentRecordsForm_Load;
            ((System.ComponentModel.ISupportInitialize)picIcon).EndInit();
            grpScan.ResumeLayout(false);
            grpScan.PerformLayout();
            grpStudentInfo.ResumeLayout(false);
            grpStudentInfo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picQR).EndInit();
            grpRecordActions.ResumeLayout(false);
            grpRecords.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvStudents).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
