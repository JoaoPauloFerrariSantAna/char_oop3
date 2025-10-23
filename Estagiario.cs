using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP4;

public class Estagiario : Funcionario
{
    public Estagiario(string nome, double salarioBase) : base(nome, salarioBase) { }

    public override double CalcularSalario()
    {
        double salario = this.ObterSalario() / 2.0;

        return salario;
    }
}
