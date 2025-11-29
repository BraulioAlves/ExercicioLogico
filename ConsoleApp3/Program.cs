using System;

namespace ConsoleApp3
{
    class Program
    {
        static void Main(string[] args)
        {
            int anos,meses,dias, resultado;

            Console.WriteLine("Quandos anos você tem? ");
            anos = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Quantos meses de idade você tem? ");
            meses = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Quantos dias de idade você tem? ");
            dias = Convert.ToInt32(Console.ReadLine());

            resultado = (anos * 365) + (meses * 30) + dias;


            Console.WriteLine("Você já viveu  " + resultado + " dias." );
            Console.ReadKey();


        }
    }
}
