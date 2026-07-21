namespace DevTraining;

public class EstoqueService{

    public bool TemEstoque(int quantidade)
{
    if (quantidade < 0)
        throw new ArgumentException("A quantidade não pode ser negativa.");

    return quantidade > 0;
}
}
