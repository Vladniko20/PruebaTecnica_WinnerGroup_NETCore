namespace WebApplicationReserva.Entidades.entidadesConsola
{
    public class DisponibilidadResponse
    {
        public int EventoId { get; set; }
        public string EventoNombre { get; set; }
        public int EntradasDisponibles { get; set; }
        public DateTime FechaEvento { get; set; }
        public decimal Precio { get; set; }
        public string Ubicacion { get; set; }
    }
}
