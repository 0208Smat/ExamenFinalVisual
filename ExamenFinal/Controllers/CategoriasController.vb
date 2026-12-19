Imports System.Collections.Generic
Imports System.Threading.Tasks
Imports Microsoft.AspNetCore.Http
Imports Microsoft.AspNetCore.Mvc
Imports ExamenFinal.DTOs
Imports ExamenFinal.Services

Namespace Controllers
    <ApiController>
    <Route("api/categorias")>
    Public Class CategoriasController
        Inherits ControllerBase

        Private ReadOnly _categoriaService As ICategoriaService

        Public Sub New(categoriaService As ICategoriaService)
            _categoriaService = categoriaService
        End Sub

        ''' <summary>
        ''' Endpoint 1: Obtener todas las categorías activas.
        ''' </summary>
        <HttpGet>
        <ProducesResponseType(GetType(IEnumerable(Of CategoriaResponseDto)), StatusCodes.Status200OK)>
        Public Async Function GetActivas() As Task(Of ActionResult(Of IEnumerable(Of CategoriaResponseDto)))
            Dim categorias = Await _categoriaService.GetActivasAsync()
            Return Ok(categorias)
        End Function

        ''' <summary>
        ''' Endpoint 2: Obtener los datos de una categoría específica por ID.
        ''' </summary>
        <HttpGet("{id:int}")>
        <ProducesResponseType(GetType(CategoriaResponseDto), StatusCodes.Status200OK)>
        <ProducesResponseType(GetType(ErrorResponseDto), StatusCodes.Status404NotFound)>
        Public Async Function GetById(id As Integer) As Task(Of ActionResult(Of CategoriaResponseDto))
            Dim categoria = Await _categoriaService.GetByIdAsync(id)
            Return Ok(categoria)
        End Function

        ''' <summary>
        ''' Registrar una nueva categoría de reclamos.
        ''' </summary>
        <HttpPost>
        <ProducesResponseType(GetType(CategoriaResponseDto), StatusCodes.Status201Created)>
        <ProducesResponseType(GetType(ErrorResponseDto), StatusCodes.Status400BadRequest)>
        <ProducesResponseType(GetType(ErrorResponseDto), StatusCodes.Status409Conflict)>
        Public Async Function Create(<FromBody> dto As CategoriaCreateDto) As Task(Of ActionResult(Of CategoriaResponseDto))
            Dim creada = Await _categoriaService.CreateAsync(dto)
            Return CreatedAtAction(NameOf(GetById), New With {.id = creada.CategoriaID}, creada)
        End Function

        ''' <summary>
        ''' Actualizar los datos o el estado activo/inactivo de una categoría.
        ''' </summary>
        <HttpPut("{id:int}")>
        <ProducesResponseType(GetType(CategoriaResponseDto), StatusCodes.Status200OK)>
        <ProducesResponseType(GetType(ErrorResponseDto), StatusCodes.Status400BadRequest)>
        <ProducesResponseType(GetType(ErrorResponseDto), StatusCodes.Status404NotFound)>
        <ProducesResponseType(GetType(ErrorResponseDto), StatusCodes.Status409Conflict)>
        Public Async Function Update(id As Integer, <FromBody> dto As CategoriaCreateDto) As Task(Of ActionResult(Of CategoriaResponseDto))
            Dim actualizada = Await _categoriaService.UpdateAsync(id, dto)
            Return Ok(actualizada)
        End Function
    End Class
End Namespace
