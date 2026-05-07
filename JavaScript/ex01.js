let input = require("readline-sync")

let precoMacarrao = 9.5
let precoSabonete = 3.5
let precoChocolate = 8

console.log("==== CAIXA SUPERMERCADO ====")

let quantMacarrao = input.questionInt("Quantidade de Macarrao: ")
let quantSabonetes = input.questionInt("Quantidade de Sabonetes: ")
let quantChocolate = input.questionInt("Quantidade de Chocolate: ")

let totalCompra = (precoChocolate * quantChocolate) + (precoMacarrao * quantMacarrao) + (precoSabonete * quantSabonetes)

console.log(`\nO total da compra deu R$${totalCompra.toFixed(2)}`)