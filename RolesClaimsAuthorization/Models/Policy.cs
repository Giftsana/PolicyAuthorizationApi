namespace PolicyAuthorizationApi.Models
{
    public class Policy
    {
        public int Id { get; set; }
        public string PolicyNumber { get; set; } = string.Empty;
        public string ClientName { get; set; } = string.Empty;
        public decimal Premium { get; set; }
    }
}
