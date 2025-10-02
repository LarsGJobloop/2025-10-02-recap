using Models;
using Services;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddSingleton<HumanMemoryService>();

builder.Services.AddCors(options =>
{
  options.AddPolicy("AllowAll",
      policy => policy
          .AllowAnyOrigin()
          .AllowAnyMethod()
          .AllowAnyHeader());
});

var app = builder.Build();

app.UseCors("AllowAll");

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
