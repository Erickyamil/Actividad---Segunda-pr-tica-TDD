namespace ProyectoLibrary.Tests;

public class PasswordValidatorTest
{
    [Theory]
    // Comprueba varios casos de prueba.
    [InlineData("Constraseña2026!", true)] 
    [InlineData("contraseña2026!", false)] //falta mayuscula
    [InlineData("CONTRASEÑA2026!", false)] //falta minuscula
    [InlineData("contraseña!", false)]     //digito faltante
    [InlineData("Contraseña", false)]      //simbolo faltante
    [InlineData("Contra!", false)]         //tamaño minimo 
    public void IsValidPassword_VariousCases_ReturnsExpectedResult(string password, bool expected)
    {
        bool result = PasswordValidator.IsValidPassword(password);
        Assert.Equal(expected, result);
    }
}
