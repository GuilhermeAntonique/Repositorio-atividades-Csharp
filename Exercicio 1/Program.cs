class Program
{
    static void Main(string[] args)
    {
        Assistente assist = new Assistente();
        assist.nome = "Carlitos";
        assist.salario = 1800.0;
        assist.ganhoAnual();
        assist.col_Matricula = "36647-09";
        assist.exibeDados();

        Console.WriteLine("\n\n");

        Assistente_Tecnico assist_tec = new Assistente_Tecnico();
        assist_tec.nome = "Marcola";
        assist_tec.salario = 2000.0;
        assist_tec.BonusSalarial();
        assist_tec.ganhoAnual();
        assist_tec.col_Matricula = "12345-67";
        assist_tec.exibeDados();

        Console.WriteLine("\n\n");

        Assistente_Admnistrativo assist_adm = new Assistente_Admnistrativo();
        assist_adm.nome = "Raphinha";
        assist_adm.salario = 2200.0;
        assist_adm.confereTurno();
        assist_adm.ganhoAnual();
        assist_adm.col_Matricula = "76543-21";
        assist_adm.exibeDados();
    }
}