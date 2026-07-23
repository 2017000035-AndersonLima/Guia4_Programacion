Algoritmo Lecc34Actv1_AndersonLima_IVD
	Definir num, res, cociente Como Entero
	Definir opc, i Como Entero
	Definir rest Como Entero
	Dimensionar rest[20]
	Definir binario, decimal, potencia, digito Como Entero
	
	Escribir "Indica si vas a ingresar un numero <1-decimal> o <2-binario>"
	Leer opc
	
	Si opc == 1 Entonces
		Escribir "dime un numero decimal"
		Leer num
		
		res = num
		i = 1
		
		Repetir
			cociente = 0
			Mientras res >= 2 Hacer
				res = res - 2
				cociente = cociente + 1
			FinMientras
			
			rest[i] <- res
			res <- cociente
			i <- i + 1
		Hasta Que res == 0 Y cociente == 0
		
		Escribir "El numero en binario es: ";
		Para i = i - 1 Hasta 1 Con Paso -1 Hacer
			Escribir Sin Saltar rest[i]
		FinPara
		
	SiNo
		Escribir "dime un numero binario"
		Leer binario
		
		decimal = 0
		potencia = 1
		
		Mientras binario > 0 Hacer
			digito = binario MOD 10
			decimal = decimal + digito * potencia
			potencia = potencia * 2
			
			cociente = 0
			res = binario
			Mientras res >= 10 Hacer
				res = res - 10
				cociente = cociente + 1
			FinMientras
			binario = cociente
		FinMientras
		
		Escribir "El numero en decimal es: ", decimal
	FinSi
FinAlgoritmo
