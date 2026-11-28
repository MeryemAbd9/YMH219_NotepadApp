using System.Text.Encodings.Web;
using System.Text.Json;

namespace YMH219_NotepadApp
{
    // Notları JSON dosyasına kaydeden ve dosyadan yükleyen sınıf
    public class NotDeposu
    {
        private readonly string dosyaYolu = "notlar.json";

        // JSON ayarları: okunaklı olsun, Türkçe harfler bozulmasın
        private readonly JsonSerializerOptions ayarlar = new JsonSerializerOptions
        {
            WriteIndented = true,
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
        };

        // Notları dosyadan yükle
        public List<Not> Yukle()
        {
            try
            {
                // Dosya yoksa (ilk açılış) boş liste ile başla
                if (!File.Exists(dosyaYolu))
                {
                    return new List<Not>();
                }

                string json = File.ReadAllText(dosyaYolu);
                return JsonSerializer.Deserialize<List<Not>>(json, ayarlar) ?? new List<Not>();
            }
            catch (JsonException)
            {
                // Dosya bozuksa programı çökertme
                MessageBox.Show("Not dosyası bozuk, boş bir liste ile başlanıyor.");
                return new List<Not>();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Notlar yüklenemedi: " + ex.Message);
                return new List<Not>();
            }
        }

        // Notları dosyaya kaydet
        public void Kaydet(List<Not> notlar)
        {
            try
            {
                string json = JsonSerializer.Serialize(notlar, ayarlar);
                File.WriteAllText(dosyaYolu, json);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Notlar kaydedilemedi: " + ex.Message);
            }
        }
    }
}