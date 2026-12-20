Imports System.ComponentModel.DataAnnotations

Namespace DTOs
    Public Class CategoriaResponseDto
        Public Property CategoriaID As Integer
        Public Property Nombre As String
        Public Property Descripcion As String
        Public Property Estado As Boolean
    End Class

    Public Class CategoriaCreateDto
        <Required(ErrorMessage:="El nombre de la categoría es obligatorio.")>
        <StringLength(100, ErrorMessage:="El nombre no puede superar los 100 caracteres.")>
        Public Property Nombre As String

        <StringLength(100, ErrorMessage:="La descripción no puede superar los 100 caracteres.")>
        Public Property Descripcion As String

        Public Property Estado As Boolean = True
    End Class
End Namespace
