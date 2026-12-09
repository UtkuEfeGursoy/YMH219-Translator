#nullable enable
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Net;
using System.Net.Http;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using YMH219_Translator.Models;

namespace YMH219_Translator.Services;

/// <summary>
/// MyMemory REST API üzerinden asenkron çeviri isteği gönderen ve JSON yanıtını çözümleyen servis.
/// </summary>
public class CeviriServisi : IDisposable
{
    private const string DefaultBaseUrl = "https://api.mymemory.translated.net/get";

    private readonly HttpClient _httpClient;
    private readonly bool _ownsHttpClient;
    private readonly string _baseUrl;

    public CeviriServisi(HttpClient? httpClient = null, string? baseUrl = null, TimeSpan? timeout = null)
    {
        if (httpClient is null)
        {
            _httpClient = new HttpClient
            {
                Timeout = timeout ?? TimeSpan.FromSeconds(10)
            };
            _httpClient.DefaultRequestHeaders.UserAgent.ParseAdd("YMH219-Translator/1.0");
            _ownsHttpClient = true;
        }
        else
        {
            _httpClient = httpClient;
            _ownsHttpClient = false;
        }

        _baseUrl = string.IsNullOrWhiteSpace(baseUrl) ? DefaultBaseUrl : baseUrl.TrimEnd('/');
    }

    public async Task<CeviriSonucu> CevirAsync(
        string metin,
        string kaynakKod,
        string hedefKod,
        CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(metin))
        {
            return new CeviriSonucu(false, string.Empty, "Lütfen çevrilecek bir metin girin.", 0, Array.Empty<SozlukOnerisi>());
        }

        if (string.Equals(kaynakKod, hedefKod, StringComparison.OrdinalIgnoreCase))
        {
            return new CeviriSonucu(false, string.Empty, "Kaynak ve hedef dil aynı olamaz. Farklı bir hedef dil seçin.", 0, Array.Empty<SozlukOnerisi>());
        }

        string trimmed = metin.Trim();
        string requestUrl = $"{_baseUrl}?q={Uri.EscapeDataString(trimmed)}&langpair={Uri.EscapeDataString(kaynakKod)}|{Uri.EscapeDataString(hedefKod)}";
        Stopwatch sw = Stopwatch.StartNew();

        try
        {
            using HttpResponseMessage response = await _httpClient.GetAsync(requestUrl, ct).ConfigureAwait(false);
            string json = await response.Content.ReadAsStringAsync(ct).ConfigureAwait(false);
            sw.Stop();

            if (!response.IsSuccessStatusCode)
            {
                string detail = response.StatusCode == HttpStatusCode.TooManyRequests
                    ? "API günlük istek limitine ulaşıldı (HTTP 429). Lütfen kısa süre sonra tekrar deneyin."
                    : $"Çeviri sunucusu hata döndürdü (HTTP {(int)response.StatusCode}).";
                return new CeviriSonucu(false, string.Empty, detail, sw.ElapsedMilliseconds, Array.Empty<SozlukOnerisi>());
            }

            return ParseMyMemoryResponse(json, sw.ElapsedMilliseconds);
        }
        catch (OperationCanceledException) when (ct.IsCancellationRequested)
        {
            sw.Stop();
            return new CeviriSonucu(false, string.Empty, "Çeviri isteği kullanıcı tarafından iptal edildi.", sw.ElapsedMilliseconds, Array.Empty<SozlukOnerisi>());
        }
        catch (TaskCanceledException)
        {
            sw.Stop();
            return new CeviriSonucu(false, string.Empty, "Çeviri servisine bağlanırken zaman aşımı oluştu. İnternet bağlantınızı kontrol edin.", sw.ElapsedMilliseconds, Array.Empty<SozlukOnerisi>());
        }
        catch (HttpRequestException ex)
        {
            sw.Stop();
            return new CeviriSonucu(
                false,
                string.Empty,
                $"Çeviri servisine ulaşılamadı (çevrimdışı veya ağ hatası): {ex.Message}",
                sw.ElapsedMilliseconds,
                Array.Empty<SozlukOnerisi>());
        }
        catch (JsonException)
        {
            sw.Stop();
            return new CeviriSonucu(false, string.Empty, "Çeviri servisinden beklenen JSON biçiminde yanıt alınamadı.", sw.ElapsedMilliseconds, Array.Empty<SozlukOnerisi>());
        }
        catch (Exception ex)
        {
            sw.Stop();
            return new CeviriSonucu(false, string.Empty, $"Beklenmeyen çeviri hatası: {ex.Message}", sw.ElapsedMilliseconds, Array.Empty<SozlukOnerisi>());
        }
    }

    private static CeviriSonucu ParseMyMemoryResponse(string json, long elapsedMs)
    {
        using JsonDocument doc = JsonDocument.Parse(json);
        JsonElement root = doc.RootElement;

        int apiStatus = 200;
        if (root.TryGetProperty("responseStatus", out JsonElement statusEl))
        {
            if (statusEl.ValueKind == JsonValueKind.Number && statusEl.TryGetInt32(out int num))
                apiStatus = num;
            else if (statusEl.ValueKind == JsonValueKind.String && int.TryParse(statusEl.GetString(), out int parsed))
                apiStatus = parsed;
        }

        string translated = string.Empty;
        if (root.TryGetProperty("responseData", out JsonElement dataEl) &&
            dataEl.TryGetProperty("translatedText", out JsonElement txtEl))
        {
            translated = WebUtility.HtmlDecode(txtEl.GetString() ?? string.Empty).Trim();
        }

        if (apiStatus != 200 || string.IsNullOrWhiteSpace(translated))
        {
            string details = root.TryGetProperty("responseDetails", out JsonElement detEl)
                ? detEl.GetString() ?? "Bilinmeyen servis hatası"
                : "Çeviri metni alınamadı.";
            return new CeviriSonucu(false, string.Empty, $"API hatası ({apiStatus}): {details}", elapsedMs, Array.Empty<SozlukOnerisi>());
        }

        List<SozlukOnerisi> oneriler = new();
        HashSet<string> seen = new(StringComparer.OrdinalIgnoreCase);

        if (root.TryGetProperty("matches", out JsonElement matchesEl) && matchesEl.ValueKind == JsonValueKind.Array)
        {
            foreach (JsonElement match in matchesEl.EnumerateArray())
            {
                string segment = match.TryGetProperty("segment", out JsonElement segEl)
                    ? WebUtility.HtmlDecode(segEl.GetString() ?? string.Empty).Trim()
                    : string.Empty;
                string trans = match.TryGetProperty("translation", out JsonElement trEl)
                    ? WebUtility.HtmlDecode(trEl.GetString() ?? string.Empty).Trim()
                    : string.Empty;

                if (string.IsNullOrWhiteSpace(trans) || !seen.Add(trans))
                {
                    continue;
                }

                double matchScore = 0.0;
                if (match.TryGetProperty("match", out JsonElement scEl))
                {
                    if (scEl.ValueKind == JsonValueKind.Number && scEl.TryGetDouble(out double d))
                        matchScore = d;
                    else if (scEl.ValueKind == JsonValueKind.String &&
                             double.TryParse(scEl.GetString(), NumberStyles.Float, CultureInfo.InvariantCulture, out double ds))
                        matchScore = ds;
                }

                string source = match.TryGetProperty("created-by", out JsonElement srcEl)
                    ? srcEl.GetString() ?? "MyMemory"
                    : "MyMemory";

                oneriler.Add(new SozlukOnerisi(segment, trans, Math.Clamp(matchScore * 100.0, 0.0, 100.0), string.IsNullOrWhiteSpace(source) ? "MyMemory" : source));
                if (oneriler.Count >= 6) break;
            }
        }

        return new CeviriSonucu(true, translated, string.Empty, elapsedMs, oneriler);
    }

    public void Dispose()
    {
        if (_ownsHttpClient)
        {
            _httpClient.Dispose();
        }
    }
}
