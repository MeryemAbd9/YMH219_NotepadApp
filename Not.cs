namespace YMH219_NotepadApp
{
    // Bir notu temsil eden sınıf
    public class Not
    {
        public string Baslik { get; set; } = "";            // notun başlığı
        public string Icerik { get; set; } = "";            // notun içeriği
        public string Kategori { get; set; } = "Kişisel";   // Okul, Kişisel, Fikirler
        public DateTime OlusturmaTarihi { get; set; }       // ilk oluşturulduğu zaman
        public DateTime DuzenlemeTarihi { get; set; }       // son düzenlendiği zaman
        public List<Gorev> Gorevler { get; set; } = new List<Gorev>();   // nota ait görevler

        // Listede görünecek yazı
        public override string ToString()
        {
            return Baslik;
        }
    }
}