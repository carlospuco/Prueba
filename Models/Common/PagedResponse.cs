namespace ProductService.Models.Common;

public class PagedResponse<T> : ApiResponse<T>
{
    public int TotalRecords { get; set; }
    public int PageNumber   { get; set; }
    public int PageSize     { get; set; }
    public int TotalPages   => PageSize > 0 ? (int)Math.Ceiling((double)TotalRecords / PageSize) : 0;

    public static PagedResponse<T> Ok(
        T   data,
        int totalRecords,
        int pageNumber,
        int pageSize,
        string message = "Operation successful.") =>
        new()
        {
            Success      = true,
            Message      = message,
            Data         = data,
            StatusCode   = 200,
            TotalRecords = totalRecords,
            PageNumber   = pageNumber,
            PageSize     = pageSize
        };
}
