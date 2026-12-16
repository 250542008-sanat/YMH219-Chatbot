using System.Text.Json.Serialization;

namespace YMH219.Chatbot.Models;

/// <summary>
/// Sohbet geçmişindeki tek bir mesajı temsil eder.
/// </summary>
public class Mesaj
{
    [JsonPropertyName("role")]
    public string Rol { get; set; } = string.Empty;

    [JsonPropertyName("content")]
    public string Icerik { get; set; } = string.Empty;

    [JsonPropertyName("timestamp")]
    public DateTime ZamanDamgasi { get; set; } = DateTime.Now;

    public Mesaj()
    {
    }

    public Mesaj(string rol, string icerik)
    {
        if (string.IsNullOrWhiteSpace(rol))
            throw new ArgumentException("Mesaj rolü boş olamaz.", nameof(rol));

        if (string.IsNullOrWhiteSpace(icerik))
            throw new ArgumentException("Mesaj içeriği boş olamaz.", nameof(icerik));

        Rol = rol.Trim().ToLowerInvariant();
        Icerik = icerik.Trim();
        ZamanDamgasi = DateTime.Now;
    }
}
