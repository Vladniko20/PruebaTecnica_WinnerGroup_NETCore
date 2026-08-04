namespace WebApplicationReserva.Entidades
{
    public class Evento
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string? Descripcion { get; set; }
        public DateTime Fecha { get; set; }
        public string? Ubicacion { get; set; }
        public int EntradasDisponibles { get; set; }
        public decimal Precio { get; set; }
        public string? Categoria { get; set; }
        public string Estado { get; set; } = "Activo";
        public DateTime FechaCreacion { get; set; }
        public ICollection<Reserva> Reservas { get; set; } = new List<Reserva>( );
    }
}
