class Gato : Animal
{
    public void Miar()
    {
        Console.WriteLine("O gato está miando: Miau!");
    }

    public override void Caminhar()
    {
        Console.WriteLine("O gato caminha de forma silenciosa.");
    }
}