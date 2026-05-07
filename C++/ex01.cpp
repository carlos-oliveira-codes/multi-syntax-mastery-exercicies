#include <iostream>
#include <stdio.h>
#include <stdlib.h>

using namespace std;

int main(){

    float precoMacarrao = 9.5, precoSabonete = 3.5, precoChocolate = 8;
    int quantMacarrao, quantSabonetes, quantChocolate;

    cout << "==== CAIXA SUPERMERCADO ====" << endl;

    cout << "Quantidade de Macarrao: ";
    cin >> quantMacarrao;

    cout << "Quantidade de Sabonetes: ";
    cin >> quantSabonetes;

    cout << "Quantidade de Chocolate: ";
    cin >> quantChocolate;

    float totalCompra = (quantChocolate * precoChocolate) + (quantMacarrao * precoMacarrao) + (quantSabonetes * precoSabonete);

    printf("O total da compra deu R$%.2f", totalCompra);


    return 0;
}