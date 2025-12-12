class Assistente_Admnistrativo : Assistente
{
    public string turno;

    public void confereTurno()
    {
        if (turno == "Noite")
    {
            salario = salario + 500;
    }
    }
}