#nullable enable
using System;
using System.Drawing;
using System.Windows.Forms;
using YMH219_Translator.UI;

namespace YMH219_Translator;

partial class MainForm
{
    private System.ComponentModel.IContainer? components = null;
    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null)) components.Dispose();
        base.Dispose(disposing);
    }

    // Zero top bar: Left History & Quick Pairs Rail + Right Translation & Dictionary Stage
    private Panel pnlRail = null!;
    private Label lblBrand = null!;
    private Label lblApiBadge = null!;
    private Label lblHizliBaslik = null!;
    private LinguaButton btnPairTrEn = null!;
    private LinguaButton btnPairEnTr = null!;
    private LinguaButton btnPairTrDe = null!;
    private Label lblGecmisBaslik = null!;
    private ListBox lstGecmis = null!;
    private LinguaButton btnDisaAktar = null!;
    private LinguaButton btnGecmisTemizle = null!;

    private Panel pnlStage = null!;
    private ComboBox cmbKaynak = null!;
    private LinguaButton btnDegistir = null!;
    private ComboBox cmbHedef = null!;
    private LinguaButton btnCevir = null!;

    private LinguaPanel cardKaynak = null!;
    private Label lblKaynakBaslik = null!;
    private Label lblKarakter = null!;
    private LinguaButton btnKaynakTemizle = null!;
    private TextBox txtKaynak = null!;

    private LinguaPanel cardHedef = null!;
    private Label lblHedefBaslik = null!;
    private LinguaButton btnKopyala = null!;
    private LinguaButton btnSesliOku = null!;
    private TextBox txtHedef = null!;

    private LinguaPanel cardSozluk = null!;
    private Label lblSozlukBaslik = null!;
    private Label lblOneriSayi = null!;
    private ListBox lstOneriler = null!;

    private Label lblDurumBanner = null!;

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();

        pnlRail = new Panel();
        lblBrand = new Label();
        lblApiBadge = new Label();
        lblHizliBaslik = new Label();
        btnPairTrEn = new LinguaButton();
        btnPairEnTr = new LinguaButton();
        btnPairTrDe = new LinguaButton();
        lblGecmisBaslik = new Label();
        lstGecmis = new ListBox();
        btnDisaAktar = new LinguaButton();
        btnGecmisTemizle = new LinguaButton();

        pnlStage = new Panel();
        cmbKaynak = new ComboBox();
        btnDegistir = new LinguaButton();
        cmbHedef = new ComboBox();
        btnCevir = new LinguaButton();

        cardKaynak = new LinguaPanel();
        lblKaynakBaslik = new Label();
        lblKarakter = new Label();
        btnKaynakTemizle = new LinguaButton();
        txtKaynak = new TextBox();

        cardHedef = new LinguaPanel();
        lblHedefBaslik = new Label();
        btnKopyala = new LinguaButton();
        btnSesliOku = new LinguaButton();
        txtHedef = new TextBox();

        cardSozluk = new LinguaPanel();
        lblSozlukBaslik = new Label();
        lblOneriSayi = new Label();
        lstOneriler = new ListBox();

        lblDurumBanner = new Label();

        pnlRail.SuspendLayout();
        pnlStage.SuspendLayout();
        cardKaynak.SuspendLayout();
        cardHedef.SuspendLayout();
        cardSozluk.SuspendLayout();
        SuspendLayout();

        // Left Rail (290px fixed dock)
        pnlRail.Dock = DockStyle.Left;
        pnlRail.Width = 290;
        pnlRail.BackColor = LinguaTheme.RailBg;
        pnlRail.Padding = new Padding(14);
        pnlRail.Controls.AddRange(new Control[]
        {
            lblBrand, lblApiBadge, lblHizliBaslik,
            btnPairTrEn, btnPairEnTr, btnPairTrDe,
            lblGecmisBaslik, lstGecmis, btnDisaAktar, btnGecmisTemizle
        });
        pnlRail.Resize += (_, _) => LayoutRail();

        lblBrand.Location = new Point(14, 14);
        lblBrand.Size = new Size(262, 22);
        lblBrand.Font = new Font("Consolas", 11.5F, FontStyle.Bold);
        lblBrand.ForeColor = LinguaTheme.Sky;
        lblBrand.Text = "LINGUAFLOW // API";

        lblApiBadge.Location = new Point(14, 42);
        lblApiBadge.Size = new Size(262, 26);
        lblApiBadge.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
        lblApiBadge.BackColor = LinguaTheme.SkySoft;
        lblApiBadge.ForeColor = Color.FromArgb(186, 230, 253);
        lblApiBadge.TextAlign = ContentAlignment.MiddleCenter;
        lblApiBadge.Text = "MyMemory REST API • Hazır";

        lblHizliBaslik.Location = new Point(14, 82);
        lblHizliBaslik.Size = new Size(262, 18);
        lblHizliBaslik.Font = new Font("Segoe UI", 8.2F, FontStyle.Bold);
        lblHizliBaslik.ForeColor = LinguaTheme.TextDim;
        lblHizliBaslik.Text = "HIZLI DİL ÇİFTLERİ";

        btnPairTrEn.Variant = LinguaBtnVariant.Secondary;
        btnPairTrEn.Location = new Point(14, 104);
        btnPairTrEn.Size = new Size(82, 32);
        btnPairTrEn.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
        btnPairTrEn.Text = "TR → EN";
        btnPairTrEn.Click += (_, _) => SelectQuickPair("tr", "en");

        btnPairEnTr.Variant = LinguaBtnVariant.Secondary;
        btnPairEnTr.Location = new Point(104, 104);
        btnPairEnTr.Size = new Size(82, 32);
        btnPairEnTr.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
        btnPairEnTr.Text = "EN → TR";
        btnPairEnTr.Click += (_, _) => SelectQuickPair("en", "tr");

        btnPairTrDe.Variant = LinguaBtnVariant.Secondary;
        btnPairTrDe.Location = new Point(194, 104);
        btnPairTrDe.Size = new Size(82, 32);
        btnPairTrDe.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
        btnPairTrDe.Text = "TR → DE";
        btnPairTrDe.Click += (_, _) => SelectQuickPair("tr", "de");

        lblGecmisBaslik.Location = new Point(14, 150);
        lblGecmisBaslik.Size = new Size(262, 18);
        lblGecmisBaslik.Font = new Font("Segoe UI", 8.2F, FontStyle.Bold);
        lblGecmisBaslik.ForeColor = LinguaTheme.Sky;
        lblGecmisBaslik.Text = "ÇEVİRİ GEÇMİŞİ";

        lstGecmis.Location = new Point(14, 174);
        lstGecmis.Size = new Size(262, 460);
        lstGecmis.BorderStyle = BorderStyle.None;
        lstGecmis.BackColor = LinguaTheme.RailBg;
        lstGecmis.DrawMode = DrawMode.OwnerDrawFixed;
        lstGecmis.ItemHeight = 66;
        lstGecmis.IntegralHeight = false;
        lstGecmis.DrawItem += LstGecmis_DrawItem;
        lstGecmis.SelectedIndexChanged += LstGecmis_SelectedIndexChanged;

        btnDisaAktar.Variant = LinguaBtnVariant.Secondary;
        btnDisaAktar.Location = new Point(14, 668);
        btnDisaAktar.Size = new Size(126, 36);
        btnDisaAktar.Text = "Dışa Aktar";
        btnDisaAktar.Click += BtnDisaAktar_Click;

        btnGecmisTemizle.Variant = LinguaBtnVariant.Rose;
        btnGecmisTemizle.Location = new Point(150, 668);
        btnGecmisTemizle.Size = new Size(126, 36);
        btnGecmisTemizle.Text = "Temizle";
        btnGecmisTemizle.Click += BtnGecmisTemizle_Click;

        // Right Stage
        pnlStage.Dock = DockStyle.Fill;
        pnlStage.BackColor = LinguaTheme.StageBg;
        pnlStage.Controls.AddRange(new Control[]
        {
            cmbKaynak, btnDegistir, cmbHedef, btnCevir,
            cardKaynak, cardHedef, cardSozluk, lblDurumBanner
        });
        pnlStage.Resize += (_, _) => LayoutStage();

        cmbKaynak.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbKaynak.FlatStyle = FlatStyle.Flat;
        cmbKaynak.BackColor = LinguaTheme.CardBg;
        cmbKaynak.ForeColor = LinguaTheme.TextBright;
        cmbKaynak.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        cmbKaynak.Location = new Point(20, 18);
        cmbKaynak.Size = new Size(210, 32);

        btnDegistir.Variant = LinguaBtnVariant.Secondary;
        btnDegistir.Location = new Point(240, 16);
        btnDegistir.Size = new Size(46, 34);
        btnDegistir.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        btnDegistir.Text = "⇄";
        btnDegistir.Click += BtnDegistir_Click;

        cmbHedef.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbHedef.FlatStyle = FlatStyle.Flat;
        cmbHedef.BackColor = LinguaTheme.CardBg;
        cmbHedef.ForeColor = LinguaTheme.TextBright;
        cmbHedef.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        cmbHedef.Location = new Point(296, 18);
        cmbHedef.Size = new Size(210, 32);

        btnCevir.Variant = LinguaBtnVariant.Sky;
        btnCevir.Location = new Point(710, 14);
        btnCevir.Size = new Size(160, 38);
        btnCevir.Text = "Asenkron Çevir";
        btnCevir.Click += BtnCevir_Click;

        // Source Card
        cardKaynak.FillColor = LinguaTheme.CardBg;
        cardKaynak.BorderColor = LinguaTheme.CardBorder;
        cardKaynak.Padding = new Padding(12);
        cardKaynak.Controls.AddRange(new Control[] { lblKaynakBaslik, lblKarakter, btnKaynakTemizle, txtKaynak });

        lblKaynakBaslik.Location = new Point(12, 10);
        lblKaynakBaslik.Size = new Size(140, 22);
        lblKaynakBaslik.BackColor = LinguaTheme.CardBg;
        lblKaynakBaslik.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
        lblKaynakBaslik.ForeColor = LinguaTheme.Sky;
        lblKaynakBaslik.Text = "KAYNAK METİN";

        lblKarakter.Location = new Point(150, 10);
        lblKarakter.Size = new Size(110, 22);
        lblKarakter.BackColor = LinguaTheme.CardBg;
        lblKarakter.Font = new Font("Consolas", 8.5F);
        lblKarakter.ForeColor = LinguaTheme.TextDim;
        lblKarakter.TextAlign = ContentAlignment.MiddleRight;
        lblKarakter.Text = "0 karakter";

        btnKaynakTemizle.Variant = LinguaBtnVariant.Ghost;
        btnKaynakTemizle.Location = new Point(320, 6);
        btnKaynakTemizle.Size = new Size(82, 28);
        btnKaynakTemizle.Font = new Font("Segoe UI", 8.2F, FontStyle.Bold);
        btnKaynakTemizle.Text = "Temizle";
        btnKaynakTemizle.Click += (_, _) =>
        {
            txtKaynak.Clear();
            txtHedef.Clear();
            lstOneriler.Items.Clear();
            lblOneriSayi.Text = "0 eşleşme";
            txtKaynak.Focus();
        };

        txtKaynak.Multiline = true;
        txtKaynak.BorderStyle = BorderStyle.None;
        txtKaynak.BackColor = LinguaTheme.InputBg;
        txtKaynak.ForeColor = LinguaTheme.TextBright;
        txtKaynak.Font = new Font("Segoe UI", 10.5F);
        txtKaynak.ScrollBars = ScrollBars.Vertical;
        txtKaynak.PlaceholderText = "Çevirmek istediğiniz kelime veya cümleyi yazın (Ctrl+Enter)...";
        txtKaynak.TextChanged += (_, _) => lblKarakter.Text = $"{txtKaynak.Text.Length} karakter";
        txtKaynak.KeyDown += TxtKaynak_KeyDown;

        // Target Card
        cardHedef.FillColor = LinguaTheme.CardBg;
        cardHedef.BorderColor = LinguaTheme.CardBorder;
        cardHedef.Padding = new Padding(12);
        cardHedef.Controls.AddRange(new Control[] { lblHedefBaslik, btnKopyala, btnSesliOku, txtHedef });

        lblHedefBaslik.Location = new Point(12, 10);
        lblHedefBaslik.Size = new Size(150, 22);
        lblHedefBaslik.BackColor = LinguaTheme.CardBg;
        lblHedefBaslik.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
        lblHedefBaslik.ForeColor = LinguaTheme.Emerald;
        lblHedefBaslik.Text = "ÇEVİRİ SONUCU";

        btnKopyala.Variant = LinguaBtnVariant.Ghost;
        btnKopyala.Location = new Point(220, 6);
        btnKopyala.Size = new Size(82, 28);
        btnKopyala.Font = new Font("Segoe UI", 8.2F, FontStyle.Bold);
        btnKopyala.Text = "Kopyala";
        btnKopyala.Click += BtnKopyala_Click;

        btnSesliOku.Variant = LinguaBtnVariant.Emerald;
        btnSesliOku.Location = new Point(310, 6);
        btnSesliOku.Size = new Size(92, 28);
        btnSesliOku.Font = new Font("Segoe UI", 8.2F, FontStyle.Bold);
        btnSesliOku.Text = "Sesli Oku";
        btnSesliOku.Click += BtnSesliOku_Click;

        txtHedef.Multiline = true;
        txtHedef.ReadOnly = true;
        txtHedef.BorderStyle = BorderStyle.None;
        txtHedef.BackColor = LinguaTheme.InputBg;
        txtHedef.ForeColor = LinguaTheme.TextBright;
        txtHedef.Font = new Font("Segoe UI", 10.5F);
        txtHedef.ScrollBars = ScrollBars.Vertical;

        // Dictionary Card
        cardSozluk.FillColor = LinguaTheme.CardBg;
        cardSozluk.BorderColor = LinguaTheme.CardBorder;
        cardSozluk.Padding = new Padding(12);
        cardSozluk.Controls.AddRange(new Control[] { lblSozlukBaslik, lblOneriSayi, lstOneriler });

        lblSozlukBaslik.Location = new Point(12, 10);
        lblSozlukBaslik.Size = new Size(360, 20);
        lblSozlukBaslik.BackColor = LinguaTheme.CardBg;
        lblSozlukBaslik.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
        lblSozlukBaslik.ForeColor = LinguaTheme.Sky;
        lblSozlukBaslik.UseMnemonic = false;
        lblSozlukBaslik.Text = "SÖZLÜK & ALTERNATİF ÖNERİLER";

        lblOneriSayi.Location = new Point(400, 10);
        lblOneriSayi.Size = new Size(160, 20);
        lblOneriSayi.BackColor = LinguaTheme.CardBg;
        lblOneriSayi.Font = new Font("Consolas", 8.5F);
        lblOneriSayi.ForeColor = LinguaTheme.TextDim;
        lblOneriSayi.TextAlign = ContentAlignment.MiddleRight;
        lblOneriSayi.Text = "0 eşleşme";

        lstOneriler.BorderStyle = BorderStyle.None;
        lstOneriler.BackColor = LinguaTheme.CardBg;
        lstOneriler.DrawMode = DrawMode.OwnerDrawFixed;
        lstOneriler.ItemHeight = 50;
        lstOneriler.IntegralHeight = false;
        lstOneriler.DrawItem += LstOneriler_DrawItem;

        // Status / Error Banner
        lblDurumBanner.BackColor = LinguaTheme.CardBg;
        lblDurumBanner.ForeColor = LinguaTheme.TextDim;
        lblDurumBanner.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblDurumBanner.TextAlign = ContentAlignment.MiddleLeft;
        lblDurumBanner.Padding = new Padding(12, 0, 12, 0);
        lblDurumBanner.Text = "MyMemory REST API hazır — Çevirmek istediğiniz metni girin.";

        // Form
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = LinguaTheme.StageBg;
        ClientSize = new Size(1180, 720);
        MinimumSize = new Size(980, 600);
        Controls.Add(pnlStage);
        Controls.Add(pnlRail);
        Name = "MainForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "YMH 219 — LinguaFlow Çok Dilli Sözlük & Çeviri";
        Load += MainForm_Load;
        FormClosing += MainForm_FormClosing;

        pnlRail.ResumeLayout(false);
        pnlStage.ResumeLayout(false);
        cardKaynak.ResumeLayout(false);
        cardKaynak.PerformLayout();
        cardHedef.ResumeLayout(false);
        cardHedef.PerformLayout();
        cardSozluk.ResumeLayout(false);
        ResumeLayout(false);

        LayoutRail();
        LayoutStage();
    }

    private void LayoutRail()
    {
        int btnY = Math.Max(260, pnlRail.ClientSize.Height - 50);
        btnDisaAktar.Top = btnY;
        btnGecmisTemizle.Top = btnY;
        lstGecmis.Height = Math.Max(80, btnY - lstGecmis.Top - 12);
    }

    private void LayoutStage()
    {
        int pad = 20;
        int w = Math.Max(500, pnlStage.ClientSize.Width - (pad * 2));
        int h = Math.Max(480, pnlStage.ClientSize.Height);

        btnCevir.Location = new Point(pad + w - btnCevir.Width, 14);
        int selectorAvail = Math.Max(220, w - btnCevir.Width - btnDegistir.Width - 36);
        int cmbW = Math.Clamp(selectorAvail / 2, 130, 240);
        cmbKaynak.Location = new Point(pad, 18);
        cmbKaynak.Width = cmbW;
        btnDegistir.Location = new Point(cmbKaynak.Right + 10, 16);
        cmbHedef.Location = new Point(btnDegistir.Right + 10, 18);
        cmbHedef.Width = cmbW;

        int dualY = 66;
        int dualH = Math.Clamp((h - 170) / 2, 175, 290);
        int halfW = (w - 14) / 2;

        cardKaynak.SetBounds(pad, dualY, halfW, dualH);
        btnKaynakTemizle.Location = new Point(cardKaynak.Width - btnKaynakTemizle.Width - 12, 8);
        lblKarakter.Location = new Point(btnKaynakTemizle.Left - lblKarakter.Width - 8, 10);
        txtKaynak.SetBounds(12, 42, cardKaynak.Width - 24, cardKaynak.Height - 54);

        cardHedef.SetBounds(pad + halfW + 14, dualY, w - halfW - 14, dualH);
        btnSesliOku.Location = new Point(cardHedef.Width - btnSesliOku.Width - 12, 8);
        btnKopyala.Location = new Point(btnSesliOku.Left - btnKopyala.Width - 8, 8);
        txtHedef.SetBounds(12, 42, cardHedef.Width - 24, cardHedef.Height - 54);

        int bannerH = 38;
        int bannerY = h - pad - bannerH;
        lblDurumBanner.SetBounds(pad, bannerY, w, bannerH);

        int dictY = dualY + dualH + 14;
        int dictH = Math.Max(110, bannerY - dictY - 12);
        cardSozluk.SetBounds(pad, dictY, w, dictH);
        lblOneriSayi.Location = new Point(cardSozluk.Width - lblOneriSayi.Width - 12, 10);
        lstOneriler.SetBounds(12, 36, cardSozluk.Width - 24, cardSozluk.Height - 46);
    }
}
