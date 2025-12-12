class CamaroteSuperior : VIP
{
    private double taxaExtra;

    public CamaroteSuperior(double preco, double adicional, double extra)
        : base(preco, adicional)
    {
        taxaExtra = extra;
    }

    public double ValorTotal()
    {
        return precoIngresso + valorAdicional + taxaExtra;
    }
}