Imports System.Collections.Generic
Imports System.Linq
Imports System.Threading.Tasks
Imports ExamenFinal.DTOs
Imports ExamenFinal.Exceptions
Imports ExamenFinal.Models
Imports ExamenFinal.Repositories

Namespace Services
    Public Class CategoriaService
        Implements ICategoriaService

        Private ReadOnly _categoriaRepo As ICategoriaRepository

        Public Sub New(categoriaRepo As ICategoriaRepository)
            _categoriaRepo = categoriaRepo
        End Sub

        Public Async Function GetActivasAsync() As Task(Of IEnumerable(Of CategoriaResponseDto)) Implements ICategoriaService.GetActivasAsync
            Dim categorias = Await _categoriaRepo.GetActivasAsync()
            Return categorias.Select(AddressOf MapToDto).ToList()
        End Function

        Public Async Function GetByIdAsync(id As Integer) As Task(Of CategoriaResponseDto) Implements ICategoriaService.GetByIdAsync
            Dim categoria = Await _categoriaRepo.GetByIdAsync(id)
            If categoria Is Nothing Then
                Throw New NotFoundException($"No se encontró la categoría con ID {id}.")
            End If
            Return MapToDto(categoria)
        End Function

        Public Async Function CreateAsync(dto As CategoriaCreateDto) As Task(Of CategoriaResponseDto) Implements ICategoriaService.CreateAsync
            Dim nombreLimpio = dto.Nombre.Trim()
            If Await _categoriaRepo.ExistsByNombreAsync(nombreLimpio) Then
                Throw New BusinessRuleException($"Ya existe una categoría registrada con el nombre '{nombreLimpio}'.")
            End If

            Dim nueva = New CategoriaReclamo With {
                .Nombre = nombreLimpio,
                .Descripcion = dto.Descripcion?.Trim(),
                .Estado = dto.Estado
            }
            Dim creada = Await _categoriaRepo.AddAsync(nueva)
            Return MapToDto(creada)
        End Function

        Public Async Function UpdateAsync(id As Integer, dto As CategoriaCreateDto) As Task(Of CategoriaResponseDto) Implements ICategoriaService.UpdateAsync
            Dim existente = Await _categoriaRepo.GetByIdAsync(id)
            If existente Is Nothing Then
                Throw New NotFoundException($"No se encontró la categoría con ID {id}.")
            End If

            Dim nombreLimpio = dto.Nombre.Trim()
            If Await _categoriaRepo.ExistsByNombreAsync(nombreLimpio, id) Then
                Throw New BusinessRuleException($"Ya existe otra categoría con el nombre '{nombreLimpio}'.")
            End If

            existente.Nombre = nombreLimpio
            existente.Descripcion = dto.Descripcion?.Trim()
            existente.Estado = dto.Estado

            Dim actualizada = Await _categoriaRepo.UpdateAsync(existente)
            Return MapToDto(actualizada)
        End Function

        Private Shared Function MapToDto(c As CategoriaReclamo) As CategoriaResponseDto
            Return New CategoriaResponseDto With {
                .CategoriaID = c.CategoriaID,
                .Nombre = c.Nombre,
                .Descripcion = c.Descripcion,
                .Estado = c.Estado
            }
        End Function
    End Class
End Namespace
