using System.Data;

namespace StudentInfoSystem;

public partial class AuditLogForm : Form
{
    private static readonly string[] Actions =
    {
        "All",
        "LOGIN",
        "LOGIN_FAILED",
        "LOGOUT",
        "SCAN",
        "ADD",
        "UPDATE",
        "DELETE",
        "USER_ADD",
        "USER_UPDATE",
        "USER_DELETE"
    };

    public AuditLogForm()
    {
        InitializeComponent();

        picIcon.Image = Ui.Glyph(Icons.AuditLog, Theme.Primary, 36);
        cboAction.Items.AddRange(Actions);
        cboAction.SelectedIndex = 0;

        Ui.StyleButton(btnSearch, Icons.Search, Theme.Primary, Color.White);
        Ui.StyleButton(btnClear, Icons.Clear, Theme.Surface, Theme.Text);
        Ui.StyleButton(btnBack, Icons.Back, Theme.Surface, Theme.Text);
        Ui.StyleGrid(dgvLogs);
    }

    private void AuditLogForm_Load(object? sender, EventArgs e)
    {
        if (!Session.CanManageRecords)
        {
            Ui.Warn("Only Admins and Super Admins can view the audit log.");
            Close();
            return;
        }
        LoadGrid();
    }

    private void txtSearch_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode != Keys.Enter) return;
        e.SuppressKeyPress = true;
        LoadGrid();
    }

    private void btnSearch_Click(object? sender, EventArgs e) => LoadGrid();

    private void btnClear_Click(object? sender, EventArgs e)
    {
        txtSearch.Clear();
        cboAction.SelectedIndex = 0;
        LoadGrid();
    }

    private void btnBack_Click(object? sender, EventArgs e) => Close();

    private void LoadGrid()
    {
        var conditions = new List<string>();
        var args = new List<object>();

        string keyword = txtSearch.Text.Trim();
        if (keyword.Length > 0)
        {
            conditions.Add("(Username LIKE ? OR Target LIKE ? OR Details LIKE ?)");
            string pattern = $"%{keyword}%";
            args.Add(pattern);
            args.Add(pattern);
            args.Add(pattern);
        }

        string action = cboAction.SelectedItem?.ToString() ?? "All";
        if (action != "All")
        {
            conditions.Add("[Action] = ?");
            args.Add(action);
        }

        string sql = "SELECT Id, CreatedAt, Username, [Action], Target, Details FROM AuditLog"
            + (conditions.Count > 0 ? " WHERE " + string.Join(" AND ", conditions) : "")
            + " ORDER BY Id DESC";

        var table = Database.Query(sql, args.ToArray());
        dgvLogs.DataSource = table;
        FormatColumns();
    }

    private void FormatColumns()
    {
        if (dgvLogs.Columns["Id"] is DataGridViewColumn idCol)
        {
            idCol.FillWeight = 40;
            idCol.HeaderText = "ID";
        }
        if (dgvLogs.Columns["CreatedAt"] is DataGridViewColumn dateCol)
        {
            dateCol.FillWeight = 115;
            dateCol.HeaderText = "Date & Time";
            dateCol.DefaultCellStyle.Format = "yyyy-MM-dd HH:mm:ss";
        }
        if (dgvLogs.Columns["Username"] is DataGridViewColumn userCol)
            userCol.FillWeight = 85;
        if (dgvLogs.Columns["Action"] is DataGridViewColumn actionCol)
            actionCol.FillWeight = 85;
        if (dgvLogs.Columns["Target"] is DataGridViewColumn targetCol)
            targetCol.FillWeight = 95;
        if (dgvLogs.Columns["Details"] is DataGridViewColumn detailsCol)
            detailsCol.FillWeight = 180;
    }
}
