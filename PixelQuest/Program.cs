using ConsoleApp2;
using System;
using System.Collections.Generic;

namespace PixelQuest
{
    class Program
    {
        static void Main(string[] args)
        {
            List<Personaje> equipo = new List<Personaje>();

            equipo.Add(new Guerrero("Arthur", 80));
            equipo.Add(new Mago("Merlin", 120));
            equipo.Add(new Guerrero("Leon", 95));

            Console.WriteLine("=== BITÁCORA DE BATALLA ===");

            foreach (Personaje personaje in equipo)
            {
                Console.WriteLine(personaje.Atacar());
            }

            Console.ReadKey();
        }
    }
}