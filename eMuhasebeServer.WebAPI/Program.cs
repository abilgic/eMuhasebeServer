using eMuhasebeServer.Application;
using eMuhasebeServer.Infrastructure;
using eMuhasebeServer.Infrastructure.Services;
using eMuhasebeServer.WebAPI.Middlewares;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Add services to the container.
builder.Services.AddExceptionHandler<ValidationExceptionHandler>();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();
builder.Services.AddControllers();
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;

    var seeder = services.GetRequiredService<RoleSeeder>();
    await seeder.SeedRolesAsync();
}

// Configure the HTTP request pipeline.
app.UseExceptionHandler();

app.UseAuthorization();

app.MapControllers();

app.Run();
