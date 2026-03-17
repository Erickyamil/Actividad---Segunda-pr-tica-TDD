using System.Text.RegularExpressions;

namespace ProyectoLibrary;

public static partial class PasswordValidator
{
    [GeneratedRegex(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[!@#$%])\S{8,}$")]
    private static partial Regex MyPasswordRegex();
    
    public static string IsValidPassword(string? password) 
    {
        bool isValid = !string.IsNullOrWhiteSpace(password) && MyPasswordRegex().IsMatch(password);
        
        return isValid ? "VÁLIDA" : "INVÁLIDA";
    }
}