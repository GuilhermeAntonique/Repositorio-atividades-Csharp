class CamaroteInferior : VIP
{
    private string setor;

    public CamaroteInferior(double preco, double adicional, string local)
        : base(preco, adicional)
    {
        setor = local;
    }

    public void MostrarLocal()
    {
        Console.WriteLine($"Setor do ingresso: {setor}");
    }
}