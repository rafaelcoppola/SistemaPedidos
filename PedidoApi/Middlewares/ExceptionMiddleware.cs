using Microsoft.AspNetCore.Mvc;

namespace PedidoApi.Middlewares;

public class ExceptionMiddleware
{
    private readonly RequestDelegate _next;

    public ExceptionMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try {
            await _next(context);
        }catch(Exception ex) {
            var statusCode = ex switch {
                ArgumentException => StatusCodes.Status400BadRequest,
                InvalidOperationException => StatusCodes.Status409Conflict,
                _ => StatusCodes.Status500InternalServerError
            };

            var problem = new ProblemDetails {
                Status = statusCode,
                Title = statusCode switch {
                    400 => "Requisição Inválida",
                    409 => "Conflito de Requisição",
                    _ => "Erro Interno do Servidor"
                },
                Detail = statusCode == 500 ? "Ocorreu um erro inesperado. Por favor, tente novamente mais tarde." : ex.Message,
                Instance = context.Request.Path
            };

            context.Response.StatusCode = statusCode;

            await context.Response.WriteAsJsonAsync(problem);
        }
    }
}
