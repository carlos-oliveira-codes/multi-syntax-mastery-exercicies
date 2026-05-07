namespace ex02
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Cabeçalho
            System.Console.WriteLine("____ RESTAURANTE____");

            //Declarando variaveis e valores
            double precoHamburguer = 22, precoBatataFrita = 12.80, precoPastel = 7.50;
            int quantHamburguer, quantBatataFrita, quantPasteis;

            //Entrando quantidades
            System.Console.Write("Quantos hamburgueres: ");
            quantHamburguer = int.Parse(Console.ReadLine());

            System.Console.Write("Quantos itens de batata-frita: ");
            quantBatataFrita = int.Parse(Console.ReadLine());

            System.Console.Write("Quantos pasteis: ");
            quantPasteis = int.Parse(Console.ReadLine());

            double totalCompra = (quantHamburguer * precoHamburguer) + (quantBatataFrita * precoBatataFrita) + (quantPasteis * precoPastel);

            System.Console.WriteLine($"O valor da compra: R${totalCompra:F2}");

        }
    }
}