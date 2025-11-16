namespace Address_Book.ApiHandler
{
    public class ApiResponse
    {
        public int Status { get; set; }
        public string? Message { get; set; }
        public bool? Success { get; set; }
        public ApiResponse(int status, bool? success = null, string? message = null)
        {
            Success = success;
            Status = status;
            Message = message ?? GetDefaultMessage(status);
        }
        private string? GetDefaultMessage(int status)
        {
            return status switch
            {
                400 => "A bad request, you have made",
                401 => "You are not Authorized",
                404 => "Resource Not found",
                500 => "Internal Server Error",
                _ => null
            };
        }
    }

    public class ApiResponse<T> : ApiResponse
    {
        public T? Data { get; set; }
        public ApiResponse(int status, T? data = default, bool? success = null, string? message = null)
            : base(status, success, message)
        {
            Data = data;
        }
    }

}
