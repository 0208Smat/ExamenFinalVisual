Imports System.Collections.Generic
Imports System.Linq
Imports System.Threading.Tasks
Imports ExamenFinal.DTOs
Imports ExamenFinal.Exceptions
Imports ExamenFinal.Models
Imports ExamenFinal.Repositories

Namespace Services
    Public Class EstadoService
        Implements IEstadoService

        Private ReadOnly _estadoRepo As IEstadoRepository

        Public Sub New(estadoRepo As IEstadoRepository)
            _estadoRepo = estadoRepo
        End Sub

        Public Async Function GetAllAsync() As Task(Of IEnumerable(Of EstadoResponseDto)) Implements IEstadoService.GetAllAsync
            Dim estados = Await _estadoRepo.GetAllAsync()
            Return estados.Select(AddressOf MapToDto).ToList()
        End Function

        Public Async Function GetByIdAsync(id As Integer) As Task(Of EstadoResponseDto) Implements IEstadoService.GetByIdAsync
            Dim estado = Await _estadoRepo.GetByIdAsync(id)
            If estado Is Nothing Then
                Throw New NotFoundException($"No se encontró el estado con ID {id}.")
            End If
            Return MapToDto(estado)
        End Function

        Public Async Function CreateAsync(dto As EstadoCreateDto) As Task(Of EstadoResponseDto) Implements IEstadoService.CreateAsync
            Dim descLimpia = dto.Descripcion.Trim()
            Dim existente = Await _estadoRepo.GetByDescripcionAsync(descLimpia)
            If existente IsNot Nothing Then
                Throw New BusinessRuleException($"Ya existe un estado registrado con la descripción '{descLimpia}'.")
            End If

            Dim nuevo = New EstadoReclamo With {
                .Descripcion = descLimpia
            }
            Dim creado = Await _estadoRepo.AddAsync(nuevo)
            Return MapToDto(creado)
        End Function

        Private Shared Function MapToDto(e As EstadoReclamo) As EstadoResponseDto
            Return New EstadoResponseDto With {
                .EstadoID = e.EstadoID,
                .Descripcion = e.Descripcion
            }
        End Function
    End Class
End Namespace
