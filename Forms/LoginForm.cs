namespace StudentInfoSystem;

public partial class LoginForm : Form
{
    public LoginForm()
    {
        InitializeComponent();
        Ui.MakeCircular(picLogo);
        Ui.StyleButton(btnLogin, Icons.Login, Theme.Primary, Color.White);
        Ui.StyleButton(btnExit, Icons.Exit, Theme.Surface, Theme.Text);
    }

    private void btnLogin_Click(object? sender, EventArgs e)
    {
        string username = txtUsername.Text.Trim();
        string password = txtPassword.Text;

        string? error = Validator.Username(username);
        if (error == null && password.Length == 0) error = "Please enter your password.";
        if (error != null)
        {
            Ui.Warn(error);
            return;
        }

        var rows = Database.Query("SELECT Username, FullName, PasswordHash, Salt, Role FROM Users WHERE Username = ?", username);
        if (rows.Rows.Count == 1)
        {
            var row = rows.Rows[0];
            if (Security.Verify(password, row["PasswordHash"].ToString()!, row["Salt"].ToString()!))
            {
                string name = row["Username"].ToString()!;
                Session.Start(name, row["FullName"].ToString()!, row["Role"].ToString()!);
                Database.Log(name, "LOGIN", name, "Successful login");
                DialogResult = DialogResult.OK;
                Close();
                return;
            }
        }

        Database.Log(username, "LOGIN_FAILED", username, "Invalid username or password");
        Ui.Warn("Invalid username or password.");
        txtPassword.Clear();
        txtPassword.Focus();
    }

    private void btnExit_Click(object? sender, EventArgs e)
    {
        if (!Ui.Confirm("Exit the application?")) return;
        DialogResult = DialogResult.Cancel;
        Close();
    }

    private void chkShowPassword_CheckedChanged(object? sender, EventArgs e) =>
        txtPassword.UseSystemPasswordChar = !chkShowPassword.Checked;
}
