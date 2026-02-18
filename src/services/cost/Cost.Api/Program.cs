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
// 🔹 Endpoints de test
app.MapGet("/", () => "Hello World!");
app.MapGet("/health", () => new { status = "ok", service = "cost" });
app.MapGet("/hello", () => "Cost service is running");

// 🔹 Run
app.Run();