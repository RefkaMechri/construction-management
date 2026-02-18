var builder = WebApplication.CreateBuilder(args);

// Charger YARP depuis appsettings.json
builder.Services.AddReverseProxy()
    .LoadFromConfig(builder.Configuration.GetSection("ReverseProxy"));

// (Optionnel) Swagger pour tester le /health de la gateway
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// (Optionnel) CORS si tu appelles depuis React/React Native plus tard
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(p =>
        p.AllowAnyOrigin()
         .AllowAnyHeader()
         .AllowAnyMethod());
});

var app = builder.Build();

app.UseCors(); // si activé

app.UseSwagger();
app.UseSwaggerUI();

// Endpoint santé de la gateway
app.MapGet("/health", () => new { status = "ok", service = "gateway" });
app.MapGet("/", () => "Hello World!");

// Activer le reverse proxy
app.MapReverseProxy();

app.Run();