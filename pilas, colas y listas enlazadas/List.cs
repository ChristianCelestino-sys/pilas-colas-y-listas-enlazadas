using System;
using System.Collections.Generic;
using System.Text;

namespace pilas__colas_y_listas_enlazadas
{
    internal class List
    {
        private List<double> lista;

        public List()
        {
            lista = new List<double>();
        }

        public void Ejecutar()
        {
            Console.WriteLine("=== LIST ===");

            lista.Add(4.5);
            lista.Add(7.2);
            lista.Add(1.9);

            Console.WriteLine("Elementos de la lista:");
            foreach (double item in lista)
            {
                Console.WriteLine(item);
            }

            lista.Remove(7.2);
            Console.WriteLine("Lista despues de eliminar un elemento:");
            foreach (double item in lista)
            {
                Console.WriteLine(item);
            }

            Console.WriteLine();
        }
    }
}
