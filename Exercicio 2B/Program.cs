class Program
{
    static void Main()
    {
        Console.WriteLine("=== Teste de Pessoas ===");

        Rica pessoaRica = new Rica(8000);
        Pobre pessoaPobre = new Pobre();
        Miseravel pessoaMiseravel = new Miseravel();

        pessoaRica.Comprar();
        pessoaRica.MostrarAcao();

        pessoaPobre.Trabalhar();
        pessoaPobre.MostrarAcao();

        pessoaMiseravel.Mendigar();
        pessoaMiseravel.MostrarAcao();
    }
}