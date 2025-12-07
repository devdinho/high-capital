namespace HighAgent.Application.Interfaces
{
    public interface IMemoryService
    {
        Task AppendMessageAsync(string conversationId, string role, string content);
        Task<IEnumerable<string>> GetShortTermContextAsync(string conversationId, int limit = 10);
    }
}
