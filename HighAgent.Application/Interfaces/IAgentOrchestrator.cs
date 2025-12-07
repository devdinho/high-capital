using HighAgent.Application.DTOs;

namespace HighAgent.Application.Interfaces
{
    public interface IAgentOrchestrator
    {
        Task<ChatResponseDto> HandleMessageAsync(ChatRequestDto request);
    }
}
