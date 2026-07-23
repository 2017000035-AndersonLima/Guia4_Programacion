Algoritmo Medidas
	Definir num Como Real
	Definir opc Como Entero
	Escribir "dime una cantidad en metros"
	Leer num
	Limpiar Pantalla
	Escribir "=====MENU PRINCIPAL====="
	Escribir "1-------------milimetros"
	Escribir "2------------centimetros"
	Escribir "3-------------decimetros"
	Escribir "4------------hectometros"
	Escribir "5-------------kilometros"
	Escribir "Elige una opcion []"
	Leer opc
	Limpiar Pantalla
	Segun opc Hacer
		1:
			Escribir "MILIMETROS"
			num=num*1000
			Escribir num
		2:
			Escribir "CENTIMETROS"
			num=num*100
			Escribir num
		3:
			Escribir "DECIMETROS"
			num=num*10
			Escribir num
		4:
			Escribir "HECTOMETROS"
			num=num/100
			Escribir num
		5:
			Escribir "KILOMETROS"
			num=num/1000
			Escribir num
		De Otro Modo:
			Escribir "opcion no valida"
	Fin Segun
FinAlgoritmo
