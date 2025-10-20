using AgenticSystem.Models;
using AgenticSystem.Services;
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll",
        policy =>
        {
            policy.AllowAnyOrigin()
                  .AllowAnyMethod()
                  .AllowAnyHeader();
        });
});
builder.Configuration.AddJsonFile("agents.json", optional: false, reloadOnChange: true);

var agentSystemConfig = builder.Configuration.Get<AgentSystemConfig>();
if (agentSystemConfig == null)
{
    throw new InvalidOperationException("agents.json dosyası yüklenemedi veya geçersiz.");
}
builder.Services.AddSingleton(agentSystemConfig);

builder.Services.AddScoped<AgentOrchestratorService>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

var app = builder.Build();
app.UseCors("AllowAll");


app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.Run();