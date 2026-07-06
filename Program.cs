using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddDbContext<LoaflineDbContext>(options =>
{
    var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
    options.UseNpgsql(connectionString);
});
builder.Services.AddTransient<IUserService, UserService>();
builder.Services.AddTransient<ILoafTypeService, LoafTypeService>();
builder.Services.AddTransient<ILoafService, LoafService>();
builder.Services.AddCors(options => {
    options.AddPolicy("AllowAngular", policy => policy
        .WithOrigins("https://localhost:4200") // Replace with your Angular dev URL
        .AllowAnyHeader()
        .AllowAnyMethod());
});
// Ensure app.UseCors("AllowAngular"); is called before app.UseAuthorization();

builder.Services.AddValidation();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{     
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.MapUserEndpoints();
app.MapLoafTypeEndpoints();
app.MapLoafEndpoints();

app.UseCors("AllowAngular");   

app.UseHttpsRedirection();

var summaries = new[]
{
    "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
};

await using (var serviceScope = app.Services.CreateAsyncScope())
await using (var dbContext = serviceScope.ServiceProvider.GetRequiredService<LoaflineDbContext>())
{
    await dbContext.Database.EnsureCreatedAsync();
}

app.MapGet("/", () => "Hello World!")
   .Produces(200, typeof(string));

app.Run();
