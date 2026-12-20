Imports System.Collections.Generic
Imports System.Linq
Imports System.Threading.Tasks
Imports Microsoft.EntityFrameworkCore
Imports ExamenFinal.Data
Imports ExamenFinal.Models

Namespace Repositories
    Public Class EstadoRepository
        Implements IEstadoRepository

        Private ReadOnly _context As ReclamosDbContext

        Public Sub New(context As ReclamosDbContext)
            _context = context
        End Sub

        Public Async Function GetAllAsync() As Task(Of IEnumerable(Of EstadoReclamo)) Implements IEstadoRepository.GetAllAsync
            Return Await _context.EstadosReclamos _
                .AsNoTracking() _
                .OrderBy(Function(e) e.EstadoID) _
                .ToListAsync()
        End Function

        Public Async Function GetByIdAsync(id As Integer) As Task(Of EstadoReclamo) Implements IEstadoRepository.GetByIdAsync
            Return Await _context.EstadosReclamos _
                .FirstOrDefaultAsync(Function(e) e.EstadoID = id)
        End Function

        Public Async Function GetByDescripcionAsync(descripcion As String) As Task(Of EstadoReclamo) Implements IEstadoRepository.GetByDescripcionAsync
            Dim descNorm = descripcion.Trim().ToLower()
            Return Await _context.EstadosReclamos _
                .AsNoTracking() _
                .FirstOrDefaultAsync(Function(e) e.Descripcion.ToLower() = descNorm)
        End Function

        Public Async Function AddAsync(estado As EstadoReclamo) As Task(Of EstadoReclamo) Implements IEstadoRepository.AddAsync
            Await _context.EstadosReclamos.AddAsync(estado)
            Await _context.SaveChangesAsync()
            Return estado
        End Function
    End Class
End Namespace
