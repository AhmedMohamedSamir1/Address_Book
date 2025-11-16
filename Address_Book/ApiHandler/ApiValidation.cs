namespace Address_Book.ApiHandler
{
    public class ApiValidation : ApiResponse
    {
        public ApiValidation() : base(400, false, "ValidationErrors") { }
        public IEnumerable<string> Errors { get; set; }
    }
}
