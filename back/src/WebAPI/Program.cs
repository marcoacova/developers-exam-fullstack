using Domain.Interfaces;
using Infrastructure.Data;
using Infrastructure.Data.Repositories;
using Infrastructure.Events;
using Microsoft.EntityFrameworkCore;
using MediatR;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddCors(o => o.AddPolicy("MyPolicy", builder =>
{
    builder.AllowAnyOrigin()
            .AllowAnyMethod()
            .AllowAnyHeader();
}));

builder.Services.AddControllers();

builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
builder.Services.AddScoped<IDomainEventHandler, DomainEventHandler>();

builder.Services.AddMediatR(cfg =>
    cfg.RegisterServicesFromAssembly(typeof(DomainEventHandler).Assembly));

builder.Services.AddDbContext<SqlDbContext>(options => options.UseInMemoryDatabase("TestDb"));
//builder.Services.AddDbContext<SqlDbContext>(options =>
//    options.UseSqlServer("Server=localhost,1433;Database=INSPAND_Exam;User Id=sa;Password=5Gi3re61sXehuSGxMqHX;TrustServerCertificate=True"));

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.MapGet("/", () => Results.Ok("API is healthy!"));
app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
