Imports System
Imports System.Collections.Generic
Imports System.ComponentModel.DataAnnotations
Imports System.Text.Json
Imports System.Text.Json.Serialization

Namespace DTOs
    Public Class ReclamoCreateDto
        <Required(ErrorMessage:="El nombre del solicitante es obligatorio.")>
        <StringLength(150, ErrorMessage:="El nombre del solicitante no puede superar los 150 caracteres.")>
        Public Property NombreSolicitante As String

        <Required(ErrorMessage:="El documento es obligatorio.")>
        <StringLength(30, ErrorMessage:="El documento no puede superar los 30 caracteres.")>
        Public Property Documento As String

        <Required(ErrorMessage:="El asunto del reclamo es obligatorio.")>
        <StringLength(150, ErrorMessage:="El asunto no puede superar los 150 caracteres.")>
        Public Property Asunto As String

        <Required(ErrorMessage:="La categoría es obligatoria.")>
        <Range(1, Integer.MaxValue, ErrorMessage:="Debe especificar un CategoriaID válido.")>
        Public Property CategoriaID As Integer?

        <Required(ErrorMessage:="La descripción del reclamo es obligatoria.")>
        Public Property Descripcion As String
    End Class

    Public Class ReclamoEstadoUpdateDto
        <Required(ErrorMessage:="El identificador del nuevo estado (EstadoID) es obligatorio.")>
        <Range(1, Integer.MaxValue, ErrorMessage:="Debe especificar un EstadoID válido.")>
        Public Property EstadoID As Integer?
    End Class

    Public Class ReclamoResponseDto
        Public Property ReclamoID As Integer
        Public Property NumeroReclamo As String
        Public Property NombreSolicitante As String
        Public Property Documento As String
        Public Property Asunto As String
        Public Property CategoriaID As Integer
        Public Property NombreCategoria As String
        Public Property Descripcion As String
        Public Property EstadoID As Integer
        Public Property NombreEstado As String
        Public Property FechaRegistro As DateTime
    End Class
End Namespace
