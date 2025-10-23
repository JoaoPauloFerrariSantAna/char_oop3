namespace OOP4;

public class Program
{
    static void Main(string[] args)
    {
        FuncionarioPj funcionarioPj = new FuncionarioPj("john", 100, 5);

        Console.WriteLine(funcionarioPj.CalcularSalario());
    }
}
