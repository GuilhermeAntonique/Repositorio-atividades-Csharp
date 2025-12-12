class Novo : Imovel
{
    private double acrescimo;

    public Novo(string endereco, double valor, double adicional)
        : base(endereco, valor)
    {
        acrescimo = adicional;
    }

    public double ObterPrecoFinal()
    {
        return valorBase + acrescimo;
    }
}