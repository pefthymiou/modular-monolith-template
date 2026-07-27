using BuildingBlocks.Domain;
using Microsoft.AspNetCore.Http;

namespace BuildingBlocks.Infrastructure.Results;

public static class ResultExtensions
{
    public static IResult ToProblem(this Result result)
    {
        if (result.IsSuccess)
        {
            throw new InvalidOperationException("Cannot convert a successful result to a problem response.");
        }

        return result.Error.Type switch
        {
            ErrorType.Validation => Microsoft.AspNetCore.Http.Results.ValidationProblem(
                new Dictionary<string, string[]> { [result.Error.Code] = [result.Error.Message] }),
            ErrorType.NotFound => Microsoft.AspNetCore.Http.Results.Problem(
                title: result.Error.Code, detail: result.Error.Message, statusCode: StatusCodes.Status404NotFound),
            ErrorType.Conflict => Microsoft.AspNetCore.Http.Results.Problem(
                title: result.Error.Code, detail: result.Error.Message, statusCode: StatusCodes.Status409Conflict),
            _ => Microsoft.AspNetCore.Http.Results.Problem(
                title: result.Error.Code, detail: result.Error.Message, statusCode: StatusCodes.Status400BadRequest),
        };
    }
}
