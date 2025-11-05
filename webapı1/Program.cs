using Microsoft.EntityFrameworkCore;
using webapý1.services;

var builder = WebApplication.CreateBuilder(args);

// Logger'ý yapýlandýr
var logger = LoggerFactory.Create(config =>
{
    config.AddConsole();
}).CreateLogger("Program");

logger.LogInformation("Uygulama baþlatýlýyor...");

// Add services to the container.
builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

// SQLite ile baðlantý yapýlandýrmasý
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite("Data Source=products.db"));

builder.Services.AddScoped<ProductService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    context.Database.EnsureCreated(); // Veritabaný yoksa otomatik oluþturur
}

logger.LogInformation("Uygulama çalýþmaya baþladý. Port: {Port}", app.Urls.FirstOrDefault() ?? "Bilinmiyor");

app.Run();
