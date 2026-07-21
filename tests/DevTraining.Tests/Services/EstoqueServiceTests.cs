namespace DevTraining.Tests;

public class EstoqueServiceTests
{
    [Theory]
    [InlineData(3, true)]
    [InlineData(1, true)]
    [InlineData(0, false)]
    public void Deve_validar_estoque(int quantidade, bool esperado)
    {
        // Arrange
        var service = new EstoqueService();

        // Act
        var resultado = service.TemEstoque(quantidade);

        // Assert
        Assert.Equal(esperado, resultado);
    }

    [Fact]
    public void Deve_lancar_excecao_quando_quantidade_for_negativa(){

          // Arrange
        var service = new EstoqueService();

         // Act + Assert
        Assert.Throws<ArgumentException>(() =>
        {
            service.TemEstoque(-5);
        });
    }
}