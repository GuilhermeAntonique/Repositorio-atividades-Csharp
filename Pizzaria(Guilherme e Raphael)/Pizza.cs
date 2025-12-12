using System;
using System.Collections.Generic;

class Pizza
{
    public int Preco;
    private Dictionary<string, int> Ingredientes_Usados = new Dictionary<string, int>();

    public void Adicionar_Ingrediente(string ingrediente, int qnt)
    {
        if (Ingredientes_Usados.ContainsKey(ingrediente))
        {
            Ingredientes_Usados[ingrediente] += qnt;
        }
        else
        {
            Ingredientes_Usados[ingrediente] = qnt;
        }
    }

    public void CalcularPreco()
    {
        int qtd_ingredientes = Ingredientes_Usados.Count;

        if (qtd_ingredientes <= 2)
        {
            Preco = 15;
        }
        else if (qtd_ingredientes <= 5)
        {
            Preco = 20;
        }
        else
        {
            Preco = 23;
        }

        Console.WriteLine("Sua pizza contém " + qtd_ingredientes + " ingredientes e custa R$" + Preco);
    }

    public void Mostrar_Ingredientes()
    {
        Console.WriteLine("Ingredientes usados na pizza:");
        foreach (var item in Ingredientes_Usados)
        {
            Console.WriteLine(item.Key +": " + item.Value + "x");
        }
    }
    public int GetQTDITENS()
    {
        return Ingredientes_Usados.Count;
    }
    public int getpreco()
    {
        return Preco;
    }
}