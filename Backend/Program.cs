using Backend;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDbContext<CacheDbContext>(o => 
    {
        var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
        ArgumentException.ThrowIfNullOrWhiteSpace(connectionString);
        o.UseSqlite(connectionString);
    }    
);

builder.Services.AddSingleton<Cache>();
builder.Services.AddHostedService(sp => sp.GetRequiredService<Cache>());

builder.Services.AddHttpClient<KvgClient>();
builder.Services.AddCors();

var app = builder.Build();

await using (var scope = app.Services.CreateAsyncScope())
{
    var db = scope.ServiceProvider.GetRequiredService<CacheDbContext>();
    await db.Database.MigrateAsync();
}

if(app.Environment.IsDevelopment())
    app.UseCors(c => c.AllowAnyOrigin().AllowAnyMethod());

app.MapEndpoints();

app.UseStaticFiles();
app.MapFallbackToFile("index.html");

app.Run();
