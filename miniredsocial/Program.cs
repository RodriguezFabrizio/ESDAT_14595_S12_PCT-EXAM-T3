/*
 * MiniRedSocial — Semana 11
 *
 * Menu:
 * 1-Agrega Persona (agregar a la lista)
 * 2-Conecta Personas (pide 2 nombres y conecta
 *      esas personas mediante la red[,])
 * 3-Son_amigos? (pide 2 nombres e indica si estan relacionados,
 *      es decir que si un amigo de un amigo los conoce)
 * 4-Fin
 */

using miniredsocial;

GrafoNPND red = new GrafoNPND();
int opcion;

do
{
    Console.Clear();
    Console.WriteLine("\n=============================");
    Console.WriteLine("      MINI RED SOCIAL");
    Console.WriteLine("=============================");
    Console.WriteLine("  1 - Agrega Persona");
    Console.WriteLine("  2 - Conecta Personas");
    Console.WriteLine("  3 - Son amigos?");
    Console.WriteLine("  4 - Ver Amigo Mayor/Menor");
    Console.WriteLine("  5 - Contar Amigos");
    Console.WriteLine("  6 - Ver Popularidad (Mas/Menos)");
    Console.WriteLine("  7 - Ver Personas Solitarias");  // Nuevo: MostrarPersonasSinAmigos
    Console.WriteLine("  8 - Eliminar Persona");         // Nuevo: EliminarPersona
    Console.WriteLine("  9 - Fin");
    Console.Write("Opcion: ");

    if (!int.TryParse(Console.ReadLine(), out opcion)) opcion = 0;

    switch (opcion)
    {

        case 1:
            Console.WriteLine("\n-- Agregar Persona --");
            Console.Write("Nombre : "); string nom = Console.ReadLine()?.Trim() ?? "";
            Console.Write("Genero : "); string gen = Console.ReadLine()?.Trim() ?? "";
            Console.Write("Edad   : "); int.TryParse(Console.ReadLine(), out int edad);

            red.AgregarPersona(new Persona { Nombre = nom, Genero = gen, Edad = edad });
            red.MostrarPersonas();
            break;

        case 2:
            Console.WriteLine("\n-- Conectar Personas --");
            Console.Write("Nombre 1: "); string n1 = Console.ReadLine()?.Trim() ?? "";
            Console.Write("Nombre 2: "); string n2 = Console.ReadLine()?.Trim() ?? "";
            red.ConectarPersonas(n1, n2);
            break;

        case 3:
            Console.WriteLine("\n-- Son Amigos? --");
            Console.Write("Nombre 1: "); string p1 = Console.ReadLine()?.Trim() ?? "";
            Console.Write("Nombre 2: "); string p2 = Console.ReadLine()?.Trim() ?? "";
            bool amigos = red.SonAmigos(p1, p2);
            Console.WriteLine(amigos
                ? $"\n  SI — '{p1}' y '{p2}' estan conectados en la red."
                : $"\n  NO — '{p1}' y '{p2}' NO estan conectados en la red.");
            break;

        case 4:
            Console.WriteLine("\n-- Estadísticas de Amigos --");
            Console.Write("Ingrese el nombre de la persona a consultar: ");
            string personaConsultada = Console.ReadLine()?.Trim() ?? "";

            Console.WriteLine();
            red.AmigoMayor(personaConsultada);
            red.AmigoMenor(personaConsultada);
            break;

        case 5:
            Console.WriteLine("\n-- Contar Amigos --");
            Console.Write("Ingrese el nombre de la persona: ");
            string nombreContar = Console.ReadLine()?.Trim() ?? "";

            int cantidadAmigos = red.ContarAmigos(nombreContar);
            Console.WriteLine($"\n  '{nombreContar}' tiene un total de {cantidadAmigos} amigo(s) en la red.");
            break;

        case 6:
            Console.WriteLine("\n-- Estadísticas de Popularidad --");
            red.PersonaMasPopular();
            red.PersonaMenosPopular();
            break;

        case 7:
            Console.WriteLine("\n-- Personas Solitarias --");
            red.MostrarPersonasSinAmigos();
            break;

        case 8:
            Console.WriteLine("\n-- Eliminar Persona --");
            Console.Write("Ingrese el nombre de la persona a eliminar: ");
            string nombreEliminar = Console.ReadLine()?.Trim() ?? "";

            red.EliminarPersona(nombreEliminar);

            // Mostramos la lista para comprobar que desapareció y la red se ajustó
            red.MostrarPersonas();
            break;

        case 9:
            Console.WriteLine("\n  Saliendo de la red...");
            break;

        default:
            Console.WriteLine("  Opcion invalida, intente de nuevo.");
            break;
    }

    // Esto pausa la pantalla para que el profesor pueda leer el resultado de las funciones
    // antes de que el menú vuelva a aparecer y limpie la consola.
    Console.WriteLine("\nPresione cualquier tecla para continuar...");
    Console.ReadKey();

} while (opcion != 9);