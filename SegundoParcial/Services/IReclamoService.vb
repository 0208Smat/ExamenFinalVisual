Imports System.Collections.Generic
Imports System.Threading.Tasks
Imports ExamenFinal.DTOs

Namespace Services
    Public Interface IReclamoService
        Function GetAllAsync() As Task(Of IEnumerable(Of ReclamoResponseDto))
        Function GetByIdAsync(id As Integer) As Task(Of ReclamoResponseDto)
        Function CreateAsync(dto As ReclamoCreateDto) As Task(Of ReclamoResponseDto)
        Function UpdateEstadoAsync(id As Integer, dto As ReclamoEstadoUpdateDto) As Task(Of ReclamoResponseDto)
    End Interface
End Namespace
