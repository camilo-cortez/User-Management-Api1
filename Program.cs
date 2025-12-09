var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Register in-memory user repository
builder.Services.AddSingleton<WebApplication1.Repositories.IUserRepository, WebApplication1.Repositories.InMemoryUserRepository>();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// Order of middleware:
// 1) Exception handling middleware (must be first to catch downstream errors)
app.UseMiddleware<WebApplication1.Middleware.ExceptionHandlingMiddleware>();

// 2) Authentication / token validation middleware (must run before authorization)
app.UseMiddleware<WebApplication1.Middleware.TokenValidationMiddleware>();

// Run ASP.NET Core authorization which relies on authentication having already run
app.UseAuthorization();

// 3) Request/Response logging middleware (last so it logs the final response)
app.UseMiddleware<WebApplication1.Middleware.RequestResponseLoggingMiddleware>();

app.MapControllers();

app.Run();
