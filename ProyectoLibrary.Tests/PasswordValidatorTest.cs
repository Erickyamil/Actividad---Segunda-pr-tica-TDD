namespace ProyectoLibrary.Tests;

public class PasswordValidatorTest
{
    [Theory]
    // Prueba casos válidos
    [InlineData("Constraseña2026!", true)] 
    [InlineData("aB1!5678", true)]          // Justo en el límite de 8
    [InlineData("MuyLargaYValida@2026", true)]

    // Prueba casos no válidos
    [InlineData("contraseña2026!", false)] // Falta mayúscula
    [InlineData("CONTRASEÑA2026!", false)] // Falta minúscula
    [InlineData("contraseña!", false)]     // Falta dígito
    [InlineData("Contraseña", false)]      // Falta símbolo
    [InlineData("Contra!", false)]         // Muy corta

    // Casos borde y entradas no válidas
    [InlineData(null, false)]              // Entrada nula
    [InlineData("", false)]                // String vacío
    [InlineData("   ", false)]              // Solo espacios
    [InlineData("Contraseña 2026!", false)] // Contiene espacio
    public void IsValidPassword_VariousCases_ReturnsExpectedResult(string? password, bool expected)
    {
        bool result = PasswordValidator.IsValidPassword(password);
        Assert.Equal(expected, result);
    }
}
