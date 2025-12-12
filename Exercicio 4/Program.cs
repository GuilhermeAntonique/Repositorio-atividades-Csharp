using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== Teste de Imóveis ===");

        Console.Write("Digite 1 - Novo | 2 - Velho: ");
        int tipo = int.Parse(Console.ReadLine());

        if (tipo == 1)
        {
            Novo imovelNovo = new Novo("Av. Paulista", 350000, 50000);
            Console.WriteLine("Preço final do imóvel novo: " + imovelNovo.ObterPrecoFinal());
        }
        else
        {
            Velho imovelVelho = new Velho("Rua Antiga", 200000, 30000);
            Console.WriteLine("Preço final do imóvel velho: " + imovelVelho.ObterPrecoFinal());
        }
        
    }
}