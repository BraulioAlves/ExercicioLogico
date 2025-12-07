using System;


namespace ConsoleApp6
{
    class Program
    {
        static void Main(string[] args)
        {
            string funcionario;
            int salarioatual, porcentagem=10, novosalario;

            Console.WriteLine("Digite o nome do funcionário:");
            funcionario = Console.ReadLine();

            Console.WriteLine("Digite o salário atual do funcionário:");
            salarioatual = int.Parse(Console.ReadLine());
            
            Console.WriteLine("O funcionário " + funcionario + " tinha um salário de R$" + salarioatual + " receberá um aumento de " + porcentagem +
             "%, totalizando um novo salário de R$" + (novosalario = salarioatual + (salarioatual * porcentagem / 100)));
            
            Console.ReadKey();
        }
    }
}