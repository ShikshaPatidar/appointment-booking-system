using System.Net;
using System.Text.Json;
using AppointmentBookingSystem.API.Models;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace AppointmentBookingSystem.API.Startup.Middlewares;

public class GlobalExceptionMiddleware(
    RequestDelegate next,
    ILogger<GlobalExceptionMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next.Invoke(context);
        }
        catch (Exception ex)
        {
            
            logger.LogError(ex, "Unhandled exception occurred");

            await HandleExceptionAsync(context, ex);

        }
    }

    private static Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        var response = new ApiErrorResponse();
        var statusCode = HttpStatusCode.InternalServerError;


        switch (exception)
        {
            // EF Core update errors (constraints, FK, unique index)
            case DbUpdateException dbEx when dbEx.InnerException is SqliteException sqliteEx:
                (statusCode, response) = HandleSqliteException(sqliteEx);
                break;

            // Fallback
            default:
                response = new ApiErrorResponse
                {
                    StatusCode = (int)statusCode,
                    Message = "An unexpected error occurred."
                };
                break;
        }

        context.Response.ContentType = "application/json";
        context.Response.StatusCode = (int)statusCode;

        return context.Response.WriteAsync(
            JsonSerializer.Serialize(response));

    }


    private static (HttpStatusCode, ApiErrorResponse) HandleSqliteException(
        SqliteException sqliteEx)
    {
        // SQLite Error Code 19 = constraint violation
        if (sqliteEx.SqliteErrorCode == 19)
        {
            return (
                HttpStatusCode.Conflict,
                new ApiErrorResponse
                {
                    StatusCode = 409,
                    Message = "Operation violates a database constraint.",
                    Detail = sqliteEx.Message
                }
            );
        }

        return (
            HttpStatusCode.InternalServerError,
            new ApiErrorResponse
            {
                StatusCode = 500,
                Message = "Database error occurred."
            }
        );
    }

}