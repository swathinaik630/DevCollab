namespace DevCollab.API.Models;

public class ErrorResponse
{
    public bool Success { get; set; } = false;

    public string Message { get; set; } = string.Empty;

    public string? Details { get; set; }

    public ErrorResponse(string message, string? details = null)
    {
        Message = message;
        Details = details;
    }
}