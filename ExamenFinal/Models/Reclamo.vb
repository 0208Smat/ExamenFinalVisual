Imports System
Imports System.ComponentModel.DataAnnotations
Imports System.ComponentModel.DataAnnotations.Schema

Namespace Models
    <Table("Reclamos")>
    Public Class Reclamo
        <Key>
        <DatabaseGenerated(DatabaseGeneratedOption.Identity)>
        Public Property ReclamoID As Integer

        <Required>
        <MaxLength(30)>
        Public Property NumeroReclamo As String

        <Required>
        <MaxLength(150)>
        Public Property NombreSolicitante As String

        <Required>
        <MaxLength(30)>
        Public Property Documento As String

        <Required>
        <MaxLength(150)>
        Public Property Asunto As String

        <Required>
        Public Property CategoriaID As Integer

        <Required>
        Public Property Descripcion As String

        <Required>
        Public Property EstadoID As Integer

        <Required>
        Public Property FechaRegistro As DateTime = DateTime.Now

        <ForeignKey(NameOf(CategoriaID))>
        Public Overridable Property Categoria As CategoriaReclamo

        <ForeignKey(NameOf(EstadoID))>
        Public Overridable Property Estado As EstadoReclamo
    End Class
End Namespace
