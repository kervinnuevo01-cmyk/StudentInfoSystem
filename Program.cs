namespace StudentInfoSystem;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        Application.SetHighDpiMode(HighDpiMode.SystemAware);
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);

        try
        {
            Database.Initialize();
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                "Could not open the database.\n\n" + ex.Message +
                "\n\nInstall the Microsoft Access Database Engine 2016 Redistributable (x64).",
                "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        // Logout returns Retry, which sends the user back to the login screen.
        while (true)
        {
            using var login = new LoginForm();
            if (login.ShowDialog() != DialogResult.OK) break;

            using var main = new MainForm();
            if (main.ShowDialog() != DialogResult.Retry) break;
        }
    }
}
