using EnterpriseAIKnowledgeAssistant.Data;
using EnterpriseAIKnowledgeAssistant.Services;
using Microsoft.EntityFrameworkCore;
using System.Net.Http.Headers;

var builder = WebApplication.CreateBuilder(args);
var baseUrl = builder.Configuration["AI:BaseUrl"];
if (string.IsNullOrWhiteSpace(baseUrl))
{
    throw new InvalidOperationException("AI:BaseUrl is not configured.");
}
// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

//Register Services
builder.Services.AddHttpClient<IAIService, AIService>(client =>
{
    client.BaseAddress = new Uri(baseUrl);
    client.DefaultRequestHeaders.Accept.Add(
       new MediaTypeWithQualityHeaderValue("application/json"));
    client.Timeout = TimeSpan.FromSeconds(120);
});
builder.Services.AddHttpClient<IEmbeddingService, EmbeddingService>(client =>
{
    client.BaseAddress = new Uri(baseUrl);
    client.Timeout = TimeSpan.FromSeconds(120);
});
builder.Services.AddScoped<
    ITextChunkingService,
    TextChunkingService>();

builder.Services.AddSingleton<InMemoryVectorStore>();
builder.Services.AddDbContext<KnowledgeDbContext>(options =>
{
    options.UseNpgsql(
        builder.Configuration.GetConnectionString("KnowledgeDb"),
        npgsql =>
        {
            npgsql.UseVector();
        });
});
builder.Services.AddScoped<IVectorStore,SupabaseVectorStore>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
