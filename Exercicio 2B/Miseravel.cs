class Miseravel : Pessoa
{
    public void Mendigar()
    {
        Console.WriteLine("A pessoa miserável está pedindo comida.");
    }

    public override void MostrarAcao()
    {
        Console.WriteLine("A pessoa miserável tenta sobreviver.");
    }
}