using AuthDemo.Api.Services;

var builder = WebApplication.CreateBuilder(args);

// Registrar nuestro servicio de identidad SQLite
builder.Services.AddScoped<IdentityService>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Política CORS genérica para permitir la app móvil
builder.Services.AddCors(options => {
    options.AddPolicy("AllowAll", policy => {
        policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader();
    });
});

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "AuthDemo API V1");
   // c.RoutePrefix = string.Empty; // Carga Swagger en la URL raíz
});

app.UseCors("AllowAll");
app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
