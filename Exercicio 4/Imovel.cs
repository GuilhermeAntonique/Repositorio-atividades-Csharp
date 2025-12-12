class Imovel
{
    protected string localizacao;
    protected double valorBase;

    public Imovel(string endereco, double valor)
    {
        localizacao = endereco;
        valorBase = valor;
    }
}