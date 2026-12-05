using System.Net;
using System.Net.Http.Json;
using Deposito.Core;
using Microsoft.AspNetCore.Mvc.Testing;

public class PredictTest: IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;

    public PredictTest(WebApplicationFactory<Program> factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task Predict_ClienteValido_DevuelveScoreNegativo()
    {
        //Ordenar
        var cliente = new BankClient
        {
            Age = 35, Job = "technician", Marital = "single", Education = "university.degree",
            CreditDefault = "no", Housing = "yes", Loan = "no", Contact = "cellular",
            Month = "may", DayOfWeek = "thu", Campaign = 2, Pdays = 6, Previous = 1,
            Poutcome = "success", EmpVarRate = 1.1f, ConsPriceIdx = 93.9f, ConsConfIdx = -36.4f,
            Euribor3m = 4.85f, NrEmployed = 5191f
        };

        var respuesta = await _client.PostAsJsonAsync("/predict", cliente);

        //test
        Assert.Equal(HttpStatusCode.OK, respuesta.StatusCode);
        var resultado = await respuesta.Content.ReadFromJsonAsync<PredictionResult>();
        Assert.True(resultado!.Score < 0);
        Assert.False(resultado.Compra);

    } 


    private record PredictionResult(float Score, bool Compra);

}
