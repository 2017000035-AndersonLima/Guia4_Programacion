Algoritmo Lecc33Actv1_AndersonLima_IVD
	Dimensionar matriz[10,2]
	Para i=1 Hasta 10 Con Paso 1 Hacer
		Limpiar Pantalla
		Escribir "Nombre"
		Leer matriz[i,1]
		Escribir "numero"
		Leer matriz[i,2]
	Fin Para
	Limpiar Pantalla
	Esperar Tecla
	Escribir "Las personas registradas son: "
	Para i=1 Hasta 10 Con Paso 1 Hacer
		Escribir "nombre: "+matriz[i,1]+" numero: "+matriz[i,2]
	Fin Para
FinAlgoritmo
