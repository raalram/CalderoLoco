using System;
using System.Collections.Generic;
using System.Text;

namespace CalderoLoco
{
    public class NodoABB
    {
        public Ingrediente Dato;
        public NodoABB? Izquierdo;   // claves menores
        public NodoABB? Derecho;     // claves mayores
    
        public NodoABB(Ingrediente dato)
        {
            Dato = dato;
        }
    
        public int Clave => Dato.Id;
    }
    
}
