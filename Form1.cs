using System.Drawing.Drawing2D;

namespace YMH219_NotepadApp
{
    public partial class Form1 : Form
    {
        // ===== RENKLER (beğenmezsen sadece burayı değiştir) =====
        readonly Color arkaPlan = Color.FromArgb(235, 241, 250);   // buz mavisi arka plan
        readonly Color kart = Color.White;                         // beyaz kutular
        readonly Color vurgu = Color.FromArgb(31, 49, 88);         // lacivert (ana renk)
        readonly Color vurguAcik = Color.FromArgb(222, 233, 248);  // seçili satır
        readonly Color ikinciRenk = Color.FromArgb(110, 150, 210); // orta mavi
        readonly Color yaziKoyu = Color.FromArgb(22, 33, 62);      // koyu lacivert yazı
        readonly Color yaziSoluk = Color.FromArgb(120, 135, 160);  // gri-mavi soluk yazı
        readonly Color yesil = Color.FromArgb(46, 139, 87);        // tamamlanan görev
        readonly Color kirmizi = Color.FromArgb(200, 70, 85);      // tamamlanmayan görev

        // ===== YAZI TİPİ (değiştirmek için sadece burayı değiştir) =====
        readonly string yaziTipi = "Segoe UI";

        // ===== VERİ =====
        NotDeposu depo = new NotDeposu();     // dosya işlemlerini yapan sınıf
        List<Not> notlar = new List<Not>();   // tüm notlar
        Not? seciliNot = null;                // şu an düzenlenen not (null = yeni not)
        string seciliKategori = "Tümü";       // kategori filtresi
        bool listeYenileniyor = false;        // liste yenilenirken seçim olayını yok saymak için

        // ===== EKRANDAKİ KONTROLLER =====
        Panel pnlSol = new Panel();
        Panel pnlSag = new Panel();
        Panel pnlListe = new Panel();
        Panel pnlGorev = new Panel();
        Button btnMenu = new YuvarlakButon();
        TextBox txtAra = new TextBox();
        Button btnTumu = new YuvarlakButon();
        Button btnOkul = new YuvarlakButon();
        Button btnKisisel = new YuvarlakButon();
        Button btnFikirler = new YuvarlakButon();
        ListBox lstNotlar = new ListBox();
        TextBox txtBaslik = new TextBox();
        ComboBox cmbKategori = new ComboBox();
        TextBox txtIcerik = new TextBox();
        Label lblGorevDurum = new Label();
        TextBox txtGorev = new TextBox();
        Button btnGorevEkle = new YuvarlakButon();
        ListBox lstGorevler = new ListBox();
        Button btnGorevSil = new YuvarlakButon();
        Button btnYeni = new YuvarlakButon();
        Button btnKaydet = new YuvarlakButon();
        Button btnAktar = new YuvarlakButon();
        Button btnSil = new YuvarlakButon();
        Label lblTarih = new Label();

        // ===== YAN MENÜ ANİMASYONU =====
        System.Windows.Forms.Timer menuTimer = new System.Windows.Forms.Timer();
        const int menuGenislik = 390;
        int menuKonum = menuGenislik;   // başta açık
        bool menuAcik = true;

        public Form1()
        {
            InitializeComponent();
            ArayuzuOlustur();

            menuTimer.Interval = 10;
            menuTimer.Tick += MenuTimer_Tick;
            Resize += (s, e) => YerlesimGuncelle();

            OlaylariBagla();

            // Kayıtlı notları dosyadan yükle (uygulama açılınca otomatik)
            notlar = depo.Yukle();
            YeniNot();
            ListeyiYenile();
        }

        // Butonlara ve kutulara ne yapacaklarını söyler
        private void OlaylariBagla()
        {
            btnYeni.Click += (s, e) => YeniNot();
            btnKaydet.Click += (s, e) => NotuKaydet();
            btnSil.Click += (s, e) => NotuSil();
            btnAktar.Click += (s, e) => TxtAktar();
            btnGorevEkle.MouseDown += (s, e) =>
            {
                btnGorevEkle.Focus();                // önce odağı al: Windows önerisi yazıyı kutuya teslim etsin
                BeginInvoke(new Action(GorevEkle));  // sonra (bir an sonra) görevi ekle
            };
            btnGorevSil.Click += (s, e) => GorevSil();
            txtGorev.KeyDown += (s, e) =>
            {
                // Görev kutusunda Enter'a basınca da eklensin
                if (e.KeyCode == Keys.Enter)
                {
                    GorevEkle();
                    e.SuppressKeyPress = true;
                }
            };

            lstNotlar.SelectedIndexChanged += (s, e) =>
            {
                if (!listeYenileniyor && lstNotlar.SelectedItem is Not n)
                {
                    NotuGoster(n);
                }
            };

            txtAra.TextChanged += (s, e) => ListeyiYenile();


            // Kayıtlı bir not açıkken kategori değiştirilirse: o kategoride yeni, boş sayfa aç
            cmbKategori.SelectionChangeCommitted += (s, e) =>
            {
                if (seciliNot != null)
                {
                    string yeniKategori = cmbKategori.SelectedItem?.ToString() ?? "Kişisel";
                    YeniNot();
                    cmbKategori.SelectedItem = yeniKategori;
                }
            };

            btnTumu.Click += (s, e) => KategoriSec("Tümü");
            btnOkul.Click += (s, e) => KategoriSec("Okul");
            btnKisisel.Click += (s, e) => KategoriSec("Kişisel");
            btnFikirler.Click += (s, e) => KategoriSec("Fikirler");
        }

        // ===== NOT İŞLEMLERİ =====

        // Listeyi arama ve kategoriye göre yeniden doldurur
        private void ListeyiYenile()
        {
            string ara = txtAra.Text.Trim().ToLower();

            List<Not> gosterilecek = notlar
                .Where(n => seciliKategori == "Tümü" || n.Kategori == seciliKategori)
                .Where(n => ara == "" || n.Baslik.ToLower().Contains(ara) || n.Icerik.ToLower().Contains(ara))
                .OrderByDescending(n => n.DuzenlemeTarihi)   // en son düzenlenen en üstte
                .ToList();

            listeYenileniyor = true;
            lstNotlar.BeginUpdate();
            lstNotlar.Items.Clear();
            foreach (Not n in gosterilecek)
            {
                lstNotlar.Items.Add(n);
            }
            if (seciliNot != null && lstNotlar.Items.Contains(seciliNot))
            {
                lstNotlar.SelectedItem = seciliNot;
            }
            lstNotlar.EndUpdate();
            listeYenileniyor = false;

            KartSayilariniGuncelle();
        }

        // Kategori kartlarındaki sayıları günceller
        private void KartSayilariniGuncelle()
        {
            btnTumu.Text = "Tüm notlar\n" + notlar.Count;
            btnOkul.Text = "Okul\n" + notlar.Count(n => n.Kategori == "Okul");
            btnKisisel.Text = "Kişisel\n" + notlar.Count(n => n.Kategori == "Kişisel");
            btnFikirler.Text = "Fikirler\n" + notlar.Count(n => n.Kategori == "Fikirler");
        }

        private void KategoriSec(string kategori)
        {
            seciliKategori = kategori;
            YeniNot();          // kategori değişince yazma alanını temizle
            ListeyiYenile();
        }

        // Seçilen notu sağ tarafta gösterir
        private void NotuGoster(Not n)
        {
            seciliNot = n;
            txtBaslik.Text = n.Baslik;
            txtIcerik.Text = n.Icerik;
            cmbKategori.SelectedItem = n.Kategori;

            lstGorevler.Items.Clear();
            foreach (Gorev g in n.Gorevler)
            {
                lstGorevler.Items.Add(g);
            }
            GorevDurumuGuncelle();
            TarihYaz(n, "");
        }

        // Ekranı boş, yeni bir not için hazırlar
        private void YeniNot()
        {
            seciliNot = null;
            lstNotlar.ClearSelected();
            txtBaslik.Clear();
            txtIcerik.Clear();

            // Bir kategori seçiliyse yeni not o kategoride başlasın
           
            if (seciliKategori == "Tümü")
            {
                cmbKategori.SelectedIndex = 1;   // varsayılan: Kişisel
            }
            else
            {
                cmbKategori.SelectedItem = seciliKategori;
            }

            lstGorevler.Items.Clear();
            GorevDurumuGuncelle();
            lblTarih.Text = "Yeni not (henüz kaydedilmedi)";
            txtBaslik.Focus();
        }

        // Notu kaydeder: yeniyse ekler, eskiyse günceller
        private void NotuKaydet()
        {
            string baslik = txtBaslik.Text.Trim();
            if (baslik == "")
            {
                MessageBox.Show("Lütfen bir başlık yazın.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtBaslik.Focus();
                return;
            }

            DateTime simdi = DateTime.Now;

            if (seciliNot == null)
            {
                // Yeni not: oluşturma tarihi sadece bir kere verilir
                seciliNot = new Not { OlusturmaTarihi = simdi };
                notlar.Add(seciliNot);
            }

            seciliNot.Baslik = baslik;
            seciliNot.Icerik = txtIcerik.Text;
            seciliNot.Kategori = cmbKategori.SelectedItem?.ToString() ?? "Kişisel";
            seciliNot.Gorevler = lstGorevler.Items.Cast<Gorev>().ToList();
            seciliNot.DuzenlemeTarihi = simdi;   // her kayıtta güncellenir

            depo.Kaydet(notlar);   // JSON dosyasına yaz
            ListeyiYenile();
            TarihYaz(seciliNot, "✓ Kaydedildi   ·   ");
        }

        // Seçili notu siler (önce onay sorar)
        private void NotuSil()
        {
            if (seciliNot == null)
            {
                MessageBox.Show("Silmek için önce listeden bir not seçin.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DialogResult cevap = MessageBox.Show("\"" + seciliNot.Baslik + "\" silinsin mi?", "Notu sil",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (cevap != DialogResult.Yes)
            {
                return;
            }

            notlar.Remove(seciliNot);
            depo.Kaydet(notlar);
            YeniNot();
            ListeyiYenile();
        }

        // Ekrandaki notu .txt dosyası olarak dışa aktarır
        private void TxtAktar()
        {
            if (txtBaslik.Text.Trim() == "" && txtIcerik.Text.Trim() == "")
            {
                MessageBox.Show("Aktarılacak bir not yok.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // Dosya adında kullanılamayan karakterleri (\ / : * ? gibi) temizle
            string dosyaAdi = string.Concat(txtBaslik.Text.Split(Path.GetInvalidFileNameChars())).Trim();
            if (dosyaAdi == "")
            {
                dosyaAdi = "not";
            }

            using (SaveFileDialog dialog = new SaveFileDialog())
            {
                dialog.Filter = "Metin dosyası (*.txt)|*.txt";
                dialog.FileName = dosyaAdi + ".txt";

                if (dialog.ShowDialog() != DialogResult.OK)
                {
                    return;
                }

                try
                {
                    using (StreamWriter yazici = new StreamWriter(dialog.FileName))
                    {
                        yazici.WriteLine(txtBaslik.Text);
                        yazici.WriteLine("Kategori: " + cmbKategori.SelectedItem);
                        if (seciliNot != null)
                        {
                            yazici.WriteLine("Oluşturma: " + seciliNot.OlusturmaTarihi.ToString("dd.MM.yyyy HH:mm"));
                            yazici.WriteLine("Son düzenleme: " + seciliNot.DuzenlemeTarihi.ToString("dd.MM.yyyy HH:mm"));
                        }
                        yazici.WriteLine(new string('-', 40));
                        yazici.WriteLine(txtIcerik.Text);

                        if (lstGorevler.Items.Count > 0)
                        {
                            yazici.WriteLine();
                            yazici.WriteLine("Görevler:");
                            foreach (Gorev g in lstGorevler.Items)
                            {
                                yazici.WriteLine((g.Tamamlandi ? "[✓] " : "[✕] ") + g.Metin);
                            }
                        }
                    }
                    MessageBox.Show("Not .txt olarak kaydedildi.", "Tamam", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Dosya kaydedilemedi: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // Alttaki tarih yazısını günceller
        private void TarihYaz(Not n, string onEk)
        {
            lblTarih.Text = onEk + "Oluşturma: " + n.OlusturmaTarihi.ToString("dd.MM.yyyy HH:mm")
                          + "   ·   Son düzenleme: " + n.DuzenlemeTarihi.ToString("dd.MM.yyyy HH:mm");
        }

        // ===== GÖREVLER =====

        private void GorevEkle()
        {
            string metin = txtGorev.Text.Trim();
            if (metin == "")
            {
                return;
            }

            lstGorevler.Items.Add(new Gorev { Metin = metin });
            txtGorev.Clear();
            GorevDurumuGuncelle();
        }

        private void GorevSil()
        {
            if (lstGorevler.SelectedIndex < 0)
            {
                MessageBox.Show("Önce silmek istediğin görevin yazısına tıkla.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            lstGorevler.Items.RemoveAt(lstGorevler.SelectedIndex);
            GorevDurumuGuncelle();
        }

        // Görev dairesine tıklanınca ✓ / ✕ arasında değiştir
        private void LstGorevler_MouseClick(object? sender, MouseEventArgs e)
        {
            int i = lstGorevler.IndexFromPoint(e.Location);

            if (i >= 0 && e.X < 40 && lstGorevler.Items[i] is Gorev g)
            {
                g.Tamamlandi = !g.Tamamlandi;
                lstGorevler.Invalidate();
                GorevDurumuGuncelle();

                // Kayıtlı bir notsa değişikliği hemen dosyaya yaz (otomatik kaydetme)
                if (seciliNot != null)
                {
                    seciliNot.Gorevler = lstGorevler.Items.Cast<Gorev>().ToList();
                    depo.Kaydet(notlar);
                }
            }
        }

        private void GorevDurumuGuncelle()
        {
            int toplam = lstGorevler.Items.Count;
            int biten = lstGorevler.Items.Cast<Gorev>().Count(g => g.Tamamlandi);
            lblGorevDurum.Text = toplam == 0 ? "" : biten + " / " + toplam + " tamam";
        }

        // ===== ARAYÜZ =====

        private void ArayuzuOlustur()
        {
            AutoScaleMode = AutoScaleMode.None;   // Windows'un otomatik büyütmesini kapat
            Text = "Not Defterim";
            ClientSize = new Size(1200, 720);
            MinimumSize = new Size(1000, 640);
            BackColor = arkaPlan;
            Font = new Font(yaziTipi, 10);
            StartPosition = FormStartPosition.CenterScreen;
            DoubleBuffered = true;

            // ----- SOL MENÜ -----
            pnlSol.SetBounds(menuKonum - menuGenislik, 0, menuGenislik, ClientSize.Height);
            pnlSol.BackColor = arkaPlan;
            pnlSol.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            Controls.Add(pnlSol);

            Label lblUygulama = Etiket("Not Defterim", 30, 18, pnlSol);
            lblUygulama.Font = new Font(yaziTipi, 20, FontStyle.Bold);

            Panel pnlAra = Kutu(30, 66, 340, 36, pnlSol);
            txtAra.SetBounds(12, 7, 316, 24);
            txtAra.PlaceholderText = "Notlarda ara...";
            txtAra.BorderStyle = BorderStyle.None;
            txtAra.Font = new Font(yaziTipi, 11);
            pnlAra.Controls.Add(txtAra);

            KartStil(btnTumu, "Tüm notlar", vurgu, 30, 118);
            KartStil(btnOkul, "Okul", ikinciRenk, 205, 118);
            KartStil(btnKisisel, "Kişisel", ikinciRenk, 30, 196);
            KartStil(btnFikirler, "Fikirler", vurgu, 205, 196);

            Label lblNotlarim = Etiket("Notlarım", 32, 280, pnlSol);
            lblNotlarim.Font = new Font(yaziTipi, 15, FontStyle.Bold);

            pnlListe.SetBounds(30, 318, 340, ClientSize.Height - 318 - 25);
            pnlListe.BackColor = kart;
            pnlListe.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            pnlSol.Controls.Add(pnlListe);
            Yuvarlat(pnlListe, 18);
            pnlListe.Resize += (s, e) => Yuvarlat(pnlListe, 18);

            lstNotlar.SetBounds(8, 10, 324, pnlListe.Height - 20);
            lstNotlar.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            lstNotlar.BorderStyle = BorderStyle.None;
            lstNotlar.BackColor = kart;
            lstNotlar.DrawMode = DrawMode.OwnerDrawFixed;
            lstNotlar.ItemHeight = 54;
            lstNotlar.DrawItem += LstNotlar_DrawItem;
            pnlListe.Controls.Add(lstNotlar);

            // ----- SAĞ TARAF: YAZMA ALANI -----
            pnlSag.BackColor = kart;
            Controls.Add(pnlSag);
            pnlSag.Resize += (s, e) => Yuvarlat(pnlSag, 18);
            YerlesimGuncelle();

            int w = pnlSag.Width - 50;
            int gorevW = 270;

            ButonStil(btnMenu, "☰", arkaPlan, yaziKoyu, 20, 16, 48, pnlSag);
            btnMenu.Font = new Font(yaziTipi, 14, FontStyle.Bold);
            btnMenu.Click += (s, e) => MenuAcKapat();
            Etiket("Menüyü aç / kapat", 78, 27, pnlSag).ForeColor = yaziSoluk;

            Etiket("Başlık", 25, 76, pnlSag).ForeColor = yaziSoluk;
            txtBaslik.SetBounds(25, 100, w, 34);
            txtBaslik.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtBaslik.Font = new Font(yaziTipi, 16, FontStyle.Bold);
            txtBaslik.BorderStyle = BorderStyle.None;
            txtBaslik.BackColor = kart;
            txtBaslik.ForeColor = yaziKoyu;
            txtBaslik.PlaceholderText = "Not başlığı";
            pnlSag.Controls.Add(txtBaslik);

            Etiket("Kategori", 25, 150, pnlSag).ForeColor = yaziSoluk;
            cmbKategori.SetBounds(25, 174, 200, 30);
            cmbKategori.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbKategori.FlatStyle = FlatStyle.Flat;
            cmbKategori.Items.AddRange(new object[] { "Okul", "Kişisel", "Fikirler" });
            cmbKategori.SelectedIndex = 1;
            pnlSag.Controls.Add(cmbKategori);

            int altY = 222;
            int alanH = pnlSag.Height - altY - 135;
            Etiket("İçerik", 25, altY, pnlSag).ForeColor = yaziSoluk;
            txtIcerik.SetBounds(25, altY + 26, w - gorevW - 15, alanH);
            txtIcerik.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            txtIcerik.Multiline = true;
            txtIcerik.ScrollBars = ScrollBars.Vertical;
            txtIcerik.BorderStyle = BorderStyle.None;
            txtIcerik.BackColor = arkaPlan;
            txtIcerik.ForeColor = yaziKoyu;
            txtIcerik.Font = new Font(yaziTipi, 12);
            pnlSag.Controls.Add(txtIcerik);

            pnlGorev.SetBounds(25 + w - gorevW, 150, gorevW, alanH + 26 + (altY - 150));
            pnlGorev.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            pnlGorev.BackColor = arkaPlan;
            pnlSag.Controls.Add(pnlGorev);
            Yuvarlat(pnlGorev, 16);
            pnlGorev.Resize += (s, e) => Yuvarlat(pnlGorev, 16);

            Label lblGorevler = Etiket("Görevler", 14, 12, pnlGorev);
            lblGorevler.Font = new Font(yaziTipi, 12, FontStyle.Bold);

            lblGorevDurum.AutoSize = true;
            lblGorevDurum.Location = new Point(gorevW - 110, 15);
            lblGorevDurum.ForeColor = yaziSoluk;
            lblGorevDurum.BackColor = Color.Transparent;
            pnlGorev.Controls.Add(lblGorevDurum);

            txtGorev.SetBounds(14, 50, gorevW - 80, 30);
            txtGorev.Font = new Font(yaziTipi, 11);
            txtGorev.BorderStyle = BorderStyle.FixedSingle;
            txtGorev.BackColor = kart;
            txtGorev.PlaceholderText = "Yeni görev...";
            pnlGorev.Controls.Add(txtGorev);
            ButonStil(btnGorevEkle, "+", vurgu, Color.White, gorevW - 58, 44, 44, pnlGorev);
            btnGorevEkle.Font = new Font(yaziTipi, 14, FontStyle.Bold);
            btnGorevEkle.BringToFront();   // + butonu her zaman en önde olsun

            lstGorevler.SetBounds(10, 98, gorevW - 20, pnlGorev.Height - 98 - 60);
            lstGorevler.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            lstGorevler.BorderStyle = BorderStyle.None;
            lstGorevler.BackColor = arkaPlan;
            lstGorevler.DrawMode = DrawMode.OwnerDrawFixed;
            lstGorevler.ItemHeight = 38;
            lstGorevler.DrawItem += LstGorevler_DrawItem;
            lstGorevler.MouseClick += LstGorevler_MouseClick;
            pnlGorev.Controls.Add(lstGorevler);

            ButonStil(btnGorevSil, "Seçili görevi sil", kart, Color.FromArgb(176, 80, 95), 14, pnlGorev.Height - 54, gorevW - 28, pnlGorev);
            btnGorevSil.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;

            int by = pnlSag.Height - 92;
            ButonStil(btnYeni, "+  Yeni not", arkaPlan, yaziKoyu, 25, by, 120, pnlSag);
            ButonStil(btnKaydet, "Kaydet", vurgu, Color.White, 155, by, 120, pnlSag);
            ButonStil(btnAktar, ".txt aktar", arkaPlan, yaziKoyu, 285, by, 120, pnlSag);
            ButonStil(btnSil, "Sil", Color.FromArgb(250, 228, 232), Color.FromArgb(176, 80, 95), 415, by, 120, pnlSag);
            foreach (Button b in new[] { btnYeni, btnKaydet, btnAktar, btnSil })
            {
                b.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
                b.BringToFront();
            }

            lblTarih.SetBounds(25, pnlSag.Height - 38, w, 24);
            lblTarih.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            lblTarih.ForeColor = yaziSoluk;
            lblTarih.Font = new Font(yaziTipi, 9);
            pnlSag.Controls.Add(lblTarih);
        }

        // ===== YAN MENÜ =====

        private void MenuAcKapat()
        {
            menuAcik = !menuAcik;
            menuTimer.Start();
        }

        private void MenuTimer_Tick(object? sender, EventArgs e)
        {
            int hedef = menuAcik ? menuGenislik : 0;

            if (menuKonum < hedef)
            {
                menuKonum = Math.Min(hedef, menuKonum + 30);
            }
            else if (menuKonum > hedef)
            {
                menuKonum = Math.Max(hedef, menuKonum - 30);
            }

            YerlesimGuncelle();

            if (menuKonum == hedef)
            {
                menuTimer.Stop();
            }
        }

        private void YerlesimGuncelle()
        {
            if (WindowState == FormWindowState.Minimized)
            {
                return;
            }

            pnlSol.Left = menuKonum - menuGenislik;
            int solKenar = menuKonum + 20;
            pnlSag.SetBounds(solKenar, 18, ClientSize.Width - solKenar - 20, ClientSize.Height - 36);
        }

        // ===== YARDIMCI METOTLAR =====

        private Label Etiket(string yazi, int x, int y, Control ebeveyn)
        {
            Label lbl = new Label();
            lbl.Text = yazi;
            lbl.AutoSize = true;
            lbl.Location = new Point(x, y);
            lbl.ForeColor = yaziKoyu;
            lbl.BackColor = Color.Transparent;
            ebeveyn.Controls.Add(lbl);
            return lbl;
        }

        private Panel Kutu(int x, int y, int w, int h, Control ebeveyn)
        {
            Panel pnl = new Panel();
            pnl.SetBounds(x, y, w, h);
            pnl.BackColor = kart;
            ebeveyn.Controls.Add(pnl);
            Yuvarlat(pnl, 18);
            return pnl;
        }

        private void KartStil(Button btn, string ad, Color renk, int x, int y)
        {
            btn.SetBounds(x, y, 165, 68);
            btn.Text = ad + "\n0";
            btn.TextAlign = ContentAlignment.MiddleLeft;
            btn.Padding = new Padding(10, 0, 0, 0);
            btn.Font = new Font(yaziTipi, 11, FontStyle.Bold);
            btn.BackColor = renk;
            btn.ForeColor = Color.White;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.Cursor = Cursors.Hand;
            pnlSol.Controls.Add(btn);
            if (btn is YuvarlakButon yb) yb.KoseYaricapi = 18;   // kartların köşesi biraz daha yuvarlak
        }

        private void ButonStil(Button btn, string yazi, Color renk, Color yaziRengi, int x, int y, int genislik, Control ebeveyn)
        {
            btn.SetBounds(x, y, genislik, 44);
            btn.Text = yazi;
            btn.BackColor = renk;
            btn.ForeColor = yaziRengi;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.Font = new Font(yaziTipi, 10, FontStyle.Bold);
            btn.Cursor = Cursors.Hand;
            ebeveyn.Controls.Add(btn);
            
        }

        private void Yuvarlat(Control c, int r)
        {
            int d = r * 2;
            if (c.Width < d || c.Height < d)
            {
                return;
            }

            GraphicsPath yol = new GraphicsPath();
            yol.AddArc(0, 0, d, d, 180, 90);
            yol.AddArc(c.Width - d, 0, d, d, 270, 90);
            yol.AddArc(c.Width - d, c.Height - d, d, d, 0, 90);
            yol.AddArc(0, c.Height - d, d, d, 90, 90);
            yol.CloseFigure();
            c.Region = new Region(yol);
        }

        // ===== LİSTE ÇİZİMLERİ =====

        private void LstNotlar_DrawItem(object? sender, DrawItemEventArgs e)
        {
            if (e.Index < 0)
            {
                return;
            }

            bool secili = (e.State & DrawItemState.Selected) != 0;
            using (Brush bg = new SolidBrush(secili ? vurguAcik : kart))
            {
                e.Graphics.FillRectangle(bg, e.Bounds);
            }

            if (lstNotlar.Items[e.Index] is Not not)
            {
                using (Font baslikFont = new Font(yaziTipi, 11, FontStyle.Bold))
                using (Font tarihFont = new Font(yaziTipi, 8.5f))
                using (Brush koyu = new SolidBrush(yaziKoyu))
                using (Brush soluk = new SolidBrush(yaziSoluk))
                {
                    e.Graphics.DrawString(not.Baslik, baslikFont, koyu, e.Bounds.X + 12, e.Bounds.Y + 7);
                    string alt = not.Kategori + "  ·  " + not.DuzenlemeTarihi.ToString("dd.MM.yyyy HH:mm");
                    e.Graphics.DrawString(alt, tarihFont, soluk, e.Bounds.X + 12, e.Bounds.Y + 31);
                }
            }

            using (Pen cizgi = new Pen(Color.FromArgb(228, 234, 244)))
            {
                e.Graphics.DrawLine(cizgi, e.Bounds.Left + 12, e.Bounds.Bottom - 1, e.Bounds.Right - 12, e.Bounds.Bottom - 1);
            }
        }

        private void LstGorevler_DrawItem(object? sender, DrawItemEventArgs e)
        {
            if (e.Index < 0)
            {
                return;
            }

            bool secili = (e.State & DrawItemState.Selected) != 0;
            using (Brush bg = new SolidBrush(secili ? vurguAcik : arkaPlan))
            {
                e.Graphics.FillRectangle(bg, e.Bounds);
            }

            if (lstGorevler.Items[e.Index] is Gorev g)
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

                Rectangle daire = new Rectangle(e.Bounds.X + 8, e.Bounds.Y + 8, 22, 22);
                using (Brush b = new SolidBrush(g.Tamamlandi ? yesil : kirmizi))
                {
                    e.Graphics.FillEllipse(b, daire);
                }
                using (Font f = new Font(yaziTipi, 9, FontStyle.Bold))
                using (StringFormat orta = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
                {
                    e.Graphics.DrawString(g.Tamamlandi ? "✓" : "✕", f, Brushes.White, daire, orta);
                }

                using (Font yf = new Font(yaziTipi, 10.5f))
                using (Brush yb = new SolidBrush(g.Tamamlandi ? yaziSoluk : yaziKoyu))
                {
                    e.Graphics.DrawString(g.Metin, yf, yb, e.Bounds.X + 38, e.Bounds.Y + 9);
                }
            }
        }
    }
}