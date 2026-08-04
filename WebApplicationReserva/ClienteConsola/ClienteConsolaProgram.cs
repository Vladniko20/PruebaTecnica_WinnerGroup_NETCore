using System.Text;
using System.Text.Json;
using WebApplicationReserva.Entidades;
using WebApplicationReserva.Entidades.entidadesConsola;

namespace WebApplicationReserva.ClienteConsola
{
    class ProgramConsola
    {

        private static readonly JsonSerializerOptions jsonOptions = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        };

        private static readonly HttpClient client;
        private const string API_URL = "https://localhost:7030/api/reservas";
        private const string API_DISPONIBILIDAD_URL = "https://localhost:7030/api/eventos/{0}/disponibilidad";
        private const string API_EVENTOS_URL = "https://localhost:7030/api/eventos";
        private const string API_RESERVAS_USUARIO_URL = "https://localhost:7030/api/usuarios/{0}/reservas";
        private const string API_CANCELAR_RESERVA_URL = "https://localhost:7030/api/reservas/{0}/cancelar";

        static ProgramConsola ( )
        {
            var handler = new HttpClientHandler( );
            handler.ServerCertificateCustomValidationCallback = ( sender, cert, chain, sslPolicyErrors ) => true;
            client = new HttpClient( handler );
        }

        static async Task Main ( string[] args )
        {
            Console.WriteLine( "=== SISTEMA DE RESERVAS DE ENTRADAS BIENVENIDO ===\n" );

            while (true)
            {

                Console.WriteLine( "1. Lista de todos los eventos" );
                Console.WriteLine( "2. Consultar disponibilidad de los eventos" );
                Console.WriteLine( "3. Realizar reserva" );
                Console.WriteLine( "4. Ver mis reservas" );
                Console.WriteLine( "5. Cancelar reserva" );
                Console.WriteLine( "6. Salir" );
                Console.Write( "\nSeleccione una opción: " );

                var opcion = Console.ReadLine( );

                switch (opcion)
                {
                    case "1":
                        await ListarEventos( );
                        break;
                    case "2":
                        await ConsultarDisponibilidad( );
                        break;
                    case "3":
                        await RealizarReserva( );
                        break;
                    case "4":
                        await VerReservasUsuario( );
                        break;
                    case "5":
                        await CancelarReserva( );
                        break;
                    case "6":
                        Console.WriteLine( "¡Hasta luego!" );
                        return;
                    default:
                        Console.WriteLine( "Opción no válida. Intente de nuevo.\n" );
                        break;
                }
            }
        }

        static async Task ListarEventos ( )
        {
            try
            {
                var response = await client.GetAsync( API_EVENTOS_URL );
                if (response.IsSuccessStatusCode)
                {
                    string json = await response.Content.ReadAsStringAsync( );
                    Console.WriteLine( "Eventos obtenidos (JSON): " + json );                   
                }
                else
                {
                    Console.WriteLine( $"¡ERROR DE LA API! Código de estado: {response.StatusCode}" );
                    Console.WriteLine( $"Razón: {response.ReasonPhrase}" );
                                   
                    string errorContent = await response.Content.ReadAsStringAsync( );
                    if (!string.IsNullOrEmpty( errorContent ))
                    {
                        Console.WriteLine( $"Detalle del error: {errorContent}" );
                    }
                }
            }
            catch (Exception ex)
            {
                // Si falla la conexión (red)
                Console.WriteLine( $"Error inesperado de conexión: {ex.Message}" );
            }
        }

        static async Task ConsultarDisponibilidad ( )
        {
            Console.Write( "\nIngrese el Id del evento: " );
            if (!int.TryParse( Console.ReadLine( ), out int eventoId ))
            {
                Console.WriteLine( "ID de evento inválido.\n" );
                return;
            }

            try
            {
                var url = string.Format( API_DISPONIBILIDAD_URL, eventoId );
                var response = await client.GetAsync( url );

                if (response.IsSuccessStatusCode)
                {
                    var content = await response.Content.ReadAsStringAsync( );
                    var disponibilidad = JsonSerializer.Deserialize<DisponibilidadResponse>( content , jsonOptions );

                    Console.WriteLine( $"\n=== DISPONIBILIDAD DEL EVENTO ===" );
                    Console.WriteLine( $"Evento: {disponibilidad.EventoNombre}" );
                    Console.WriteLine( $"Fecha: {disponibilidad.FechaEvento:dd/MM/yyyy HH:mm}" );
                    Console.WriteLine( $"Ubicación: {disponibilidad.Ubicacion}" );
                    Console.WriteLine( $"Entradas disponibles: {disponibilidad.EntradasDisponibles}" );
                    Console.WriteLine( $"Precio por entrada: ${disponibilidad.Precio:F2}\n" );
                }
                else
                {
                    var error = await response.Content.ReadAsStringAsync( );
                    Console.WriteLine( $"\nError: {error}\n" );
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine( $"\nError de conexión: {ex.Message}\n" );
            }
        }

        static async Task RealizarReserva ( )
        {
            Console.Write( "\nIngrese el Id del evento: " );
            if (!int.TryParse( Console.ReadLine( ), out int eventoId ))
            {
                Console.WriteLine( "ID de evento inválido.\n" );
                return;
            }

            Console.Write( "Ingrese el Id del usuario: " );
            if (!int.TryParse( Console.ReadLine( ), out int usuarioId ))
            {
                Console.WriteLine( "ID de usuario inválido.\n" );
                return;
            }

            Console.Write( "Ingrese la cantidad de entradas: " );
            if (!int.TryParse( Console.ReadLine( ), out int cantidad ) || cantidad <= 0)
            {
                Console.WriteLine( "Cantidad inválida.\n" );
                return;
            }

            // Confirmar reserva
            Console.WriteLine( $"\n¿Confirma la reserva de {cantidad} entradas para el evento {eventoId}? (S/N)" );
            var confirmacion = Console.ReadLine( )?.ToUpper( );
            if (confirmacion != "S")
            {
                Console.WriteLine( "Reserva cancelada.\n" );
                return;
            }

            var request = new ReservaRequest
            {
                EventoId = eventoId,
                UsuarioId = usuarioId,
                CantidadEntradas = cantidad
            };

            var json = JsonSerializer.Serialize( request );
            var content = new StringContent( json, Encoding.UTF8, "application/json" );

            try
            {
                var response = await client.PostAsync( API_URL, content );
                var responseContent = await response.Content.ReadAsStringAsync( );

                if (response.IsSuccessStatusCode)
                {
                    var reserva = JsonSerializer.Deserialize<ReservaResponse>( responseContent, jsonOptions );
                    Console.WriteLine( $"\n ¡RESERVA EXITOSA!" );
                    Console.WriteLine( $"ID de reserva: {reserva.ReservaId}" );
                    Console.WriteLine( $"Código confirmación: {reserva.CodigoConfirmacion}" );
                    Console.WriteLine( $"Evento: {reserva.Evento}" );
                    Console.WriteLine( $"Usuario: {reserva.Usuario}" );
                    Console.WriteLine( $"Entradas: {reserva.Entradas}" );
                    Console.WriteLine( $"Total: ${reserva.PrecioTotal:F2}" );
                    Console.WriteLine( $"Fecha: {reserva.Fecha:dd/MM/yyyy HH:mm}\n" );
                }
                else
                {
                    // --- CAMBIOS AQUÍ (YA NO INTENTA CONVERTIR A JSON) ---
                    Console.WriteLine( $"\n Error en la reserva (Código: {response.StatusCode})" );
                    Console.WriteLine( $"Detalle enviado por la API: {responseContent}" );
                    Console.WriteLine( );
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine( $"\n  Error de conexión: {ex.Message}\n" );
            }
        }

        static async Task VerReservasUsuario ( )
        {
            Console.Write( "\nIngrese el código del usuario: " );
            if (!int.TryParse( Console.ReadLine( ), out int usuarioId ))
            {
                Console.WriteLine( "ID de usuario inválido.\n" );
                return;
            }

            try
            {
                var url = string.Format( API_RESERVAS_USUARIO_URL, usuarioId );
                var response = await client.GetAsync( url );

                if (response.IsSuccessStatusCode)
                {
                    var content = await response.Content.ReadAsStringAsync( );
                    var reservas = JsonSerializer.Deserialize<List<ReservaUsuarioResponse>>( content , jsonOptions );

                    if (reservas.Count == 0)
                    {
                        Console.WriteLine( "\nNo hay reservas para este usuario.\n" );
                        return;
                    }

                    Console.WriteLine( $"\n=== RESERVAS DEL USUARIO ===\n" );
                    Console.WriteLine( $"{"ID",-5} {"Evento",-30} {"Entradas",-10} {"Total",-12} {"Estado",-12} {"Fecha",-20}" );
                    Console.WriteLine( new string( '-', 90 ) );

                    foreach (var reserva in reservas)
                    {
                        Console.WriteLine( $"{reserva.Id,-5} {reserva.Evento,-30} {reserva.CantidadEntradas,-10} ${reserva.PrecioTotal,-12:F2} {reserva.Estado,-12} {reserva.FechaReserva:dd/MM/yyyy HH:mm}" );
                    }
                    Console.WriteLine( );
                }
                else
                {
                    Console.WriteLine( $"\nError al obtener reservas\n" );
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine( $"\nError de conexión: {ex.Message}\n" );
            }
        }

        static async Task CancelarReserva ( )
        {
            Console.Write( "\nIngrese el Id de la reserva a cancelar: " );
            if (!int.TryParse( Console.ReadLine( ), out int reservaId ))
            {
                Console.WriteLine( "ID de reserva inválido.\n" );
                return;
            }

            Console.WriteLine( $"\n¿Confirma la cancelación de la reserva {reservaId}? (S/N)" );
            var confirmacion = Console.ReadLine( )?.ToUpper( );
            if (confirmacion != "S")
            {
                Console.WriteLine( "Cancelación anulada.\n" );
                return;
            }

            try
            {
                var url = string.Format( API_CANCELAR_RESERVA_URL, reservaId );
                var response = await client.PutAsync( url, null );
                var responseContent = await response.Content.ReadAsStringAsync( );

                if (response.IsSuccessStatusCode)
                {
                    var result = JsonSerializer.Deserialize<CancelarResponse>( responseContent , jsonOptions );
                    Console.WriteLine( $"\n {result.Mensaje}\n" );
                }
                else
                {
                    var error = JsonSerializer.Deserialize<ErrorResponse>( responseContent , jsonOptions );
                    Console.WriteLine( $"\n Error: {error.Mensaje}\n" );
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine( $"\n Error de conexión: {ex.Message}\n" );
            }
        }

    }
}


