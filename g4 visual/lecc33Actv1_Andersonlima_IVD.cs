internal class Program
{
    private static void Main(string[] args)
    {
        Console.WriteLine("<<<<<GUIA-TELEFONICA>>>>>");
        String[,] matriz = new string[10, 2];
        for (int i = 0; i < 3; i++)
        {
            Console.WriteLine("Escriba el nombre");
            matriz[i, 0] = Console.ReadLine();
            Console.WriteLine("Escriba el número");
            matriz[i, 1] = Console.ReadLine();
        }
        for (int i = 0; i < 3; i++)
        {
            Console.WriteLine("Registro " + (i + 1));
            Console.WriteLine("nombre: " + matriz[i, 0]);
            Console.WriteLine("número: " + matriz[i, 1]);
        }
    }
}