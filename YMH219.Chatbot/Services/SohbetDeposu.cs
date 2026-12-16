using System.Text;
using System.Text.Json;
using YMH219.Chatbot.Models;

namespace YMH219.Chatbot.Services;

/// <summary>
/// Sohbet geçmişini JSON dosyasına kaydetme ve dosyadan okuma işlemlerini yönetir.
/// </summary>
public static class SohbetDeposu
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        PropertyNameCaseInsensitive = true
    };

    public static void Kaydet(string dosyaYolu, IEnumerable<Mesaj> mesajlar)
    {
        if (string.IsNullOrWhiteSpace(dosyaYolu))
            throw new ArgumentException("Dosya yolu boş olamaz.", nameof(dosyaYolu));

        var json = JsonSerializer.Serialize(mesajlar, JsonOptions);
        File.WriteAllText(dosyaYolu, json, Encoding.UTF8);
    }

    public static List<Mesaj> Yukle(string dosyaYolu)
    {
        if (string.IsNullOrWhiteSpace(dosyaYolu))
            throw new ArgumentException("Dosya yolu boş olamaz.", nameof(dosyaYolu));

        if (!File.Exists(dosyaYolu))
            throw new FileNotFoundException("Seçilen sohbet dosyası bulunamadı.", dosyaYolu);

        var json = File.ReadAllText(dosyaYolu, Encoding.UTF8);
        return JsonSerializer.Deserialize<List<Mesaj>>(json, JsonOptions) ?? new List<Mesaj>();
    }
}
