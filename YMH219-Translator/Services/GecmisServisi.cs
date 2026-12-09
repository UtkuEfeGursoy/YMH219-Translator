#nullable enable
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.Json;
using YMH219_Translator.Models;

namespace YMH219_Translator.Services;

/// <summary>
/// Çeviri geçmişini JSON dosyasında kalıcı olarak yöneten ve dışa aktaran servis.
/// </summary>
public class GecmisServisi
{
    private const int MaxHistoryItems = 50;
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true
    };

    private readonly List<CeviriKaydi> _kayitlar = new();
    public string DosyaYolu { get; }
    public IReadOnlyList<CeviriKaydi> Kayitlar => _kayitlar;

    public GecmisServisi(string? dosyaYolu = null)
    {
        DosyaYolu = dosyaYolu ?? Path.Combine(AppContext.BaseDirectory, "translation_history.json");
    }

    public void Yukle()
    {
        _kayitlar.Clear();
        if (!File.Exists(DosyaYolu)) return;

        try
        {
            string json = File.ReadAllText(DosyaYolu, Encoding.UTF8);
            List<CeviriKaydi>? items = JsonSerializer.Deserialize<List<CeviriKaydi>>(json, JsonOptions);
            if (items is not null)
            {
                _kayitlar.AddRange(items);
            }
        }
        catch
        {
            // Bozuk geçmiş dosyası başlangıcı engellemesin
        }
    }

    public void Ekle(CeviriKaydi kayit)
    {
        _kayitlar.Insert(0, kayit);
        if (_kayitlar.Count > MaxHistoryItems)
        {
            _kayitlar.RemoveRange(MaxHistoryItems, _kayitlar.Count - MaxHistoryItems);
        }
        Kaydet();
    }

    public void Temizle()
    {
        _kayitlar.Clear();
        Kaydet();
    }

    public void DosyayaAktar(string hedefYol)
    {
        string ext = Path.GetExtension(hedefYol).ToLowerInvariant();
        if (ext == ".json")
        {
            string json = JsonSerializer.Serialize(_kayitlar, JsonOptions);
            File.WriteAllText(hedefYol, json, Encoding.UTF8);
            return;
        }

        StringBuilder sb = new();
        sb.AppendLine("YMH 219 — LinguaFlow Çeviri Geçmişi");
        sb.AppendLine(new string('=', 48));
        foreach (CeviriKaydi k in _kayitlar)
        {
            sb.AppendLine($"[{k.Tarih:dd.MM.yyyy HH:mm}] {k.KaynakDil.ToUpperInvariant()} -> {k.HedefDil.ToUpperInvariant()}");
            sb.AppendLine($"  Kaynak : {k.KaynakMetin}");
            sb.AppendLine($"  Çeviri : {k.CevrilenMetin}");
            sb.AppendLine();
        }
        File.WriteAllText(hedefYol, sb.ToString(), Encoding.UTF8);
    }

    private void Kaydet()
    {
        string? dir = Path.GetDirectoryName(DosyaYolu);
        if (!string.IsNullOrWhiteSpace(dir)) Directory.CreateDirectory(dir);
        string json = JsonSerializer.Serialize(_kayitlar, JsonOptions);
        File.WriteAllText(DosyaYolu, json, Encoding.UTF8);
    }
}
