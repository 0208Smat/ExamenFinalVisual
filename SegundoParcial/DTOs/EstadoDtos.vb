Imports System.ComponentModel.DataAnnotations

Namespace DTOs
    Public Class EstadoResponseDto
        Public Property EstadoID As Integer
        Public Property Descripcion As String
    End Class

    Public Class EstadoCreateDto
        <Required(ErrorMessage:="La descripción del estado es obligatoria.")>
        <StringLength(100, ErrorMessage:="La descripción no puede superar los 100 caracteres.")>
        Public Property Descripcion As String
    End Class
End Namespace
