namespace Exercicio_4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Digite um numero");
            int n = int.Parse(Console.ReadLine());

            if ( n % 2 == 0)
            {
                Console.WriteLine("Numero Par");
            }

            else
            {
                Console.WriteLine("Numero Impar");
            }
        }
    }
}
