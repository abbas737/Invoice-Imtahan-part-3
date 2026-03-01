namespace ASP.NET_imtahan_Project.Common;

public class ApiResponse<T>
{
    public bool Success { get; set; } = true;

    public string Message { get; set; } = string.Empty;

    public T? Data { get; set; } 

    public static ApiResponse<T> SuccessResponse(
                                               T data,
                                               string message = "Opration executed successfully")
    {
        return new ApiResponse<T>
        {
            Success = true,
            Message = message,
            Data = data

        };
    }

    public static ApiResponse<T> FailResponse(string message = "Operation failed")
    {
        return new ApiResponse<T>
        {
            Success = false,
            Message = message,
            Data = default
        };
    }
}
