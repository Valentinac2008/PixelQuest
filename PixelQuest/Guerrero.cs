using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp2
{
        class Guerrero : Personaje
        {
            public int Fuerza { get; set; }

            public Guerrero(string nombre, int fuerza) : base(nombre)
            {
                Fuerza = fuerza;
            }

            public override string Atacar()
            {
                return $"{Nombre} (Guerrero) ataca con su espada. Fuerza: {Fuerza}.";
            }
        }
}
