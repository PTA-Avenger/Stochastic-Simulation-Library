using StochasticSim.Core.Abstractions;
using StochasticSim.Algorithms.MonteCarlo;
using StochasticSim.Algorithms.LatinHypercube;
using StochasticSim.Algorithms.QuasiMonteCarlo;
using StochasticSim.Kinetics.GillespieDirect;
using StochasticSim.Kinetics.FirstReactionMethod;
using StochasticSim.Kinetics.NextReactionMethod;
using StochasticSim.Kinetics.TauLeaping;
using StochasticSim.Kinetics.SlowScaleSSA;
using StochasticSim.Kinetics.Hybrid;
using StochasticSim.Performance.Parallel;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo 
    { 
        Title = "Stochastic Simulation API", 
        Version = "v1",
        Description = "Professional-grade .NET 10 library for complex stochastic simulations."
    });
});

// Register strategies and engines
builder.Services.AddTransient<MonteCarloStrategy>();
builder.Services.AddTransient<LatinHypercubeStrategy>();
builder.Services.AddTransient<HaltonSequenceStrategy>();
builder.Services.AddTransient<SobolSequenceStrategy>();
builder.Services.AddTransient<GillespieDirectStrategy>();
builder.Services.AddTransient<FirstReactionMethodStrategy>();
builder.Services.AddTransient<NextReactionMethodStrategy>();
builder.Services.AddTransient<TauLeapingStrategy>();
builder.Services.AddTransient<ParallelSimulationEngine>();
builder.Services.AddTransient<ParallelKineticsEngine>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
