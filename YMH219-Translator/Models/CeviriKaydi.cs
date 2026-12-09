namespace YMH219_Translator.Models;

/// <summary>
/// Yerel JSON geçmiş dosyasında saklanan çeviri kaydını temsil eder.
/// </summary>
public class CeviriKaydi
{
    public string Id { get; set; } = Guid.NewGuid().ToString("N")[..8];
    public DateTime Tarih { get; set; } = DateTime.Now;
    public string KaynakDil { get; set; } = "tr";
    public string HedefDil { get; set; } = "en";
    public string KaynakMetin { get; set; } = string.Empty;
    public string CevrilenMetin { get; set; } = string.Empty;
}
