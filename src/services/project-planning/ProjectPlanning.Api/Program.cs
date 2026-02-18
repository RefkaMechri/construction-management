var builder = WebApplication.CreateBuilder(args);

// 🔹 Ajouter Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddControllers();

var app = builder.Build();

// 🔹 Swagger UI doit être disponible dès le début
app.UseSwagger();
app.UseSwaggerUI();
app.MapControllers(); // OBLIGATOIRE
app.MapGet("/", () => "Hello World!");
app.MapGet("/health", () => new { status = "ok", service = "project-planning" });
app.MapGet("/hello", () => "Project Planning service is running");

app.Run();