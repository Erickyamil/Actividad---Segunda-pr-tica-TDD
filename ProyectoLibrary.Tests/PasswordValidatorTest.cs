namespace ProyectoLibrary.Tests;

public class PasswordValidatorTest
{
    [Theory]
    // Prueba casos válidos
    [InlineData("Constraseña2026!", "VÁLIDA")] 
    [InlineData("aB1!5678", "VÁLIDA")]
    [InlineData("MuyLargaYValida@2026", "VÁLIDA")]

    // Prueba casos no válidos
    [InlineData("contraseña2026!", "INVÁLIDA")] 
    [InlineData("CONTRASEÑA2026!", "INVÁLIDA")]
    [InlineData("contraseña!", "INVÁLIDA")]
    [InlineData("Contraseña", "INVÁLIDA")]
    [InlineData("Contra!", "INVÁLIDA")]

    // Casos borde y entradas no válidas
    [InlineData(null, "INVÁLIDA")]
    [InlineData("", "INVÁLIDA")]
    [InlineData("   ", "INVÁLIDA")]
    [InlineData("Contraseña 2026!", "INVÁLIDA")]

    public void IsValidPassword_VariousCases_ReturnsExpectedResult(string? password, string expected)
    {
        string result = PasswordValidator.IsValidPassword(password);
        
        Assert.Equal(expected, result);
    }
}