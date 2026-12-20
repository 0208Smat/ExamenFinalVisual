Imports System.Collections.Generic
Imports System.Linq
Imports System.Threading.Tasks
Imports Microsoft.EntityFrameworkCore
Imports ExamenFinal.Data
Imports ExamenFinal.Models

Namespace Repositories
    Public Class CategoriaRepository
        Implements ICategoriaRepository

        Private ReadOnly _context As ReclamosDbContext

        Public Sub New(context As ReclamosDbContext)
            _context = context
        End Sub

        Public Async Function GetActivasAsync() As Task(Of IEnumerable(Of CategoriaReclamo)) Implements ICategoriaRepository.GetActivasAsync
            Return Await _context.CategoriasReclamos _
                .AsNoTracking() _
                .Where(Function(c) c.Estado = True) _
                .OrderBy(Function(c) c.CategoriaID) _
                .ToListAsync()
        End Function

        Public Async Function GetByIdAsync(id As Integer) As Task(Of CategoriaReclamo) Implements ICategoriaRepository.GetByIdAsync
            Return Await _context.CategoriasReclamos _
                .FirstOrDefaultAsync(Function(c) c.CategoriaID = id)
        End Function

        Public Async Function ExistsByNombreAsync(nombre As String, Optional excludeId As Integer? = Nothing) As Task(Of Boolean) Implements ICategoriaRepository.ExistsByNombreAsync
            Dim nombreNorm = nombre.Trim().ToLower()
            Dim query = _context.CategoriasReclamos.AsQueryable()
            If excludeId.HasValue Then
                query = query.Where(Function(c) c.CategoriaID <> excludeId.Value)
            End If
            Return Await query.AnyAsync(Function(c) c.Nombre.ToLower() = nombreNorm)
        End Function

        Public Async Function AddAsync(categoria As CategoriaReclamo) As Task(Of CategoriaReclamo) Implements ICategoriaRepository.AddAsync
            Await _context.CategoriasReclamos.AddAsync(categoria)
            Await _context.SaveChangesAsync()
            Return categoria
        End Function

        Public Async Function UpdateAsync(categoria As CategoriaReclamo) As Task(Of CategoriaReclamo) Implements ICategoriaRepository.UpdateAsync
            _context.CategoriasReclamos.Update(categoria)
            Await _context.SaveChangesAsync()
            Return categoria
        End Function
    End Class
End Namespace
