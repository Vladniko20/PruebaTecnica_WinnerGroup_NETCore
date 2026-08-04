using Microsoft.EntityFrameworkCore;
using Microsoft.Data.SqlClient;
using System.Text.Json.Serialization;
using System;
using System.Text.Json.Serialization;
using WebApplicationReserva.Entidades;
using WebApplicationReserva.Data;
using Microsoft.OpenApi.Models; 

var builder = WebApplication.CreateBuilder( args );


//configuracion base de datos sql server//
builder.Services.AddDbContext<ReservaDbContext>( options =>
    options.UseSqlServer( builder.Configuration.GetConnectionString( "DefaultConnection" ) ) );

//Swagger//
builder.Services.AddEndpointsApiExplorer( );
builder.Services.AddSwaggerGen( );

//Configuracion serializacion JSON
builder.Services.Configure<Microsoft.AspNetCore.Http.Json.JsonOptions>( options =>
{
    options.SerializerOptions.PropertyNamingPolicy = null;   
    options.SerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
    options.SerializerOptions.WriteIndented = true;
    options.SerializerOptions.Converters.Add( new JsonStringEnumConverter( ) );
} );

var app = builder.Build( );

if (app.Environment.IsDevelopment())
{
    app.UseSwagger( );
    app.UseSwaggerUI( c =>
    {
        c.SwaggerEndpoint( "/swagger/v1/swagger.json", "API de Reservas" );       
    } );
}

//API para reservas de entradas
app.MapPost( "/api/reservas", async(ReservaEntradasRequest request, ReservaDbContext db ) =>
{
    try
    {
        // Validar que el evento existe
        var evento = await db.Eventos.FindAsync( request.EventoId );
        if (evento == null)
        {
            return Results.NotFound( new { mensaje = "Evento no encontrado" } );
        }

        // Validar que el usuario existe
        var usuario = await db.Usuarios.FindAsync( request.UsuarioId );
        if (usuario == null)
        {
            return Results.NotFound( new { mensaje = "Usuario no encontrado" } );
        }

        // Validar disponibilidad de entradas
        if (evento.EntradasDisponibles < request.CantidadEntradas)
        {
            return Results.BadRequest( new
            {
                mensaje = "No hay suficientes entradas disponibles",
                disponibles = evento.EntradasDisponibles,
                solicitadas = request.CantidadEntradas
            } );
        }

        // Calcular precio total
        var precioTotal = evento.Precio * request.CantidadEntradas;

        // Crear la reserva
        var reserva = new Reserva
        {
            EventoId = request.EventoId,
            UsuarioId = request.UsuarioId,
            CantidadEntradas = request.CantidadEntradas,
            PrecioTotal = precioTotal,
            FechaReserva = DateTime.Now,
            Estado = "Confirmada",
            CodigoConfirmacion = $"RES-{DateTime.Now.Year}-{new Random( ).Next( 1000, 9999 )}"
        };

        // Actualizar disponibilidad de entradas
        evento.EntradasDisponibles -= request.CantidadEntradas;

        db.Reservas.Add( reserva );
        await db.SaveChangesAsync( );

        return Results.Ok( new
        {
            mensaje = "Reserva exitosa",
            reservaId = reserva.Id,
            evento = evento.Nombre,
            usuario = usuario.Nombre,
            entradas = request.CantidadEntradas,
            precioTotal = precioTotal,
            fecha = reserva.FechaReserva,
            codigoConfirmacion = reserva.CodigoConfirmacion
        } );
    }
    catch (Exception ex)
    {
        // Esto imprimirá el ERROR REAL en la ventana de la API
        Console.WriteLine( "\n¡¡¡ ERROR INTERNO DE LA API DETECTADO !!!" );
        Console.WriteLine( ex.Message );
        Console.WriteLine( ex.StackTrace );

        // Devuelves un error claro para que la Consola pueda leerlo
        return Results.BadRequest( $"Error interno: {ex.Message}" );
    }

} );

// API para consultar reservas de un usuario
app.MapGet( "/api/usuarios/{usuarioId}/reservas", async ( int usuarioId, ReservaDbContext db ) =>
{
    var reservas = await db.Reservas
        .Where( r => r.UsuarioId == usuarioId )
        .Include( r => r.Evento )
        .OrderByDescending( r => r.FechaReserva )
        .Select( r => new
        {
            r.Id,
            evento = r.Evento.Nombre,
            r.CantidadEntradas,
            r.PrecioTotal,
            r.FechaReserva,
            r.Estado,
            r.CodigoConfirmacion,
            fechaEvento = r.Evento.Fecha
        } )
        .ToListAsync( );

    return Results.Ok( reservas );
} );

// API para cancelar reserva
app.MapGet( "/api/eventos", async ( ReservaDbContext db ) =>
{
    var eventos = await db.Eventos.ToListAsync( );
    return Results.Ok( eventos );
} );

// API eventos con disponibilidad
app.MapGet( "/api/eventos/{id}/disponibilidad", async ( int id, ReservaDbContext db ) =>
{
    var evento = await db.Eventos.FindAsync( id );
    if (evento == null)
    {
        return Results.NotFound( new { mensaje = "Evento no encontrado" } );
    }

    return Results.Ok( new
    {
        eventoId = evento.Id,
        eventoNombre = evento.Nombre,
        fechaEvento = evento.Fecha,
        ubicacion = evento.Ubicacion,
        entradasDisponibles = evento.EntradasDisponibles,
        precio = evento.Precio
    } );
} );

// API cancelar la reserva
app.MapPut( "/api/reservas/{reservaId}/cancelar", async ( int reservaId, ReservaDbContext db ) =>
{
    var reserva = await db.Reservas.FindAsync( reservaId );
    if (reserva == null)
    {
        return Results.NotFound( new { mensaje = "Reserva no encontrada" } );
    }

    if (reserva.Estado == "Cancelada")
    {
        return Results.BadRequest( new { mensaje = "La reserva ya está cancelada" } );
    }

    var evento = await db.Eventos.FindAsync( reserva.EventoId );
    if (evento != null)
    {
        // Devolver las entradas
        evento.EntradasDisponibles += reserva.CantidadEntradas;
    }

    reserva.Estado = "Cancelada";
    await db.SaveChangesAsync( );

    return Results.Ok( new { mensaje = "Reserva cancelada exitosamente" } );
} );

app.Run( );


