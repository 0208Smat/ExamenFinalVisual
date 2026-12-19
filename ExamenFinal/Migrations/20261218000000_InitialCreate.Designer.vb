Imports System
Imports Microsoft.EntityFrameworkCore
Imports Microsoft.EntityFrameworkCore.Infrastructure
Imports Microsoft.EntityFrameworkCore.Metadata
Imports Microsoft.EntityFrameworkCore.Migrations
Imports ExamenFinal.Data

Namespace Migrations
    <DbContext(GetType(ReclamosDbContext))>
    <Migration("20261218000000_InitialCreate")>
    Partial Public Class InitialCreate
        Protected Overrides Sub BuildTargetModel(modelBuilder As ModelBuilder)
            modelBuilder _
                .HasAnnotation("ProductVersion", "8.0.11") _
                .HasAnnotation("Relational:MaxIdentifierLength", 128)

            SqlServerModelBuilderExtensions.UseIdentityColumns(modelBuilder)

            modelBuilder.Entity("ExamenFinal.Models.CategoriaReclamo",
                Sub(b)
                    b.Property(Of Integer)("CategoriaID").ValueGeneratedOnAdd().HasColumnType("int")
                    SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property(Of Integer)("CategoriaID"))
                    b.Property(Of String)("Nombre").IsRequired().HasMaxLength(100).HasColumnType("nvarchar(100)")
                    b.Property(Of String)("Descripcion").HasMaxLength(100).HasColumnType("nvarchar(100)")
                    b.Property(Of Boolean)("Estado").ValueGeneratedOnAdd().HasColumnType("bit").HasDefaultValue(True)
                    b.HasKey("CategoriaID")
                    b.ToTable("CategoriasReclamos", DirectCast(Nothing, String))

                    b.HasData(
                        New With {.CategoriaID = 1, .Nombre = "Soporte Técnico", .Descripcion = "Inconvenientes de acceso y funcionamiento de sistemas", .Estado = True},
                        New With {.CategoriaID = 2, .Nombre = "Facturación y Pagos", .Descripcion = "Consultas o diferencias en cobros y facturas", .Estado = True},
                        New With {.CategoriaID = 3, .Nombre = "Atención al Cliente", .Descripcion = "Reclamos sobre calidad de atención en sucursales", .Estado = True},
                        New With {.CategoriaID = 4, .Nombre = "Infraestructura", .Descripcion = "Reportes sobre instalaciones físicas o equipos", .Estado = True},
                        New With {.CategoriaID = 5, .Nombre = "Servicio Legado (Inactivo)", .Descripcion = "Categoría dada de baja para pruebas de validación", .Estado = False}
                    )
                End Sub)

            modelBuilder.Entity("ExamenFinal.Models.EstadoReclamo",
                Sub(b)
                    b.Property(Of Integer)("EstadoID").ValueGeneratedOnAdd().HasColumnType("int")
                    SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property(Of Integer)("EstadoID"))
                    b.Property(Of String)("Descripcion").IsRequired().HasMaxLength(100).HasColumnType("nvarchar(100)")
                    b.HasKey("EstadoID")
                    b.ToTable("EstadosReclamos", DirectCast(Nothing, String))

                    b.HasData(
                        New With {.EstadoID = 1, .Descripcion = "Pendiente"},
                        New With {.EstadoID = 2, .Descripcion = "En Proceso"},
                        New With {.EstadoID = 3, .Descripcion = "Resuelto"},
                        New With {.EstadoID = 4, .Descripcion = "Rechazado"}
                    )
                End Sub)

            modelBuilder.Entity("ExamenFinal.Models.Reclamo",
                Sub(b)
                    b.Property(Of Integer)("ReclamoID").ValueGeneratedOnAdd().HasColumnType("int")
                    SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property(Of Integer)("ReclamoID"))
                    b.Property(Of String)("NumeroReclamo").IsRequired().HasMaxLength(30).HasColumnType("nvarchar(30)")
                    b.Property(Of String)("NombreSolicitante").IsRequired().HasMaxLength(150).HasColumnType("nvarchar(150)")
                    b.Property(Of String)("Documento").IsRequired().HasMaxLength(30).HasColumnType("nvarchar(30)")
                    b.Property(Of String)("Asunto").IsRequired().HasMaxLength(150).HasColumnType("nvarchar(150)")
                    b.Property(Of Integer)("CategoriaID").HasColumnType("int")
                    b.Property(Of String)("Descripcion").IsRequired().HasColumnType("nvarchar(max)")
                    b.Property(Of Integer)("EstadoID").HasColumnType("int")
                    b.Property(Of DateTime)("FechaRegistro").HasColumnType("datetime")

                    b.HasKey("ReclamoID")
                    b.HasIndex("CategoriaID")
                    b.HasIndex("EstadoID")
                    b.HasIndex("NumeroReclamo").IsUnique()
                    b.ToTable("Reclamos", DirectCast(Nothing, String))

                    b.HasData(
                        New With {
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
                        New With {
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
                End Sub)

            modelBuilder.Entity("ExamenFinal.Models.Reclamo",
                Sub(b)
                    b.HasOne("ExamenFinal.Models.CategoriaReclamo", "Categoria") _
                        .WithMany("Reclamos") _
                        .HasForeignKey("CategoriaID") _
                        .OnDelete(DeleteBehavior.Restrict) _
                        .IsRequired()

                    b.HasOne("ExamenFinal.Models.EstadoReclamo", "Estado") _
                        .WithMany("Reclamos") _
                        .HasForeignKey("EstadoID") _
                        .OnDelete(DeleteBehavior.Restrict) _
                        .IsRequired()

                    b.Navigation("Categoria")
                    b.Navigation("Estado")
                End Sub)

            modelBuilder.Entity("ExamenFinal.Models.CategoriaReclamo",
                Sub(b)
                    b.Navigation("Reclamos")
                End Sub)

            modelBuilder.Entity("ExamenFinal.Models.EstadoReclamo",
                Sub(b)
                    b.Navigation("Reclamos")
                End Sub)

        End Sub
    End Class
End Namespace
