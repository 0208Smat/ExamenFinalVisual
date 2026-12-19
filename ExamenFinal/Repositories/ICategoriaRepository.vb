Imports System.Collections.Generic
Imports System.Threading.Tasks
Imports ExamenFinal.Models

Namespace Repositories
    Public Interface ICategoriaRepository
        Function GetActivasAsync() As Task(Of IEnumerable(Of CategoriaReclamo))
        Function GetByIdAsync(id As Integer) As Task(Of CategoriaReclamo)
        Function ExistsByNombreAsync(nombre As String, Optional excludeId As Integer? = Nothing) As Task(Of Boolean)
        Function AddAsync(categoria As CategoriaReclamo) As Task(Of CategoriaReclamo)
        Function UpdateAsync(categoria As CategoriaReclamo) As Task(Of CategoriaReclamo)
    End Interface
End Namespace
