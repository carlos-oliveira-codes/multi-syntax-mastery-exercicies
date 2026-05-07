preco_macarrao = 9.5
preco_sabonete = 3.5
preco_chocolate = 8

print("====CAIXA DE SUPERMERCADO====\n")

quant_macarrao = float(input("Quantidade de macarrao: "))
quant_sabonete = float(input("Quantidade de sabonetes: "))
quant_chocolate = float(input("Quantidade de chocolates: "))

total_compra = (preco_chocolate * quant_chocolate) + (preco_macarrao * quant_macarrao) + (preco_sabonete * quant_sabonete)

print(f"O total da compra deu R${total_compra:.2f}")