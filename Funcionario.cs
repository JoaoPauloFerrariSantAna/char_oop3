using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP4;

public class Funcionario
{
    public string Nome;
    private double SalarioBase;

    public Funcionario(string nome, double salarioBase)
    {
        this.Nome = nome;
        this.SalarioBase = salarioBase;
    }

    public double ObterSalario()
    {
        return this.SalarioBase;
    }

    public virtual double CalcularSalario()
    {
        return this.SalarioBase;
    }
}
