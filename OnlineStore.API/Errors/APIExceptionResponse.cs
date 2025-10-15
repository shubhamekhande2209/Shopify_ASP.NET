namespace OnlineStore.API.Errors
{
    public class APIExceptionResponse : APIErrorRespose
    {
        public string? Details { get; set; }

        public APIExceptionResponse(int statusCode, string? message = null,string? details=null) : base(statusCode, message)
        {
            Details = details;
        }
    }
}
