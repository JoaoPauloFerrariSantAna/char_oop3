using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP4;

public class FuncionarioClt : Funcionario
{
    public FuncionarioClt(string nome, double salarioBase) : base(nome, salarioBase) { }

    public override double CalcularSalario()
    {
        return base.ObterSalario();
    }
}
