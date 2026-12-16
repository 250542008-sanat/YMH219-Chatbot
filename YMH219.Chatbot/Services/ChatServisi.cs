using System.Net;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using YMH219.Chatbot.Models;

namespace YMH219.Chatbot.Services;

/// <summary>
/// Ollama yerel LLM API'si ile asenkron iletişim kuran ve konuşma bağlamını kapsülleyen servis sınıfı.
/// </summary>
public class ChatServisi : IChatServisi
{
    private readonly HttpClient _httpClient;
    private readonly List<Mesaj> _gecmis = new();
    private readonly JsonSerializerOptions _jsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public SohbetAyarlari Ayarlar { get; }
    public IReadOnlyList<Mesaj> Gecmis => _gecmis.AsReadOnly();

    public ChatServisi(SohbetAyarlari? ayarlar = null, HttpClient? httpClient = null)
    {
        Ayarlar = ayarlar ?? new SohbetAyarlari();
        _httpClient = httpClient ?? new HttpClient
        {
            Timeout = TimeSpan.FromSeconds(Ayarlar.ZamanAsimiSaniye)
        };
    }

    public async Task<Mesaj> MesajGonderAsync(string kullaniciMesaji, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(kullaniciMesaji))
            throw new ArgumentException("Gönderilecek mesaj boş olamaz.", nameof(kullaniciMesaji));

        var yeniKullaniciMesaji = new Mesaj("user", kullaniciMesaji);

        var istekMesajlari = new List<OllamaMesajDto>();

        if (!string.IsNullOrWhiteSpace(Ayarlar.SistemTalimati))
        {
            istekMesajlari.Add(new OllamaMesajDto
            {
                Role = "system",
                Content = Ayarlar.SistemTalimati.Trim()
            });
        }

        foreach (var mesaj in _gecmis)
        {
            istekMesajlari.Add(new OllamaMesajDto
            {
                Role = mesaj.Rol,
                Content = mesaj.Icerik
            });
        }

        istekMesajlari.Add(new OllamaMesajDto
        {
            Role = yeniKullaniciMesaji.Rol,
            Content = yeniKullaniciMesaji.Icerik
        });

        var istekGovdesi = new OllamaChatIstekDto
        {
            Model = Ayarlar.ModelAdi.Trim(),
            Messages = istekMesajlari,
            Stream = false
        };

        var jsonIcerik = JsonSerializer.Serialize(istekGovdesi, _jsonOptions);
        using var httpContent = new StringContent(jsonIcerik, Encoding.UTF8, "application/json");
        var endpoint = $"{Ayarlar.BaseUrl.TrimEnd('/')}/api/chat";

        try
        {
            using var yanit = await _httpClient.PostAsync(endpoint, httpContent, cancellationToken);
            var yanitGovdesi = await yanit.Content.ReadAsStringAsync(cancellationToken);

            if (!yanit.IsSuccessStatusCode)
            {
                if (yanit.StatusCode == HttpStatusCode.NotFound)
                {
                    throw new ChatServisiException(
                        $"'{Ayarlar.ModelAdi}' modeli Ollama üzerinde bulunamadı. Terminalde 'ollama pull {Ayarlar.ModelAdi}' komutunu çalıştırarak indirebilirsiniz.");
                }

                throw new ChatServisiException(
                    $"LLM servisi hata döndürdü (HTTP {(int)yanit.StatusCode}): {yanitGovdesi}");
            }

            var cozumlenenYanit = JsonSerializer.Deserialize<OllamaChatYanitDto>(yanitGovdesi, _jsonOptions);
            var botMetni = cozumlenenYanit?.Message?.Content;

            if (string.IsNullOrWhiteSpace(botMetni))
            {
                throw new ChatServisiException("Modelden geçerli bir yanıt alınamadı (boş içerik).");
            }

            var botMesaji = new Mesaj("assistant", botMetni);

            _gecmis.Add(yeniKullaniciMesaji);
            _gecmis.Add(botMesaji);

            return botMesaji;
        }
        catch (ChatServisiException)
        {
            throw;
        }
        catch (HttpRequestException ex)
        {
            throw new ChatServisiException(
                $"LLM servisine ({Ayarlar.BaseUrl}) erişilemedi. Ollama'nın açık ve çalışır durumda olduğundan emin olun.",
                ex);
        }
        catch (TaskCanceledException ex) when (!cancellationToken.IsCancellationRequested)
        {
            throw new ChatServisiException(
                $"İstek {Ayarlar.ZamanAsimiSaniye} saniye içinde yanıt vermedi (zaman aşımı). Model yükleniyor olabilir, tekrar deneyin.",
                ex);
        }
        catch (JsonException ex)
        {
            throw new ChatServisiException("LLM servisinden gelen JSON yanıtı çözümlenemedi.", ex);
        }
    }

    public async Task<IReadOnlyList<string>> ModelleriListeleAsync(CancellationToken cancellationToken = default)
    {
        var endpoint = $"{Ayarlar.BaseUrl.TrimEnd('/')}/api/tags";

        try
        {
            using var yanit = await _httpClient.GetAsync(endpoint, cancellationToken);
            if (!yanit.IsSuccessStatusCode)
            {
                throw new ChatServisiException($"Model listesi alınamadı (HTTP {(int)yanit.StatusCode}).");
            }

            var json = await yanit.Content.ReadAsStringAsync(cancellationToken);
            var sonuc = JsonSerializer.Deserialize<OllamaTagsYanitDto>(json, _jsonOptions);

            var modeller = sonuc?.Models?
                .Where(m => !string.IsNullOrWhiteSpace(m.Name))
                .Select(m => m.Name)
                .Distinct()
                .ToList() ?? new List<string>();

            return modeller;
        }
        catch (ChatServisiException)
        {
            throw;
        }
        catch (HttpRequestException ex)
        {
            throw new ChatServisiException(
                $"Ollama servisine ({Ayarlar.BaseUrl}) ulaşılamadı. Uygulamanın açık olduğundan emin olun.",
                ex);
        }
        catch (TaskCanceledException ex) when (!cancellationToken.IsCancellationRequested)
        {
            throw new ChatServisiException("Model listesi alınırken bağlantı zaman aşımına uğradı.", ex);
        }
        catch (JsonException ex)
        {
            throw new ChatServisiException("Model listesi JSON formatı çözümlenemedi.", ex);
        }
    }

    public void GecmisiTemizle()
    {
        _gecmis.Clear();
    }

    public void GecmisiYukle(IEnumerable<Mesaj> mesajlar)
    {
        ArgumentNullException.ThrowIfNull(mesajlar);
        _gecmis.Clear();
        _gecmis.AddRange(mesajlar.Where(m => !string.IsNullOrWhiteSpace(m.Rol) && !string.IsNullOrWhiteSpace(m.Icerik)));
    }

    public void SistemTalimatiniGuncelle(string yeniTalimat)
    {
        Ayarlar.SistemTalimati = yeniTalimat?.Trim() ?? string.Empty;
    }

    public void ModeliGuncelle(string yeniModel)
    {
        if (string.IsNullOrWhiteSpace(yeniModel))
            throw new ArgumentException("Model adı boş olamaz.", nameof(yeniModel));

        Ayarlar.ModelAdi = yeniModel.Trim();
    }

    public void Dispose()
    {
        _httpClient.Dispose();
    }

    private sealed class OllamaChatIstekDto
    {
        [JsonPropertyName("model")]
        public string Model { get; set; } = string.Empty;

        [JsonPropertyName("messages")]
        public List<OllamaMesajDto> Messages { get; set; } = new();

        [JsonPropertyName("stream")]
        public bool Stream { get; set; }
    }

    private sealed class OllamaMesajDto
    {
        [JsonPropertyName("role")]
        public string Role { get; set; } = string.Empty;

        [JsonPropertyName("content")]
        public string Content { get; set; } = string.Empty;
    }

    private sealed class OllamaChatYanitDto
    {
        [JsonPropertyName("message")]
        public OllamaMesajDto? Message { get; set; }
    }

    private sealed class OllamaTagsYanitDto
    {
        [JsonPropertyName("models")]
        public List<OllamaModelBilgiDto>? Models { get; set; }
    }

    private sealed class OllamaModelBilgiDto
    {
        [JsonPropertyName("name")]
        public string Name { get; set; } = string.Empty;
    }
}
