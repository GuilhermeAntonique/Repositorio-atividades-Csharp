class Funcionario
{
    public string nome;
    public double salario;
    public double ganho_anual;

    public void addAumento(double valor)
    {
        salario = salario + valor;
    }

    public void ganhoAnual()
    {
        ganho_anual = salario * 12;
    }

    public virtual void exibeDados()
    {
        Console.WriteLine("\nNome: " + nome + "\nSalario: R$" + salario + "\nGanho anual: R$" + ganho_anual);
    }
}