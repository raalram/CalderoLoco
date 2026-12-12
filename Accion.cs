namespace CalderoLoco
{
    public enum TipoAccion
    {
        Recoger,
        Soltar
    }

    public class Accion
    {
        // Propiedades
        public TipoAccion Tipo { get; }
        public Ingrediente Ingrediente { get; }

        // Constructor
        public Accion(TipoAccion tipo, Ingrediente ingrediente)
        {
            Tipo = tipo;
            Ingrediente = ingrediente;
        }

        public override string ToString()
        {
            return $"{Tipo}: {Ingrediente.Nombre}";
        }
    }
}