using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP4;

public class FuncionarioPj : Funcionario
{
    private int ProjetosIntregues;

    public FuncionarioPj(string nome, double salarioBase, int projetosIntregues) : base(nome, salarioBase)
    {
        this.ProjetosIntregues = projetosIntregues;
    }

    public override double CalcularSalario()
    {
        double salarioInicial = base.CalcularSalario();
        return salarioInicial + ((salarioInicial * 0.10) * this.ProjetosIntregues);
    }
}
