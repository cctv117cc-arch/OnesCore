using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace OnesShotSqid.Exceptions;

public class InvalidSqidException : Exception
{
    public InvalidSqidException(string message) : base(message)
    {
    }
}

public sealed class SqidExceptionHandler : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        if (exception is not InvalidSqidException) return false;

        httpContext.Response.StatusCode = StatusCodes.Status404NotFound;
        return true;       
    }
}

