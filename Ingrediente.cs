namespace CalderoLoco
{
    public class Ingrediente
    {
        //propiedades
        public int Id { get; }
        public string Nombre { get; }
        public string Descripcion { get; }

        //contructor
        public Ingrediente (int id, string nombre, string descripcion)
        {
            Id = id;
            Nombre = nombre;
            Descripcion = descripcion;
        }

        //muestra el ingrediente con su id, nombre y descripción
        public override string ToString()
        {
            return $"[{Id}] {Nombre}: {Descripcion}";
        }

    }
}
