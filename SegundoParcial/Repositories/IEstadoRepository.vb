Imports System.Collections.Generic
Imports System.Threading.Tasks
Imports ExamenFinal.Models

Namespace Repositories
    Public Interface IEstadoRepository
        Function GetAllAsync() As Task(Of IEnumerable(Of EstadoReclamo))
        Function GetByIdAsync(id As Integer) As Task(Of EstadoReclamo)
        Function GetByDescripcionAsync(descripcion As String) As Task(Of EstadoReclamo)
        Function AddAsync(estado As EstadoReclamo) As Task(Of EstadoReclamo)
    End Interface
End Namespace
