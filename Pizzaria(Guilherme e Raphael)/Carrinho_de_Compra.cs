using System.Numerics;

class Carrinho_de_Compra
{
    private List<Pizza> Pizzas = new List<Pizza>();

    public void AddItens(Pizza p)
    {
        if (p.GetQTDITENS() > 0)
        {
            Pizzas.Add(p);
            Console.WriteLine("\nPizza Adicionada no seu carrinho");

        }
        else
        {
            Console.WriteLine("\nVoce precisa adicionar pelo menos um ingrediente a pizza");

        }


    }

    public int ValorTotal()
    {

        int vtotal = 0;
        foreach (Pizza p in Pizzas)
        {
            vtotal += p.getpreco();

        }
        return vtotal;
    }

    public void mostrartudo()
    {
        Console.WriteLine("\n\nValor total: " + ValorTotal());
    }
}