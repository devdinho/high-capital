using HighAgent.Application.DTOs;
using HighAgent.Application.Interfaces;

namespace HighAgent.Application.Services
{
    public class AgentOrchestrator : IAgentOrchestrator
    {
        private readonly ILLMService _llm;
        private readonly IMemoryService _memory;
        private readonly IFunctionService _functions;

        public AgentOrchestrator(ILLMService llm, IMemoryService memory, IFunctionService functions)
        {
            _llm = llm;
            _memory = memory;
            _functions = functions;
        }

        public async Task<ChatResponseDto> HandleMessageAsync(ChatRequestDto request)
        {
            // Ensure conversation id
            var conversationId = request.ConversationId ?? Guid.NewGuid().ToString();

            // Save user message into memory
            await _memory.AppendMessageAsync(conversationId, "user", request.Message);

            // Build context
            var shortContext = await _memory.GetShortTermContextAsync(conversationId);

            // Prepare system prompt + messages (simplified)
            var systemPrompt = "You are HighAgent-SDR: collect name, procedure, unit, time and schedule. Follow the 5-step flow. Use function calls for availability and booking.";

            var llmResp = await _llm.RequestAsync(systemPrompt, shortContext, request.Message);

            // Handle function_call if present (mocked flow)
            if (llmResp.FunctionCall != null)
            {
                var result = await _functions.HandleAsync(conversationId, llmResp.FunctionCall);
                // Append function result to memory and convert to reply
                await _memory.AppendMessageAsync(conversationId, "function", result);
                await _memory.AppendMessageAsync(conversationId, "agent", result);

                return new ChatResponseDto
                {
                    ConversationId = conversationId,
                    Reply = result,
                    HandoffRequired = false
                };
            }

            // Otherwise simple text reply
            await _memory.AppendMessageAsync(conversationId, "agent", llmResp.Content);

            return new ChatResponseDto
            {
                ConversationId = conversationId,
                Reply = llmResp.Content,
                HandoffRequired = false
            };
        }
    }
}
