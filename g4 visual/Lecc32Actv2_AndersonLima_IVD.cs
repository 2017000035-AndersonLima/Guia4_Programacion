internal class Program
{
    private static void Main(string[] args)
    {
        Console.WriteLine("Horoscopo");
        Console.WriteLine("Digite su dia de nacimiento:");
        Console.WriteLine("Digite su mes de nacimiento:");
        double dia = Convert.ToDouble(Console.ReadLine());
        double mes = Convert.ToDouble(Console.ReadLine());
        switch (mes)
        {
            case 1:
                if (dia >= 1 && dia <= 19)
                    Console.WriteLine("Su signo zodiacal es Capricornio.");
                else
                    Console.WriteLine("Su signo zodiacal es Acuario.");
                break;
            case 2:
                if (dia >= 1 && dia <= 18)
                    Console.WriteLine("Su signo zodiacal es Acuario.");
                else
                    Console.WriteLine("Su signo zodiacal es Piscis.");
                break;
            case 3:
                if (dia >= 1 && dia <= 20)
                    Console.WriteLine("Su signo zodiacal es Piscis.");
                else
                    Console.WriteLine("Su signo zodiacal es Aries.");
                break;
            case 4:
                if (dia >= 1 && dia <= 19)
                    Console.WriteLine("Su signo zodiacal es Aries.");
                else
                    Console.WriteLine("Su signo zodiacal es Tauro.");
                break; 
            case 5:
                if (dia >= 1 && dia <= 20)
                    Console.WriteLine("Su signo zodiacal es Tauro.");
                else
                    Console.WriteLine("Su signo zodiacal es Géminis.");
                break;
            case 6:
                if (dia >= 1 && dia <= 20)
                    Console.WriteLine("Su signo zodiacal es Géminis.");
                else
                    Console.WriteLine("Su signo zodiacal es Cáncer.");
                break;
            case 7:
                if (dia >= 1 && dia <= 22)
                    Console.WriteLine("Su signo zodiacal es Cáncer.");
                else
                    Console.WriteLine("Su signo zodiacal es Leo.");
                break;
            case 8:
                if (dia >= 1 && dia <= 22)
                    Console.WriteLine("Su signo zodiacal es Leo.");
                else
                    Console.WriteLine("Su signo zodiacal es Virgo.");
                break;
            case 9:
                if (dia >= 1 && dia <= 22)
                    Console.WriteLine("Su signo zodiacal es Virgo.");
                else
                    Console.WriteLine("Su signo zodiacal es Libra.");
                break;
            case 10:
                if (dia >= 1 && dia <= 22)
                    Console.WriteLine("Su signo zodiacal es Libra.");
                else
                    Console.WriteLine("Su signo zodiacal es Escorpio.");
                break;
            case 11:
                if (dia >= 1 && dia <= 21)
                    Console.WriteLine("Su signo zodiacal es Escorpio.");
                else
                    Console.WriteLine("Su signo zodiacal es Sagitario.");
                break;
            case 12:
                if (dia >= 1 && dia <= 21)
                    Console.WriteLine("Su signo zodiacal es Sagitario.");
                else
                    Console.WriteLine("Su signo zodiacal es Capricornio.");
                break;
        }
    }
}