using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace eMuhasebeServer.WebAPI.Middlewares
{
    public class ValidationExceptionHandler : IExceptionHandler
    {
        public async ValueTask<bool> TryHandleAsync(
            HttpContext httpContext,
            Exception exception,
            CancellationToken cancellationToken)
        {
            if (exception is not FluentValidation.ValidationException validationException)
                return false;

            var errors = validationException.Errors
                .GroupBy(e => e.PropertyName)
                .ToDictionary(
                    g => g.Key,
                    g => g.Select(e => e.ErrorMessage).ToArray());

            httpContext.Response.StatusCode = 400;

            var problem = new ProblemDetails
            {
                Status = 400,
                Title = "Validasyon Hatası",
                Detail = "Girdiğiniz verilerde doğrulama hataları mevcut.",
                Extensions = { { "errors", errors } }
            };

            await httpContext.Response.WriteAsJsonAsync(problem, cancellationToken);
            return true;
        }
    }

}
