using Microsoft.Extensions.Caching.Memory;
using HighAgent.Application.Interfaces;

namespace HighAgent.Infrastructure.Services
{
    public class InMemoryMemoryService : IMemoryService
    {
        private readonly IMemoryCache _cache;
        public InMemoryMemoryService(IMemoryCache cache)
        {
            _cache = cache;
        }

        public Task AppendMessageAsync(string conversationId, string role, string content)
        {
            var key = $"ctx:{conversationId}";
            var existing = _cache.GetOrCreate(key, e => new List<string>());
            existing.Add($"{role}: {content}");
            _cache.Set(key, existing, TimeSpan.FromMinutes(30));
            return Task.CompletedTask;
        }

        public Task<IEnumerable<string>> GetShortTermContextAsync(string conversationId, int limit = 10)
        {
            var key = $"ctx:{conversationId}";
            var existing = _cache.GetOrCreate(key, e => new List<string>());
            var last = existing.TakeLast(limit);
            return Task.FromResult(last.AsEnumerable());
        }
    }
}
