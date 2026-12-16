using YMH219.Chatbot.Models;

namespace YMH219.Chatbot.Services;

/// <summary>
/// Sohbet servisi sözleşmesini tanımlar. Farklı LLM sağlayıcıları bu arayüzü uygulayabilir.
/// </summary>
public interface IChatServisi : IDisposable
{
    SohbetAyarlari Ayarlar { get; }
    IReadOnlyList<Mesaj> Gecmis { get; }

    Task<Mesaj> MesajGonderAsync(string kullaniciMesaji, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<string>> ModelleriListeleAsync(CancellationToken cancellationToken = default);
    void GecmisiTemizle();
    void GecmisiYukle(IEnumerable<Mesaj> mesajlar);
    void SistemTalimatiniGuncelle(string yeniTalimat);
    void ModeliGuncelle(string yeniModel);
}
