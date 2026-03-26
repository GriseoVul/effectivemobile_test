var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.MapGet(
        "/",
        () =>
        {
            return "Hello from EffectiveMobile!";
        }
    )
    .WithName("HelloEM");

app.MapGet(
        "/health",
        () =>
        {
            return "Healthy";
        }
    )
    .WithName("Health");

app.Run();
