using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp2
{
        abstract class Personaje
        {
            private string nombre;

            public string Nombre
            {
                get { return nombre; }
                set
                {
                    if (!string.IsNullOrWhiteSpace(value))
                        nombre = value;
                    else
                        throw new Exception("El nombre no puede estar vacío.");
                }
            }

            public Personaje(string nombre)
            {
                Nombre = nombre;
            }

            public abstract string Atacar();
        }
    }
}
