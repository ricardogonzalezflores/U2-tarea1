using System;
using System.Collections.Generic;

namespace ProgramacionEstructurada22
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int edad = 0, cantidad = 0;

            cantidad = PedirCantidad();

            if (cantidad == 1)
            {
                Console.WriteLine("caso especial");
                Console.WriteLine("ingrese el nombre");
                string nombre = Console.ReadLine();

                edad = PedirEdad();

                if (edad >= 18)
                {
                    Console.WriteLine(nombre + " mayor de edad");
                }
                else
                {
                    Console.WriteLine(nombre + " menor de edad");
                }
            }
            else
            {
                List<string> generalnombre = new List<string>();
                List<int> generaledad = new List<int>();

                List<string> nombresMayores = new List<string>();
                List<int> edadesMayores = new List<int>();

                List<string> nombresMenores = new List<string>();
                List<int> edadesMenores = new List<int>();

                for (int i = 1; i <= cantidad; i++)
                {
                    Console.WriteLine("ingrese el nombre");
                    string nombre = Console.ReadLine();

                    edad = PedirEdad();

                    if (edad >= 18)
                    {
                        nombresMayores.Add(nombre);
                        edadesMayores.Add(edad);
                    }
                    else
                    {
                        nombresMenores.Add(nombre);
                        edadesMenores.Add(edad);
                    }

                    generalnombre.Add(nombre);
                    generaledad.Add(edad);
                }

                MostrarListas(nombresMayores, edadesMayores,
                              nombresMenores, edadesMenores,
                              generalnombre, generaledad);
            }
        }

        // FUNCION 1
        static int PedirCantidad()
        {
            int cantidad = 0;
            bool mystic;
            int bucle1 = 1;
            string entrada;

            while (bucle1 != 2)
            {
                Console.WriteLine("ingrese la cantidadskcnkcns de personas");
                entrada = Console.ReadLine();

                mystic = int.TryParse(entrada, out cantidad);

                if (mystic && cantidad >= 1)
                {
                    Console.WriteLine("cantidad: " + cantidad);
                    bucle1 = 2;
                }
                else
                {
                    Console.WriteLine("incorrecto");
                }
            }

            return cantidad;
        }

        // FUNCION 2
        static int PedirEdad()
        {
            int edad = 0;
            bool mystic;
            int bucle1 = 1;
            string entrada;

            while (bucle1 != 2)
            {
                Console.WriteLine("ingrese la edad");
                entrada = Console.ReadLine();

                mystic = int.TryParse(entrada, out edad);

                if (mystic && edad >= 1)
                {
                    bucle1 = 2;
                }
                else
                {
                    Console.WriteLine("edad invalida");
                }
            }

            return edad;
        }

        // PROCEDIMIENTO
        static void MostrarListas(
            List<string> nombresMayores, List<int> edadesMayores,
            List<string> nombresMenores, List<int> edadesMenores,
            List<string> generalnombre, List<int> generaledad)
        {
            Console.WriteLine("\nLista de personas mayores:");
            for (int i = 0; i < nombresMayores.Count; i++)
            {
                Console.WriteLine(nombresMayores[i] + " - " + edadesMayores[i]);
            }

            Console.WriteLine("\nLista de personas menores:");
            for (int i = 0; i < nombresMenores.Count; i++)
            {
                Console.WriteLine(nombresMenores[i] + " - " + edadesMenores[i]);
            }

            Console.WriteLine("\nLista General:");
            for (int i = 0; i < generalnombre.Count; i++)
            {
                Console.WriteLine(generalnombre[i] + " - " + generaledad[i]);
            }
        }
    }
}