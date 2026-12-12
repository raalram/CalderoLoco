namespace CalderoLoco
{
    public enum TipoEvento
    {
        LlegadaCliente,
        PedidoPocion,
        ServirPocion,
        ValoracionCliente
    }

    public class Evento
    {
        public TipoEvento Tipo { get; }
        public string Descripcion { get; }

        public Evento(TipoEvento tipo, string descripcion)
        {
            Tipo = tipo;
            Descripcion = descripcion;
        }

        public override string ToString()
        {
            return $"{Tipo}: {Descripcion}";
        }
    }
}