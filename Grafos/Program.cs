using System;
using System.Collections.Generic;
using System.Linq;

namespace Grafos
{
    class Nodo
    {
        public string Nombre;
        public List<Nodo> Conexiones;

        public Nodo(string nombre)
        {
            Nombre = nombre;
            Conexiones = new List<Nodo>();
        }
    }

    class Grafo
    {
        public List<Nodo> Nodos = new List<Nodo>();

        public Nodo AgregarNodo(string nombre)
        {
            var existe = Nodos.FirstOrDefault(n => n.Nombre == nombre);
            if (existe != null) return existe;

            var nuevo = new Nodo(nombre);
            Nodos.Add(nuevo);
            return nuevo;
        }

        /// <summary>
        /// Metodo Conectar
        /// </summary>
        public void Conectar(string nombre1, string nombre2)
        {
            var nodoA = AgregarNodo(nombre1);
            var nodoB = AgregarNodo(nombre2);

            if (!nodoA.Conexiones.Contains(nodoB)) nodoA.Conexiones.Add(nodoB);
            if (!nodoB.Conexiones.Contains(nodoA)) nodoB.Conexiones.Add(nodoA);
        }

        public Nodo Buscar(string nombre)
        {
            return Nodos.FirstOrDefault(n => n.Nombre == nombre);
        }

        public List<string> BFS(string inicio)
        {
            var start = Buscar(inicio);
            if (start == null) return new List<string>();

            var resultado = new List<string>();
            var cola = new Queue<Nodo>();
            var visitados = new HashSet<Nodo>();

            cola.Enqueue(start);
            visitados.Add(start);

            while (cola.Count > 0)
            {
                var actual = cola.Dequeue();
                resultado.Add(actual.Nombre);

                foreach (var vecino in actual.Conexiones)
                {
                    if (!visitados.Contains(vecino))
                    {
                        visitados.Add(vecino);
                        cola.Enqueue(vecino);
                    }
                }
            }

            // ✅ Faltaba esta línea:
            return resultado;
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Grafo g = new Grafo();

            g.Conectar("Managua", "Masaya");
            g.Conectar("Managua", "Carazo");
            g.Conectar("Masaya", "Granada");

            var start = "Masaya";

            Console.WriteLine($"Mostrar grafo desde {start}:");
            Console.WriteLine(string.Join(" -> ", g.BFS(start)));
        }
    }
}
