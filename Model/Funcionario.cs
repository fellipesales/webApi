public class Funcionario
{
    public decimal Salario { get; set; }
    public decimal PDesc { get; set; }

    public Funcionario(decimal salario, decimal pDesc)
    {
        Salario = salario;
        PDesc = pDesc;
    }
    public decimal CalcularDescontoSalario()
    {
        return this.Salario - ((this.Salario * this.PDesc) / 100);
    }

}