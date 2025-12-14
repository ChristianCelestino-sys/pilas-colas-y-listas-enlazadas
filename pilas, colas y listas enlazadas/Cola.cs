using System;
using System.Collections.Generic;
using System.Text;

namespace pilas__colas_y_listas_enlazadas
{
    internal class Cola
    {
        private Queue<string> cola;

        public Cola()
        {
            cola = new Queue<string>();
        }

        public void Ejecutar()
        {
            Console.WriteLine("=== COLA (QUEUE) ===");

            cola.Enqueue("Juan");
            cola.Enqueue("Maria");
            cola.Enqueue("Pedro");

            Console.WriteLine("Elementos en la cola:");
            foreach (string item in cola)
            {
                Console.WriteLine(item);
            }

            Console.WriteLine("Elemento atendido: " + cola.Dequeue());
            Console.WriteLine();
        }
    }
}
