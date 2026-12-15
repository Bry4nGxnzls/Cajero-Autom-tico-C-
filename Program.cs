using System;

public class Program
{
    public static void Main(string[] args)
    {
        int pinSecreto = 1234;
        int intentosMaximos = 3;
        int intentos = 0;
        double saldo = 1000.0;

        while (intentos < intentosMaximos)
        {
            Console.WriteLine("Introducir PIN");
            int pinInsertado = int.Parse(Console.ReadLine() ?? "0");

            if (pinInsertado == pinSecreto)
            {
                Console.WriteLine("PIN Correcto.");
                break;
            }
            else
            {
                Console.WriteLine("PIN Incorrecto.");
                intentos++;
            }
        }

        if (intentos == intentosMaximos)
        {
            Console.WriteLine("Has agotado la cantidad de intentos.");
        }

        int opcion = 0;

        if (intentos < intentosMaximos)
        {
            do
            {
                Console.WriteLine("=== CAJERO AUTOMÁTICO ===");
                Console.WriteLine("1. Consultar saldo.");
                Console.WriteLine("2. Ingresar dinero.");
                Console.WriteLine("3. Retirar dinero.");
                Console.WriteLine("4. Simular ahorro mensual.");
                Console.WriteLine("5. Salir.");
                Console.WriteLine("Elige una opción.");

                opcion = int.Parse(Console.ReadLine() ?? "0");

                switch (opcion)
                {
                    case 1:
                        Opcion1(saldo);
                        break;

                    case 2:
                        Opcion2(saldo);
                        break;

                    case 3:
                        Opcion3(saldo);
                        break;

                    case 4:
                        Opcion4(saldo);
                        break;

                    case 5:
                        Opcion5();
                        break;

                    default:
                        Console.WriteLine("Opción no válida.");
                        break;
                }

            } while (opcion != 5);
        }
    }

    static void Opcion1(double saldo)
    {
        Console.WriteLine("Consultar saldo.");
        Console.WriteLine("Tu saldo actual es: " + saldo);
    }

    static void Opcion2(double saldo)
    {
        Console.WriteLine("¿Cuánto dinero deseas ingresar?");
        double dinero = double.Parse(Console.ReadLine() ?? "0");

        if (dinero <= 0)
        {
            Console.WriteLine("Error: la cantidad debe ser mayor que 0.");
        }
        else
        {
            saldo = saldo + dinero;
            Console.WriteLine("Nuevo saldo: " + saldo);
        }
    }

    static void Opcion3(double saldo)
    {
        Console.WriteLine("¿Cuánto dinero deseas retirar?");
        double dinero = double.Parse(Console.ReadLine() ?? "0");

        if (dinero <= 0)
        {
            Console.WriteLine("Error: la cantidad debe ser mayor que 0.");
        }
        else if (dinero > saldo)
        {
            Console.WriteLine("Error: Saldo insuficiente.");
        }
        else
        {
            saldo = saldo - dinero;
            Console.WriteLine("Nuevo saldo: " + saldo);
        }
    }

    static void Opcion4(double saldo)
    {
        Console.WriteLine("--- Simulación de ahorro ---");

        Console.WriteLine("¿Cuántos meses quiere simular?");
        int meses = int.Parse(Console.ReadLine() ?? "0");

        Console.WriteLine("¿Cuánto dinero aportará cada mes?");
        double ahorroMensual = double.Parse(Console.ReadLine() ?? "0");

        for (int mes = 1; mes <= meses; mes++)
        {
            saldo = saldo + ahorroMensual;
            Console.WriteLine("Mes " + mes + ": " + saldo + " €");
        }
    }

    static void Opcion5()
    {
        Console.WriteLine("Gracias por utilizar nuestro cajero. ¡Hasta pronto!");
    }
}