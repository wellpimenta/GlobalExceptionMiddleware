
using System.Net;
using System.Text.Json;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using System;
using System.Threading.Tasks;

namespace GlobalExceptionMiddleware.Middleware
{
    public class GlobalExceptionHandleMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<GlobalExceptionHandleMiddleware> _logger;

        public GlobalExceptionHandleMiddleware(RequestDelegate next, ILogger<GlobalExceptionHandleMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro não tratado.");
                await HandleExceptionAsync(context, ex);
            }
        }

        private Task HandleExceptionAsync(HttpContext context, Exception exception)
        {
            context.Response.ContentType = "application/json";
            context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;

            string message = "Ocorreu um erro inesperado.";

            if (exception is UnauthorizedAccessException)
            {
                context.Response.StatusCode = (int)HttpStatusCode.Unauthorized;
                message = "Acesso não autorizado.";
            }

            if(exception is ArgumentException)
            {
                context.Response.StatusCode = (int)HttpStatusCode.BadRequest;
                message = "Requisição inválida.";
            }

            if(exception is KeyNotFoundException)
            {
                context.Response.StatusCode = (int)HttpStatusCode.NotFound;
                message = "Contato não encontrado.";
            }

            if(exception is InvalidOperationException)
            {
                context.Response.StatusCode = (int)HttpStatusCode.Conflict;
                message = "Conflito na operação.";
            }

            if(exception is NotImplementedException)
            {
                context.Response.StatusCode = (int)HttpStatusCode.NotImplemented;
                message = "Funcionalidade não implementada.";
            }

            if(exception is TimeoutException)
            {
                context.Response.StatusCode = (int)HttpStatusCode.RequestTimeout;
                message = "Tempo de requisição esgotado.";
            }

            // Adiciona mais tipos de exceções conforme necessário

            var response = new
            {
                context.Response.StatusCode,
                Message = message,
                Detailed = exception.Message
            };

            return context.Response.WriteAsync(JsonSerializer.Serialize(response));
        }
    }
}
