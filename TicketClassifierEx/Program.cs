using TicketClassifierEx.Services;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllersWithViews();
builder.Services.AddSingleton<TicketClassificationService>();

var app = builder.Build();
app.MapDefaultControllerRoute();
app.Run();
