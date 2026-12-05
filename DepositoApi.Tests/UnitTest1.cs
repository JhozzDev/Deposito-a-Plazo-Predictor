using System.Net;
using System.Net.Http.Json;
using Deposito.Core;
using Microsoft.AspNetCore.Mvc.Testing;

public class PredictTest : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;

    public PredictTest(WebApplicationFactory<Program> factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task Predict_ClienteValido_DevuelveScoreNegativo()
    {
        var cliente = ClienteValido();

        var respuesta = await _client.PostAsJsonAsync("/predict", cliente);

        Assert.Equal(HttpStatusCode.OK, respuesta.StatusCode);
        var resultado = await respuesta.Content.ReadFromJsonAsync<PredictionResult>();
        Assert.True(resultado!.Score < 0);
        Assert.False(resultado.Compra);
    }

    [Fact]
    public async Task Predict_EdadInvalida_Devuelve400()
    {
        var cliente = ClienteValido();
        cliente.Age = -5;

        var respuesta = await _client.PostAsJsonAsync("/predict", cliente);

        Assert.Equal(HttpStatusCode.BadRequest, respuesta.StatusCode);
    }

    [Fact]
    public async Task Predict_JobDesconocido_Devuelve400()
    {
        var cliente = ClienteValido();
        cliente.Job = "astronauta";

        var respuesta = await _client.PostAsJsonAsync("/predict", cliente);

        Assert.Equal(HttpStatusCode.BadRequest, respuesta.StatusCode);
    }

    private static BankClient ClienteValido() => new()
    {
        Age = 35, Job = "technician", Marital = "single", Education = "university.degree",
        CreditDefault = "no", Housing = "yes", Loan = "no", Contact = "cellular",
        Month = "may", DayOfWeek = "thu", Campaign = 2, Pdays = 6, Previous = 1,
        Poutcome = "success", EmpVarRate = 1.1f, ConsPriceIdx = 93.9f, ConsConfIdx = -36.4f,
        Euribor3m = 4.85f, NrEmployed = 5191f
    };

    private record PredictionResult(float Score, bool Compra);
}
