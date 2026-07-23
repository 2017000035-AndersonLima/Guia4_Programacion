internal class Program
{
    private static void Main(string[] args)
    {
        int lado1, lado2, lado3;
        Console.WriteLine("Triangulos");
        Console.WriteLine("Digite el valor del primer lado del triangulo:");
        lado1 = Convert.ToInt32(Console.ReadLine());
        Console.WriteLine("Digite el valor del segundo lado del triangulo:");
        lado2 = Convert.ToInt32(Console.ReadLine());
        Console.WriteLine("Digite el valor del tercer lado del triangulo:");
        lado3 = Convert.ToInt32(Console.ReadLine());
        if (lado1 == lado2 && lado2 == lado3)
        {
            Console.WriteLine("El triangulo es equilatero.");
        }
        else if (lado1 == lado2 || lado1 == lado3 || lado2 == lado3)
        {
            Console.WriteLine("El triangulo es isosceles.");
        }
        else
        {
            Console.WriteLine("El triangulo es escaleno.");
        }
    }
}