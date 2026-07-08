using System;
using System.Collections.Generic;
using System.Linq;

namespace AlgoritmosDeOrdenacion
{
    // Clase necesaria para el Ejercicio 1
    public class Libro
    {
        public int Id { get; set; }
        public string Titulo { get; set; }
        public string Autor { get; set; }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("==================================================");
            Console.WriteLine("        EJERCICIO 1: BUBBLE SORT (LIBROS)         ");
            Console.WriteLine("==================================================");
            BubbleSortLibros();

            Console.WriteLine("\n==================================================");
            Console.WriteLine("      EJERCICIO 2: SELECTION SORT (PRECIOS)       ");
            Console.WriteLine("==================================================");
            SelectionSortPrecios();

            Console.WriteLine("\n==================================================");
            Console.WriteLine("      EJERCICIO 3: INSERTION SORT (TIEMPOS)       ");
            Console.WriteLine("==================================================");
            InsertionSortTiempos();

            Console.WriteLine("\nPresiona cualquier tecla para salir...");
            Console.ReadKey();
        }

        // --- Lógica del Ejercicio 1 ---
        static void BubbleSortLibros()
        {
            List<Libro> libros = new List<Libro>
            {
                new Libro { Id = 1, Titulo = "El Quijote", Autor = "Miguel de Cervantes" },
                new Libro { Id = 2, Titulo = "Cien Años de Soledad", Autor = "Gabriel García Márquez" },
                new Libro { Id = 3, Titulo = "1984", Autor = "George Orwell" },
                new Libro { Id = 4, Titulo = "Fahrenheit 451", Autor = "Ray Bradbury" }
            };

            Console.WriteLine("Estado inicial: " + string.Join(", ", libros.Select(l => l.Titulo)));

            int n = libros.Count;
            for (int i = 0; i < n - 1; i++)
            {
                for (int j = 0; j < n - i - 1; j++)
                {
                    if (string.Compare(libros[j].Titulo, libros[j + 1].Titulo) > 0)
                    {
                        var temp = libros[j];
                        libros[j] = libros[j + 1];
                        libros[j + 1] = temp;
                    }
                }
                Console.WriteLine($"Pasada {i + 1}: " + string.Join(", ", libros.Select(l => l.Titulo)));
            }
        }

        // --- Lógica del Ejercicio 2 ---
        static void SelectionSortPrecios()
        {
            int[] precios = { 250, 120, 75, 300, 100, 180, 90, 220 };
            Console.WriteLine("Estado inicial: " + string.Join(", ", precios));

            int n = precios.Length;
            for (int i = 0; i < n - 1; i++)
            {
                int minIndex = i;

                for (int j = i + 1; j < n; j++)
                {
                    if (precios[j] < precios[minIndex])
                    {
                        minIndex = j;
                    }
                }

                Console.WriteLine($"Iteración {i + 1}: Índice mín = {minIndex} (Valor: {precios[minIndex]})");

                int temp = precios[minIndex];
                precios[minIndex] = precios[i];
                precios[i] = temp;
            }

            Console.WriteLine("Arreglo final ordenado: " + string.Join(", ", precios));
        }

        // --- Lógica del Ejercicio 3 ---
        static void InsertionSortTiempos()
        {
            int[] tiempos = { 58, 54, 60, 52, 57, 56, 59 };
            Console.WriteLine("Tiempos iniciales: " + string.Join(", ", tiempos));

            int n = tiempos.Length;

            for (int i = 1; i < n; ++i)
            {
                int nuevoTiempo = tiempos[i];
                int j = i - 1;

                while (j >= 0 && tiempos[j] > nuevoTiempo)
                {
                    tiempos[j + 1] = tiempos[j];
                    j = j - 1;
                }

                tiempos[j + 1] = nuevoTiempo;

                Console.WriteLine($"Paso {i} (Insertando {nuevoTiempo}): " + string.Join(", ", tiempos));
            }
        }
    }
}