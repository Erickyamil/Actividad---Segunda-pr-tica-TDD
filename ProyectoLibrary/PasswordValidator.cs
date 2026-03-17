using System.Text.RegularExpressions;

namespace ProyectoLibrary;

public static partial class PasswordValidator
{
    // Usamos una expresión y el motor Regex.
    [GeneratedRegex(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[!@#$%])\S{8,}$")]
    private static partial Regex MyPasswordRegex();

    public static bool IsValidPassword(string? password) =>
        !string.IsNullOrWhiteSpace(password) && MyPasswordRegex().IsMatch(password);
}