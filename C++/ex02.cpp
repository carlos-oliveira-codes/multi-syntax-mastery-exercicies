#include <iostream>
#include <stdlib.h>
#include <iomanip>

using namespace std;

int main()
{

    // Cabeçalho
    cout << "____ RESTAURANTE ____" << endl;

    // Declarando variaveis e valores
    float preco_hamburguer = 22, preco_batata_frita = 12.80, preco_pastel = 7.50;
    int quant_hamburguer, quant_batata_frita, quant_pasteis;

    // Entrando quantidades
    cout << "Quantidade de Hamburgueres: ";
    cin >> quant_hamburguer;

    cout << "Quantidade de itens de batata-frita: ";
    cin >> quant_batata_frita;

    cout << "Quantidade de Pasteis: ";
    cin >> quant_pasteis;

    float total_compra = (quant_hamburguer * preco_hamburguer) + (quant_batata_frita * preco_batata_frita) + (quant_pasteis * preco_pastel);

    cout << endl
         << "O valor da compra: R$" << fixed << setprecision(2) << total_compra;

    return 0;
}