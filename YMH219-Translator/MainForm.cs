#nullable enable
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using YMH219_Translator.Models;
using YMH219_Translator.Services;
using YMH219_Translator.UI;

namespace YMH219_Translator;

public partial class MainForm : Form
{
    private CeviriServisi _ceviriServisi;
    private readonly GecmisServisi _gecmisServisi;
    private readonly SesliOkumaServisi _sesliOkumaServisi;
    private CancellationTokenSource? _activeCts;

    private readonly Font _cardTitleFont = new("Segoe UI", 9.2F, FontStyle.Bold);
    private readonly Font _cardSubFont = new("Segoe UI", 8.2F, FontStyle.Regular);
    private readonly Font _badgeMonoFont = new("Consolas", 8.5F, FontStyle.Bold);

    public MainForm()
    {
        InitializeComponent();
        _ceviriServisi = new CeviriServisi();
        _gecmisServisi = new GecmisServisi();
        _sesliOkumaServisi = new SesliOkumaServisi();
        PopulateLanguageCombos();
    }

    private void PopulateLanguageCombos()
    {
        foreach (DilSecenegi dil in DilSecenegi.VarsayilanDiller)
        {
            cmbKaynak.Items.Add(dil);
            cmbHedef.Items.Add(dil);
        }

        cmbKaynak.SelectedIndex = 0; // Türkçe
        cmbHedef.SelectedIndex = 1;  // İngilizce
    }

    private async void MainForm_Load(object? sender, EventArgs e)
    {
        _gecmisServisi.Yukle();
        RefreshHistoryList();

        string[] args = Environment.GetCommandLineArgs();
        if (Array.Exists(args, a => a == "--demo-live"))
        {
            cmbKaynak.SelectedIndex = 0;
            cmbHedef.SelectedIndex = 1;
            txtKaynak.Text = "Nesne tabanlı programlama ile asenkron web API entegrasyonu geliştiriyoruz.";
            await ExecuteTranslationAsync();
        }
        else if (Array.Exists(args, a => a == "--demo-offline"))
        {
            cmbKaynak.SelectedIndex = 0;
            cmbHedef.SelectedIndex = 1;
            txtKaynak.Text = "Çevrimdışı ağ bağlantısı hata kontrolü testi";
            if (_gecmisServisi.Kayitlar.Count == 0)
            {
                _gecmisServisi.Ekle(new CeviriKaydi
                {
                    KaynakDil = "tr",
                    HedefDil = "en",
                    KaynakMetin = "Yapay zeka ve görüntü işleme",
                    CevrilenMetin = "Artificial intelligence and image processing"
                });
                RefreshHistoryList();
            }

            _ceviriServisi.Dispose();
            _ceviriServisi = new CeviriServisi(baseUrl: "http://127.0.0.1:1/get", timeout: TimeSpan.FromSeconds(2));
            await ExecuteTranslationAsync();
        }
    }

    private void SelectQuickPair(string srcCode, string dstCode)
    {
        SelectComboByCode(cmbKaynak, srcCode);
        SelectComboByCode(cmbHedef, dstCode);
        SetBanner($"Dil çifti seçildi: {srcCode.ToUpperInvariant()} → {dstCode.ToUpperInvariant()}", LinguaTheme.CardBg, LinguaTheme.TextBright);
    }

    private static void SelectComboByCode(ComboBox combo, string code)
    {
        for (int i = 0; i < combo.Items.Count; i++)
        {
            if (combo.Items[i] is DilSecenegi d && string.Equals(d.Kod, code, StringComparison.OrdinalIgnoreCase))
            {
                combo.SelectedIndex = i;
                return;
            }
        }
    }

    private void BtnDegistir_Click(object? sender, EventArgs e)
    {
        int srcIdx = cmbKaynak.SelectedIndex;
        cmbKaynak.SelectedIndex = cmbHedef.SelectedIndex;
        cmbHedef.SelectedIndex = srcIdx;

        if (!string.IsNullOrWhiteSpace(txtHedef.Text))
        {
            string prevOut = txtHedef.Text;
            txtHedef.Text = txtKaynak.Text;
            txtKaynak.Text = prevOut;
        }
    }

    private async void BtnCevir_Click(object? sender, EventArgs e) => await ExecuteTranslationAsync();

    private async void TxtKaynak_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.Control && e.KeyCode == Keys.Enter)
        {
            e.SuppressKeyPress = true;
            await ExecuteTranslationAsync();
        }
    }

    private async Task ExecuteTranslationAsync()
    {
        if (cmbKaynak.SelectedItem is not DilSecenegi src || cmbHedef.SelectedItem is not DilSecenegi dst)
        {
            return;
        }

        _activeCts?.Cancel();
        _activeCts?.Dispose();
        _activeCts = new CancellationTokenSource();
        CancellationToken ct = _activeCts.Token;

        SetLoadingState(true, src, dst);
        CeviriSonucu sonuc = await _ceviriServisi.CevirAsync(txtKaynak.Text, src.Kod, dst.Kod, ct);
        SetLoadingState(false, src, dst);

        if (!sonuc.Basarili)
        {
            lblApiBadge.BackColor = LinguaTheme.RoseSoft;
            lblApiBadge.ForeColor = Color.FromArgb(254, 205, 211);
            lblApiBadge.Text = "Bağlantı / İstek Hatası";
            SetBanner($"Hata: {sonuc.HataMesaji}", LinguaTheme.RoseSoft, Color.FromArgb(254, 205, 211));
            return;
        }

        txtHedef.Text = sonuc.CevrilenMetin;
        PopulateMatches(sonuc.Oneriler);

        _gecmisServisi.Ekle(new CeviriKaydi
        {
            KaynakDil = src.Kod,
            HedefDil = dst.Kod,
            KaynakMetin = txtKaynak.Text.Trim(),
            CevrilenMetin = sonuc.CevrilenMetin
        });
        RefreshHistoryList();

        lblApiBadge.BackColor = LinguaTheme.EmeraldSoft;
        lblApiBadge.ForeColor = Color.FromArgb(167, 243, 208);
        lblApiBadge.Text = $"API Yanıtı • {sonuc.GecikmeMs} ms";
        SetBanner($"Başarılı ({src.KisaKod} → {dst.KisaKod}) • {sonuc.GecikmeMs} ms • {sonuc.Oneriler.Count} sözlük önerisi",
            LinguaTheme.EmeraldSoft, Color.FromArgb(167, 243, 208));
    }

    private void SetLoadingState(bool loading, DilSecenegi src, DilSecenegi dst)
    {
        btnCevir.Enabled = !loading;
        btnDegistir.Enabled = !loading;
        btnCevir.Text = loading ? "Çevriliyor..." : "Asenkron Çevir";

        if (loading)
        {
            lblApiBadge.BackColor = LinguaTheme.SkySoft;
            lblApiBadge.ForeColor = Color.FromArgb(186, 230, 253);
            lblApiBadge.Text = $"İstek Gönderiliyor ({src.KisaKod} → {dst.KisaKod})";
            SetBanner("MyMemory API sunucusuna asenkron istek gönderiliyor (arayüz aktif)...", LinguaTheme.SkySoft, LinguaTheme.TextBright);
        }
    }

    private void SetBanner(string message, Color bg, Color fg)
    {
        lblDurumBanner.BackColor = bg;
        lblDurumBanner.ForeColor = fg;
        lblDurumBanner.Text = message;
    }

    private void PopulateMatches(System.Collections.Generic.IReadOnlyList<SozlukOnerisi> oneriler)
    {
        lstOneriler.BeginUpdate();
        try
        {
            lstOneriler.Items.Clear();
            foreach (SozlukOnerisi oneri in oneriler)
            {
                lstOneriler.Items.Add(oneri);
            }
            lblOneriSayi.Text = $"{oneriler.Count} eşleşme";
        }
        finally
        {
            lstOneriler.EndUpdate();
        }
    }

    private void RefreshHistoryList()
    {
        lstGecmis.BeginUpdate();
        try
        {
            lstGecmis.Items.Clear();
            foreach (CeviriKaydi kayit in _gecmisServisi.Kayitlar)
            {
                lstGecmis.Items.Add(kayit);
            }
        }
        finally
        {
            lstGecmis.EndUpdate();
        }
    }

    private void LstGecmis_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (lstGecmis.SelectedItem is not CeviriKaydi kayit) return;

        SelectComboByCode(cmbKaynak, kayit.KaynakDil);
        SelectComboByCode(cmbHedef, kayit.HedefDil);
        txtKaynak.Text = kayit.KaynakMetin;
        txtHedef.Text = kayit.CevrilenMetin;
    }

    private void BtnKopyala_Click(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtHedef.Text)) return;
        Clipboard.SetText(txtHedef.Text);
        SetBanner("Çeviri metni panoya kopyalandı.", LinguaTheme.SkySoft, Color.FromArgb(186, 230, 253));
    }

    private void BtnSesliOku_Click(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtHedef.Text))
        {
            SetBanner("Seslendirilecek çeviri metni bulunamadı.", LinguaTheme.RoseSoft, Color.FromArgb(254, 205, 211));
            return;
        }

        string hedefKod = (cmbHedef.SelectedItem as DilSecenegi)?.Kod ?? "en";
        string? err = _sesliOkumaServisi.Oku(txtHedef.Text, hedefKod);
        if (err is null)
        {
            SetBanner($"Sesli okuma oynatılıyor ({hedefKod.ToUpperInvariant()})...", LinguaTheme.EmeraldSoft, Color.FromArgb(167, 243, 208));
        }
        else
        {
            SetBanner(err, LinguaTheme.RoseSoft, Color.FromArgb(254, 205, 211));
        }
    }

    private void BtnDisaAktar_Click(object? sender, EventArgs e)
    {
        if (_gecmisServisi.Kayitlar.Count == 0)
        {
            MessageBox.Show("Dışa aktarılacak çeviri geçmişi henüz boş.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        using SaveFileDialog dialog = new()
        {
            Title = "Çeviri Geçmişini Dışa Aktar",
            Filter = "Metin Dosyası (*.txt)|*.txt|JSON Dosyası (*.json)|*.json",
            FileName = $"ceviri_gecmisi_{DateTime.Now:yyyyMMdd_HHmm}.txt"
        };

        if (dialog.ShowDialog() != DialogResult.OK) return;
        _gecmisServisi.DosyayaAktar(dialog.FileName);
        SetBanner($"Geçmiş kaydedildi: {System.IO.Path.GetFileName(dialog.FileName)}", LinguaTheme.EmeraldSoft, Color.FromArgb(167, 243, 208));
    }

    private void BtnGecmisTemizle_Click(object? sender, EventArgs e)
    {
        _gecmisServisi.Temizle();
        RefreshHistoryList();
        SetBanner("Çeviri geçmişi temizlendi.", LinguaTheme.CardBg, LinguaTheme.TextDim);
    }

    private void LstGecmis_DrawItem(object? sender, DrawItemEventArgs e)
    {
        if (e.Index < 0 || e.Index >= lstGecmis.Items.Count) return;
        if (lstGecmis.Items[e.Index] is not CeviriKaydi item) return;

        Graphics g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

        using SolidBrush bg = new(LinguaTheme.RailBg);
        g.FillRectangle(bg, e.Bounds);

        bool selected = (e.State & DrawItemState.Selected) == DrawItemState.Selected;
        Rectangle card = new(e.Bounds.X + 2, e.Bounds.Y + 3, e.Bounds.Width - 6, e.Bounds.Height - 6);
        using GraphicsPath path = LinguaTheme.CreateRoundedRect(card, 8f);
        using SolidBrush cardBg = new(LinguaTheme.CardBg);
        using Pen cardBorder = new(selected ? LinguaTheme.Sky : LinguaTheme.CardBorder, selected ? 1.4f : 1f);
        g.FillPath(cardBg, path);
        g.DrawPath(cardBorder, path);

        string pair = $"{item.KaynakDil.ToUpperInvariant()} → {item.HedefDil.ToUpperInvariant()}";
        TextRenderer.DrawText(g, pair, _badgeMonoFont, new Rectangle(card.X + 10, card.Y + 5, 86, 16), LinguaTheme.Sky,
            TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);
        TextRenderer.DrawText(g, item.Tarih.ToString("HH:mm"), _badgeMonoFont, new Rectangle(card.Right - 60, card.Y + 5, 50, 16), LinguaTheme.TextMuted,
            TextFormatFlags.Right | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);
        TextRenderer.DrawText(g, item.KaynakMetin, _cardTitleFont, new Rectangle(card.X + 10, card.Y + 21, card.Width - 20, 20), LinguaTheme.TextBright,
            TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
        TextRenderer.DrawText(g, item.CevrilenMetin, _cardSubFont, new Rectangle(card.X + 10, card.Y + 41, card.Width - 20, 17), LinguaTheme.TextDim,
            TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
    }

    private void LstOneriler_DrawItem(object? sender, DrawItemEventArgs e)
    {
        if (e.Index < 0 || e.Index >= lstOneriler.Items.Count) return;
        if (lstOneriler.Items[e.Index] is not SozlukOnerisi item) return;

        Graphics g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

        using SolidBrush bg = new(LinguaTheme.CardBg);
        g.FillRectangle(bg, e.Bounds);

        Rectangle card = new(e.Bounds.X + 2, e.Bounds.Y + 2, e.Bounds.Width - 6, e.Bounds.Height - 4);
        using GraphicsPath path = LinguaTheme.CreateRoundedRect(card, 7f);
        using SolidBrush rowBg = new(LinguaTheme.InputBg);
        using Pen rowBorder = new(LinguaTheme.CardBorder, 1f);
        g.FillPath(rowBg, path);
        g.DrawPath(rowBorder, path);

        TextRenderer.DrawText(g, item.Ceviri, _cardTitleFont, new Rectangle(card.X + 10, card.Y + 4, card.Width - 130, 21), LinguaTheme.TextBright,
            TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);

        string sub = string.IsNullOrWhiteSpace(item.Segment) ? item.Kaynak : $"{item.Segment}  •  {item.Kaynak}";
        TextRenderer.DrawText(g, sub, _cardSubFont, new Rectangle(card.X + 10, card.Y + 25, card.Width - 130, 17), LinguaTheme.TextDim,
            TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);

        Color pctCol = item.EslesmeOrani >= 75 ? LinguaTheme.Emerald : LinguaTheme.Sky;
        TextRenderer.DrawText(g, $"%{item.EslesmeOrani:F0}", _badgeMonoFont, new Rectangle(card.Right - 96, card.Y + 5, 86, 18), pctCol,
            TextFormatFlags.Right | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);

        int barW = 76;
        RectangleF track = new(card.Right - barW - 10, card.Y + 26, barW, 5);
        using GraphicsPath tp = LinguaTheme.CreateRoundedRect(track, 2.5f);
        using SolidBrush tb = new(LinguaTheme.CardBg);
        g.FillPath(tb, tp);

        float fw = Math.Max(6f, barW * (float)Math.Clamp(item.EslesmeOrani / 100.0, 0.08, 1.0));
        using GraphicsPath fp = LinguaTheme.CreateRoundedRect(new RectangleF(track.X, track.Y, fw, track.Height), 2.5f);
        using SolidBrush fb = new(pctCol);
        g.FillPath(fb, fp);
    }

    private void MainForm_FormClosing(object? sender, FormClosingEventArgs e)
    {
        _activeCts?.Cancel();
        _activeCts?.Dispose();
        _ceviriServisi.Dispose();
        _sesliOkumaServisi.Dispose();
        _cardTitleFont.Dispose();
        _cardSubFont.Dispose();
        _badgeMonoFont.Dispose();
    }
}
