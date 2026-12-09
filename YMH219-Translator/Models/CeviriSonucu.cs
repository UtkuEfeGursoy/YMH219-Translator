namespace YMH219_Translator.Models;

/// <summary>
/// Asenkron web API çeviri isteğinin sonucunu ve alternatif sözlük eşleşmelerini taşır.
/// </summary>
public record CeviriSonucu(
    bool Basarili,
    string CevrilenMetin,
    string HataMesaji,
    long GecikmeMs,
    IReadOnlyList<SozlukOnerisi> Oneriler);
