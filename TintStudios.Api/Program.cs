using Microsoft.EntityFrameworkCore;
using System.Text.Json.Serialization;
using TintStudios.Api.Data;

var builder = WebApplication.CreateBuilder(args);

// Controllers + JSON settings (fix object cycle error)
builder.Services
.AddControllers()
.AddJsonOptions(options =>
{
    options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
    options.JsonSerializerOptions.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull;
});

// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Database
builder.Services.AddDbContext<AppDbContext>(options =>
options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"))
);

// CORS (allow React/Vite frontend)
builder.Services.AddCors(options =>
{
options.AddPolicy("AllowVite", policy =>
policy.WithOrigins("http://localhost:5173")
.AllowAnyHeader()
.AllowAnyMethod()
);
});

var app = builder.Build();

// Enable CORS
app.UseCors("AllowVite");

// Swagger in dev
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
