class Assistente : Funcionario
{
    private string matricula;

    public string col_Matricula
    {
        get { return matricula; }       
        set { matricula = value; }      
    }
    public override void exibeDados()
    {
        Console.WriteLine("\nNumero de matricula: " + matricula + "\nNome: " + nome + "\nSalario: R$" + salario + "\nGanho anual: R$" + ganho_anual);
    }
}