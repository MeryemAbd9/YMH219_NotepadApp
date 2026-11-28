# Not Defteri Uygulaması

**Ders:** Nesne Tabanlı Programlama (YMH 219)
**Öğrenci:** Meryem Abdurrahman
**Numara:** 250541605

## Proje Hakkında
Notları bilgisayarda kalıcı olarak saklayan bir Windows Forms not defteri uygulamasıdır. Notlar JSON biçiminde bir dosyaya serileştirilerek kaydedilir ve uygulama açıldığında otomatik olarak geri yüklenir.

## Özellikler
- Başlık ve içerikten oluşan not ekleme, listeleme, düzenleme ve silme
- Notların JSON dosyasına kaydedilmesi ve açılışta otomatik yüklenmesi (serileştirme)
- Seçili notu .txt dosyası olarak dışa aktarma
- Her not için oluşturma ve son düzenleme tarihi
- Kategoriler (Okul, Kişisel, Fikirler) ve kategoriye göre filtreleme
- Başlık ve içerikte arama
- Her nota görev ekleme; görevleri tamamlandı (✓) / tamamlanmadı (✕) olarak işaretleme
- Görev durumu değişince otomatik kaydetme
- Kayarak açılıp kapanan yan menü
- Hata yönetimi: dosya bulunamadığında veya bozuk olduğunda program çökmez

## Sınıflar
- **Not:** Bir notu temsil eder (başlık, içerik, kategori, tarihler, görevler)
- **Gorev:** Bir nota ait tek bir görev (metin, tamamlandı mı)
- **NotDeposu:** Notları JSON dosyasına kaydeder ve dosyadan yükler
- **YuvarlakButon:** Button sınıfından miras alan, kenarları yumuşak çizilen özel buton
- **Form1:** Kullanıcı arayüzü ve olaylar

## Kullanılan Teknolojiler
- C# / .NET 10
- Windows Forms
- System.Text.Json (ek NuGet paketi gerekmez)
- System.IO (File, StreamWriter)

## Çalıştırma
1. Projeyi Visual Studio ile açın.
2. F5 tuşuna basarak çalıştırın.
3. Notlar, programın çalıştığı klasördeki `notlar.json` dosyasında saklanır.

## Ekran Görüntüleri
![Menü açık](screenshots/ekran1.png)
![Menü kapalı](screenshots/ekran2.png)

## Bilinen Sınırlamalar
- Kategoriler sabittir (Okul, Kişisel, Fikirler); yeni kategori eklenemez.
- Metin biçimlendirme (kalın, renkli yazı) yoktur.