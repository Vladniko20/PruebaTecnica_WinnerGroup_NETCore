namespace WebApplicationReserva.Entidades
{
    public class Usuario
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Email { get; set; }
        public string? Telefono { get; set; }
        public DateTime FechaRegistro { get; set; }
        public string Estado { get; set; } = "Activo";
        public ICollection<Reserva> Reservas { get; set; } = new List<Reserva>( );
    }
}
