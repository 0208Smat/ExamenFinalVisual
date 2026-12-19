Imports System.Collections.Generic
Imports System.Threading.Tasks
Imports ExamenFinal.DTOs

Namespace Services
    Public Interface IEstadoService
        Function GetAllAsync() As Task(Of IEnumerable(Of EstadoResponseDto))
        Function GetByIdAsync(id As Integer) As Task(Of EstadoResponseDto)
        Function CreateAsync(dto As EstadoCreateDto) As Task(Of EstadoResponseDto)
    End Interface
End Namespace
