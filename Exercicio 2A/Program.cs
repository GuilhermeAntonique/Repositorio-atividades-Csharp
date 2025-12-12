class Program
{
    static void Main()
    {
        Console.WriteLine("=== Teste de Animais ===");

        Cachorro dog = new Cachorro();
        Gato cat = new Gato();

        dog.Latir();
        dog.Caminhar();

        cat.Miar();
        cat.Caminhar();
    }
}