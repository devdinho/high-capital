using HighAgent.Application.Interfaces;

namespace HighAgent.Infrastructure.Services
{
    public class OpenAiLLMService : ILLMService
    {
        private readonly ILogger<OpenAiLLMService> _logger;
        public OpenAiLLMService(ILogger<OpenAiLLMService> logger)
        {
            _logger = logger;
        }

        public async Task<LLMResponse> RequestAsync(string systemPrompt, IEnumerable<string> contextMessages, string userMessage)
        {
            // For MVP: return a naive deterministic reply
            await Task.Delay(50);
            var combined = $"{systemPrompt}\nContext:\n{string.Join('\n', contextMessages)}\nUser: {userMessage}";
            // Very basic rule-based reply for now
            if (userMessage.Contains("horário") || userMessage.Contains("agendar"))
            {
                return new LLMResponse
                {
                    Content = "Vou consultar horários. Um momento...",
                    FunctionCall = new FunctionCall { Name = "query_availability", ArgumentsJson = JsonSerializer.Serialize(new { unit_id = "unit-a", procedure = "consulta" }) }
                };
            }

            return new LLMResponse { Content = "Entendi. Pode me dizer seu nome, por favor?" };
        }
    }
}
