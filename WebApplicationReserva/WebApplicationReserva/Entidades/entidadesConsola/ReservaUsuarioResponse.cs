namespace WebApplicationReserva.Entidades.entidadesConsola
{
    public class ReservaUsuarioResponse
    {
        public int Id { get; set; }
        public string Evento { get; set; }
        public int CantidadEntradas { get; set; }
        public decimal PrecioTotal { get; set; }
        public DateTime FechaReserva { get; set; }
        public string Estado { get; set; }
        public string CodigoConfirmacion { get; set; }
        public DateTime FechaEvento { get; set; }
    }
}
