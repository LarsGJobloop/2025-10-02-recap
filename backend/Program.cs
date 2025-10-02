using Models;
using Services;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddSingleton<HumanMemoryService>();

var app = builder.Build();

app.MapPost("/memorize",
  (
    HumanMemoryCreateInfo createInfo,
    HumanMemoryService memoryService
  ) =>
{
  return memoryService.Memorize(createInfo);
});

app.MapGet("/memories", (HumanMemoryService memoryService) =>
{
  return memoryService.RecallAllMemories();
});

app.Run();
