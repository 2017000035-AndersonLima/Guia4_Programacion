Algoritmo Lecc32Act2_AndersonLima_IVD
	Definir d,m Como Entero
	Escribir "Dime el dia de nacimiento"
	leer d
	Escribir "Dime el mes de nacimiento"
	leer m
	Segun m Hacer
		1:
			Si d<21 Entonces
				Escribir "Capricornio"
			SiNo
				Escribir "Acuario"
			Fin Si
		2:
			Si d<20 Entonces
				Escribir "Acuario"
			SiNo
				Escribir "Piscis"
			Fin Si
		3:
			Si d<21 Entonces
				Escribir "Piscis"
			SiNo
				Escribir "Aries"
			Fin Si
		4:
			Si d<20 Entonces
				Escribir "Aries"
			SiNo
				Escribir "Tauro"
			Fin Si
		5:
			Si d<21 Entonces
				Escribir "Tauro"
			SiNo
				Escribir "Géminis"
			Fin Si
		6:
			Si d<21 Entonces
				Escribir "Géminis"
			SiNo
				Escribir "Cancer"
			Fin Si
		7:
			Si d<23 Entonces
				Escribir "Cancer"
			SiNo
				Escribir "Leo"
			Fin Si
		8:
			Si d<23 Entonces
				Escribir "Leo"
			SiNo
				Escribir "Virgo"
			Fin Si
		9:
			Si d<23 Entonces
				Escribir "Virgo"
			SiNo
				Escribir "Libra"
			Fin Si
		10:
			Si d<23 Entonces
				Escribir "Libra"
			SiNo
				Escribir "Escorpio"
			Fin Si
		11:
			Si d<22 Entonces
				Escribir "Escorpio"
			SiNo
				Escribir "Sagitario"
			Fin Si
		12:
			Si d<22 Entonces
				Escribir "Sagitario"
			SiNo
				Escribir "Capricornio"
			Fin Si
		De Otro Modo:
			Escribir "Mes no valido"
	Fin Segun
FinAlgoritmo
