class Ingresso
{
    protected double precoIngresso;

    public Ingresso(double preco)
    {
        precoIngresso = preco;
    }

    public virtual void ExibirValor()
    {
        Console.WriteLine($"Preço do ingresso: R$ {precoIngresso}");
    }
}