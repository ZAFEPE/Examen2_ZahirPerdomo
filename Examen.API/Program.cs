using Microsoft.EntityFrameworkCore;
using Examen.API.DataBase;
using Scalar.AspNetCore; 

var builder = WebApplication.CreateBuilder(args);
//Add database service 
builder.Services.AddDbContext<AppDbContext> (options => 
    options.UseSqlite(builder.Configuration
    .GetConnectionString("DefaultConnection")) 
);
// Add services to the container.
builder.Services.AddOpenApi();

builder.Services.AddControllers();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();
//dotnet ef migrations add InitialCreate /// para crear el codigo de la tabal
//dotnet ef database update

//dotnet build /// para ver errores y warnings
app.UseAuthorization();

app.MapControllers();

app.Run();