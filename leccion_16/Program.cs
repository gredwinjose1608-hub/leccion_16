using System;
using System.Collections.Generic;
using System.Linq;

namespace leccion_16
{
    class Program
    {
        static void Main(string[] args)
        {
            // PASO 3: El grupo de estudiantes

            List<Estudiante> grupo = new List<Estudiante>();

            grupo.Add(new Estudiante("Ana", "Sistemas", 92));
            grupo.Add(new Estudiante("Luis", "Sistemas", 68));
            grupo.Add(new Estudiante("Sara", "Electrónica", 85));
            grupo.Add(new Estudiante("Juan", "Electrónica", 74));

            foreach (Estudiante e in grupo)
            {
                Console.WriteLine(e);
            }


            // PASO 4: Where y Select

            List<Estudiante> altos =
                grupo.Where(e => e.Nota >= 80).ToList();

            foreach (Estudiante e in altos)
            {
                Console.WriteLine(e.Nombre);
            }

            List<string> nombres =
                grupo.Select(e => e.Nombre.ToUpper()).ToList();

            Console.WriteLine(string.Join(", ", nombres));


            // PASO 5: OrderBy y FirstOrDefault

            List<Estudiante> orden =
                grupo.OrderBy(e => e.Nota).ToList();

            foreach (Estudiante e in orden)
            {
                Console.WriteLine(e);
            }

            Estudiante mejor =
                grupo.OrderByDescending(e => e.Nota).First();

            Console.WriteLine($"Mejor: {mejor.Nombre}");

            Estudiante? x =
                grupo.FirstOrDefault(e => e.Nota > 95);

            Console.WriteLine(x == null);


            // PASO 6: Contar, comprobar, sumar y promediar

            Console.WriteLine(grupo.Count(e => e.Nota >= 70));
            Console.WriteLine(grupo.Any(e => e.Nota == 100));
            Console.WriteLine(grupo.All(e => e.Nota >= 60));
            Console.WriteLine(grupo.Sum(e => e.Nota));
            Console.WriteLine(grupo.Average(e => e.Nota));
            Console.WriteLine(grupo.Max(e => e.Nota));
            Console.WriteLine(grupo.Min(e => e.Nota));


            // PASO 7: GroupBy

            var grupos = grupo.GroupBy(e => e.Carrera);

            foreach (var g in grupos)
            {
                Console.Write($"{g.Key}: {g.Count()} ");
                Console.WriteLine($"promedio {g.Average(e => e.Nota)}");
            }


            // PASO 8: Sintaxis de consulta

            var buenos = from e in grupo
                         where e.Nota >= 80
                         orderby e.Nombre
                         select e.Nombre;

            foreach (string n in buenos)
            {
                Console.WriteLine(n);
            }

            // Equivale a:
            // grupo.Where(e => e.Nota >= 80)
            //      .OrderBy(e => e.Nombre).Select(e => e.Nombre)
        }
    }
}