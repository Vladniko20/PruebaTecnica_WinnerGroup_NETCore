namespace WebApplicationReserva.Entidades
{
    public class Reserva
    {
        public int Id { get; set; }
        public int EventoId { get; set; }
        public int UsuarioId { get; set; }
        public int CantidadEntradas { get; set; }
        public decimal PrecioTotal { get; set; }
        public DateTime FechaReserva { get; set; }
        public string Estado { get; set; } = "Confirmada";
        public string? CodigoConfirmacion { get; set; }
        public DateTime? FechaVencimiento { get; set; }

        // Propiedades de navegación
        public Evento Evento { get; set; }
        public Usuario Usuario { get; set; }
    }
}
