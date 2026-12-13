using System.Data;
using Microsoft.Data.SqlClient;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();

// let the React app (Vite dev server) call this API
builder.Services.AddCors(options => options.AddDefaultPolicy(policy =>
    policy.WithOrigins((builder.Configuration["AllowedOrigins"] ?? "http://localhost:5173").Split(';')).AllowAnyHeader().WithMethods("GET")));

builder.Services.AddScoped<IDbConnection>(_ =>
    new SqlConnection(builder.Configuration.GetConnectionString("MovieAdminContext")));

var app = builder.Build();

app.UseHttpsRedirection();

app.UseCors();

app.UseAuthorization();

app.MapControllers();

app.Run();