using Microsoft.EntityFrameworkCore;
using ServerSentEventsSignalR.API.Services;
using ServerSentEventsSignalR.Application.Interfaces;
using ServerSentEventsSignalR.Application.Services;
using ServerSentEventsSignalR.Hubs;
using ServerSentEventsSignalR.Infrastructure.Data;
using ServerSentEventsSignalR.Infrastructure.Services;

var builder = WebApplication.CreateBuilder(args);

// Core services
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Database (SQL Server)
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DbConnection")));

// Real-time communication
builder.Services.AddSignalR();

// Application Services
builder.Services.AddSingleton<ProductBroadcaster>();

// Infrastructure Services
builder.Services.AddScoped<IProductRepository, ProductRepository>();
builder.Services.AddHostedService<ProductMonitorService>();

// API Services (Adapters)
builder.Services.AddSingleton<IProductNotifier, SignalRProductNotifier>();

// CORS for local demos
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

var app = builder.Build();

// Apply migrations/ensure DB
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseStaticFiles();

app.UseRouting();
app.UseCors("AllowAll");
app.UseAuthorization();

app.MapControllers();

app.MapHub<ChatHub>("/chathub");
app.MapHub<NotificationHub>("/notificationhub");
app.MapHub<ProductHub>("/hubs/product");

app.MapFallbackToFile("index.html");

app.Run();

