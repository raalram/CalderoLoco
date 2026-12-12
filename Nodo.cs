namespace CalderoLoco
{
    public class Nodo<T>
    {
        public T Dato { get; set; } //guarda referencia a un tipo de dato
        public Nodo<T>? Siguiente { get; set; } //guarda la referencia a otro nodo

        //constructor
        public Nodo(T dato)
        {
            Dato = dato;
            Siguiente = null;
        }
    }
}
