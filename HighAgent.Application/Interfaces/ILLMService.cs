namespace HighAgent.Application.Interfaces
{
    public interface ILLMService
    {
        Task<LLMResponse> RequestAsync(string systemPrompt, IEnumerable<string> contextMessages, string userMessage);
    }

    public class LLMResponse
    {
        public string Content { get; set; } = string.Empty;
        public FunctionCall? FunctionCall { get; set; }
    }

    public class FunctionCall
    {
        public string Name { get; set; } = string.Empty;
        public string ArgumentsJson { get; set; } = string.Empty;
    }
}
