namespace YMH219_Translator.Models;

/// <summary>
/// Çeviri kaynak ve hedef dil seçeneğini temsil eder.
/// </summary>
public record DilSecenegi(string Kod, string Ad, string KisaKod)
{
    public override string ToString() => $"{Ad} ({KisaKod})";

    public static IReadOnlyList<DilSecenegi> VarsayilanDiller { get; } = new DilSecenegi[]
    {
        new("tr", "Türkçe", "TR"),
        new("en", "İngilizce", "EN"),
        new("de", "Almanca", "DE"),
        new("fr", "Fransızca", "FR"),
        new("es", "İspanyolca", "ES"),
        new("it", "İtalyanca", "IT"),
        new("ru", "Rusça", "RU"),
        new("ar", "Arapça", "AR"),
        new("ja", "Japonca", "JA"),
        new("ko", "Korece", "KO"),
        new("pt", "Portekizce", "PT"),
        new("nl", "Hollandaca", "NL")
    };
}
