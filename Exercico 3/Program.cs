namespace Exercicio_3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Nota 1 = ");
            double n1 = Double.Parse(Console.ReadLine());

            Console.WriteLine("Nota 2 = ");
            double n2 = Double.Parse(Console.ReadLine());

            Console.WriteLine("Nota 3 = ");
            double n3 = Double.Parse(Console.ReadLine());

            Double m = (n1 + n2 + n3) / 3;

            Console.WriteLine("Media = " + m);
        }
    }
}
