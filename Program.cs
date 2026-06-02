var builder = WebApplication.CreateBuilder(args);

builder.WebHost.UseUrls("http://0.0.0.0:5000");
builder.Services.AddControllers();

var app = builder.Build();

app.MapGet("/", () => Results.Redirect("/health"));
app.MapControllers();

app.Run();
