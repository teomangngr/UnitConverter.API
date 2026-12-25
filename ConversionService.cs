namespace UnitConverter.Api;

public static class ConversionService
{
    // Her birim, kendi kategorisinin taban birimine (metre veya gram) cevrilir.
    private static readonly Dictionary<string, (string Category, double ToBase)> Units =
        new(StringComparer.OrdinalIgnoreCase)
        {
            ["mm"] = ("length", 0.001),
            ["cm"] = ("length", 0.01),
            ["m"] = ("length", 1),
            ["km"] = ("length", 1000),
            ["in"] = ("length", 0.0254),
            ["ft"] = ("length", 0.3048),
            ["mi"] = ("length", 1609.344),

            ["mg"] = ("mass", 0.001),
            ["g"] = ("mass", 1),
            ["kg"] = ("mass", 1000),
            ["lb"] = ("mass", 453.59237),
            ["oz"] = ("mass", 28.349523125),
        };

    private static readonly HashSet<string> Temperatures =
        new(StringComparer.OrdinalIgnoreCase) { "C", "F", "K" };

    public static IReadOnlyList<string> AllUnits()
    {
        return Units.Keys.Concat(Temperatures).OrderBy(u => u).ToList();
    }

    public static double Convert(double value, string from, string to)
    {
        if (string.IsNullOrWhiteSpace(from) || string.IsNullOrWhiteSpace(to))
            throw new ArgumentException("from ve to bos olamaz.");

        from = from.Trim();
        to = to.Trim();

        if (Temperatures.Contains(from) || Temperatures.Contains(to))
        {
            if (!Temperatures.Contains(from) || !Temperatures.Contains(to))
                throw new ArgumentException("Sicaklik birimi baska bir kategoriye cevrilemez.");
            return FromCelsius(ToCelsius(value, from), to);
        }

        if (!Units.TryGetValue(from, out var source))
            throw new ArgumentException($"Bilinmeyen birim: {from}");
        if (!Units.TryGetValue(to, out var target))
            throw new ArgumentException($"Bilinmeyen birim: {to}");
        if (source.Category != target.Category)
            throw new ArgumentException($"{from} ile {to} ayni kategori degil.");

        var inBase = value * source.ToBase;
        return inBase / target.ToBase;
    }

    private static double ToCelsius(double value, string unit) => unit.ToUpperInvariant() switch
    {
        "C" => value,
        "F" => (value - 32) * 5 / 9,
        "K" => value - 273.15,
        _ => throw new ArgumentException($"Bilinmeyen sicaklik birimi: {unit}")
    };

    private static double FromCelsius(double celsius, string unit) => unit.ToUpperInvariant() switch
    {
        "C" => celsius,
        "F" => celsius * 9 / 5 + 32,
        "K" => celsius + 273.15,
        _ => throw new ArgumentException($"Bilinmeyen sicaklik birimi: {unit}")
    };
}
