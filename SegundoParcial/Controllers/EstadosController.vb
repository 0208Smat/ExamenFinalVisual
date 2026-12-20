Imports System.Collections.Generic
Imports System.Threading.Tasks
Imports Microsoft.AspNetCore.Http
Imports Microsoft.AspNetCore.Mvc
Imports ExamenFinal.DTOs
Imports ExamenFinal.Services

Namespace Controllers
    <ApiController>
    <Route("api/estados")>
    Public Class EstadosController
        Inherits ControllerBase

        Private ReadOnly _estadoService As IEstadoService

        Public Sub New(estadoService As IEstadoService)
            _estadoService = estadoService
        End Sub

        ''' <summary>
        ''' Endpoint 3: Obtener todos los estados disponibles.
        ''' </summary>
        <HttpGet>
        <ProducesResponseType(GetType(IEnumerable(Of EstadoResponseDto)), StatusCodes.Status200OK)>
        Public Async Function GetAll() As Task(Of ActionResult(Of IEnumerable(Of EstadoResponseDto)))
            Dim estados = Await _estadoService.GetAllAsync()
            Return Ok(estados)
        End Function

        ''' <summary>
        ''' Endpoint 4: Consultar un estado específico por ID.
        ''' </summary>
        <HttpGet("{id:int}")>
        <ProducesResponseType(GetType(EstadoResponseDto), StatusCodes.Status200OK)>
        <ProducesResponseType(GetType(ErrorResponseDto), StatusCodes.Status404NotFound)>
        Public Async Function GetById(id As Integer) As Task(Of ActionResult(Of EstadoResponseDto))
            Dim estado = Await _estadoService.GetByIdAsync(id)
            Return Ok(estado)
        End Function

        ''' <summary>
        ''' Registrar un nuevo estado de reclamo.
        ''' </summary>
        <HttpPost>
        <ProducesResponseType(GetType(EstadoResponseDto), StatusCodes.Status201Created)>
        <ProducesResponseType(GetType(ErrorResponseDto), StatusCodes.Status400BadRequest)>
        <ProducesResponseType(GetType(ErrorResponseDto), StatusCodes.Status409Conflict)>
        Public Async Function Create(<FromBody> dto As EstadoCreateDto) As Task(Of ActionResult(Of EstadoResponseDto))
            Dim creado = Await _estadoService.CreateAsync(dto)
            Return CreatedAtAction(NameOf(GetById), New With {.id = creado.EstadoID}, creado)
        End Function
    End Class
End Namespace
