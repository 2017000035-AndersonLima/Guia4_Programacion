Algoritmo Lecc35Act2_AndersonLima_IVD
	Definir p, b, c Como Real
	Definir b200, b100, b50, b20, b10, b5, b1 Como Entero
	Definir m50, m25, m10, m5, m1 Como Entero
	
	Escribir "Ingrese el precio del producto: ";
	Leer p
	Escribir "Ingrese el billete recibido: ";
	Leer b
	
	c <- b - p
	
	Si c < 0 Entonces
		Escribir "El billete no alcanza para cubrir el precio"
	SiNo
		Escribir "El vuelto a entregar es: ", c
		
		b200 <- Dividir(c, 200)
		c <- c - (b200 * 200)
		
		b100 <- Dividir(c, 100)
		c <- c - (b100 * 100)
		
		b50 <- Dividir(c, 50)
		c <- c - (b50 * 50)
		
		b20 <- Dividir(c, 20)
		c <- c - (b20 * 20)
		
		b10 <- Dividir(c, 10)
		c <- c - (b10 * 10)
		
		b5 <- Dividir(c, 5)
		c <- c - (b5 * 5)
		
		b1 <- Dividir(c, 1)
		c <- c - (b1 * 1)
		
		c <- c * 100
		m50 <- Dividir(c, 50)
		c <- c - (m50 * 50)
		
		m25 <- Dividir(c, 25)
		c <- c - (m25 * 25)
		
		m10 <- Dividir(c, 10)
		c <- c - (m10 * 10)
		
		m5 <- Dividir(c, 5)
		c <- c - (m5 * 5)
		
		m1 <- Dividir(c, 1)
		
		Escribir "--- Desglose del vuelto ---"
		Si b200 > 0 Entonces
			Escribir "Billetes de Q200: ", b200
		FinSi
		Si b100 > 0 Entonces
			Escribir "Billetes de Q100: ", b100
		FinSi
		Si b50 > 0 Entonces
			Escribir "Billetes de Q50: ", b50
		FinSi
		Si b20 > 0 Entonces
			Escribir "Billetes de Q20: ", b20
		FinSi
		Si b10 > 0 Entonces
			Escribir "Billetes de Q10: ", b10
		FinSi
		Si b5 > 0 Entonces
			Escribir "Billetes de Q5: ", b5
		FinSi
		Si b1 > 0 Entonces
			Escribir "Billetes de Q1: ", b1
		FinSi
		Si m50 > 0 Entonces
			Escribir "Monedas de Q0.50: ", m50
		FinSi
		Si m25 > 0 Entonces
			Escribir "Monedas de Q0.25: ", m25
		FinSi
		Si m10 > 0 Entonces
			Escribir "Monedas de Q0.10: ", m10
		FinSi
		Si m5 > 0 Entonces
			Escribir "Monedas de Q0.05: ", m5
		FinSi
		Si m1 > 0 Entonces
			Escribir "Monedas de Q0.01: ", m1
		FinSi
	FinSi
FinAlgoritmo

Funcion resultado <- Dividir(valor, divisor)
	Definir resultado Como Entero
	
	resultado <- 0
	Mientras valor >= divisor Hacer
		valor <- valor - divisor
		resultado <- resultado + 1
	FinMientras
FinFuncion