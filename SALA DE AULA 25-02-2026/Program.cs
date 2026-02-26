namespace SALA_DE_AULA_25_02_2026
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Digite o valor de X1");
            double x1 = double.Parse(Console.ReadLine());

            Console.WriteLine("Digite o valor de Y1");
            double y1 = double.Parse(Console.ReadLine());

            Console.WriteLine("Digite o valor de X2");
            double x2 = double.Parse(Console.ReadLine());

            Console.WriteLine("Digite o valor de Y2");
            double y2 = double.Parse(Console.ReadLine());

            double DX = x2 - x1;

            double DY = y1 - y2;

            double D = Math.Sqrt((DX * DX) + (DY * DY));

            Console.WriteLine("Distancia = " + D);

           

        }
    }
}
