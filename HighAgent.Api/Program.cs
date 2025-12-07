using HighAgent.Application.Interfaces;
using HighAgent.Application.Services;
using HighAgent.Infrastructure.Services;
using Microsoft.Extensions.Caching.Memory;

var builder = WebApplication.CreateBuilder(args);

// Add services
builder.Services.AddMemoryCache();
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// DI: application
builder.Services.AddScoped<IAgentOrchestrator, AgentOrchestrator>();

// DI: infrastructure
builder.Services.AddSingleton<HighAgent.Application.Interfaces.ILLMService, OpenAiLLMService>();
builder.Services.AddSingleton<HighAgent.Application.Interfaces.IMemoryService, InMemoryMemoryService>();
builder.Services.AddSingleton<HighAgent.Application.Interfaces.IFunctionService, MockFunctionService>();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();
app.MapPost("/agent/message", async (HighAgent.Application.DTOs.ChatRequestDto req, IAgentOrchestrator orchestrator) =>
{
    var resp = await orchestrator.HandleMessageAsync(req);
    return Results.Ok(resp);
});

app.Run();
