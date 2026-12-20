Imports System.Collections.Generic
Imports System.Threading.Tasks
Imports Microsoft.AspNetCore.Http
Imports Microsoft.AspNetCore.Mvc
Imports ExamenFinal.DTOs
Imports ExamenFinal.Services

Namespace Controllers
    <ApiController>
    <Route("api/reclamos")>
    Public Class ReclamosController
        Inherits ControllerBase

        Private ReadOnly _reclamoService As IReclamoService

        Public Sub New(reclamoService As IReclamoService)
            _reclamoService = reclamoService
        End Sub

        ''' <summary>
        ''' Endpoint 5: Registrar un nuevo reclamo generando número automático, fecha actual y estado Pendiente.
        ''' </summary>
        <HttpPost>
        <ProducesResponseType(GetType(ReclamoResponseDto), StatusCodes.Status201Created)>
        <ProducesResponseType(GetType(ErrorResponseDto), StatusCodes.Status400BadRequest)>
        <ProducesResponseType(GetType(ErrorResponseDto), StatusCodes.Status409Conflict)>
        Public Async Function Create(<FromBody> dto As ReclamoCreateDto) As Task(Of ActionResult(Of ReclamoResponseDto))
            Dim creado = Await _reclamoService.CreateAsync(dto)
            Return CreatedAtAction(NameOf(GetById), New With {.id = creado.ReclamoID}, creado)
        End Function

        ''' <summary>
        ''' Endpoint 6: Listar todos los reclamos registrados incluyendo nombre de categoría y estado.
        ''' </summary>
        <HttpGet>
        <ProducesResponseType(GetType(IEnumerable(Of ReclamoResponseDto)), StatusCodes.Status200OK)>
        Public Async Function GetAll() As Task(Of ActionResult(Of IEnumerable(Of ReclamoResponseDto)))
            Dim reclamos = Await _reclamoService.GetAllAsync()
            Return Ok(reclamos)
        End Function

        ''' <summary>
        ''' Endpoint 7: Consultar el detalle completo de un reclamo específico por ID.
        ''' </summary>
        <HttpGet("{id:int}")>
        <ProducesResponseType(GetType(ReclamoResponseDto), StatusCodes.Status200OK)>
        <ProducesResponseType(GetType(ErrorResponseDto), StatusCodes.Status404NotFound)>
        Public Async Function GetById(id As Integer) As Task(Of ActionResult(Of ReclamoResponseDto))
            Dim reclamo = Await _reclamoService.GetByIdAsync(id)
            Return Ok(reclamo)
        End Function

        ''' <summary>
        ''' Actualizar el estado de un reclamo durante su proceso de atención (PUT /api/reclamos/{id}/estado).
        ''' </summary>
        <HttpPut("{id:int}/estado")>
        <ProducesResponseType(GetType(ReclamoResponseDto), StatusCodes.Status200OK)>
        <ProducesResponseType(GetType(ErrorResponseDto), StatusCodes.Status400BadRequest)>
        <ProducesResponseType(GetType(ErrorResponseDto), StatusCodes.Status404NotFound)>
        <ProducesResponseType(GetType(ErrorResponseDto), StatusCodes.Status409Conflict)>
        Public Async Function UpdateEstado(id As Integer, <FromBody> dto As ReclamoEstadoUpdateDto) As Task(Of ActionResult(Of ReclamoResponseDto))
            Dim actualizado = Await _reclamoService.UpdateEstadoAsync(id, dto)
            Return Ok(actualizado)
        End Function

        ''' <summary>
        ''' Actualizar el estado de un reclamo mediante PATCH (/api/reclamos/{id}/estado).
        ''' </summary>
        <HttpPatch("{id:int}/estado")>
        <ProducesResponseType(GetType(ReclamoResponseDto), StatusCodes.Status200OK)>
        <ProducesResponseType(GetType(ErrorResponseDto), StatusCodes.Status400BadRequest)>
        <ProducesResponseType(GetType(ErrorResponseDto), StatusCodes.Status404NotFound)>
        <ProducesResponseType(GetType(ErrorResponseDto), StatusCodes.Status409Conflict)>
        Public Async Function PatchEstado(id As Integer, <FromBody> dto As ReclamoEstadoUpdateDto) As Task(Of ActionResult(Of ReclamoResponseDto))
            Dim actualizado = Await _reclamoService.UpdateEstadoAsync(id, dto)
            Return Ok(actualizado)
        End Function
    End Class
End Namespace
