using MTCaptcha.NetCore.Extensions;

var builder = WebApplication.CreateBuilder(args);

// Add MTCaptcha services
builder.Services.AddMTCaptcha(builder.Configuration.GetSection("MTCaptcha"));

// Add services for MVC/API
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

var app = builder.Build();

// Configure the HTTP request pipeline
app.UseHttpsRedirection();

// Map API controllers (ConfigController handles /api/config)
app.MapControllers();

// Simple endpoint to get config as JavaScript
app.MapGet("/mtcaptcha-config.js", (IConfiguration configuration) => {
    var siteKey = configuration["MTCaptcha:SiteKey"] ?? "";
    var js = $"window.MTCAPTCHA_SITE_KEY = '{siteKey}';";
    return Results.Content(js, "application/javascript");
});

// Root redirect
app.MapGet("/", () => Results.Redirect("/index.html"));

// Serve static files
app.UseStaticFiles();

app.Run();
