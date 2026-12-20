Imports System.Collections.Generic
Imports System.ComponentModel.DataAnnotations
Imports System.ComponentModel.DataAnnotations.Schema

Namespace Models
    <Table("EstadosReclamos")>
    Public Class EstadoReclamo
        <Key>
        <DatabaseGenerated(DatabaseGeneratedOption.Identity)>
        Public Property EstadoID As Integer

        <Required>
        <MaxLength(100)>
        Public Property Descripcion As String

        Public Overridable Property Reclamos As ICollection(Of Reclamo) = New List(Of Reclamo)()
    End Class
End Namespace
