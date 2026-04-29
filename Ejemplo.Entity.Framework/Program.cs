using Ejemplo.Entity.Framework.Models;
using Ejemplo.Entity.Framework.Services;
using Microsoft.EntityFrameworkCore;
using System.Runtime.CompilerServices;

var builder = WebApplication.CreateBuilder(args);
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<AppDbContext>(options => options.UseSqlite(connectionString));
builder.Services.AddScoped<IUsuarioRepository, UsuarioService>();
var app = builder.Build();

await using (var scope = app.Services.CreateAsyncScope())
{
    var db  = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await db.Database.EnsureCreatedAsync();
}

app.MapGet("/", () => "Hello World!");
app.MapGet("/usuarios", async (IUsuarioRepository usuarioService) => await usuarioService.ObtenerTodos());

app.Run();
