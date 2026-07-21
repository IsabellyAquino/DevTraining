namespace DevTraining.Tests;

public class EstoqueServiceTests
{
    [Fact]
    public void Deve_retornar_true_quando_houver_estoque()
    {
        // Arrange
        var service = new EstoqueService();

        // Act
        var resultado = service.TemEstoque(3);

        // Assert
        Assert.True(resultado);
    }

    [Fact]
    public void Deve_retornar_false_quando_nao_houver_estoque()
    {
        // Arrange
        var service = new EstoqueService();

        // Act
        var resultado = service.TemEstoque(0);

        // Assert
        Assert.False(resultado);
    }

    
}
