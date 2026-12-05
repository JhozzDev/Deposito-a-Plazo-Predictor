using Deposito.Core;
using Microsoft.ML;

var mlContext = new MLContext();
var model = mlContext.Model.Load("model.zip", out var modelInputSchema);

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddOpenApi();
builder.Services.AddSingleton(mlContext);
builder.Services.AddSingleton(model);
builder.Services.AddSingleton<IDepositPredictor, DepositPredictor>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.MapGet("/health", () => "Healthy");
app.MapGet("/model", () => new { columnas = modelInputSchema.Count });
app.MapPost("/predict", (BankClient client, IDepositPredictor predictor) =>
{
    var errors = BankClientValidator.Validate(client);
    if (errors.Count > 0) return Results.ValidationProblem(errors);

    var score = predictor.Score(client);
    return Results.Ok(new { score, compra = score >= -1.5f });
});

app.Run();

public partial class Program { }