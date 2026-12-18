namespace StudentInfoSystem;

public partial class MainForm : Form
{
    public MainForm()
    {
        InitializeComponent();
        Ui.MakeCircular(picLogo);
    }

    private void MainForm_Load(object? sender, EventArgs e)
    {
        lblWelcome.Text = $"Welcome, {Session.FullName} ({Session.Username})  -  {Session.RoleName}";

        // Role rules:
        // - Super Admin sees Users + Audit Log (Logout moves to row 2).
        // - Admin sees Audit Log (Users hidden).
        // - Regular User sees Student Records + Logout only.
        bool isSuperAdmin = Session.IsSuperAdmin;
        bool canViewLogs = Session.CanManageRecords;

        btnUsers.Visible = isSuperAdmin;
        btnAuditLog.Visible = canViewLogs;

        if (isSuperAdmin)
        {
            btnUsers.Location = new Point(310, 262);
            btnAuditLog.Location = new Point(596, 262);
            btnLogout.Location = new Point(20, 408);
        }
        else if (canViewLogs)
        {
            btnAuditLog.Location = new Point(310, 262);
            btnLogout.Location = new Point(596, 262);
        }
        else
        {
            btnLogout.Location = new Point(310, 262);
        }

        RefreshCounts();
    }

    private void RefreshCounts()
    {
        lblTotalStudents.Text = Count("SELECT COUNT(*) FROM Students").ToString();
        lblRegular.Text = Count("SELECT COUNT(*) FROM Students WHERE EnrollmentStatus = ?", "Regular").ToString();
        lblGraduated.Text = Count("SELECT COUNT(*) FROM Students WHERE EnrollmentStatus = ?", "Graduated").ToString();
    }

    private static int Count(string sql, params object?[] args) => Convert.ToInt32(Database.Scalar(sql, args));

    private void OpenChild(Form form)
    {
        Hide();
        using (form) form.ShowDialog(this);
        Show();
        RefreshCounts();
    }

    private void btnRecords_Click(object? sender, EventArgs e) => OpenChild(new StudentRecordsForm());

    private void btnUsers_Click(object? sender, EventArgs e) => OpenChild(new UsersForm());

    private void btnAuditLog_Click(object? sender, EventArgs e) => OpenChild(new AuditLogForm());

    private void btnLogout_Click(object? sender, EventArgs e)
    {
        if (!Ui.Confirm("Log out of the system?")) return;
        Database.Log(Session.Username, "LOGOUT", Session.Username, "User logged out");
        Session.End();
        DialogResult = DialogResult.Retry;
        Close();
    }
}
