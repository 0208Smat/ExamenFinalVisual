Imports System.Collections.Generic
Imports System.ComponentModel.DataAnnotations
Imports System.ComponentModel.DataAnnotations.Schema

Namespace Models
    <Table("CategoriasReclamos")>
    Public Class CategoriaReclamo
        <Key>
        <DatabaseGenerated(DatabaseGeneratedOption.Identity)>
        Public Property CategoriaID As Integer

        <Required>
        <MaxLength(100)>
        Public Property Nombre As String

        <MaxLength(100)>
        Public Property Descripcion As String

        <Required>
        Public Property Estado As Boolean = True

        Public Overridable Property Reclamos As ICollection(Of Reclamo) = New List(Of Reclamo)()
    End Class
End Namespace
