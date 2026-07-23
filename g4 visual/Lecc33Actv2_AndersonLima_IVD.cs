internal class Program
{
    private static void Main(string[] args)
    {
        string frase;
        string invertida = "";

        Console.WriteLine("invertir palabras");
        Console.WriteLine("Ingrese una frase: ");
        frase = Console.ReadLine();
        for (int i = frase.Length - 1; i >= 0; i--)
        {
            invertida += frase[i];
        }

        Console.WriteLine("La frase invertida es: " + invertida);
    }
}