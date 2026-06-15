using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace miniredsocial {

    internal class GrafoNPND {
        private int[,] red;         
        private Persona[] lista;    
        private int cantPersonas;
        private const int MAX = 100;

        public GrafoNPND() {
            lista        = new Persona[MAX];
            red          = new int[MAX, MAX];
            cantPersonas = 0;
        }


        public bool AgregarPersona(Persona p) {
            if (cantPersonas >= MAX) {
                Console.WriteLine("  Red llena.");
                return false;
            }
            for (int i = 0; i < cantPersonas; i++) {
                if (lista[i].Nombre.ToLower() == p.Nombre.ToLower()) {
                    Console.WriteLine($"  '{p.Nombre}' ya esta en la red.");
                    return false;
                }
            }
            lista[cantPersonas] = p;
            cantPersonas++;
            Console.WriteLine($"  '{p.Nombre}' agregado/a. Total en red: {cantPersonas}");
            return true;
        }


        private int BuscarIndice(string nombre) {
            for (int i = 0; i < cantPersonas; i++) {
                if (lista[i].Nombre.ToLower() == nombre.ToLower())
                    return i;
            }
            return -1;
        }


        public bool ConectarPersonas(string nombre1, string nombre2) {
            int i = BuscarIndice(nombre1);
            int j = BuscarIndice(nombre2);
            if (i == -1) { Console.WriteLine($"  No se encontro '{nombre1}' en la red."); return false; }
            if (j == -1) { Console.WriteLine($"  No se encontro '{nombre2}' en la red."); return false; }
            if (i == j)  { Console.WriteLine("  Una persona no puede conectarse consigo misma."); return false; }
            red[i, j] = 1;
            red[j, i] = 1;
            Console.WriteLine($"  '{nombre1}' y '{nombre2}' ahora son amigos.");
            return true;
        }


        public bool SonAmigos(string nombre1, string nombre2)
        {
            int inicio = BuscarIndice(nombre1);
            int fin = BuscarIndice(nombre2);

            if (inicio == -1)
            {
                Console.WriteLine($"  No se encontro '{nombre1}' en la red.");
                return false;
            }

            if (fin == -1)
            {
                Console.WriteLine($"  No se encontro '{nombre2}' en la red.");
                return false;
            }

            if (inicio == fin)
                return true;

            if (red[inicio, fin] == 1)
                return true;

            for (int k = 0; k < cantPersonas; k++)
            {
                if (red[inicio, k] == 1 && red[k, fin] == 1)
                {
                    return true;
                }
            }
            return false;
        }

        public void MostrarPersonas() {
            if (cantPersonas == 0) {
                Console.WriteLine("  La red esta vacia.");
                return;
            }
            Console.WriteLine($"\n  Personas en la red ({cantPersonas}):");
            for (int i = 0; i < cantPersonas; i++) {
                Console.WriteLine($"  [{i}] {lista[i].Nombre} | {lista[i].Genero} | {lista[i].Edad} años");
            }
        }
        public int ContarAmigos(string nombre)
        {
            // BuscarIndice ya existe en tu GrafoNPND
            int i = BuscarIndice(nombre);
            if (i == -1) return 0;

            int totalAmigos = 0;
            for (int j = 0; j < cantPersonas; j++)
            {
                // Revisamos tu matriz 'red'
                if (red[i, j] == 1)
                {
                    totalAmigos++;
                }
            }
            return totalAmigos;
        }
        public void PersonaMasPopular()
        {
            int recordAmigos = -1;
            string masPopular = "";

            for (int i = 0; i < cantPersonas; i++)
            {
                int amigosActuales = 0;
                for (int j = 0; j < cantPersonas; j++)
                {
                    if (red[i, j] == 1) amigosActuales++;
                }

                if (amigosActuales > recordAmigos)
                {
                    recordAmigos = amigosActuales;
                    masPopular = lista[i].Nombre; // 'lista' es el arreglo de Personas
                }
            }
            Console.WriteLine($"La persona mas popular es '{masPopular}' con {recordAmigos} amigos.");
        }
        public bool EliminarAmistad(string nombre1, string nombre2)
        {
            int i = BuscarIndice(nombre1);
            int j = BuscarIndice(nombre2);

            if (i == -1 || j == -1) return false;

            // Simplemente apagamos el "1" convirtiéndolo en "0"
            red[i, j] = 0;
            red[j, i] = 0;

            Console.WriteLine($"'{nombre1}' y '{nombre2}' ya no son amigos.");
            return true;
        }
        public void AmigoMayor(string nombre)
        {
            int i = BuscarIndice(nombre);
            if (i == -1)
            {
                Console.WriteLine($"No se encontro a '{nombre}'.");
                return;
            }

            int mayorEdad = -1;
            string amigoMayor = "";
            bool tieneAmigos = false;

            // Recorremos la fila de esta persona
            for (int j = 0; j < cantPersonas; j++)
            {
                // Si hay un 1, significa que 'j' es su amigo
                if (red[i, j] == 1)
                {
                    tieneAmigos = true;
                    // Retamos la edad del amigo actual contra el récord
                    if (lista[j].Edad > mayorEdad)
                    {
                        mayorEdad = lista[j].Edad;
                        amigoMayor = lista[j].Nombre;
                    }
                }
            }

            if (tieneAmigos)
            {
                Console.WriteLine($"El amigo mayor de {nombre} es '{amigoMayor}' con {mayorEdad} años.");
            }
            else
            {
                Console.WriteLine($"{nombre} no tiene amigos en la red.");
            }
        }
        public void AmigoMenor(string nombre)
        {
            int i = BuscarIndice(nombre);
            if (i == -1) return;

            int menorEdad = 999; // Empezamos muy alto
            string amigoMenor = "";
            bool tieneAmigos = false;

            for (int j = 0; j < cantPersonas; j++)
            {
                if (red[i, j] == 1)
                {
                    tieneAmigos = true;
                    // Si la edad del amigo es menor que el récord, lo actualizamos
                    if (lista[j].Edad < menorEdad)
                    {
                        menorEdad = lista[j].Edad;
                        amigoMenor = lista[j].Nombre;
                    }
                }
            }

            if (tieneAmigos)
            {
                Console.WriteLine($"El amigo menor de {nombre} es '{amigoMenor}' con {menorEdad} años.");
            }
        }
        public void PersonaMenosPopular()
        {
            // Si la red está vacía, no hacemos nada para evitar errores
            if (cantPersonas == 0)
            {
                Console.WriteLine("La red está vacía.");
                return;
            }

            int recordMinimo = 999; // Empezamos muy alto
            string menosPopular = "";

            for (int i = 0; i < cantPersonas; i++)
            {
                int amigosActuales = 0;

                // Contamos cuántos amigos tiene la persona 'i'
                for (int j = 0; j < cantPersonas; j++)
                {
                    if (red[i, j] == 1) amigosActuales++;
                }

                // Si la cantidad de amigos es MENOR que nuestro récord actual, actualizamos
                if (amigosActuales < recordMinimo)
                {
                    recordMinimo = amigosActuales;
                    menosPopular = lista[i].Nombre;
                }
            }

            Console.WriteLine($"  La persona menos popular es '{menosPopular}' con {recordMinimo} amigos.");
        }
        public void MostrarPersonasSinAmigos()
        {
            Console.WriteLine("\n  Personas sin amigos (Solitarios):");
            bool haySolitarios = false;

            for (int i = 0; i < cantPersonas; i++)
            {
                int conexiones = 0;
                for (int j = 0; j < cantPersonas; j++)
                {
                    if (red[i, j] == 1) conexiones++;
                }

                // Si terminó de revisar y se quedó en 0
                if (conexiones == 0)
                {
                    Console.WriteLine($"  - {lista[i].Nombre}");
                    haySolitarios = true;
                }
            }

            if (!haySolitarios) Console.WriteLine("  Todos en la red tienen al menos un amigo.");
        }
        public void EliminarPersona(string nombre)
        {
            // 1. Buscamos a la persona
            int i = BuscarIndice(nombre);

            if (i == -1)
            {
                Console.WriteLine($"  No se encontro a '{nombre}' en la red.");
                return;
            }

            int ultimoIndice = cantPersonas - 1;

            // 2. Si la persona a borrar NO es la última de la lista,
            // usamos al último usuario para tapar su hueco.
            if (i != ultimoIndice)
            {
                // Pasamos el objeto Persona de la última posición al hueco
                lista[i] = lista[ultimoIndice];

                // Copiamos todas las conexiones (fila y columna) del último al hueco
                for (int k = 0; k < cantPersonas; k++)
                {
                    red[i, k] = red[ultimoIndice, k]; // Copiamos sus amistades (Fila)
                    red[k, i] = red[k, ultimoIndice]; // Copiamos quién lo considera amigo (Columna)
                }
            }

            // 3. Limpiamos el rastro de la última fila y columna (que ahora ya fue movida)
            for (int k = 0; k < cantPersonas; k++)
            {
                red[ultimoIndice, k] = 0;
                red[k, ultimoIndice] = 0;
            }

            // Destruimos el objeto de la última posición
            lista[ultimoIndice] = null;

            // 4. Reducimos el tamaño oficial de la red
            cantPersonas--;

            Console.WriteLine($"  '{nombre}' ha sido eliminado/a de la red por completo y sus conexiones fueron borradas.");
        }
    }
}
