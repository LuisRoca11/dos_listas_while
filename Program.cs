// Realizar un programa que permita cargar dos listas de 15 valores cada una. Informar con un 
// mensaje cual de las dos listas tiene un valor acumulado mayor 
//(mensajes "Lista 1 mayor", "Lista 2 mayor", "Listas iguales"). 
//Tener en cuenta que puede haber dos o más estructuras repetitivas en un algoritmo.

using System;

namespace dos_listas
{
    class Program
    {
        static void Main(string[] args)
        {
            int x = 1, y = 1, lista1 = 0, lista2 = 0, suma1=0, suma2=0;

            while (x <= 2)
            {
                while (y <= 15)
                {
                    if (x < 2)
                    {
                        Console.Write("Ingrese un numero de la lista 1: ");
                        lista1 = int.Parse(Console.ReadLine());
                        suma1 = suma1 + lista1;
                    }
                    else
                    {
                        Console.Write("Ingrese un numero de la lista 2: ");
                        lista2 = int.Parse(Console.ReadLine());
                        suma2 = suma2 + lista2;
                    }
                    y = y + 1;

                }
                x = x + 1;
            }

            if (suma1 > suma2)
            {
                Console.WriteLine("Lista 1 mayor");
            }
            else if (suma2 > suma1)
            {
                Console.WriteLine("Lista 2 mayor");
            }
            else
            {
                Console.WriteLine("Listas iguales");
            }

            Console.ReadKey();
        }
    }
}

