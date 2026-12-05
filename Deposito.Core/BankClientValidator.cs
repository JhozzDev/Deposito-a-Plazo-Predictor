namespace Deposito.Core;

// El modelo fue entrenado con estos valores exactos. Cualquier otro se codifica como vector
// vacio y produce un score "valido" en silencio, por eso se rechaza en la frontera.
public static class BankClientValidator
{
    private static readonly string[] Jobs = ["admin.", "blue-collar", "entrepreneur", "housemaid", "management",
        "retired", "self-employed", "services", "student", "technician", "unemployed", "unknown"];

    private static readonly string[] Maritals = ["divorced", "married", "single", "unknown"];
    private static readonly string[] Educations = ["basic.4y", "basic.6y", "basic.9y", "high.school", "illiterate",
        "professional.course", "university.degree", "unknown"];
    private static readonly string[] YesNoUnknown = ["no", "unknown", "yes"];
    private static readonly string[] Contacts = ["cellular", "telephone"];
    private static readonly string[] Months = ["apr", "aug", "dec", "jul", "jun", "mar", "may", "nov", "oct", "sep"];
    private static readonly string[] Days = ["fri", "mon", "thu", "tue", "wed"];
    private static readonly string[] Poutcomes = ["failure", "nonexistent", "success"];

    public static Dictionary<string, string[]> Validate(BankClient c)
    {
        var errors = new Dictionary<string, string[]>();

        void Error(string field, string message) => errors[field] = [message];

        void InRange(string field, float value, float min, float max)
        {
            if (!float.IsFinite(value) || value < min || value > max)
                Error(field, $"Debe estar entre {min} y {max}.");
        }

        void OneOf(string field, string? value, string[] allowed)
        {
            if (value is null) Error(field, "Requerido.");
            else if (!allowed.Contains(value))
                Error(field, $"Valor no visto en entrenamiento. Permitidos: {string.Join(", ", allowed)}.");
        }

        InRange(nameof(c.Age), c.Age, 18, 100);
        InRange(nameof(c.Campaign), c.Campaign, 1, 100);
        InRange(nameof(c.Previous), c.Previous, 0, 100);
        InRange(nameof(c.Pdays), c.Pdays, -1, 999); // 999 = nunca fue contactado, es valido en el dataset

        // Los indicadores macro no se acotan: sus rangos cambian con el tiempo y un valor
        // actual rechazado seria peor que uno fuera de la muestra.
        foreach (var (field, value) in new (string, float)[]
        {
            (nameof(c.EmpVarRate), c.EmpVarRate), (nameof(c.ConsPriceIdx), c.ConsPriceIdx),
            (nameof(c.ConsConfIdx), c.ConsConfIdx), (nameof(c.Euribor3m), c.Euribor3m),
            (nameof(c.NrEmployed), c.NrEmployed)
        })
            if (!float.IsFinite(value)) Error(field, "Debe ser un numero valido.");

        OneOf(nameof(c.Job), c.Job, Jobs);
        OneOf(nameof(c.Marital), c.Marital, Maritals);
        OneOf(nameof(c.Education), c.Education, Educations);
        OneOf(nameof(c.CreditDefault), c.CreditDefault, YesNoUnknown);
        OneOf(nameof(c.Housing), c.Housing, YesNoUnknown);
        OneOf(nameof(c.Loan), c.Loan, YesNoUnknown);
        OneOf(nameof(c.Contact), c.Contact, Contacts);
        OneOf(nameof(c.Month), c.Month, Months);
        OneOf(nameof(c.DayOfWeek), c.DayOfWeek, Days);
        OneOf(nameof(c.Poutcome), c.Poutcome, Poutcomes);

        return errors;
    }
}
