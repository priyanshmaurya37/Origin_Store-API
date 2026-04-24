using Microsoft.EntityFrameworkCore;
using Origin_Store.Models;
using Origin_Store.Servies;

var builder = WebApplication.CreateBuilder(args);


// Add img servies 
builder.Services.AddScoped<ImageServies>();

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

//cors 
builder.Services.AddCors(Options =>
{
    Options.AddPolicy("AllowAll", builder =>
    {
        builder.AllowAnyOrigin()
               .AllowAnyMethod()
               .AllowAnyHeader();
    });
});
//cors


builder.Services.AddDbContext<DatabaseConnection>(
    x=>x.UseSqlServer(builder.Configuration.GetConnectionString("myconnection"))
    );


var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseAuthorization();

// Api user 
app.UseCors("AllowAll");

app.MapControllers();

app.Run();
