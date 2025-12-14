using pilas__colas_y_listas_enlazadas;
using System;

namespace EstructurasLineales
{
    class Program
    {
        static void Main(string[] args)
        {
            Pila pila = new Pila();
            Cola cola = new Cola();
            List lista = new List();

            pila.Ejecutar();
            cola.Ejecutar();
            lista.Ejecutar();

            Console.WriteLine("Presiona una tecla para salir...");
            Console.ReadKey();
        }
    }
}
