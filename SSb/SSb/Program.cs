using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.DependencyInjection;
using SSb.Hubs;

var builder = WebApplication.CreateBuilder(args);

// Fix URL to make startup targets deterministic
builder.WebHost.UseUrls("http://localhost:5000");

// Add SignalR
builder.Services.AddSignalR();

// Allow static files and simple CORS for development
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy => policy
        .AllowAnyHeader()
        .AllowAnyMethod()
        .AllowCredentials()
        .SetIsOriginAllowed(_ => true));
});

var app = builder.Build();

// Log startup URL for troubleshooting
app.Logger.LogInformation("Starting SSb Chat on http://localhost:5000");

app.UseCors();
app.UseDefaultFiles();
app.UseStaticFiles();

app.MapHub<ChatHub>("/chatHub");

app.MapGet("/health", () => Results.Ok("OK"));

app.Run();
