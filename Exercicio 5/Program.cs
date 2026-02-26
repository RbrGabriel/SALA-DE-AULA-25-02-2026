namespace Exercicio_5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Valor de A");
            int a = int.Parse(Console.ReadLine());

            Console.WriteLine("Valor de B");
            int b = int.Parse(Console.ReadLine());

            Console.WriteLine("Valor de C");
            int c = int.Parse(Console.ReadLine());

            if (a > b && a > c)
            {
                Console.WriteLine("Numero Maior = " + a);
            }

            else if (b > a && b > c)
            {
                Console.WriteLine("Numero Maior = " + b);
            }

            else
            {
				Console.WriteLine("Numero Maior = " + c);
			}

            int s = a + b + c;

            if (s % 2 == 0)
            {
                Console.WriteLine("A soma dos numero é Par");
            }

            else
            {
                Console.WriteLine("A soma dos numero é Impar");

            }
        }
    }
}
