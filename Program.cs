using Microsoft.EntityFrameworkCore;
using OnEstoque.Data;
using WhatsappDocsAPI.Data;
using WhatsappDocsAPI.Repositories;
using WhatsappDocsAPI.Repository;

var builder = WebApplication.CreateBuilder(args);

// Add services
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
    {
        Title = "WhatsappDocsAPI",
        Version = "v1",
        Description = "API para gerenciamento de cadastros e imagens"
    });
});


builder.Services.AddDbContext<MaesterdbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<DapperContext>();

builder.Services.AddScoped<AtestadosRepository>();
builder.Services.AddScoped<ImagensAtestadosRepository>();
builder.Services.AddScoped<PessoaRepository>();

var Allow = "Cors";
builder.Services.AddCors(options =>
{
    options.AddPolicy(name: Allow,
    builder =>
    {
        builder.AllowAnyOrigin()
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

var app = builder.Build();

app.UseCors(Allow);

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
