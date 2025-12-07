namespace HighAgent.Application.Interfaces
{
    public interface IFunctionService
    {
        Task<string> HandleAsync(string conversationId, FunctionCall functionCall);
    }
}
