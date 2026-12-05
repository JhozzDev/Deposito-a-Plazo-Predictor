using Microsoft.ML;
using Microsoft.ML.Data;
using Deposito.Core;

public sealed class DepositPredictor : IDepositPredictor
{
    private readonly PredictionEngine<BankClient, BankPrediction> _engine;
    private readonly object _gate = new();

    public DepositPredictor(MLContext ml, ITransformer model)
        => _engine = ml.Model.CreatePredictionEngine<BankClient, BankPrediction>(model);

    public float Score(BankClient client)
    {
        lock (_gate) return _engine.Predict(client).Score;
    }
}
