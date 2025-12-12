class Rica : Pessoa
{
    private double dinheiro;

    public Rica(double saldo)
    {
        dinheiro = saldo;
    }

    public void Comprar()
    {
        Console.WriteLine($"A pessoa rica fez uma compra. Dinheiro restante: {dinheiro - 200}");
    }

    public override void MostrarAcao()
    {
        Console.WriteLine("A pessoa rica está investindo em imóveis.");
    }
}