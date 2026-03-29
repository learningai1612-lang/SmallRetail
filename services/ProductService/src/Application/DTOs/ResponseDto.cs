namespace ProductService.API.Application.DTOs;

/// <summary>
/// DTO for API error responses
/// </summary>
public class ErrorResponse
{
    public string Message { get; set; } = null!;
    public string? Code { get; set; }
    public Dictionary<string, string[]>? Errors { get; set; }
    public string? TraceId { get; set; }
    public DateTime Timestamp { get; set; }
}

/// <summary>
/// DTO for generic API responses
/// </summary>
public class ApiResponse<T>
{
    public bool Success { get; set; }
    public T? Data { get; set; }
    public string? Message { get; set; }
    public ErrorResponse? Error { get; set; }
}
