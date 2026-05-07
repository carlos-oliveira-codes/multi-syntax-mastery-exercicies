#Cabeçalho
print("_____ RESTAURANTE_____\n")

#Declarando valores
preco_hamburguer = 22
preco_batata_frita = 12.80
preco_pastel = 7.50

#Entrando a quantidade
quant_hamburguer = int(input("Quantos hambugueres: "))
quant_batata_grita = int(input("Quantas itens de batata-frita: "))
quant_pastel = int(input("Quantos pasteis: "))

total_compra = (quant_hamburguer * preco_hamburguer) + (quant_batata_grita * preco_batata_frita) + (quant_pastel * preco_pastel)

print(f"O valor total da sua compra: R${total_compra:.2f}")