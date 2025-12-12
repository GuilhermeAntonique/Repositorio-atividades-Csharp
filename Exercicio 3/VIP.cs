class VIP : Ingresso
{
    protected double valorAdicional;

    public VIP(double preco, double adicional) : base(preco)
    {
        valorAdicional = adicional;
    }

    public double ObterValorVIP()
    {
        return precoIngresso + valorAdicional;
    }
}