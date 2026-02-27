using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi;
using NewTemplate.Data;
using NewTemplate.Repositories.Implementation;
using NewTemplate.Repositories.Implementations;
using NewTemplate.Repositories.Interfaces;
using NewTemplate.Service.Implementation;
using NewTemplate.Service.Interfaces;
using NewTemplate.Services.Implementations;
using NewTemplate.Services.Interfaces;

var builder = WebApplication.CreateBuilder(args);

// Register DbContext
var defaultConn = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<FraudShieldDbContext>(options =>
{
    if (!string.IsNullOrEmpty(defaultConn))
    {
        options.UseSqlServer(defaultConn);
    }
    else
    {
        // Fallback to InMemory database for testing when no connection string is provided
        options.UseInMemoryDatabase("FraudShield_InMemory");
    }
});

// Register Repositories
builder.Services.AddScoped<IScenarioRepository, ScenarioRepository>();

// Register Services
builder.Services.AddScoped<IScenarioService, ScenarioService>();

// Register DetectionRule Repository & Service
builder.Services.AddScoped<IDetectionRuleRepository, DetectionRuleRepository>();
builder.Services.AddScoped<IDetectionRuleService, DetectionRuleService>();


// ✅ Register repositories
builder.Services.AddScoped<ITransactionRepository, TransactionRepository>();//add

// ✅ Register services
builder.Services.AddScoped<ITransactionService, TransactionService>();//add


// ✅ RiskScore
builder.Services.AddScoped<IRiskScoreRepository, RiskScoreRepository>();
builder.Services.AddScoped<IRiskScoreService, RiskScoreService>();



builder.Services.AddControllers();

// ✅ Swagger setup
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "FraudShield API",
        Version = "v1"
    });
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "FraudShield API v1");
    });
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.Run();
