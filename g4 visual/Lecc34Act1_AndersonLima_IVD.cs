internal class Program
{
    private static void Main(string[] args)
    {
        int num, res, cociente;
        int opc, i;
        int[] rest = new int[20];
        int binario, decimalNum, potencia, digito;

        Console.WriteLine("Indica si vas a ingresar un numero <1-decimal> o <2-binario>");
        opc = int.Parse(Console.ReadLine());

        if (opc == 1)
        {
            Console.WriteLine("dime un numero decimal");
            num = int.Parse(Console.ReadLine());

            res = num;
            i = 1;

            do
            {
                cociente = 0;
                while (res >= 2)
                {
                    res -= 2;
                    cociente++;
                }

                rest[i] = res;
                res = cociente;
                i++;
            }
            while (!(res == 0 && cociente == 0));

            Console.Write("El numero en binario es: ");
            for (int j = i - 1; j >= 1; j--)
            {
                Console.Write(rest[j]);
            }
            Console.WriteLine();
        }
        else
        {
            Console.WriteLine("dime un numero binario");
            binario = int.Parse(Console.ReadLine());

            decimalNum = 0;
            potencia = 1;

            while (binario > 0)
            {
                digito = binario % 10;
                decimalNum += digito * potencia;
                potencia *= 2;

                cociente = 0;
                res = binario;
                while (res >= 10)
                {
                    res -= 10;
                    cociente++;
                }
                binario = cociente;
            }

            Console.WriteLine("El numero en decimal es: " + decimalNum);
        }
    }
}