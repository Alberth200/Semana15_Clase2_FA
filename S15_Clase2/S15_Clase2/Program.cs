using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace S15_Clase2
{
    internal class Program
    {
        //tridimencional [ , , ,]
        //for estructura repetetiva, usar dos, uno recorre filas y el otro fro las columnas
        static int[,] Mnumeros = new int[10, 10];

        public static ConsoleColor ConsoleColor { get; private set; }

        static void Main(string[] args)
        {
            Insertar();
             
            Mostrar();
        }
        static void Insertar() 
        {
            for (int i = 0; i < Mnumeros.GetLength(0); i++)
            {
                for (int j = 0; j < Mnumeros.GetLength(1); j++)
                {
                    if (i == j)
                    {     
                        Mnumeros[i, j] = 1;
                    }
                    //nada, por defecto 0
                }
            }
        }
        static void Mostrar() 
        {
            for (int i = 0; i < Mnumeros.GetLength(0); i++)
            {
                for (int j = 0; j < Mnumeros.GetLength(1); j++)
                {
                    if (i == j) // if(i== j) == 1
                    {
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.Write(Mnumeros[i, j] + " ");
                        Console.ResetColor();
                    }
                    else
                    {
                        Console.Write(Mnumeros[i, j] + " ");
                    }
                }
                Console.WriteLine(); //salto de linea para que la siguiente fila se imprima

            }
        }
    }
}
