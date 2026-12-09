namespace YMH219_Translator.Models;

/// <summary>
/// MyMemory sözlük/çeviri belleğinden dönen alternatif karşılık önerisini temsil eder.
/// </summary>
public record SozlukOnerisi(
    string Segment,
    string Ceviri,
    double EslesmeOrani,
    string Kaynak);
