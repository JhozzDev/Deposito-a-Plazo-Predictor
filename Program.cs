using Deposito.Core;
using Microsoft.ML;
using Microsoft.ML.Data;
using Microsoft.ML.Trainers.FastTree;

MLContext mlContext = new MLContext();
IDataView data = mlContext.Data.LoadFromTextFile<BankRow>("data/processed/bank_clean.csv", hasHeader: true, separatorChar: ';');
var clean = mlContext.Transforms.DropColumns("Duration").Fit(data).Transform(data);
var clean2 = mlContext.Transforms.Conversion.MapValue(
    "Label",
    new[] { new KeyValuePair<string, bool>("yes", true), new KeyValuePair<string, bool>("no", false) },
    "Y").Fit(clean).Transform(clean);

var rows = mlContext.Data.CreateEnumerable<BankRow>(clean2, reuseRowObject: false, ignoreMissingColumns: true).ToList();
var train = mlContext.Data.TrainTestSplit(clean2, testFraction: 0.2, seed: 1);

var pipeline = mlContext.Transforms.Categorical.OneHotEncoding("JobEncoded", "Job")
    .Append(mlContext.Transforms.Categorical.OneHotEncoding("MaritalEncoded", "Marital"))
    .Append(mlContext.Transforms.Categorical.OneHotEncoding("EducationEncoded", "Education"))
    .Append(mlContext.Transforms.Categorical.OneHotEncoding("DefaultEncoded", "CreditDefault"))
    .Append(mlContext.Transforms.Categorical.OneHotEncoding("HousingEncoded", "Housing"))
    .Append(mlContext.Transforms.Categorical.OneHotEncoding("LoanEncoded", "Loan"))
    .Append(mlContext.Transforms.Categorical.OneHotEncoding("ContactEncoded", "Contact"))
    .Append(mlContext.Transforms.Categorical.OneHotEncoding("MonthEncoded", "Month"))
    .Append(mlContext.Transforms.Categorical.OneHotEncoding("DayOfWeekEncoded", "DayOfWeek"))
    .Append(mlContext.Transforms.Categorical.OneHotEncoding("PoutcomeEncoded", "Poutcome"))
    .Append(mlContext.Transforms.Concatenate("Features",
        "Age", "Campaign", "Pdays", "Previous", "EmpVarRate", "ConsPriceIdx", "ConsConfIdx", "Euribor3m", "NrEmployed",
        "JobEncoded", "MaritalEncoded", "EducationEncoded", "DefaultEncoded", "HousingEncoded", "LoanEncoded",
        "ContactEncoded", "MonthEncoded", "DayOfWeekEncoded", "PoutcomeEncoded"))
    .Append(mlContext.Transforms.NormalizeMinMax("Features", "Features"));

var prepared = pipeline.Fit(train.TrainSet).Transform(train.TrainSet);




//SDCA Logistic Regression Model

var sdcModel = mlContext.BinaryClassification.Trainers.SdcaLogisticRegression(
    labelColumnName: "Label", featureColumnName: "Features");

var sdcTrainedModel = pipeline.Append(sdcModel).Fit(train.TrainSet);

var sdcPredictions = sdcTrainedModel.Transform(train.TestSet);

var sdcMetrics = mlContext.BinaryClassification.Evaluate(sdcPredictions, labelColumnName: "Label", scoreColumnName: "Score");

// FastTree Model

var fastTree = mlContext.BinaryClassification.Trainers.FastTree(
    labelColumnName: "Label", featureColumnName: "Features");

var treeModel = pipeline.Append(fastTree).Fit(train.TrainSet);

var fastTreeModel = pipeline.Append(fastTree).Fit(train.TrainSet);

var predictions = fastTreeModel.Transform(train.TestSet);

var metrics = mlContext.BinaryClassification.Evaluate(predictions, labelColumnName: "Label", scoreColumnName: "Score");

// LightGBM Model

var lightGbm = mlContext.BinaryClassification.Trainers.LightGbm(
    labelColumnName: "Label", featureColumnName: "Features");

var lgbmModel = pipeline.Append(lightGbm).Fit(train.TrainSet);

var lgbmPredictions = lgbmModel.Transform(train.TestSet);

var lgbmMetrics = mlContext.BinaryClassification.Evaluate(lgbmPredictions, labelColumnName: "Label", scoreColumnName: "Score");


// Testtimg AUC

var lt = (Microsoft.ML.Data.BinaryPredictionTransformer<Microsoft.ML.Calibrators.CalibratedModelParametersBase<Microsoft.ML.Trainers.LinearBinaryModelParameters, Microsoft.ML.Calibrators.PlattCalibrator>>)sdcTrainedModel.LastTransformer;
var w = lt.Model.SubModel.Weights;
var sn = default(Microsoft.ML.Data.VBuffer<System.ReadOnlyMemory<char>>);
prepared.Schema["Features"].Annotations.GetValue("SlotNames", ref sn);
var wv = w.ToArray();
var sv = sn.DenseValues().ToArray();

foreach (var (name, weight) in sv.Zip(wv, (n, v) => (n, v)).OrderByDescending(x => Math.Abs(x.v)).Take(12))
    Console.WriteLine($"{weight,8:F3}  {name}");

var cv = mlContext.BinaryClassification.CrossValidate(
    clean2, pipeline.Append(lightGbm), numberOfFolds: 5, labelColumnName: "Label", seed: 1);

foreach (var r in cv)
    Console.WriteLine($"AUC: {r.Metrics.AreaUnderRocCurve:P2}");

mlContext.Model.Save(lgbmModel, train.TrainSet.Schema, "model.zip");

var loaded = mlContext.Model.Load("model.zip", out var schema);





var engine = mlContext.Model.CreatePredictionEngine<BankClient, BankPrediction>(loaded);

var nuevo = new BankClient
{
    Age = 35, Job = "technician", Marital = "single", Education = "university.degree",
    CreditDefault = "no", Housing = "yes", Loan = "no", Contact = "cellular",
    Month = "may", DayOfWeek = "thu", Campaign = 2, Pdays = 6, Previous = 1,
    Poutcome = "success", EmpVarRate = 1.1f, ConsPriceIdx = 93.9f, ConsConfIdx = -36.4f,
    Euribor3m = 4.85f, NrEmployed = 5191f
};

var pred = engine.Predict(nuevo);
Console.WriteLine($"score={pred.Score:F3}  compra={pred.Score >= -1.5f}");


