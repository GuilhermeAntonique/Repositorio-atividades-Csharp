class Velho : Imovel
{
    private double abatimento;

    public Velho(string endereco, double valor, double desconto)
        : base(endereco, valor)
    {
        abatimento = desconto;
    }

    public double ObterPrecoFinal()
    {
        return valorBase - abatimento;
    }
}