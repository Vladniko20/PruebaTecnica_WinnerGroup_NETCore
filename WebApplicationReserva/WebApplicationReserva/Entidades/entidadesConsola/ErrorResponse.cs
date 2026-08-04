namespace WebApplicationReserva.Entidades.entidadesConsola
{
    public class ErrorResponse
    {
        public string Mensaje { get; set; }

        public int? Disponibles { get; set; }
        public int? Solicitadas { get; set; }
    }
}
