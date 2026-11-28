namespace YMH219_NotepadApp
{
    // Bir notun içindeki tek bir görev (yapılacak iş)
    public class Gorev
    {
        public string Metin { get; set; } = "";   // görevin yazısı
        public bool Tamamlandi { get; set; }       // yapıldı mı? (true = ✓, false = ✕)

        public override string ToString()
        {
            return Metin;
        }
    }
}