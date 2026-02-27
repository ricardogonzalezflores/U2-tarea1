namespace ProgramacionEstructurada22
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int edad=0, cantidad=0, bucle1 = 1;
            string Entradacantidad, nombre,EntradaEdad;
            bool mystic;


            while (bucle1 != 2)
            {
                Console.WriteLine("ingrese la cantidad de personas");
                Entradacantidad = Console.ReadLine();

                mystic = int.TryParse(Entradacantidad, out cantidad);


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
            if (cantidad == 1)
            {


                Console.WriteLine("caso especial");
                Console.WriteLine("ingrese el nombre");
                nombre = Console.ReadLine();
                bucle1 = 1;
                while (bucle1 != 2)
                {
                    Console.WriteLine("ingrese la edad");
                    EntradaEdad = Console.ReadLine();
                    mystic = int.TryParse(EntradaEdad, out edad);
                    if (mystic && edad >= 1)
                    {
                        if (edad >= 18)
                        {
                            Console.WriteLine(nombre + " mayor de edad");
                        }
                        else
                        {
                            Console.WriteLine(nombre + " menor de edad");
                        }

                        bucle1 = 2;
                    }
                    else
                    {
                        Console.WriteLine("edad invalida");
                    }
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
                    nombre = Console.ReadLine();

                    bucle1 = 1;
                    while (bucle1 != 2)
                    {
                        Console.WriteLine("ingrese la edad");
                        EntradaEdad = Console.ReadLine();
                        mystic = int.TryParse(EntradaEdad, out edad);


                        if (mystic && edad >= 1)
                        {
                            if (edad >= 18)
                            {
                                nombresMayores.Add(nombre);
                                edadesMayores.Add(edad);

                                generalnombre.Add(nombre);
                                generaledad.Add(edad);
                            }
                            else
                            {
                                nombresMenores.Add(nombre);
                                edadesMenores.Add(edad);
                                generalnombre.Add(nombre);
                                generaledad.Add(edad);
                            }
                            bucle1 = 2;
                        }

                        else
                        {
                            Console.WriteLine("edad invalida");
                        }
                    }
                   

                }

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
}