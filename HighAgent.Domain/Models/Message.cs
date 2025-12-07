namespace HighAgent.Domain.Models
{
    public class Message
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string ConversationId { get; set; } = default!;
        public string Role { get; set; } = default!; // user | agent | system
        public string Content { get; set; } = default!;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
