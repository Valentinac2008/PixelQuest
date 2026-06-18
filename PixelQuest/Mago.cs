using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace ConsoleApp2
{
    class Mago : Personaje
    {
        public int Mana { get; set; }

        public Mago(string nombre, int mana) : base(nombre)
        {
            Mana = mana;
        }

        public override string Atacar()
        {
            return $"{Nombre} (Mago) lanza una bola de fuego. Maná: {Mana}.";
        }
    }
}
