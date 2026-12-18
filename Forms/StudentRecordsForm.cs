using System.Data;



namespace StudentInfoSystem;



public partial class StudentRecordsForm : Form

{

    private const string SelectSql =

        "SELECT StudentNumber, FullName, Program, YearLevel, ContactNumber, EnrollmentStatus FROM Students";



    private string? _selectedNumber;



    public StudentRecordsForm()

    {

        InitializeComponent();



        Ui.MakeCircular(picIcon);

        cmbProgram.Items.AddRange(Validator.Programs);

        cmbYearLevel.Items.AddRange(Validator.YearLevels);

        cmbStatus.Items.AddRange(Validator.Statuses);



        Ui.StyleButton(btnAdd, Icons.Add, Theme.Primary, Color.White);

        Ui.StyleButton(btnUpdate, Icons.Update, Theme.Primary, Color.White);

        Ui.StyleButton(btnDelete, Icons.Delete, Theme.Danger, Color.White);

        Ui.StyleButton(btnSearch, Icons.Search, Theme.Surface, Theme.Text);

        Ui.StyleButton(btnClear, Icons.Clear, Theme.Surface, Theme.Text);

        Ui.StyleButton(btnBack, Icons.Back, Theme.Surface, Theme.Text);

        Ui.StyleGrid(dgvStudents);

    }



    private void StudentRecordsForm_Load(object? sender, EventArgs e)

    {

        // Role rules: a regular User is scan-only; only Admin and Super Admin can edit records.

        bool canEdit = Session.CanManageRecords;

        btnAdd.Enabled = canEdit;

        btnUpdate.Enabled = canEdit;

        btnDelete.Enabled = canEdit;

        txtStudentNumber.Enabled = canEdit;

        txtFullName.Enabled = canEdit;

        txtContactNumber.Enabled = canEdit;

        cmbProgram.Enabled = canEdit;

        cmbYearLevel.Enabled = canEdit;

        cmbStatus.Enabled = canEdit;

        LoadGrid();

    }



    private void txtScan_KeyDown(object? sender, KeyEventArgs e)

    {

        if (e.KeyCode != Keys.Enter) return;

        e.SuppressKeyPress = true;



        string code = txtScan.Text.Trim();

        txtScan.Clear();

        if (code.Length == 0) return;



        var rows = Database.Query(SelectSql + " WHERE StudentNumber = ?", code);

        if (rows.Rows.Count == 0)

        {

            Ui.Warn($"No student record matches \"{code}\".");

            return;

        }



        dgvStudents.DataSource = rows;

        LoadFields(rows.Rows[0]);

        Database.Log(Session.Username, "SCAN", code, "Record opened by scan");

    }



    private void txtStudentNumber_TextChanged(object? sender, EventArgs e)

    {

        picQR.Image?.Dispose();

        picQR.Image = null;

        string number = txtStudentNumber.Text.Trim();

        if (Validator.StudentNumber(number) == null)

            picQR.Image = QrHelper.Create(number);

    }



    private void dgvStudents_CellClick(object? sender, DataGridViewCellEventArgs e)

    {

        if (e.RowIndex < 0) return;

        var row = ((DataRowView)dgvStudents.Rows[e.RowIndex].DataBoundItem!).Row;

        LoadFields(row);

    }



    private void btnAdd_Click(object? sender, EventArgs e)

    {

        string? error = ValidateInputs();

        if (error != null)

        {

            Ui.Warn(error);

            return;

        }



        string number = txtStudentNumber.Text.Trim();

        if (Exists(number))

        {

            Ui.Warn("This student number already exists.");

            return;

        }



        Database.Execute(

            "INSERT INTO Students (StudentNumber, FullName, ContactNumber, Program, YearLevel, EnrollmentStatus) VALUES (?, ?, ?, ?, ?, ?)",

            number, txtFullName.Text.Trim(), txtContactNumber.Text.Trim(),

            cmbProgram.SelectedItem!.ToString()!, cmbYearLevel.SelectedItem!.ToString()!, cmbStatus.SelectedItem!.ToString()!);



        QrHelper.Save(number);

        Database.Log(Session.Username, "ADD", number, $"Added student {txtFullName.Text.Trim()}");

        ClearFields();

        LoadGrid();

        Ui.Info("Student record saved.");

    }



    private void btnUpdate_Click(object? sender, EventArgs e)

    {

        if (_selectedNumber == null)

        {

            Ui.Warn("Select a record in the table first.");

            return;

        }



        string? error = ValidateInputs();

        if (error != null)

        {

            Ui.Warn(error);

            return;

        }



        string number = txtStudentNumber.Text.Trim();

        if (number != _selectedNumber && Exists(number))

        {

            Ui.Warn("That student number is already used by another record.");

            return;

        }



        Database.Execute(

            "UPDATE Students SET StudentNumber = ?, FullName = ?, ContactNumber = ?, Program = ?, YearLevel = ?, EnrollmentStatus = ? WHERE StudentNumber = ?",

            number, txtFullName.Text.Trim(), txtContactNumber.Text.Trim(),

            cmbProgram.SelectedItem!.ToString()!, cmbYearLevel.SelectedItem!.ToString()!, cmbStatus.SelectedItem!.ToString()!,

            _selectedNumber);



        if (number != _selectedNumber) QrHelper.Delete(_selectedNumber);

        QrHelper.Save(number);

        Database.Log(Session.Username, "UPDATE", _selectedNumber, $"Record updated (now {number})");

        _selectedNumber = number;

        LoadGrid();

        Ui.Info("Student record updated.");

    }



    private void btnDelete_Click(object? sender, EventArgs e)

    {

        if (_selectedNumber == null)

        {

            Ui.Warn("Select a record in the table first.");

            return;

        }

        if (!Ui.Confirm($"Delete student record {_selectedNumber}? This cannot be undone.")) return;



        Database.Execute("DELETE FROM Students WHERE StudentNumber = ?", _selectedNumber);

        QrHelper.Delete(_selectedNumber);

        Database.Log(Session.Username, "DELETE", _selectedNumber, "Student record deleted");

        ClearFields();

        LoadGrid();

    }



    private void btnSearch_Click(object? sender, EventArgs e)

    {

        var conditions = new List<string>();

        var args = new List<object>();



        string number = txtStudentNumber.Text.Trim();

        string name = txtFullName.Text.Trim();

        if (number.Length > 0)

        {

            conditions.Add("StudentNumber LIKE ?");

            args.Add($"%{number}%");

        }

        if (name.Length > 0)

        {

            conditions.Add("FullName LIKE ?");

            args.Add($"%{name}%");

        }



        string sql = SelectSql

            + (conditions.Count > 0 ? " WHERE " + string.Join(" AND ", conditions) : "")

            + " ORDER BY StudentNumber";

        var table = Database.Query(sql, args.ToArray());

        dgvStudents.DataSource = table;

        if (table.Rows.Count == 0) Ui.Info("No matching student records found.");

    }



    private void btnClear_Click(object? sender, EventArgs e)

    {

        ClearFields();

        LoadGrid();

    }



    private void btnBack_Click(object? sender, EventArgs e) => Close();



    private string? ValidateInputs() =>

        Validator.StudentNumber(txtStudentNumber.Text.Trim())

        ?? Validator.FullName(txtFullName.Text.Trim())

        ?? Validator.ContactNumber(txtContactNumber.Text.Trim())

        ?? (cmbProgram.SelectedItem == null ? "Please select a program." : null)

        ?? (cmbYearLevel.SelectedItem == null ? "Please select a year level." : null)

        ?? (cmbStatus.SelectedItem == null ? "Please select an enrollment status." : null);



    private static bool Exists(string number) =>

        Convert.ToInt32(Database.Scalar("SELECT COUNT(*) FROM Students WHERE StudentNumber = ?", number)) > 0;



    private void LoadGrid() => dgvStudents.DataSource = Database.Query(SelectSql + " ORDER BY StudentNumber");



    private void LoadFields(DataRow row)

    {

        _selectedNumber = row["StudentNumber"].ToString();

        txtStudentNumber.Text = _selectedNumber;

        txtFullName.Text = row["FullName"].ToString();

        txtContactNumber.Text = row["ContactNumber"].ToString();

        cmbProgram.SelectedItem = row["Program"].ToString();

        cmbYearLevel.SelectedItem = row["YearLevel"].ToString();

        cmbStatus.SelectedItem = row["EnrollmentStatus"].ToString();

    }



    private void ClearFields()

    {

        _selectedNumber = null;

        txtScan.Clear();

        txtStudentNumber.Clear();

        txtFullName.Clear();

        txtContactNumber.Clear();

        cmbProgram.SelectedIndex = -1;

        cmbYearLevel.SelectedIndex = -1;

        cmbStatus.SelectedIndex = -1;

    }

}

