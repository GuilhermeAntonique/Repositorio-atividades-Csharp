using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== Teste de Ingressos ===");

        Console.Write("Digite 1 - Normal | 2 - VIP: ");
        int tipo = int.Parse(Console.ReadLine());

        if (tipo == 1)
        {
            Normal ingressoNormal = new Normal(40);
            ingressoNormal.MostrarTipo();
            ingressoNormal.ExibirValor();
        }
        else
        {
            Console.Write("Digite 1 - Camarote Superior | 2 - Camarote Inferior: ");
            int tipoVip = int.Parse(Console.ReadLine());

            if (tipoVip == 1)
            {
                CamaroteSuperior vipSup = new CamaroteSuperior(40, 20, 15);
                Console.WriteLine("Ingresso VIP - Camarote Superior");
                Console.WriteLine("Preço final: " + vipSup.ValorTotal());
            }
            else
            {
                CamaroteInferior vipInf = new CamaroteInferior(40, 20, "Área Premium");
                Console.WriteLine("Ingresso VIP - Camarote Inferior");
                vipInf.ExibirValor();
                vipInf.MostrarLocal();
            }
        }

    }
}