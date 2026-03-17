using System.Text.RegularExpressions;

namespace ProyectoLibrary;

public static class PasswordValidator
{
    private static readonly Regex PasswordRegex = new (
        @"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[!@#$%]).{8,}$", 
        RegexOptions.Compiled
    );

    public static bool IsValidPassword(string password)
    {
        return PasswordRegex.IsMatch(password);
    }
}
