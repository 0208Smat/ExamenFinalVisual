Imports System
Imports System.Collections.Generic
Imports System.Linq
Imports System.Threading.Tasks
Imports ExamenFinal.DTOs
Imports ExamenFinal.Exceptions
Imports ExamenFinal.Models
Imports ExamenFinal.Repositories

Namespace Services
    Public Class ReclamoService
        Implements IReclamoService

        Private ReadOnly _reclamoRepo As IReclamoRepository
        Private ReadOnly _categoriaRepo As ICategoriaRepository
        Private ReadOnly _estadoRepo As IEstadoRepository

        Public Sub New(
            reclamoRepo As IReclamoRepository,
            categoriaRepo As ICategoriaRepository,
            estadoRepo As IEstadoRepository)

            _reclamoRepo = reclamoRepo
            _categoriaRepo = categoriaRepo
            _estadoRepo = estadoRepo
        End Sub

        Public Async Function GetAllAsync() As Task(Of IEnumerable(Of ReclamoResponseDto)) Implements IReclamoService.GetAllAsync
            Dim reclamos = Await _reclamoRepo.GetAllWithRelationsAsync()
            Return reclamos.Select(AddressOf MapToDto).ToList()
        End Function

        Public Async Function GetByIdAsync(id As Integer) As Task(Of ReclamoResponseDto) Implements IReclamoService.GetByIdAsync
            Dim reclamo = Await _reclamoRepo.GetByIdWithRelationsAsync(id)
            If reclamo Is Nothing Then
                Throw New NotFoundException($"No se encontró el reclamo con ID {id}.")
            End If
            Return MapToDto(reclamo)
        End Function

        Public Async Function CreateAsync(dto As ReclamoCreateDto) As Task(Of ReclamoResponseDto) Implements IReclamoService.CreateAsync
            ' Regla: Validar que los campos obligatorios no contengan únicamente espacios en blanco
            If String.IsNullOrWhiteSpace(dto.NombreSolicitante) OrElse
               String.IsNullOrWhiteSpace(dto.Documento) OrElse
               String.IsNullOrWhiteSpace(dto.Asunto) OrElse
               String.IsNullOrWhiteSpace(dto.Descripcion) Then
                Throw New ArgumentException("Todos los campos del reclamo son obligatorios y no pueden estar vacíos.")
            End If

            ' Regla: Verificar que la categoría exista y esté activa (409 Conflict por regla de negocio)
            Dim categoria = Await _categoriaRepo.GetByIdAsync(dto.CategoriaID.Value)
            If categoria Is Nothing Then
                Throw New BusinessRuleException($"La categoría con ID {dto.CategoriaID.Value} no existe.")
            End If
            If Not categoria.Estado Then
                Throw New BusinessRuleException($"La categoría '{categoria.Nombre}' se encuentra inactiva y no admite nuevos reclamos.")
            End If

            ' Regla: Asignar automáticamente el estado inicial 'Pendiente'
            Dim estadoPendiente = Await _estadoRepo.GetByDescripcionAsync("Pendiente")
            If estadoPendiente Is Nothing Then
                Throw New BusinessRuleException("No se encontró el estado inicial 'Pendiente' configurado en la base de datos.")
            End If

            ' Regla: Generar automáticamente el número único de reclamo (ej. REC-2026-0003)
            Dim numeroGenerado = Await GenerarNumeroReclamoUnicoAsync()

            Dim nuevoReclamo = New Reclamo With {
                .NumeroReclamo = numeroGenerado,
                .NombreSolicitante = dto.NombreSolicitante.Trim(),
                .Documento = dto.Documento.Trim(),
                .Asunto = dto.Asunto.Trim(),
                .CategoriaID = categoria.CategoriaID,
                .Descripcion = dto.Descripcion.Trim(),
                .EstadoID = estadoPendiente.EstadoID,
                .FechaRegistro = DateTime.Now
            }

            Dim creado = Await _reclamoRepo.AddAsync(nuevoReclamo)
            Return MapToDto(creado)
        End Function

        Public Async Function UpdateEstadoAsync(id As Integer, dto As ReclamoEstadoUpdateDto) As Task(Of ReclamoResponseDto) Implements IReclamoService.UpdateEstadoAsync
            Dim reclamo = Await _reclamoRepo.GetByIdAsync(id)
            If reclamo Is Nothing Then
                Throw New NotFoundException($"No se encontró el reclamo con ID {id}.")
            End If

            Dim nuevoEstado = Await _estadoRepo.GetByIdAsync(dto.EstadoID.Value)
            If nuevoEstado Is Nothing Then
                Throw New BusinessRuleException($"El estado con ID {dto.EstadoID.Value} no existe.")
            End If

            reclamo.EstadoID = nuevoEstado.EstadoID
            Dim actualizado = Await _reclamoRepo.UpdateAsync(reclamo)
            Return MapToDto(actualizado)
        End Function

        Private Async Function GenerarNumeroReclamoUnicoAsync() As Task(Of String)
            Dim correlativo = Await _reclamoRepo.GetNextCorrelativoAsync()
            Dim anho = DateTime.Now.Year
            Dim candidato = $"REC-{anho}-{correlativo:D4}"

            While Await _reclamoRepo.ExistsNumeroReclamoAsync(candidato)
                correlativo += 1
                candidato = $"REC-{anho}-{correlativo:D4}"
            End While

            Return candidato
        End Function

        Private Shared Function MapToDto(r As Reclamo) As ReclamoResponseDto
            Return New ReclamoResponseDto With {
                .ReclamoID = r.ReclamoID,
                .NumeroReclamo = r.NumeroReclamo,
                .NombreSolicitante = r.NombreSolicitante,
                .Documento = r.Documento,
                .Asunto = r.Asunto,
                .CategoriaID = r.CategoriaID,
                .NombreCategoria = If(r.Categoria IsNot Nothing, r.Categoria.Nombre, String.Empty),
                .Descripcion = r.Descripcion,
                .EstadoID = r.EstadoID,
                .NombreEstado = If(r.Estado IsNot Nothing, r.Estado.Descripcion, String.Empty),
                .FechaRegistro = r.FechaRegistro
            }
        End Function
    End Class
End Namespace
