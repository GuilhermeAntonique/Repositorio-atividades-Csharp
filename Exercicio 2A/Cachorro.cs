class Cachorro : Animal
{
    public void Latir()
    {
        Console.WriteLine("O cachorro está latindo: Au Au!");
    }

    public override void Caminhar()
    {
        Console.WriteLine("O cachorro está andando pelo quintal.");
    }
}