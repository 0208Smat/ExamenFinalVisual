Imports System.Collections.Generic
Imports System.Threading.Tasks
Imports ExamenFinal.DTOs

Namespace Services
    Public Interface ICategoriaService
        Function GetActivasAsync() As Task(Of IEnumerable(Of CategoriaResponseDto))
        Function GetByIdAsync(id As Integer) As Task(Of CategoriaResponseDto)
        Function CreateAsync(dto As CategoriaCreateDto) As Task(Of CategoriaResponseDto)
        Function UpdateAsync(id As Integer, dto As CategoriaCreateDto) As Task(Of CategoriaResponseDto)
    End Interface
End Namespace
