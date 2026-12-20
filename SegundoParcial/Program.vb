Imports System
Imports System.IO
Imports System.Linq
Imports System.Reflection
Imports Microsoft.AspNetCore.Builder
Imports Microsoft.AspNetCore.Http
Imports Microsoft.AspNetCore.Mvc
Imports Microsoft.EntityFrameworkCore
Imports Microsoft.Extensions.Configuration
Imports Microsoft.Extensions.DependencyInjection
Imports Microsoft.Extensions.Hosting
Imports Microsoft.OpenApi.Models
Imports ExamenFinal.Data
Imports ExamenFinal.DTOs
Imports ExamenFinal.Middleware
Imports ExamenFinal.Repositories
Imports ExamenFinal.Services

Module Program
    Sub Main(args As String())
        Dim builder = WebApplication.CreateBuilder(args)

        builder.Services.AddCors(
            Sub(options)
                options.AddPolicy("AllowAll",
                    Sub(policy)
                        policy.AllowAnyOrigin() _
                              .AllowAnyMethod() _
                              .AllowAnyHeader()
                    End Sub)
            End Sub)

        builder.Services.AddControllers() _
            .ConfigureApiBehaviorOptions(
                Sub(options)
                    options.InvalidModelStateResponseFactory =
                        Function(context)
                            Dim errores = context.ModelState _
                                .Where(Function(e) e.Value.Errors.Count > 0) _
                                .ToDictionary(
                                    Function(kvp) kvp.Key,
                                    Function(kvp) kvp.Value.Errors.Select(Function(err) err.ErrorMessage).ToArray())

                            Dim respuesta = New ErrorResponseDto With {
                                .StatusCode = StatusCodes.Status400BadRequest,
                                .Mensaje = "Error de validación en los datos enviados.",
                                .Detalle = "Verifique los campos obligatorios y las restricciones de formato.",
                                .FechaUtc = DateTime.UtcNow,
                                .Errores = errores
                            }

                            Return New BadRequestObjectResult(respuesta)
                        End Function
                End Sub)

        builder.Services.AddEndpointsApiExplorer()
        builder.Services.AddSwaggerGen(
            Sub(options)
                options.SwaggerDoc("v1", New OpenApiInfo With {
                    .Title = "ExamenFinal - API REST de Gestión de Reclamos",
                    .Version = "v1",
                    .Description = "API REST en Visual Basic .NET 8, Entity Framework Core 8 y SQL Server para registrar y administrar reclamos, categorías y estados."
                })

                Dim xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml"
                Dim xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile)
                If File.Exists(xmlPath) Then
                    options.IncludeXmlComments(xmlPath)
                End If
            End Sub)

        builder.Services.AddDbContext(Of ReclamosDbContext)(
            Sub(options)
                options.UseSqlServer(builder.Configuration.GetConnectionString("ReclamosDB"))
            End Sub)

        ' Inyección de Dependencias: Repositorios y Servicios
        builder.Services.AddScoped(Of ICategoriaRepository, CategoriaRepository)()
        builder.Services.AddScoped(Of IEstadoRepository, EstadoRepository)()
        builder.Services.AddScoped(Of IReclamoRepository, ReclamoRepository)()

        builder.Services.AddScoped(Of ICategoriaService, CategoriaService)()
        builder.Services.AddScoped(Of IEstadoService, EstadoService)()
        builder.Services.AddScoped(Of IReclamoService, ReclamoService)()

        Dim app = builder.Build()

        ' Middleware centralizado para el manejo global de excepciones
        app.UseMiddleware(Of ExceptionHandlingMiddleware)()

        app.UseSwagger()
        app.UseSwaggerUI(
            Sub(c)
                c.SwaggerEndpoint("/swagger/v1/swagger.json", "ExamenFinal API v1")
                c.RoutePrefix = "swagger"
            End Sub)

        app.UseCors("AllowAll")
        app.UseHttpsRedirection()

        ' Redirección automática desde la raíz hacia Swagger UI
        app.MapGet("/", Function() Results.Redirect("/swagger/index.html")).ExcludeFromDescription()

        app.MapControllers()

        app.Run()
    End Sub
End Module
