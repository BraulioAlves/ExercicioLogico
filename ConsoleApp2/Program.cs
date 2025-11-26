using System;
using System.Collections.Generic;
// See https://aka.ms/new-console-template for more information
namespace ConsoleApp2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int numero1, numero2, numero3, numero4, soma;

            Console.WriteLine("Digite o primeiro número: ");
            numero1 = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Digite o segundo número: ");
            numero2 = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Digite o terceiro número: ");
            numero3 = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Digite o quarto número: ");
            numero4 = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("A soma dos números é: " + (soma = numero1 + numero2 + numero3 + numero4));

            Console.ReadKey();
        }
    }
}