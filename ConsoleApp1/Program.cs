using System;


namespace ConsoleApp1
{
    class Program
    {
       
        static void Main(string[] args)
        {
             int numero1, numero2, soma, divisao, subtracao, multiplicacao;

            Console.WriteLine("Digite o primeiro número: " );
             numero1 = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Digite o segundo número: " );
             numero2 = Convert.ToInt32(Console.ReadLine());
                
            Console.WriteLine("A soma dos números é: " + (soma = numero1 + numero2));

            Console.WriteLine("A subtração dos números é: " + (subtracao = numero1 - numero2));

            Console.WriteLine("A multiplicação dos números é: " + (multiplicacao = numero1 * numero2));

            Console.WriteLine("A divisão dos números é: " + (divisao = numero1 / numero2));

            Console.ReadKey();
        }
    }
}
