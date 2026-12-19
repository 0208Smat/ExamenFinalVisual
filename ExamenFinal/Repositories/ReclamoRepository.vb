Imports System.Collections.Generic
Imports System.Linq
Imports System.Threading.Tasks
Imports Microsoft.EntityFrameworkCore
Imports ExamenFinal.Data
Imports ExamenFinal.Models

Namespace Repositories
    Public Class ReclamoRepository
        Implements IReclamoRepository

        Private ReadOnly _context As ReclamosDbContext

        Public Sub New(context As ReclamosDbContext)
            _context = context
        End Sub

        Public Async Function GetAllWithRelationsAsync() As Task(Of IEnumerable(Of Reclamo)) Implements IReclamoRepository.GetAllWithRelationsAsync
            Return Await _context.Reclamos _
                .Include(Function(r) r.Categoria) _
                .Include(Function(r) r.Estado) _
                .AsNoTracking() _
                .OrderByDescending(Function(r) r.ReclamoID) _
                .ToListAsync()
        End Function

        Public Async Function GetByIdWithRelationsAsync(id As Integer) As Task(Of Reclamo) Implements IReclamoRepository.GetByIdWithRelationsAsync
            Return Await _context.Reclamos _
                .Include(Function(r) r.Categoria) _
                .Include(Function(r) r.Estado) _
                .AsNoTracking() _
                .FirstOrDefaultAsync(Function(r) r.ReclamoID = id)
        End Function

        Public Async Function GetByIdAsync(id As Integer) As Task(Of Reclamo) Implements IReclamoRepository.GetByIdAsync
            Return Await _context.Reclamos _
                .FirstOrDefaultAsync(Function(r) r.ReclamoID = id)
        End Function

        Public Async Function GetNextCorrelativoAsync() As Task(Of Integer) Implements IReclamoRepository.GetNextCorrelativoAsync
            Dim ultimoId = Await _context.Reclamos _
                .Select(Function(r) CType(r.ReclamoID, Integer?)) _
                .MaxAsync()
            Return If(ultimoId.HasValue, ultimoId.Value + 1, 1)
        End Function

        Public Async Function ExistsNumeroReclamoAsync(numeroReclamo As String) As Task(Of Boolean) Implements IReclamoRepository.ExistsNumeroReclamoAsync
            Return Await _context.Reclamos.AnyAsync(Function(r) r.NumeroReclamo = numeroReclamo)
        End Function

        Public Async Function AddAsync(reclamo As Reclamo) As Task(Of Reclamo) Implements IReclamoRepository.AddAsync
            Await _context.Reclamos.AddAsync(reclamo)
            Await _context.SaveChangesAsync()
            Return Await GetByIdWithRelationsAsync(reclamo.ReclamoID)
        End Function

        Public Async Function UpdateAsync(reclamo As Reclamo) As Task(Of Reclamo) Implements IReclamoRepository.UpdateAsync
            _context.Reclamos.Update(reclamo)
            Await _context.SaveChangesAsync()
            Return Await GetByIdWithRelationsAsync(reclamo.ReclamoID)
        End Function
    End Class
End Namespace
