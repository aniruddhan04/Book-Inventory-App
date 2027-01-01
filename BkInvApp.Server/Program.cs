
using BkInvAppInfrastructure;
using Microsoft.OpenApi;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
RegisterModules.Register(builder.Services);

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Book Inventory API",
        Version = "v1",
        Description = "API for managing and searching book records."
    });
});

builder.Services.AddCors(options =>
{
    options.AddPolicy(name: "CustomCorsPolicy",
        policy => policy.WithOrigins("http://localhost:49957").AllowAnyHeader().AllowAnyMethod());
});
var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.UseCors("CustomCorsPolicy");

app.UseAuthorization();


app.MapControllers();

app.Run();
