using System.Text.Json;
using HighAgent.Application.Interfaces;

namespace HighAgent.Infrastructure.Services
{
    public class MockFunctionService : IFunctionService
    {
        public Task<string> HandleAsync(string conversationId, FunctionCall functionCall)
        {
            // Very simple mock behavior based on function name in arguments
            if (functionCall.Name == "query_availability")
            {
                var args = JsonSerializer.Deserialize<Dictionary<string, string>>(functionCall.ArgumentsJson);
                var unit = args != null && args.ContainsKey("unit_id") ? args["unit_id"] : "Unit A";
                var times = new[] { "2025-12-10T09:00", "2025-12-10T10:00", "2025-12-11T14:00" };
                var result = $"Available times for {unit}: {string.Join(", ", times)}";
                return Task.FromResult(result);
            }

            if (functionCall.Name == "simulate_booking")
            {
                var bookingId = Guid.NewGuid().ToString();
                return Task.FromResult($"Booking confirmed (id: {bookingId}).");
            }

            return Task.FromResult($"Unhandled function: {functionCall.Name}");
        }
    }
}
