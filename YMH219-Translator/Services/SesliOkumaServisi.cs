#nullable enable
using System;
using System.IO;
using System.Media;
using System.Runtime.InteropServices;

namespace YMH219_Translator.Services;

/// <summary>
/// Çevrilen metni Windows SAPI/OneCore ses motoruyla harici NuGet paketi gerektirmeden seslendiren servis.
/// </summary>
public class SesliOkumaServisi : IDisposable
{
    private const string OneCoreVoicesPath = @"HKEY_LOCAL_MACHINE\SOFTWARE\Microsoft\Speech_OneCore\Voices";
    private object? _activeVoice;
    private SoundPlayer? _player;

    public string? Oku(string metin, string dilKodu)
    {
        if (string.IsNullOrWhiteSpace(metin)) return "Seslendirilecek metin boş.";

        Durdur();

        try
        {
            Type? voiceType = Type.GetTypeFromProgID("SAPI.SpVoice");
            if (voiceType is null)
            {
                return "Windows SAPI ses sentezleme bileşeni bulunamadı.";
            }

            dynamic voice = Activator.CreateInstance(voiceType)!;
            dynamic? oneCoreToken = FindOneCoreVoiceToken(dilKodu);

            if (oneCoreToken is not null)
            {
                using MemoryStream wav = SynthesizeToWavStream(voice, oneCoreToken, metin);
                _player = new SoundPlayer(wav);
                _player.Play();
                MarshalComObject(oneCoreToken);
                MarshalComObject(voice);
                return null;
            }

            // SAPI5 standart seslerinden dil eşleşmesi ara
            dynamic voices = voice.GetVoices();
            int count = (int)voices.Count;
            for (int i = 0; i < count; i++)
            {
                dynamic token = voices.Item(i);
                string desc = ((string)token.GetDescription()).ToLowerInvariant();
                if (MatchesLanguage(desc, dilKodu))
                {
                    voice.Voice = token;
                    break;
                }
            }

            _activeVoice = voice;
            voice.Speak(metin, 3); // 1 (Async) | 2 (PurgeBeforeSpeak)
            return null;
        }
        catch (Exception ex)
        {
            return $"Sesli okuma başlatılamadı: {ex.Message}";
        }
    }

    public void Durdur()
    {
        if (_player is not null)
        {
            try { _player.Stop(); } catch { }
            _player.Dispose();
            _player = null;
        }

        if (_activeVoice is not null)
        {
            try
            {
                dynamic v = _activeVoice;
                v.Speak(string.Empty, 2);
            }
            catch { }
            MarshalComObject(_activeVoice);
            _activeVoice = null;
        }
    }

    private static dynamic? FindOneCoreVoiceToken(string dilKodu)
    {
        try
        {
            Type? catType = Type.GetTypeFromProgID("SAPI.SpObjectTokenCategory");
            if (catType is null) return null;

            dynamic cat = Activator.CreateInstance(catType)!;
            cat.SetId(OneCoreVoicesPath, false);
            dynamic tokens = cat.EnumerateTokens();
            int count = (int)tokens.Count;

            dynamic? matched = null;
            for (int i = 0; i < count; i++)
            {
                dynamic tok = tokens.Item(i);
                string desc = ((string)tok.GetDescription()).ToLowerInvariant();
                if (MatchesLanguage(desc, dilKodu))
                {
                    matched = tok;
                    break;
                }
                MarshalComObject(tok);
            }

            MarshalComObject(tokens);
            MarshalComObject(cat);
            return matched;
        }
        catch
        {
            return null;
        }
    }

    private static MemoryStream SynthesizeToWavStream(dynamic voice, dynamic token, string metin)
    {
        Type? memType = Type.GetTypeFromProgID("SAPI.SpMemoryStream");
        dynamic mem = Activator.CreateInstance(memType!)!;

        dynamic fmt = mem.Format;
        fmt.Type = 22; // SAFT22kHz16BitMono
        mem.Format = fmt;

        voice.Voice = token;
        voice.AudioOutputStream = mem;
        voice.Speak(metin, 0);

        byte[] pcm = (byte[])mem.GetData();
        voice.AudioOutputStream = null;
        MarshalComObject(mem);

        MemoryStream wav = new(pcm.Length + 44);
        using (BinaryWriter bw = new(wav, System.Text.Encoding.ASCII, leaveOpen: true))
        {
            bw.Write("RIFF".ToCharArray());
            bw.Write(36 + pcm.Length);
            bw.Write("WAVE".ToCharArray());
            bw.Write("fmt ".ToCharArray());
            bw.Write(16);
            bw.Write((short)1);
            bw.Write((short)1);
            bw.Write(22050);
            bw.Write(44100);
            bw.Write((short)2);
            bw.Write((short)16);
            bw.Write("data".ToCharArray());
            bw.Write(pcm.Length);
            bw.Write(pcm);
        }
        wav.Position = 0;
        return wav;
    }

    private static bool MatchesLanguage(string descLower, string dilKodu) => dilKodu.ToLowerInvariant() switch
    {
        "tr" => descLower.Contains("turkish") || descLower.Contains("tolga") || descLower.Contains("türkçe"),
        "en" => descLower.Contains("english") || descLower.Contains("zira") || descLower.Contains("david") || descLower.Contains("mark"),
        "de" => descLower.Contains("german") || descLower.Contains("hedda") || descLower.Contains("stefan"),
        "fr" => descLower.Contains("french") || descLower.Contains("hortense") || descLower.Contains("paul"),
        "es" => descLower.Contains("spanish") || descLower.Contains("helena") || descLower.Contains("pablo"),
        "it" => descLower.Contains("italian") || descLower.Contains("elsa"),
        "ru" => descLower.Contains("russian") || descLower.Contains("irina") || descLower.Contains("pavel"),
        _ => descLower.Contains(dilKodu.ToLowerInvariant())
    };

    private static void MarshalComObject(object? obj)
    {
        if (obj is not null && Marshal.IsComObject(obj))
        {
            try { Marshal.ReleaseComObject(obj); } catch { }
        }
    }

    public void Dispose()
    {
        Durdur();
    }
}
