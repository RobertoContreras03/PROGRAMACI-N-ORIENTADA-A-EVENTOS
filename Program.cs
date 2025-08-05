using System;
using System.Security.Authentication.ExtendedProtection;
//importa librerias.
namespace miprograma //contenedor.
{
    class Program //clase principal.

    {
        static void Main(string[] args) //Punto, inicio del programa.
        {

            //--RETO PARA DESARROLLAR EN CLASE
            // Crear un programa que:
            //Pida dos numeros
            //Muestre la suma , resta ,multiplicacion y division 
            //BONUS: Que muestre un mensaje de error si el segundo numero es 0 en la divisíon.
            Console.WriteLine("Ingresa el primer numero:");
            int numero1 = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Ingresa el segundo numero:");
            int numero2 = Convert.ToInt32(Console.ReadLine());

            int suma = numero1 + numero2;
            int resta = numero1 - numero2;
            int multiplicacion = numero1 * numero2;


            if (numero2 != 0)
            {
                int division = numero1 / numero2;
                Console.WriteLine($"Division: {division}");
            }
            else
            {
                Console.WriteLine("Error, no es posible dividir entre cero.");
            }
            Console.WriteLine($"Suma: {suma}");
            Console.WriteLine($"Resta: {resta}");
            Console.WriteLine($"Multiplicacion: {multiplicacion}");
        }

    }
}
