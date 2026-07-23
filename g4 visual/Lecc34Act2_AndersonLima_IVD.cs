
internal class Program
{
    private static void Main(string[] args)
    {
        double peso, altura, imc;
        Console.WriteLine("Indice de masa corporal");
        Console.Write("Ingrese su peso en kilogramos: ");
        peso = double.Parse(Console.ReadLine());
        Console.Write("Ingrese su altura en metros: ");
        altura = double.Parse(Console.ReadLine());
        imc = peso / (altura * altura);
        Console.WriteLine("Su indice de masa corporal es: ", imc);
    }
}