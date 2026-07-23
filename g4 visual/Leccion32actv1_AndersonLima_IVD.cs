internal class Program
{
    private static void Main(string[] args)
    {
        Console.WriteLine("Medidas");
        Console.WriteLine("Ingrese la medida en metros:");
        Double num = Convert.ToDouble(Console.ReadLine());
        int opcion;
        Console.WriteLine("Seleccione la unidad de medida a convertir:");
        Console.WriteLine("1. Milímetros");
        Console.WriteLine("2. Centímetros");
        Console.WriteLine("3. Decímetros");
        Console.WriteLine("4. Hectómetros");
        Console.WriteLine("5. Kilómetros");
        Console.WriteLine("Elija una opción:");
        opcion = Convert.ToInt32(Console.ReadLine());
        switch (opcion) {
            case 1:
                Console.WriteLine($"{num} metros son {num * 1000} milímetros");
                break;
            case 2:
                Console.WriteLine($"{num} metros son {num * 100} centímetros");
                break;
            case 3:
                Console.WriteLine($"{num} metros son {num * 10} decímetros");
                break;
            case 4:
                Console.WriteLine($"{num} metros son {num / 100} hectómetros");
                break;
            case 5:
                Console.WriteLine($"{num} metros son {num / 1000} kilómetros");
                break;
        }
    }
}