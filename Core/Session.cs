namespace StudentInfoSystem;

public static class Session
{
    public static string Username { get; private set; } = "";
    public static string FullName { get; private set; } = "";
    public static string Role { get; private set; } = "";

    public static bool IsSuperAdmin => Role == "SA";
    public static bool CanManageRecords => Role is "SA" or "A";
    public static string RoleName => Role switch { "SA" => "Super Admin", "A" => "Admin", _ => "User" };

    public static void Start(string username, string fullName, string role)
    {
        Username = username;
        FullName = fullName;
        Role = role;
    }

    public static void End() => Username = FullName = Role = "";
}
