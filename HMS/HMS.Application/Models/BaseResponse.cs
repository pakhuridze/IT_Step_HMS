namespace HMS.Application.Models;

public class BaseResponse<T>
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public T? Data { get; set; }

    // წარმატებული პასუხისთვის
    public static BaseResponse<T> SuccessResponse(T data, string message = "Success")
    {
        return new BaseResponse<T> { Success = true, Message = message, Data = data };
    }

    // შეცდომის პასუხისთვის
    public static BaseResponse<T> FailureResponse(string message)
    {
        return new BaseResponse<T> { Success = false, Message = message, Data = default };
    }
}