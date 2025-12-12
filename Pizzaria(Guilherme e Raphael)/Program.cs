class Program
{
    static void Main(string[] args)
    {
        Pizza p1 = new Pizza();
        Pizza p2 = new Pizza();
        Pizza p3 = new Pizza();

        Carrinho_de_Compra carrin = new Carrinho_de_Compra();

        p1.Adicionar_Ingrediente("Queijo", 1);
        p1.Adicionar_Ingrediente("Frango", 1);
        p1.CalcularPreco();
        p1.Mostrar_Ingredientes();
        carrin.AddItens(p1);

        Console.WriteLine("\n\n");

        p2.Adicionar_Ingrediente("Peperoni", 1);
        p2.Adicionar_Ingrediente("Carne desfiada", 1);
        p2.Adicionar_Ingrediente("Salsinha", 1);
        p2.CalcularPreco();
        p2.Mostrar_Ingredientes();
        carrin.AddItens(p2);

        Console.WriteLine("\n\n");

        p3.Adicionar_Ingrediente("Camarao", 1);
        p3.Adicionar_Ingrediente("Atum", 1);
        p3.CalcularPreco();
        p3.Mostrar_Ingredientes();
        carrin.AddItens(p3);

        Console.WriteLine("\n\n");

        carrin.mostrartudo();
    }
}