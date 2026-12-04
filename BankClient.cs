using Microsoft.ML.Data;

// Entrada de un cliente nuevo: mismas columnas con las que se entreno (sin Duration ni Y).
public class BankClient
{
    public float Age { get; set; }
    public string? Job { get; set; }
    public string? Marital { get; set; }
    public string? Education { get; set; }
    public string? CreditDefault { get; set; }
    public string? Housing { get; set; }
    public string? Loan { get; set; }
    public string? Contact { get; set; }
    public string? Month { get; set; }
    public string? DayOfWeek { get; set; }
    public float Campaign { get; set; }
    public float Pdays { get; set; }
    public float Previous { get; set; }
    public string? Poutcome { get; set; }
    public float EmpVarRate { get; set; }
    public float ConsPriceIdx { get; set; }
    public float ConsConfIdx { get; set; }
    public float Euribor3m { get; set; }
    public float NrEmployed { get; set; }
}

public class BankPrediction
{
    [ColumnName("Score")] public float Score { get; set; }
}
