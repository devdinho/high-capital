namespace HighAgent.Application.DTOs
{
    public class ChatResponseDto
    {
        public string ConversationId { get; set; } = default!;
        public string Reply { get; set; } = default!;
        public bool HandoffRequired { get; set; } = false;
    }
}
