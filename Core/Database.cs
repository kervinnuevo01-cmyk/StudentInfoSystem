using System.Data;
using System.Data.OleDb;
using System.Reflection;
using System.Runtime.InteropServices;

namespace StudentInfoSystem;

public static class Database
{
    private const string Provider = "Microsoft.ACE.OLEDB.16.0";
    public static readonly string FolderPath = Path.Combine(AppContext.BaseDirectory, "Database");
    public static readonly string FilePath = Path.Combine(FolderPath, "StudentInfoSystem.accdb");
    private static string ConnectionString => $"Provider={Provider};Data Source={FilePath};";

    private static readonly (string Name, string Sql)[] Tables =
    {
        ("Students", "CREATE TABLE Students (StudentNumber TEXT(20) PRIMARY KEY, FullName TEXT(255), ContactNumber TEXT(11), Program TEXT(10), YearLevel TEXT(10), EnrollmentStatus TEXT(20))"),
        ("Users", "CREATE TABLE Users (Username TEXT(255) PRIMARY KEY, FullName TEXT(255), PasswordHash TEXT(255), Salt TEXT(255), Role TEXT(2))"),
        ("AuditLog", "CREATE TABLE AuditLog (Id AUTOINCREMENT PRIMARY KEY, Username TEXT(255), [Action] TEXT(50), Target TEXT(255), Details TEXT(255), CreatedAt DATETIME)")
    };

    public static void Initialize()
    {
        string step = "create folder";
        try
        {
            Directory.CreateDirectory(FolderPath);
            step = "create database file";
            if (!File.Exists(FilePath)) CreateFile();
            step = "create tables";
            CreateMissingTables();
            step = "check Super Admin";
            EnsureSuperAdmin();
        }
        catch (Exception ex)
        {
            throw new Exception($"Failed at step '{step}': {ex.Message}", ex);
        }
    }

    public static OleDbConnection Open()
    {
        var conn = new OleDbConnection(ConnectionString);
        conn.Open();
        return conn;
    }

    public static DataTable Query(string sql, params object?[] args)
    {
        using var conn = Open();
        using var cmd = CreateCommand(conn, sql, args);
        using var adapter = new OleDbDataAdapter(cmd);
        var table = new DataTable();
        adapter.Fill(table);
        return table;
    }

    public static object? Scalar(string sql, params object?[] args)
    {
        using var conn = Open();
        using var cmd = CreateCommand(conn, sql, args);
        return cmd.ExecuteScalar();
    }

    public static int Execute(string sql, params object?[] args)
    {
        using var conn = Open();
        using var cmd = CreateCommand(conn, sql, args);
        return cmd.ExecuteNonQuery();
    }

    public static void Log(string username, string action, string target, string details)
    {
        Execute("INSERT INTO AuditLog (Username, [Action], Target, Details, CreatedAt) VALUES (?, ?, ?, ?, ?)",
            Truncate(username, 255), action, Truncate(target, 255), Truncate(details, 255), DateTime.Now);
    }

    private static string Truncate(string value, int max) => value.Length <= max ? value : value[..max];

    // Every value goes through a parameter marker, never into the SQL text.
    private static OleDbCommand CreateCommand(OleDbConnection conn, string sql, object?[] args)
    {
        var cmd = new OleDbCommand(sql, conn);
        foreach (var arg in args)
        {
            if (arg is DateTime dt)
                cmd.Parameters.Add(new OleDbParameter { OleDbType = OleDbType.Date, Value = dt });
            else if (arg == null || arg == DBNull.Value)
                cmd.Parameters.Add(new OleDbParameter { OleDbType = OleDbType.VarWChar, Value = DBNull.Value });
            else
                cmd.Parameters.Add(new OleDbParameter { OleDbType = OleDbType.VarWChar, Value = arg.ToString() });
        }
        return cmd;
    }

    private static void CreateFile()
    {
        object catalog = Activator.CreateInstance(Type.GetTypeFromProgID("ADOX.Catalog")!)!;
        catalog.GetType().InvokeMember("Create", BindingFlags.InvokeMethod, null, catalog, new object[] { ConnectionString });
        Marshal.FinalReleaseComObject(catalog);
    }

    private static void CreateMissingTables()
    {
        var existing = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        using (var conn = Open())
        {
            foreach (DataRow row in conn.GetSchema("Tables").Rows)
                if (row["TABLE_TYPE"].ToString() == "TABLE")
                    existing.Add(row["TABLE_NAME"].ToString()!);
        }

        foreach (var (name, sql) in Tables)
            if (!existing.Contains(name)) Execute(sql);
    }

    private static void EnsureSuperAdmin()
    {
        if (Convert.ToInt32(Scalar("SELECT COUNT(*) FROM Users")) == 0)
        {
            var (hash, salt) = Security.HashPassword("admin123");
            Execute("INSERT INTO Users (Username, FullName, PasswordHash, Salt, Role) VALUES (?, ?, ?, ?, ?)",
                "admin", "System Administrator", hash, salt, "SA");
            Log("system", "USER_ADD", "admin", "Default Super Admin account created");
        }

        if (Convert.ToInt32(Scalar("SELECT COUNT(*) FROM Users WHERE Role = 'SA'")) == 0)
        {
            var first = Query("SELECT TOP 1 Username FROM Users ORDER BY Username");
            Execute("UPDATE Users SET Role = 'SA' WHERE Username = ?", first.Rows[0]["Username"]!.ToString());
        }
    }

}