// See https://aka.ms/new-console-template for more information
using Examen.Context;
using Examen.Models;
using System;
using System.Linq;

namespace Examen
{
    class Program
    {
        static void Main(string[] args)
        {
            using (var context = new General_Context())
            {

                int opcion;
                do
                {
                    Console.Clear();
                    Console.WriteLine("Sistema CRUD para Bibliotecas y Libros");
                    Console.WriteLine("1. Crear Biblioteca");
                    Console.WriteLine("2. Crear Libro");
                    Console.WriteLine("3. Consultar Bibliotecas");
                    Console.WriteLine("4. Consultar Libros");
                    Console.WriteLine("5. Actualizar Biblioteca");
                    Console.WriteLine("6. Actualizar Libro");
                    Console.WriteLine("7. Eliminar Biblioteca");
                    Console.WriteLine("8. Eliminar Libro");
                    Console.WriteLine("0. Salir");
                    Console.Write("Seleccione una opción: ");
                    opcion = Convert.ToInt32(Console.ReadLine());

                    switch (opcion)
                    {
                        case 1:
                            CrearBiblioteca(context);
                            break;
                        case 2:
                            CrearLibro(context);
                            break;
                        case 3:
                            ConsultarBibliotecas(context);
                            break;
                        case 4:
                            ConsultarLibros(context);
                            break;
                        case 5:
                            ActualizarBiblioteca(context);
                            break;
                        case 6:
                            ActualizarLibro(context);
                            break;
                        case 7:
                            EliminarBiblioteca(context);
                            break;
                        case 8:
                            EliminarLibro(context);
                            break;
                        case 0:
                            Console.WriteLine("Saliendo...");
                            break;
                        default:
                            Console.WriteLine("Opción inválida.");
                            break;
                    }
                } while (opcion != 0);
            }
        }

        // Crear Biblioteca
        static void CrearBiblioteca(General_Context context)
        {
            Console.WriteLine("Ingrese el nombre de la biblioteca:");
            string nombre = Console.ReadLine();
            Console.WriteLine("Ingrese la ubicación:");
            string ubicacion = Console.ReadLine();
            Console.WriteLine("Ingrese el teléfono:");
            string telefono = Console.ReadLine();
            Console.WriteLine("Ingrese el horario de apertura:");
            string horarioApertura = Console.ReadLine();
            Console.WriteLine("Ingrese el horario de cierre:");
            string horarioCierre = Console.ReadLine();
            Console.WriteLine("Ingrese el email:");
            string email = Console.ReadLine();
            Console.WriteLine("Ingrese el nombre del encargado:");
            string encargado = Console.ReadLine();
            Console.WriteLine("Ingrese la cantidad de libros:");
            int cantidadLibros = Convert.ToInt32(Console.ReadLine());

            var nuevaBiblioteca = new Biblioteca(nombre, ubicacion, telefono, horarioApertura, horarioCierre, email, encargado, cantidadLibros);
            context.Bibliotecas.Add(nuevaBiblioteca);
            context.SaveChanges();
            Console.WriteLine("Biblioteca creada exitosamente.");
        }

        // Crear Libro
        static void CrearLibro(General_Context context)
        {
            Console.WriteLine("Ingrese el título del libro:");
            string titulo = Console.ReadLine();
            Console.WriteLine("Ingrese el autor:");
            string autor = Console.ReadLine();
            Console.WriteLine("Ingrese el género:");
            string genero = Console.ReadLine();
            Console.WriteLine("Ingrese el año de publicación:");
            int anioPublicacion = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Ingrese el idioma:");
            string idioma = Console.ReadLine();
            Console.WriteLine("Ingrese el ISBN:");
            string isbn = Console.ReadLine();
            Console.WriteLine("Ingrese el número de páginas:");
            int paginas = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Ingrese la editorial:");
            string editorial = Console.ReadLine();
            Console.WriteLine("Ingrese el ID de la biblioteca asociada:");
            int bibliotecaId = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Ingrese la fecha de creación (YYYY-MM-DD) o presione Enter para usar la fecha actual:");
            DateTime fechaCreacion = DateTime.Now;


            var nuevoLibro = new Libro(titulo, autor, genero, anioPublicacion, idioma, isbn, paginas, editorial, bibliotecaId, fechaCreacion);
            context.libros.Add(nuevoLibro);
            context.SaveChanges();
            Console.WriteLine("Libro creado exitosamente.");
        }

        // Leer Bibliotecas
        static void ConsultarBibliotecas(General_Context context)
        {
            var bibliotecas = context.Bibliotecas.ToList();
            foreach (var biblioteca in bibliotecas)
            {
                biblioteca.Imprimir();
            }
            Console.WriteLine("Presione cualquier tecla para continuar...");
            Console.ReadKey();
        }

        // Leer Libros
        static void ConsultarLibros(General_Context context)
        {
            var libros = context.libros.ToList();
            foreach (var libro in libros)
            {
                libro.Imprimir();
            }
            Console.WriteLine("Presione cualquier tecla para continuar...");
            Console.ReadKey();
        }

        // Actualizar Biblioteca
        static void ActualizarBiblioteca(General_Context context)
        {
            Console.WriteLine("Ingrese el ID de la biblioteca a actualizar:");
            int id = Convert.ToInt32(Console.ReadLine());
            var biblioteca = context.Bibliotecas.Find(id);

            if (biblioteca != null)
            {
                Console.WriteLine("Ingrese el nuevo nombre de la biblioteca:");
                biblioteca.nombre = Console.ReadLine();
                Console.WriteLine("Ingrese la nueva ubicación:");
                biblioteca.ubicacion = Console.ReadLine();
                

                context.SaveChanges();
                Console.WriteLine("Biblioteca actualizada exitosamente.");
            }
            else
            {
                Console.WriteLine("Biblioteca no encontrada.");
            }
        }

        // Actualizar Libro
        static void ActualizarLibro(General_Context context)
        {
            Console.WriteLine("Ingrese el ID del libro a actualizar:");
            int id = Convert.ToInt32(Console.ReadLine());
            var libro = context.libros.Find(id);

            if (libro != null)
            {
                Console.WriteLine("Ingrese el nuevo título del libro:");
                libro.titulo = Console.ReadLine();
                

                context.SaveChanges();
                Console.WriteLine("Libro actualizado exitosamente.");
            }
            else
            {
                Console.WriteLine("Libro no encontrado.");
            }
        }

        // Eliminar Biblioteca
        static void EliminarBiblioteca(General_Context context)
        {
            Console.WriteLine("Ingrese el ID de la biblioteca a eliminar:");
            int id = Convert.ToInt32(Console.ReadLine());
            var biblioteca = context.Bibliotecas.Find(id);

            if (biblioteca != null)
            {
                context.Bibliotecas.Remove(biblioteca);
                context.SaveChanges();
                Console.WriteLine("Biblioteca eliminada exitosamente.");
            }
            else
            {
                Console.WriteLine("Biblioteca no encontrada.");
            }
        }

        // Eliminar Libro
        static void EliminarLibro(General_Context context)
        {
            Console.WriteLine("Ingrese el ID del libro a eliminar:");
            int id = Convert.ToInt32(Console.ReadLine());
            var libro = context.libros.Find(id);

            if (libro != null)
            {
                context.libros.Remove(libro);
                context.SaveChanges();
                Console.WriteLine("Libro eliminado exitosamente.");
            }
            else
            {
                Console.WriteLine("Libro no encontrado.");
            }
        }
    }
}
