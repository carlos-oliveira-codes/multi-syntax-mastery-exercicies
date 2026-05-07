namespace ex01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double precoMacarrao = 9.5, precoSabonete = 3.5, precoChocolate = 8;

            System.Console.WriteLine("==== Supermercado ====");

            System.Console.Write("Quantidade Macarrao: ");
            int quantMacarrao = int.Parse(Console.ReadLine());
            System.Console.Write("Quantidade Chocolate: ");
            int quantChocolate = int.Parse(Console.ReadLine());
            System.Console.WriteLine("Quantidade Sabonetes: ");
            int quantSabonete = int.Parse(Console.ReadLine());

            double totalCompra = (precoChocolate * quantChocolate) + (precoMacarrao * quantMacarrao) + (precoSabonete * quantSabonete);

            System.Console.WriteLine($"\nO total da compra deu R${totalCompra:F2}");
        }
    }
}