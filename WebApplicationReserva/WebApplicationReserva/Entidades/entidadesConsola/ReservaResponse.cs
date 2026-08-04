namespace WebApplicationReserva.Entidades.entidadesConsola
{
    public class ReservaResponse
    {
        public string Mensaje { get; set; }

        public int ReservaId { get; set; }
        public string Evento { get; set; }
        public string Usuario { get; set; }
        public int Entradas { get; set; }
        public decimal PrecioTotal { get; set; }
        public DateTime Fecha { get; set; }
        public string CodigoConfirmacion { get; set; }
    }
}
