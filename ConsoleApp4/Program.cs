namespace ConsoleApp4
{
    class Program
    {
        static void Main(string[] args)
        {
            int moradores, votosBrancos, votosNulos, votosValidos, PersentualBrancos, PercentualNulos, PercentualValidos;

            Console.WriteLine("Escreva o total de moradores :");
            moradores = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Escreva o total de votos brancos :");
            votosBrancos = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Escreva o total de votos nulos :");
            votosNulos = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Escreva o total de votos válidos :");
            votosValidos = Convert.ToInt32(Console.ReadLine());


            PersentualBrancos = (votosBrancos * 100) / moradores;
            PercentualNulos = (votosNulos * 100) / moradores;
            PercentualValidos = (votosValidos * 100) / moradores;

            Console.WriteLine("Votos brancos  : " + PersentualBrancos + "%");
            Console.WriteLine("Votos nulos  : " + PercentualNulos + "%");
            Console.WriteLine("Votos válidos  : " + PercentualValidos + "%");

            Console.ReadKey();
        }
    }
}
