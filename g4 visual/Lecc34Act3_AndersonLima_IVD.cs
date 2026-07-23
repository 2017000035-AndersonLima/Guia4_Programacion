internal class Program
{
    private static void Main(string[] args)
    {
        Console.WriteLine("Conversor de grados");
        Console.WriteLine("Ingrese los grados en centigrados:");
        double centigrados = double.Parse(Console.ReadLine());
        double fahrenheit = (centigrados * 9/5) + 32;
        double kelvin = centigrados + 273.15;
        double Celsius = centigrados;
        Console.WriteLine($"Los grados en Fahrenheit son: {fahrenheit}");
        Console.WriteLine($"Los grados en Kelvin son: {kelvin}");
        Console.WriteLine($"Los grados en Celsius son: {Celsius}");
    }
}