namespace OnlineStore.API.Errors
{
    public class APIValidationErrorResponse : APIErrorRespose
    {
        public IEnumerable<string> Errors { get; set; } = new List<string>();
        public APIValidationErrorResponse() : base(400)
        {
        }
    }
}
