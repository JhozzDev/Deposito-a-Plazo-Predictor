using Microsoft.ML;
using Microsoft.ML.Data;

MLContext mlContext = new MLContext();
IDataView data = mlContext.Data.LoadFromTextFile<BankRow>("data/processed/bank_clean.csv", hasHeader: true, separatorChar: ';');
var clean = mlContext.Transforms.DropColumns("Duration").Fit(data).Transform(data);
var clean2 = mlContext.Transforms.Conversion.MapValue(
    "Label",
    new[] { new KeyValuePair<string, bool>("yes", true), new KeyValuePair<string, bool>("no", false) },
    "Y").Fit(clean).Transform(clean);

var rows = mlContext.Data.CreateEnumerable<BankRow>(clean2, reuseRowObject: false, ignoreMissingColumns: true).ToList();
var train = mlContext.Data.TrainTestSplit(clean2, testFraction: 0.2, seed: 1);
Console.WriteLine($"train={mlContext.Data.CreateEnumerable<BankRow>(train.TrainSet, false, true).Count()} test={mlContext.Data.CreateEnumerable<BankRow>(train.TestSet, false, true).Count()}");
