namespace YMH219.Chatbot.Services;

/// <summary>
/// LLM servisi ile iletişim sırasında oluşan hataları kullanıcı dostu şekilde taşır.
/// </summary>
public class ChatServisiException : Exception
{
    public ChatServisiException(string mesaj) : base(mesaj)
    {
    }

    public ChatServisiException(string mesaj, Exception icHata) : base(mesaj, icHata)
    {
    }
}
