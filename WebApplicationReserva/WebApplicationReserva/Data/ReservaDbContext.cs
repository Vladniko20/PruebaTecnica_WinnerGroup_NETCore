using Microsoft.EntityFrameworkCore;
using System;
using WebApplicationReserva.Entidades;

namespace WebApplicationReserva.Data
{
    public class ReservaDbContext : DbContext
    {
        public ReservaDbContext ( DbContextOptions<ReservaDbContext> options ): base(options ) {}

        public DbSet<Evento> Eventos { get; set; }
        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<Reserva> Reservas { get; set; }

        protected override void OnModelCreating ( ModelBuilder modelBuilder )
        {
            /// Configurar relaciones
            modelBuilder.Entity<Reserva>( )
                .HasOne( r => r.Evento )
                .WithMany( e => e.Reservas )
                .HasForeignKey( r => r.EventoId )
                .OnDelete( DeleteBehavior.Restrict );

            modelBuilder.Entity<Reserva>( )
                .HasOne( r => r.Usuario )
                .WithMany( u => u.Reservas )
                .HasForeignKey( r => r.UsuarioId )
                .OnDelete( DeleteBehavior.Restrict );

            // Configurar índices
            modelBuilder.Entity<Usuario>( )
                .HasIndex( u => u.Email )
                .IsUnique( );

            // Configurar valores por defecto
            modelBuilder.Entity<Evento>( )
                .Property( e => e.FechaCreacion )
                .HasDefaultValueSql( "GETDATE()" );

            modelBuilder.Entity<Usuario>( )
                .Property( u => u.FechaRegistro )
                .HasDefaultValueSql( "GETDATE()" );

            modelBuilder.Entity<Reserva>( )
                .Property( r => r.FechaReserva )
                .HasDefaultValueSql( "GETDATE()" );

            // data para pruebas
            modelBuilder.Entity<Evento>( ).HasData(
                new Evento
                {
                    Id = 1,
                    Nombre = "Concierto de Rock",
                    Descripcion = "Gran concierto de rock con bandas internacionales",
                    Fecha = DateTime.Now.AddDays( 30 ),
                    Ubicacion = "Estadio Nacional",
                    EntradasDisponibles = 100,
                    Precio = 75.50m,
                    Categoria = "Música",
                    Estado = "Activo"
                },
                new Evento
                {
                    Id = 2,
                    Nombre = "Teatro Musical",
                    Descripcion = "Clásico musical en el teatro principal",
                    Fecha = DateTime.Now.AddDays( 45 ),
                    Ubicacion = "Teatro Municipal",
                    EntradasDisponibles = 50,
                    Precio = 45.00m,
                    Categoria = "Teatro",
                    Estado = "Activo"
                },
                new Evento
                {
                    Id = 3,
                    Nombre = "Conferencia Tecnológica",
                    Descripcion = "Conferencia sobre las últimas tendencias en tecnología",
                    Fecha = DateTime.Now.AddDays( 15 ),
                    Ubicacion = "Centro de Convenciones",
                    EntradasDisponibles = 200,
                    Precio = 150.00m,
                    Categoria = "Conferencia",
                    Estado = "Activo"
                }
            );

            modelBuilder.Entity<Usuario>( ).HasData(
                new Usuario
                {
                    Id = 1,
                    Nombre = "Juan Pérez",
                    Email = "juan.perez@email.com",
                    Telefono = "555-1234"
                },
                new Usuario
                {
                    Id = 2,
                    Nombre = "María García",
                    Email = "maria.garcia@email.com",
                    Telefono = "555-5678"
                },
                new Usuario
                {
                    Id = 3,
                    Nombre = "Carlos Rodríguez",
                    Email = "carlos.rodriguez@email.com",
                    Telefono = "555-9012"
                }
            );
        }
    }

}

