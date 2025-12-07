using System;

namespace ConsoleApp6
{
    class Program
    {
        static void Main(string[] args)
        {
            int carrovendido, totalvendas, salariofixo, valortotalreceber;

            Console.WriteLine("Digite o número de carros vendidos: ");
            carrovendido = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Escreva o valor total das vendas: ");
            totalvendas = Convert.ToInt32(Console.ReadLine());

            

            Console.WriteLine("Escreva o valor do salário fixo: ");
            salariofixo = Convert.ToInt32(Console.ReadLine());


            Console.WriteLine("O valor total a receber é de: " + "R$" + (valortotalreceber = salariofixo +(carrovendido * totalvendas * 5 / 100)));




            Console.ReadKey();
        }
    }
}