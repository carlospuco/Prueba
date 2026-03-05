namespace ProductService.Models.Common;

public class ApiResponse<T>
{
    public bool         Success    { get; set; }
    public string       Message    { get; set; } = string.Empty;
    public T?           Data       { get; set; }
    public List<string> Errors     { get; set; } = new();
    public int          StatusCode { get; set; }

    public static ApiResponse<T> Ok(T data, string message = "Operation successful") =>
        new() { Success = true, Message = message, Data = data, StatusCode = 200 };

    public static ApiResponse<T> Created(T data, string message = "Resource created successfully.") =>
        new() { Success = true, Message = message, Data = data, StatusCode = 201 };

    public static ApiResponse<T> NotFound(string message = "Resource not found.") =>
        new() { Success = false, Message = message, StatusCode = 404 };

    public static ApiResponse<T> BadRequest(string message, List<string>? errors = null) =>
        new() { Success = false, Message = message, Errors = errors ?? new(), StatusCode = 400 };

    public static ApiResponse<T> InternalError(string message = "An unexpected error occurred.") =>
        new() { Success = false, Message = message, StatusCode = 500 };
}
