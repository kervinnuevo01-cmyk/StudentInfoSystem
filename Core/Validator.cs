using System.Text.RegularExpressions;

namespace StudentInfoSystem;

public static class Validator
{
    public static readonly string[] Programs = { "BSIT", "BSCS", "BSCpE", "BSIS", "BSBA", "BSED" };
    public static readonly string[] YearLevels = { "1st Year", "2nd Year", "3rd Year", "4th Year" };
    public static readonly string[] Statuses = { "Regular", "Irregular", "On Leave", "Graduated" };
    public static readonly string[] Roles = { "SA", "A", "U" };

    public static string? StudentNumber(string s) =>
        Regex.IsMatch(s, @"^\d{4}-\d{5}$") ? null : "Student number must follow the format 2026-00123.";

    public static string? FullName(string s) =>
        Regex.IsMatch(s, @"^[A-Za-z .'\-]{3,255}$")
            ? null
            : "Full name must be at least 3 characters and contain only letters, spaces, periods, apostrophes, and hyphens.";

    public static string? ContactNumber(string s) =>
        Regex.IsMatch(s, @"^09\d{9}$") ? null : "Contact number must be 11 digits and start with 09.";

    public static string? Username(string s) =>
        s.Length >= 4 && !s.Any(char.IsWhiteSpace) ? null : "Username must be at least 4 characters with no spaces.";

    public static string? UserFullName(string s) =>
        s.Length >= 3 ? null : "Full name must be at least 3 characters.";

    public static string? NewPassword(string s) =>
        s.Length >= 6 ? null : "Password must be at least 6 characters.";
}
