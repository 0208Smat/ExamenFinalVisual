Imports System.Collections.Generic
Imports System.Threading.Tasks
Imports ExamenFinal.Models

Namespace Repositories
    Public Interface IReclamoRepository
        Function GetAllWithRelationsAsync() As Task(Of IEnumerable(Of Reclamo))
        Function GetByIdWithRelationsAsync(id As Integer) As Task(Of Reclamo)
        Function GetByIdAsync(id As Integer) As Task(Of Reclamo)
        Function GetNextCorrelativoAsync() As Task(Of Integer)
        Function ExistsNumeroReclamoAsync(numeroReclamo As String) As Task(Of Boolean)
        Function AddAsync(reclamo As Reclamo) As Task(Of Reclamo)
        Function UpdateAsync(reclamo As Reclamo) As Task(Of Reclamo)
    End Interface
End Namespace
