using System;
using System.Collections.Generic;
using System.Text;

namespace pilas__colas_y_listas_enlazadas
{
    internal class Pila
    {
        private Stack<int> pila;

        public Pila()
        {
            pila = new Stack<int>();
        }

        public void Ejecutar()
        {
            Console.WriteLine("=== PILA (STACK) ===");

            pila.Push(1);
            pila.Push(2);
            pila.Push(3);

            Console.WriteLine("Elementos en la pila:");
            foreach (int item in pila)
            {
                Console.WriteLine(item);
            }

            Console.WriteLine("Elemento eliminado: " + pila.Pop());
            Console.WriteLine();
        }

    }
}
