using Microsoft.ML;

var mlContext = new MLContext();
var model = mlContext.Model.Load("model.zip", out var modelInputSchema);

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.MapGet("/health", () => "Healthy");
app.MapGet("/model", () => new { columnas = modelInputSchema.Count });

app.MapPost("/predict", (BankClient client) =>
{
    // shortcut: crear el engine por petición es seguro pero no barato; usar PredictionEnginePool con volumen alto
    var engine = mlContext.Model.CreatePredictionEngine<BankClient, BankPrediction>(model);
    var pred = engine.Predict(client);
    return new { score = pred.Score, compra = pred.Score >= -1.5f };
});

app.Run();
