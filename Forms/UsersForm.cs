using System.Data;

namespace StudentInfoSystem;

public partial class UsersForm : Form
{
    private string? _selectedUser;
    private string? _selectedRole;

    public UsersForm()
    {
        InitializeComponent();

        picIcon.Image = Ui.Glyph(Icons.Users, Theme.Primary, 36);
        cboRole.Items.AddRange(Validator.Roles);
        txtPassword.UseSystemPasswordChar = true;

        Ui.StyleButton(btnAdd, Icons.Add, Theme.Primary, Color.White);
        Ui.StyleButton(btnUpdate, Icons.Update, Theme.Primary, Color.White);
        Ui.StyleButton(btnDelete, Icons.Delete, Theme.Danger, Color.White);
        Ui.StyleButton(btnClear, Icons.Clear, Theme.Surface, Theme.Text);
        Ui.StyleButton(btnBack, Icons.Back, Theme.Surface, Theme.Text);
        Ui.StyleGrid(dgvUsers);
    }

    private void UsersForm_Load(object? sender, EventArgs e)
    {
        // Only the Super Admin can open this screen.
        if (!Session.IsSuperAdmin)
        {
            Ui.Warn("Only the Super Admin can manage user accounts.");
            Close();
            return;
        }
        LoadGrid();
    }

    private void dgvUsers_CellClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0) return;
        var row = ((DataRowView)dgvUsers.Rows[e.RowIndex].DataBoundItem!).Row;
        _selectedUser = row["Username"].ToString();
        _selectedRole = row["Role"].ToString();
        txtUsername.Text = _selectedUser;
        txtUsername.ReadOnly = true;
        txtFullName.Text = row["FullName"].ToString();
        txtPassword.Clear();
        cboRole.SelectedItem = _selectedRole;
    }

    private void btnAdd_Click(object? sender, EventArgs e)
    {
        string username = txtUsername.Text.Trim();
        string fullName = txtFullName.Text.Trim();
        string password = txtPassword.Text;

        string? error = Validator.Username(username)
            ?? Validator.UserFullName(fullName)
            ?? Validator.NewPassword(password);
        if (error == null && cboRole.SelectedItem == null) error = "Please select a role.";
        if (error != null)
        {
            Ui.Warn(error);
            return;
        }

        if (Convert.ToInt32(Database.Scalar("SELECT COUNT(*) FROM Users WHERE Username = ?", username)) > 0)
        {
            Ui.Warn("That username already exists.");
            return;
        }

        string role = cboRole.SelectedItem!.ToString()!;
        var (hash, salt) = Security.HashPassword(password);
        Database.Execute("INSERT INTO Users (Username, FullName, PasswordHash, Salt, Role) VALUES (?, ?, ?, ?, ?)",
            username, fullName, hash, salt, role);
        Database.Log(Session.Username, "USER_ADD", username, $"Account created with role {role}");

        ClearFields();
        LoadGrid();
        Ui.Info("User account created.");
    }

    private void btnUpdate_Click(object? sender, EventArgs e)
    {
        if (_selectedUser == null)
        {
            Ui.Warn("Select an account in the table first.");
            return;
        }

        string fullName = txtFullName.Text.Trim();
        string password = txtPassword.Text;
        string role = cboRole.SelectedItem?.ToString() ?? "";

        string? error = Validator.UserFullName(fullName)
            ?? (password.Length > 0 ? Validator.NewPassword(password) : null)
            ?? (role.Length == 0 ? "Please select a role." : null);
        if (error != null)
        {
            Ui.Warn(error);
            return;
        }

        if (_selectedUser.Equals(Session.Username, StringComparison.OrdinalIgnoreCase) && role != _selectedRole)
        {
            Ui.Warn("You cannot change your own role.");
            return;
        }
        if (_selectedRole == "SA" && role != "SA" && CountSuperAdmins() <= 1)
        {
            Ui.Warn("The last Super Admin cannot be demoted.");
            return;
        }

        Database.Execute("UPDATE Users SET FullName = ?, Role = ? WHERE Username = ?", fullName, role, _selectedUser);
        if (password.Length > 0)
        {
            var (hash, salt) = Security.HashPassword(password);
            Database.Execute("UPDATE Users SET PasswordHash = ?, Salt = ? WHERE Username = ?", hash, salt, _selectedUser);
        }

        Database.Log(Session.Username, "USER_UPDATE", _selectedUser,
            $"Role {role}" + (password.Length > 0 ? ", password changed" : ""));
        ClearFields();
        LoadGrid();
        Ui.Info("User account updated.");
    }

    private void btnDelete_Click(object? sender, EventArgs e)
    {
        if (_selectedUser == null)
        {
            Ui.Warn("Select an account in the table first.");
            return;
        }
        if (_selectedUser.Equals(Session.Username, StringComparison.OrdinalIgnoreCase))
        {
            Ui.Warn("You cannot delete your own account.");
            return;
        }
        if (_selectedRole == "SA" && CountSuperAdmins() <= 1)
        {
            Ui.Warn("The last Super Admin account cannot be removed.");
            return;
        }
        if (!Ui.Confirm($"Delete the account '{_selectedUser}'?")) return;

        Database.Execute("DELETE FROM Users WHERE Username = ?", _selectedUser);
        Database.Log(Session.Username, "USER_DELETE", _selectedUser, "Account deleted");
        ClearFields();
        LoadGrid();
    }

    private void btnClear_Click(object? sender, EventArgs e)
    {
        ClearFields();
    }

    private void btnBack_Click(object? sender, EventArgs e) => Close();

    private static int CountSuperAdmins() =>
        Convert.ToInt32(Database.Scalar("SELECT COUNT(*) FROM Users WHERE Role = ?", "SA"));

    private void LoadGrid() =>
        dgvUsers.DataSource = Database.Query("SELECT Username, FullName, Role FROM Users ORDER BY Username");

    private void ClearFields()
    {
        _selectedUser = null;
        _selectedRole = null;
        txtUsername.Clear();
        txtUsername.ReadOnly = false;
        txtFullName.Clear();
        txtPassword.Clear();
        cboRole.SelectedItem = "U";
    }
}
