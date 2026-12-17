# YMH219-Chatbot

C# Windows Forms kullanılarak geliştirilmiş, yerel bir Büyük Dil Modeline (Ollama) `HttpClient` ile asenkron olarak bağlanan, JSON yanıtlarını `System.Text.Json` ile çözümleyen, konuşma geçmişini tutarak bağlamı koruyan ve sohbet mantığını ayrı bir servis sınıfında kapsülleyen sohbet botu uygulaması.

## Kullanılan Teknolojiler ve API Bilgisi

- **C# / .NET 8 Windows Forms**
- **`System.Net.Http` (`HttpClient`)** — Yerel LLM servisine POST/GET istekleri
- **Asenkron Programlama (`async` / `await`)** — Arayüzü bloklamadan yanıt bekleme
- **`System.Text.Json`** — İstek/yanıt JSON serileştirme, çözümleme ve sohbet kaydı
- **Harici NuGet Paketi:** Yok (tüm bileşenler .NET standart kütüphanesi ile gelir)
- **Kullanılan LLM Servisi:** Ollama (`http://localhost:11434/api/chat` ve `/api/tags` — ücretsiz, yerel çalışır, API anahtarı gerektirmez)

## Proje Mimarisi

- `Models/Mesaj.cs`: Sohbet geçmişindeki her mesajın rol (`user`/`assistant`), içerik ve zaman damgası bilgilerini tutan model.
- `Models/SohbetAyarlari.cs`: LLM servis adresi, seçili model adı, sistem talimatı ve zaman aşımı ayarlarını tutan yapılandırma modeli.
- `Services/IChatServisi.cs`: Sohbet servisi sözleşmesini tanımlayan arayüz.
- `Services/ChatServisi.cs`: `HttpClient` üzerinden Ollama API'sine asenkron istek gönderen, `List<Mesaj>` koleksiyonuyla bağlamı yöneten, JSON yanıtlarını çözümleyen ve ağ/zaman aşımı/model hatalarını yakalayan servis sınıfı.
- `Services/ChatServisiException.cs`: LLM servisi iletişim hatalarını kullanıcı dostu mesajlarla arayüze ileten özel hata sınıfı.
- `Services/SohbetDeposu.cs`: Konuşma geçmişini JSON dosyası olarak kaydeden ve dosyadan geri yükleyen yardımcı sınıf.
- `Forms/MainForm.cs`: Kullanıcı arayüzü, model ve rol (sistem talimatı) seçimi, sohbet kaydetme/yükleme, geçmişi temizleme, durum çubuğu ve hata geri bildirimleri.

## Kurulum ve Çalıştırma Adımları

1. [ollama.com](https://ollama.com/) üzerinden Ollama'yı kurun ve terminalde bir model indirin:
~~~bash
ollama pull llama3.2
~~~
2. Depoyu bilgisayarınıza klonlayın:
~~~bash
git clone https://github.com/250542008-sanat/YMH219-Chatbot.git
~~~
3. `YMH219-Chatbot.sln` dosyasını Visual Studio ile açın (veya proje klasöründe `dotnet run` çalıştırın).
4. `F5` tuşuna basarak uygulamayı başlatın (ek NuGet paketi veya API anahtarı yapılandırması gerekmez).
5. Üst bardan **Yenile** ile yüklü modelinizi seçin, isterseniz sistem talimatı/rol belirleyin ve mesajınızı yazıp **Gönder** butonuna basın.

## Uygulamanın Temel Özellikleri

- **Asenkron Sohbet ve Bağlam Yönetimi:** Konuşma geçmişi bellekte tutularak her yeni soruda önceki mesajların bağlamı korunur; yanıt beklenirken arayüz donmaz.
- **Model ve Sistem Talimatı (Rol) Seçimi:** Ollama'daki yüklü modeller listelenebilir; Ders Asistanı, Genel Asistan ve Kod İnceleyici şablonları seçilebilir veya özel talimat yazılabilir.
- **Sohbet Geçmişini Kaydetme, Yükleme ve Temizleme:** Yapılan konuşmalar `.json` formatında dışa aktarılabilir, daha sonra tekrar yüklenerek bağlama eklenebilir veya onaylı şekilde temizlenebilir.
- **Servis ve Hata Yönetimi:** Ollama kapalı olduğunda, seçili model yüklü olmadığında, bağlantı zaman aşımına uğradığında veya boş mesaj gönderilmek istendiğinde uygulama çökmeden anlaşılır uyarılar verir.

## Ekran Görüntüleri

<img width="1470" height="956" alt="Ekran Resmi 2026-12-17 10 30 02" src="https://github.com/user-attachments/assets/fb4d8646-0b9e-472c-84fe-1121a3b37cf1" />

<img width="1470" height="956" alt="Ekran Resmi 2026-12-17 10 30 14" src="https://github.com/user-attachments/assets/d36ea290-bd97-459e-809e-f97ba9f62201" />

<img width="1470" height="956" alt="Ekran Resmi 2026-12-17 10 30 43" src="https://github.com/user-attachments/assets/103111a7-e4b2-4740-b852-1df47a13bd46" />


## Bilinen Sınırlamalar / Geliştirme Notları

- Uygulama Windows Forms tabanlı olduğu için yalnızca Windows ortamında (.NET 8 Desktop Runtime ile) çalışır.
- Yanıtlar akış (streaming) yerine tek parça (`stream: false`) alındığından ilk yanıt süresi donanıma (RAM/GPU) ve seçili modele göre birkaç saniye sürebilir.
- Uygulama çalışırken yerel Ollama servisinin arka planda açık olması gerekir; kapalı olduğunda yalnızca bilgilendirici hata mesajı gösterilir.

## Geliştirici

Mustafa Şahingöz - 250542008
