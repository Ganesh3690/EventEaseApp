namespace EventEase.Models
{
    public class User
    {
        public string? Name { get; set; }
        public string? Email { get; set; }
        public List<int> RegisteredEventIds { get; set; } = new();
    }
}