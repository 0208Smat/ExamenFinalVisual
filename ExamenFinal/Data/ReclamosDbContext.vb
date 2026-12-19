Imports System
Imports Microsoft.EntityFrameworkCore
Imports ExamenFinal.Models

Namespace Data
    Public Class ReclamosDbContext
        Inherits DbContext

        Public Sub New(options As DbContextOptions(Of ReclamosDbContext))
            MyBase.New(options)
        End Sub

        Public Property CategoriasReclamos As DbSet(Of CategoriaReclamo)
        Public Property EstadosReclamos As DbSet(Of EstadoReclamo)
        Public Property Reclamos As DbSet(Of Reclamo)

        Protected Overrides Sub OnModelCreating(modelBuilder As ModelBuilder)
            MyBase.OnModelCreating(modelBuilder)

            ' Tabla: CategoriasReclamos
            modelBuilder.Entity(Of CategoriaReclamo)(
                Sub(entity)
                    entity.ToTable("CategoriasReclamos")
                    entity.HasKey(Function(c) c.CategoriaID)
                    entity.Property(Function(c) c.Nombre).IsRequired().HasMaxLength(100)
                    entity.Property(Function(c) c.Descripcion).HasMaxLength(100)
                    entity.Property(Function(c) c.Estado).IsRequired().HasDefaultValue(True)
                End Sub)

            ' Tabla: EstadosReclamos
            modelBuilder.Entity(Of EstadoReclamo)(
                Sub(entity)
                    entity.ToTable("EstadosReclamos")
                    entity.HasKey(Function(e) e.EstadoID)
                    entity.Property(Function(e) e.Descripcion).IsRequired().HasMaxLength(100)
                End Sub)

            ' Tabla: Reclamos
            modelBuilder.Entity(Of Reclamo)(
                Sub(entity)
                    entity.ToTable("Reclamos")
                    entity.HasKey(Function(r) r.ReclamoID)

                    entity.Property(Function(r) r.NumeroReclamo).IsRequired().HasMaxLength(30)
                    entity.HasIndex(Function(r) r.NumeroReclamo).IsUnique()

                    entity.Property(Function(r) r.NombreSolicitante).IsRequired().HasMaxLength(150)
                    entity.Property(Function(r) r.Documento).IsRequired().HasMaxLength(30)
                    entity.Property(Function(r) r.Asunto).IsRequired().HasMaxLength(150)
                    entity.Property(Function(r) r.Descripcion).IsRequired()
                    entity.Property(Function(r) r.FechaRegistro).IsRequired().HasColumnType("datetime")

                    entity.HasOne(Function(r) r.Categoria) _
                          .WithMany(Function(c) c.Reclamos) _
                          .HasForeignKey(Function(r) r.CategoriaID) _
                          .OnDelete(DeleteBehavior.Restrict)

                    entity.HasOne(Function(r) r.Estado) _
                          .WithMany(Function(e) e.Reclamos) _
                          .HasForeignKey(Function(r) r.EstadoID) _
                          .OnDelete(DeleteBehavior.Restrict)
                End Sub)

            ' ==================================================================
            ' SEED DATA INICIAL: Categorías, Estados y Reclamos de ejemplo
            ' ==================================================================
            modelBuilder.Entity(Of CategoriaReclamo)().HasData(
                New CategoriaReclamo With {.CategoriaID = 1, .Nombre = "Soporte Técnico", .Descripcion = "Inconvenientes de acceso y funcionamiento de sistemas", .Estado = True},
                New CategoriaReclamo With {.CategoriaID = 2, .Nombre = "Facturación y Pagos", .Descripcion = "Consultas o diferencias en cobros y facturas", .Estado = True},
                New CategoriaReclamo With {.CategoriaID = 3, .Nombre = "Atención al Cliente", .Descripcion = "Reclamos sobre calidad de atención en sucursales", .Estado = True},
                New CategoriaReclamo With {.CategoriaID = 4, .Nombre = "Infraestructura", .Descripcion = "Reportes sobre instalaciones físicas o equipos", .Estado = True},
                New CategoriaReclamo With {.CategoriaID = 5, .Nombre = "Servicio Legado (Inactivo)", .Descripcion = "Categoría dada de baja para pruebas de validación", .Estado = False}
            )

            modelBuilder.Entity(Of EstadoReclamo)().HasData(
                New EstadoReclamo With {.EstadoID = 1, .Descripcion = "Pendiente"},
                New EstadoReclamo With {.EstadoID = 2, .Descripcion = "En Proceso"},
                New EstadoReclamo With {.EstadoID = 3, .Descripcion = "Resuelto"},
                New EstadoReclamo With {.EstadoID = 4, .Descripcion = "Rechazado"}
            )

            modelBuilder.Entity(Of Reclamo)().HasData(
                New Reclamo With {
                    .ReclamoID = 1,
                    .NumeroReclamo = "REC-2026-0001",
                    .NombreSolicitante = "Juan Pérez",
                    .Documento = "4567890",
                    .Asunto = "Problema con el servicio",
                    .CategoriaID = 1,
                    .Descripcion = "No puedo acceder al servicio solicitado desde la plataforma web.",
                    .EstadoID = 1,
                    .FechaRegistro = New DateTime(2026, 12, 18, 9, 0, 0)
                },
                New Reclamo With {
                    .ReclamoID = 2,
                    .NumeroReclamo = "REC-2026-0002",
                    .NombreSolicitante = "María Gómez",
                    .Documento = "3891234",
                    .Asunto = "Diferencia en monto facturado",
                    .CategoriaID = 2,
                    .Descripcion = "Se registró un cargo duplicado en el extracto del mes actual.",
                    .EstadoID = 2,
                    .FechaRegistro = New DateTime(2026, 12, 18, 10, 30, 0)
                }
            )
        End Sub
    End Class
End Namespace
