using System;

class Program
{
    static void Main(string[] args)
    {
        int cantidad = 0, edad;
        string nombre, canti;
        int condi = 1;
        bool conver;

        while (condi != 2)
        {
            Console.Write("Cuantas personas quiere ingresar: ");
            canti = Console.ReadLine();
            conver = int.TryParse(canti, out cantidad);

            if (conver)
            {

                if (cantidad >= 1)
                {
                    condi = 2;
                }


                else
                {
                    Console.WriteLine("Ingrese un termino valido(numero >=1)");
                    Console.WriteLine("");
                }
            }
            else
            {
                Console.WriteLine("Ingresa un numero valido (mayor o igual a 1)");
            }
        }

        if (cantidad == 1)
        {
            Console.WriteLine("Ingrese el nombre de la persona");
            nombre = Console.ReadLine();

            Console.WriteLine("Ingrese la edad");
            edad = int.Parse(Console.ReadLine());

            if (edad > 17)
            {
                Console.WriteLine(nombre + ", es mayor de edad");
            }
            else
            {
                Console.WriteLine(nombre + ", es menor de edad");
            }
        }
        else
        {
            List<string> nombresPersonasMayores = new List<string>();
            List<int> edadesPersonasMayores = new List<int>();

            List<string> nombresPersonasMenores = new List<string>();
            List<int> edadesPersonasMenores = new List<int>();

            for (int i = 1; i <= cantidad; i++)
            {
                Console.WriteLine("Ingrese el nombre de la persona");
                nombre = Console.ReadLine();

                Console.WriteLine("Ingrese la edad");
                edad = int.Parse(Console.ReadLine());


                if (edad >= 18)
                {
                    nombresPersonasMayores.Add(nombre);
                    edadesPersonasMayores.Add(edad);

                }
                else
                {
                    nombresPersonasMenores.Add(nombre);
                    edadesPersonasMenores.Add(edad);
                }
            }
            Console.WriteLine("");
            Console.WriteLine("");

            Console.WriteLine("Lista general");
            for (int i = 0; i < nombresPersonasMayores.Count; i++)
            {
                Console.WriteLine(nombresPersonasMayores[i] + " - " + edadesPersonasMayores[i]);
            }


            for (int i = 0; i < nombresPersonasMenores.Count; i++)
            {
                Console.WriteLine(nombresPersonasMenores[i] + " - " + edadesPersonasMenores[i]);
            }

            if (nombresPersonasMayores.Count >= 1)
            {
                Console.WriteLine("Lista de mayores");
                for (int i = 0; i < nombresPersonasMayores.Count; i++)
                {
                    Console.WriteLine(nombresPersonasMayores[i] + " - " + edadesPersonasMayores[i]);
                }
            }

            if (nombresPersonasMenores.Count >= 1)
            {
                Console.WriteLine("Lista de menores");
                for (int i = 0; i < nombresPersonasMenores.Count; i++)
                {
                    Console.WriteLine(nombresPersonasMenores[i] + " - " + edadesPersonasMenores[i]);
                }





            }

        }
    }
}
