//Iniciando a biblioteca e função require para uso do input no console
let input = require("readline-sync")

//Cabeçalho
console.log("____ RESTAURANTE ____\n")

let precoHamburguer = 22
let precoBatataFrita = 12.80
let precoPastel = 7.50

//Entrando quantidades

let quantHamburguer = parseInt(input.question("Quantos hamburgueres: "))
let quantBatataFrita = parseInt(input.question("Quantos itens de batata-frita: "))
let quantPasteis = parseInt(input.question("Quantos pasteis: "))

let total_compra = (quantHamburguer * precoHamburguer) + (quantBatataFrita * precoBatataFrita) + (quantPasteis * precoPastel)

console.log(`O valor da sua compra: R$${total_compra.toFixed(2)}`)