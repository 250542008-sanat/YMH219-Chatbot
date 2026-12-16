namespace YMH219.Chatbot.Models;

/// <summary>
/// LLM servisine bağlanmak için gerekli yapılandırma bilgilerini tutar.
/// </summary>
public class SohbetAyarlari
{
    public string BaseUrl { get; set; } = "http://localhost:11434";
    public string ModelAdi { get; set; } = "llama3.2";
    public string SistemTalimati { get; set; } =
        "Sen Nesne Tabanlı Programlama (YMH 219) dersi için yardımcı olan, açık ve anlaşılır Türkçe yanıtlar veren bir asistansın.";
    public int ZamanAsimiSaniye { get; set; } = 120;
}
