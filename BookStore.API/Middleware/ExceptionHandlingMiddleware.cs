using System.Diagnostics;
using System.Net;
using BookStore.Core.Exceptions;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;

namespace BookStore.API.Middleware;

public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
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
        catch (Exception exception)
        {
            await HandleExceptionAsync(context, exception);
        }
    }

    private async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        var problemDetails = exception switch
        {
            NotFoundException => CreateProblemDetails(context, exception.Message, StatusCodes.Status404NotFound, "https://tools.ietf.org/html/rfc9110#section-15.5.5"),
            BookStore.Core.Exceptions.UnauthorizedException => CreateProblemDetails(context, exception.Message, StatusCodes.Status401Unauthorized, "https://tools.ietf.org/html/rfc9110#section-15.5.2"),
            ValidationException validationException => CreateValidationProblemDetails(context, validationException),
            _ => CreateProblemDetails(context, "Internal Server Error", StatusCodes.Status500InternalServerError, "https://tools.ietf.org/html/rfc9110#section-15.6.1")
        };

        if (problemDetails.Status == StatusCodes.Status500InternalServerError)
        {
            _logger.LogError(exception, "Unhandled exception");
        }
        else
        {
            _logger.LogWarning(exception, "Request failed with status {StatusCode}", problemDetails.Status);
        }

        context.Response.StatusCode = problemDetails.Status ?? (int)HttpStatusCode.InternalServerError;
        context.Response.ContentType = "application/json";

        await context.Response.WriteAsJsonAsync(problemDetails);
    }

    private static ProblemDetails CreateProblemDetails(HttpContext context, string title, int status, string type)
    {
        return new ProblemDetails
        {
            Type = type,
            Title = title,
            Status = status,
            Instance = context.Request.Path,
            Extensions =
            {
                ["traceId"] = Activity.Current?.Id
            }
        };
    }

    private static ValidationProblemDetails CreateValidationProblemDetails(HttpContext context, ValidationException exception)
    {
        var errors = exception.Errors
            .GroupBy(x => x.PropertyName)
            .ToDictionary(x => x.Key, x => x.Select(error => error.ErrorMessage).ToArray());

        return new ValidationProblemDetails(errors)
        {
            Type = "https://tools.ietf.org/html/rfc9110#section-15.5.1",
            Title = "Validation failed",
            Status = StatusCodes.Status400BadRequest,
            Instance = context.Request.Path,
            Extensions =
            {
                ["traceId"] = Activity.Current?.Id
            }
        };
    }
}
