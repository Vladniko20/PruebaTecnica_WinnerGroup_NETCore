namespace WebApplicationReserva.Entidades.entidadesConsola
{
    public class EventoResponse
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public DateTime Fecha { get; set; }
        public int EntradasDisponibles { get; set; }
        public decimal Precio { get; set; }
        public string Ubicacion { get; set; }
        public string Categoria { get; set; }
    }
}
