namespace HighAgent.Domain.Models
{
    public class Slot
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string ConversationId { get; set; } = default!;
        public string Name { get; set; } = default!;
        public string? Value { get; set; }
        public DateTime? FilledAt { get; set; }
    }
}
