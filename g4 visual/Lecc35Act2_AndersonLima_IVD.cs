internal class Program
{
    private static void Main(string[] args)
    {
        static int Dividir(double valor, double divisor)
        {
            int resultado = 0;
            while (valor >= divisor)
            {
                valor -= divisor;
                resultado++;
            }
            return resultado;
        }

        static void Main(string[] args)
        {
            double p, b, c;
            int b200, b100, b50, b20, b10, b5, b1;
            int m50, m25, m10, m5, m1;

            Console.Write("Ingrese el precio del producto: ");
            p = double.Parse(Console.ReadLine());

            Console.Write("Ingrese el billete recibido: ");
            b = double.Parse(Console.ReadLine());

            c = b - p;

            if (c < 0)
            {
                Console.WriteLine("El billete no alcanza para cubrir el precio");
            }
            else
            {
                Console.WriteLine("El vuelto a entregar es: " + c);

                b200 = Dividir(c, 200);
                c -= b200 * 200;

                b100 = Dividir(c, 100);
                c -= b100 * 100;

                b50 = Dividir(c, 50);
                c -= b50 * 50;

                b20 = Dividir(c, 20);
                c -= b20 * 20;

                b10 = Dividir(c, 10);
                c -= b10 * 10;

                b5 = Dividir(c, 5);
                c -= b5 * 5;

                b1 = Dividir(c, 1);
                c -= b1 * 1;

                c *= 100;
                m50 = Dividir(c, 50);
                c -= m50 * 50;

                m25 = Dividir(c, 25);
                c -= m25 * 25;

                m10 = Dividir(c, 10);
                c -= m10 * 10;

                m5 = Dividir(c, 5);
                c -= m5 * 5;

                m1 = Dividir(c, 1);

                Console.WriteLine("--- Desglose del vuelto ---");
                if (b200 > 0) Console.WriteLine("Billetes de Q200: " + b200);
                if (b100 > 0) Console.WriteLine("Billetes de Q100: " + b100);
                if (b50 > 0) Console.WriteLine("Billetes de Q50: " + b50);
                if (b20 > 0) Console.WriteLine("Billetes de Q20: " + b20);
                if (b10 > 0) Console.WriteLine("Billetes de Q10: " + b10);
                if (b5 > 0) Console.WriteLine("Billetes de Q5: " + b5);
                if (b1 > 0) Console.WriteLine("Billetes de Q1: " + b1);
                if (m50 > 0) Console.WriteLine("Monedas de Q0.50: " + m50);
                if (m25 > 0) Console.WriteLine("Monedas de Q0.25: " + m25);
                if (m10 > 0) Console.WriteLine("Monedas de Q0.10: " + m10);
                if (m5 > 0) Console.WriteLine("Monedas de Q0.05: " + m5);
                if (m1 > 0) Console.WriteLine("Monedas de Q0.01: " + m1);
            }
}
}