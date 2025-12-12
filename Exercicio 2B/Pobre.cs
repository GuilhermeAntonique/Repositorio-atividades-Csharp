class Pobre : Pessoa
{
    public void Trabalhar()
    {
        Console.WriteLine("A pessoa pobre está trabalhando muito.");
    }

    public override void MostrarAcao()
    {
        Console.WriteLine("A pessoa pobre está economizando centavos.");
    }
}