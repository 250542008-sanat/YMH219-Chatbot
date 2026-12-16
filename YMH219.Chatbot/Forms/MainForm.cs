using YMH219.Chatbot.Models;
using YMH219.Chatbot.Services;

namespace YMH219.Chatbot.Forms;

public partial class MainForm : Form
{
    private readonly IChatServisi _chatServisi;
    private readonly Dictionary<string, string> _rolSablonlari = new()
    {
        ["YMH 219 Ders Asistanı"] =
            "Sen Nesne Tabanlı Programlama (YMH 219) dersi için yardımcı olan, C# ve OOP kavramlarını örneklerle ve anlaşılır Türkçe ile açıklayan bir ders asistanısın.",
        ["Genel Asistan"] =
            "Sen yardımcı, nazik ve net Türkçe yanıtlar veren genel amaçlı bir yapay zeka asistanısın.",
        ["Kod İnceleyici"] =
            "Sen deneyimli bir C# yazılım geliştiricisisin. Verilen kodları OOP ilkeleri, okunabilirlik ve hata yönetimi açısından kısa ve somut önerilerle değerlendirirsin."
    };

    private bool _istekDevamEdiyor;

    public MainForm()
    {
        _chatServisi = new ChatServisi(new SohbetAyarlari());
        InitializeComponent();
        RolSablonlariniDoldur();
    }

    private void RolSablonlariniDoldur()
    {
        cmbRolSablonu.Items.Clear();
        foreach (var rolAdi in _rolSablonlari.Keys)
        {
            cmbRolSablonu.Items.Add(rolAdi);
        }

        if (cmbRolSablonu.Items.Count > 0)
        {
            cmbRolSablonu.SelectedIndex = 0;
        }
    }

    private async void MainForm_Load(object? sender, EventArgs e)
    {
        BilgiMesajiEkle("Hoş geldiniz! Sohbete başlamak için aşağıya bir mesaj yazıp Gönder butonuna basın.");
        await ModelleriYukleAsync(sessiz: true);
    }

    private void CmbRolSablonu_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (cmbRolSablonu.SelectedItem is string seciliRol &&
            _rolSablonlari.TryGetValue(seciliRol, out var talimat))
        {
            txtSistemTalimati.Text = talimat;
            _chatServisi.SistemTalimatiniGuncelle(talimat);
        }
    }

    private async void BtnModelleriYenile_Click(object? sender, EventArgs e)
    {
        await ModelleriYukleAsync(sessiz: false);
    }

    private async Task ModelleriYukleAsync(bool sessiz)
    {
        try
        {
            DurumGuncelle("Ollama modelleri kontrol ediliyor...");
            var modeller = await _chatServisi.ModelleriListeleAsync();

            if (modeller.Count > 0)
            {
                var mevcutSecim = cmbModel.Text;
                cmbModel.Items.Clear();
                foreach (var model in modeller)
                {
                    cmbModel.Items.Add(model);
                }

                cmbModel.Text = modeller.Contains(mevcutSecim) ? mevcutSecim : modeller[0];
                _chatServisi.ModeliGuncelle(cmbModel.Text);
                DurumGuncelle($"Hazır — {modeller.Count} yerel model bulundu.");
            }
            else
            {
                DurumGuncelle("Ollama açık ancak yüklü model bulunamadı (ör. ollama pull llama3.2).");
            }
        }
        catch (ChatServisiException ex)
        {
            DurumGuncelle("Ollama bağlantısı kurulamadı.");
            if (!sessiz)
            {
                MessageBox.Show(ex.Message, "Bağlantı Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }

    private async void BtnGonder_Click(object? sender, EventArgs e)
    {
        await MesajGonderIslemiAsync();
    }

    private async void TxtMesaj_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Enter && !e.Shift)
        {
            e.SuppressKeyPress = true;
            await MesajGonderIslemiAsync();
        }
    }

    private async Task MesajGonderIslemiAsync()
    {
        if (_istekDevamEdiyor)
            return;

        var kullaniciMetni = txtMesaj.Text.Trim();
        if (string.IsNullOrWhiteSpace(kullaniciMetni))
            return;

        var seciliModel = cmbModel.Text.Trim();
        if (string.IsNullOrWhiteSpace(seciliModel))
        {
            MessageBox.Show("Lütfen bir model adı girin veya seçin (ör. llama3.2).",
                "Model Gerekli", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        _chatServisi.ModeliGuncelle(seciliModel);
        _chatServisi.SistemTalimatiniGuncelle(txtSistemTalimati.Text);

        var kullaniciMesaji = new Mesaj("user", kullaniciMetni);
        SohbeteMesajYaz("Sen", kullaniciMesaji.Icerik, kullaniciMesaji.ZamanDamgasi, Color.FromArgb(30, 64, 175));
        txtMesaj.Clear();

        ArayuzKilitle(true, $"'{seciliModel}' yanıt hazırlıyor...");

        try
        {
            var botYaniti = await _chatServisi.MesajGonderAsync(kullaniciMetni);
            SohbeteMesajYaz("Asistan", botYaniti.Icerik, botYaniti.ZamanDamgasi, Color.FromArgb(22, 101, 52));
            DurumGuncelle($"Hazır — Toplam {_chatServisi.Gecmis.Count} mesaj bağlamda tutuluyor.");
        }
        catch (ChatServisiException ex)
        {
            HataMesajiEkle(ex.Message);
            DurumGuncelle("Hata: LLM servisine erişilemedi.");
            MessageBox.Show(ex.Message, "Servis Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        catch (Exception ex)
        {
            HataMesajiEkle($"Beklenmeyen hata: {ex.Message}");
            DurumGuncelle("Beklenmeyen bir hata oluştu.");
            MessageBox.Show($"Beklenmeyen bir hata oluştu:\n{ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            ArayuzKilitle(false);
            txtMesaj.Focus();
        }
    }

    private void BtnTemizle_Click(object? sender, EventArgs e)
    {
        if (_istekDevamEdiyor)
            return;

        if (_chatServisi.Gecmis.Count == 0 && rtbSohbet.TextLength == 0)
            return;

        var onay = MessageBox.Show(
            "Konuşma geçmişi ve ekrandaki mesajlar temizlenecek. Devam etmek istiyor musunuz?",
            "Geçmişi Temizle",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question);

        if (onay != DialogResult.Yes)
            return;

        _chatServisi.GecmisiTemizle();
        rtbSohbet.Clear();
        BilgiMesajiEkle("Sohbet geçmişi temizlendi. Yeni bir konuşma başlatabilirsiniz.");
        DurumGuncelle("Hazır — Geçmiş temizlendi.");
    }

    private void BtnKaydet_Click(object? sender, EventArgs e)
    {
        if (_chatServisi.Gecmis.Count == 0)
        {
            MessageBox.Show("Kaydedilecek bir sohbet geçmişi bulunmuyor.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        using var dialog = new SaveFileDialog
        {
            Title = "Sohbet Geçmişini Kaydet",
            Filter = "JSON Dosyası (*.json)|*.json",
            FileName = $"sohbet_{DateTime.Now:yyyyMMdd_HHmm}.json"
        };

        if (dialog.ShowDialog() != DialogResult.OK)
            return;

        try
        {
            SohbetDeposu.Kaydet(dialog.FileName, _chatServisi.Gecmis);
            DurumGuncelle($"Sohbet kaydedildi: {Path.GetFileName(dialog.FileName)}");
            MessageBox.Show("Sohbet geçmişi başarıyla kaydedildi.", "Kaydedildi", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Dosya kaydedilemedi:\n{ex.Message}", "Kayıt Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void BtnYukle_Click(object? sender, EventArgs e)
    {
        if (_istekDevamEdiyor)
            return;

        using var dialog = new OpenFileDialog
        {
            Title = "Sohbet Geçmişi Yükle",
            Filter = "JSON Dosyası (*.json)|*.json"
        };

        if (dialog.ShowDialog() != DialogResult.OK)
            return;

        try
        {
            var yuklenenMesajlar = SohbetDeposu.Yukle(dialog.FileName);
            _chatServisi.GecmisiYukle(yuklenenMesajlar);

            rtbSohbet.Clear();
            foreach (var mesaj in _chatServisi.Gecmis)
            {
                var gonderen = mesaj.Rol == "user" ? "Sen" : "Asistan";
                var renk = mesaj.Rol == "user" ? Color.FromArgb(30, 64, 175) : Color.FromArgb(22, 101, 52);
                SohbeteMesajYaz(gonderen, mesaj.Icerik, mesaj.ZamanDamgasi, renk);
            }

            DurumGuncelle($"Sohbet yüklendi — {_chatServisi.Gecmis.Count} mesaj bağlama eklendi.");
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Dosya yüklenemedi:\n{ex.Message}", "Okuma Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void ArayuzKilitle(bool kilitli, string? durumMesaji = null)
    {
        _istekDevamEdiyor = kilitli;
        btnGonder.Enabled = !kilitli;
        btnTemizle.Enabled = !kilitli;
        btnYukle.Enabled = !kilitli;
        btnModelleriYenile.Enabled = !kilitli;
        cmbModel.Enabled = !kilitli;
        btnGonder.Text = kilitli ? "Bekleyin..." : "Gönder";

        if (!string.IsNullOrWhiteSpace(durumMesaji))
        {
            DurumGuncelle(durumMesaji);
        }
    }

    private void SohbeteMesajYaz(string gonderen, string icerik, DateTime zaman, Color baslikRengi)
    {
        rtbSohbet.SelectionStart = rtbSohbet.TextLength;
        rtbSohbet.SelectionLength = 0;

        rtbSohbet.SelectionColor = baslikRengi;
        rtbSohbet.SelectionFont = new Font("Segoe UI", 10F, FontStyle.Bold);
        rtbSohbet.AppendText($"{gonderen} [{zaman:HH:mm}]{Environment.NewLine}");

        rtbSohbet.SelectionColor = Color.FromArgb(30, 41, 59);
        rtbSohbet.SelectionFont = new Font("Segoe UI", 10.5F, FontStyle.Regular);
        rtbSohbet.AppendText($"{icerik}{Environment.NewLine}{Environment.NewLine}");

        rtbSohbet.ScrollToCaret();
    }

    private void BilgiMesajiEkle(string metin)
    {
        rtbSohbet.SelectionStart = rtbSohbet.TextLength;
        rtbSohbet.SelectionLength = 0;
        rtbSohbet.SelectionColor = Color.Gray;
        rtbSohbet.SelectionFont = new Font("Segoe UI", 9.5F, FontStyle.Italic);
        rtbSohbet.AppendText($"[Bilgi] {metin}{Environment.NewLine}{Environment.NewLine}");
        rtbSohbet.ScrollToCaret();
    }

    private void HataMesajiEkle(string metin)
    {
        rtbSohbet.SelectionStart = rtbSohbet.TextLength;
        rtbSohbet.SelectionLength = 0;
        rtbSohbet.SelectionColor = Color.Firebrick;
        rtbSohbet.SelectionFont = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        rtbSohbet.AppendText($"[Hata] {metin}{Environment.NewLine}{Environment.NewLine}");
        rtbSohbet.ScrollToCaret();
    }

    private void DurumGuncelle(string metin)
    {
        lblDurum.Text = metin;
    }
}
