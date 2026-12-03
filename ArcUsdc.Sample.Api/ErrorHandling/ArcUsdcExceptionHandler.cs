using ArcUsdc.Exceptions;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace ArcUsdc.Sample.Api.ErrorHandling;

public sealed class ArcUsdcExceptionHandler(
    IProblemDetailsService problemDetailsService,
    ILogger<ArcUsdcExceptionHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        var problem = CreateProblemDetails(exception);

        if (problem is null)
        {
            // Not one of ours: let ASP.NET Core return a generic 500
            return false;
        }

        logger.LogWarning("Request failed with {Status}: {Message}", problem.Status, exception.Message);

        httpContext.Response.StatusCode = problem.Status!.Value;

        return await problemDetailsService.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = httpContext,
            ProblemDetails = problem,
            Exception = exception
        });
    }

    private static ProblemDetails? CreateProblemDetails(Exception exception)
    {
        if (exception is InsufficientBalanceException insufficient)
        {
            var problem = Create(StatusCodes.Status422UnprocessableEntity, "Insufficient balance", exception.Message);
            problem.Extensions["missing"] = insufficient.Missing;
            problem.Extensions["available"] = insufficient.Available;
            return problem;
        }

        if (exception is TransactionFailedException failed)
        {
            var problem = Create(StatusCodes.Status422UnprocessableEntity, "Transaction failed", exception.Message);
            problem.Extensions["transactionHash"] = failed.TransactionHash;
            return problem;
        }

        if (exception is ArcNetworkException)
        {
            return Create(StatusCodes.Status502BadGateway, "Arc network unavailable", exception.Message);
        }

        if (exception is ArcUsdcException)
        {
            return Create(StatusCodes.Status422UnprocessableEntity, "Transfer rejected", exception.Message);
        }

        if (exception is ArgumentException)
        {
            return Create(StatusCodes.Status400BadRequest, "Invalid request", exception.Message);
        }

        return null;
    }

    private static ProblemDetails Create(int status, string title, string detail) => new()
    {
        Status = status,
        Title = title,
        Detail = detail
    };
}