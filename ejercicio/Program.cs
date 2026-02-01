using System;
using System.Collections.Generic;

class Persona
{
    public string Nombre { get; set; }

    public Persona(string nombre)
    {
        Nombre = nombre;
    }
}

class Program
{
    static void Main()
    {
        Queue<Persona> cola = new Queue<Persona>();
        int totalAsientos = 30;

        for (int i = 1; i <= totalAsientos; i++)
        {
            cola.Enqueue(new Persona("Persona " + i));
            Console.WriteLine("Ingresó: Persona " + i);
        }

        Console.WriteLine("\nAsignación de asientos:\n");

        int asiento = 1;
        while (cola.Count > 0)
        {
            Persona p = cola.Dequeue();
            Console.WriteLine("Asiento " + asiento + ": " + p.Nombre);
            asiento++;
        }

        Console.WriteLine("\nTodos los asientos fueron ocupados.");
    }
}
