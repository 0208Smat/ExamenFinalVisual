Imports System
Imports Microsoft.EntityFrameworkCore.Migrations

Namespace Migrations
    Partial Public Class InitialCreate
        Inherits Migration

        Protected Overrides Sub Up(migrationBuilder As MigrationBuilder)
            migrationBuilder.CreateTable(
                name:="CategoriasReclamos",
                columns:=Function(table) New With {
                    .CategoriaID = table.Column(Of Integer)(type:="int", nullable:=False).Annotation("SqlServer:Identity", "1, 1"),
                    .Nombre = table.Column(Of String)(type:="nvarchar(100)", maxLength:=100, nullable:=False),
                    .Descripcion = table.Column(Of String)(type:="nvarchar(100)", maxLength:=100, nullable:=True),
                    .Estado = table.Column(Of Boolean)(type:="bit", nullable:=False, defaultValue:=True)
                },
                constraints:=Sub(table)
                                 table.PrimaryKey("PK_CategoriasReclamos", Function(x) x.CategoriaID)
                             End Sub)

            migrationBuilder.CreateTable(
                name:="EstadosReclamos",
                columns:=Function(table) New With {
                    .EstadoID = table.Column(Of Integer)(type:="int", nullable:=False).Annotation("SqlServer:Identity", "1, 1"),
                    .Descripcion = table.Column(Of String)(type:="nvarchar(100)", maxLength:=100, nullable:=False)
                },
                constraints:=Sub(table)
                                 table.PrimaryKey("PK_EstadosReclamos", Function(x) x.EstadoID)
                             End Sub)

            migrationBuilder.CreateTable(
                name:="Reclamos",
                columns:=Function(table) New With {
                    .ReclamoID = table.Column(Of Integer)(type:="int", nullable:=False).Annotation("SqlServer:Identity", "1, 1"),
                    .NumeroReclamo = table.Column(Of String)(type:="nvarchar(30)", maxLength:=30, nullable:=False),
                    .NombreSolicitante = table.Column(Of String)(type:="nvarchar(150)", maxLength:=150, nullable:=False),
                    .Documento = table.Column(Of String)(type:="nvarchar(30)", maxLength:=30, nullable:=False),
                    .Asunto = table.Column(Of String)(type:="nvarchar(150)", maxLength:=150, nullable:=False),
                    .CategoriaID = table.Column(Of Integer)(type:="int", nullable:=False),
                    .Descripcion = table.Column(Of String)(type:="nvarchar(max)", nullable:=False),
                    .EstadoID = table.Column(Of Integer)(type:="int", nullable:=False),
                    .FechaRegistro = table.Column(Of DateTime)(type:="datetime", nullable:=False)
                },
                constraints:=Sub(table)
                                 table.PrimaryKey("PK_Reclamos", Function(x) x.ReclamoID)
                                 table.ForeignKey(
                                     name:="FK_Reclamos_CategoriasReclamos_CategoriaID",
                                     column:=Function(x) x.CategoriaID,
                                     principalTable:="CategoriasReclamos",
                                     principalColumn:="CategoriaID",
                                     onDelete:=ReferentialAction.Restrict)
                                 table.ForeignKey(
                                     name:="FK_Reclamos_EstadosReclamos_EstadoID",
                                     column:=Function(x) x.EstadoID,
                                     principalTable:="EstadosReclamos",
                                     principalColumn:="EstadoID",
                                     onDelete:=ReferentialAction.Restrict)
                             End Sub)

            migrationBuilder.CreateIndex(
                name:="IX_Reclamos_CategoriaID",
                table:="Reclamos",
                column:="CategoriaID")

            migrationBuilder.CreateIndex(
                name:="IX_Reclamos_EstadoID",
                table:="Reclamos",
                column:="EstadoID")

            migrationBuilder.CreateIndex(
                name:="IX_Reclamos_NumeroReclamo",
                table:="Reclamos",
                column:="NumeroReclamo",
                unique:=True)

            migrationBuilder.InsertData(
                table:="CategoriasReclamos",
                columns:=New String() {"CategoriaID", "Descripcion", "Estado", "Nombre"},
                values:=New Object(,) {
                    {1, "Inconvenientes de acceso y funcionamiento de sistemas", True, "Soporte Técnico"},
                    {2, "Consultas o diferencias en cobros y facturas", True, "Facturación y Pagos"},
                    {3, "Reclamos sobre calidad de atención en sucursales", True, "Atención al Cliente"},
                    {4, "Reportes sobre instalaciones físicas o equipos", True, "Infraestructura"},
                    {5, "Categoría dada de baja para pruebas de validación", False, "Servicio Legado (Inactivo)"}
                })

            migrationBuilder.InsertData(
                table:="EstadosReclamos",
                columns:=New String() {"EstadoID", "Descripcion"},
                values:=New Object(,) {
                    {1, "Pendiente"},
                    {2, "En Proceso"},
                    {3, "Resuelto"},
                    {4, "Rechazado"}
                })

            migrationBuilder.InsertData(
                table:="Reclamos",
                columns:=New String() {"ReclamoID", "Asunto", "CategoriaID", "Descripcion", "Documento", "EstadoID", "FechaRegistro", "NombreSolicitante", "NumeroReclamo"},
                values:=New Object(,) {
                    {1, "Problema con el servicio", 1, "No puedo acceder al servicio solicitado desde la plataforma web.", "4567890", 1, New DateTime(2026, 12, 18, 9, 0, 0), "Juan Pérez", "REC-2026-0001"},
                    {2, "Diferencia en monto facturado", 2, "Se registró un cargo duplicado en el extracto del mes actual.", "3891234", 2, New DateTime(2026, 12, 18, 10, 30, 0), "María Gómez", "REC-2026-0002"}
                })
        End Sub

        Protected Overrides Sub Down(migrationBuilder As MigrationBuilder)
            migrationBuilder.DropTable(name:="Reclamos")
            migrationBuilder.DropTable(name:="CategoriasReclamos")
            migrationBuilder.DropTable(name:="EstadosReclamos")
        End Sub
    End Class
End Namespace
