namespace HighAgent.Application.DTOs
{
    public class ChatRequestDto
    {
        public string? ConversationId { get; set; }
        public string Message { get; set; } = default!;
    }
}
