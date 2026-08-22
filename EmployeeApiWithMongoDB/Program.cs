using EmployeeApiWithMongoDB.Models;
using EmployeeApiWithMongoDB.Services;

var builder = WebApplication.CreateBuilder(args);

//Add appsettings to the container
builder.Services.Configure<EmployeeDatabaseSettings>(
    builder.Configuration.GetSection("EmployeeDatabase"));

// Add services to the container.
builder.Services.AddSingleton<EmployeeService>();

//Add swagger package
builder.Services.AddSwaggerGen();

//Allow Angular Cors
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngular", policy =>
    {
        policy.WithOrigins("http://localhost:4200")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseCors("AllowAngular");

app.UseAuthorization();

app.MapControllers();

app.Run();
