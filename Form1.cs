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

        // ===== EKRANDAKİ KONTROLLER =====
        Panel pnlSol = new Panel();      // açılıp kapanan yan menü
        Panel pnlSag = new Panel();      // not yazma alanı
        Panel pnlListe = new Panel();    // not listesinin beyaz kutusu
        Panel pnlGorev = new Panel();    // görevler kutusu
        Button btnMenu = new Button();
        TextBox txtAra = new TextBox();
        Button btnTumu = new Button();
        Button btnOkul = new Button();
        Button btnKisisel = new Button();
        Button btnFikirler = new Button();
        ListBox lstNotlar = new ListBox();
        TextBox txtBaslik = new TextBox();
        ComboBox cmbKategori = new ComboBox();
        TextBox txtIcerik = new TextBox();
        Label lblGorevDurum = new Label();
        TextBox txtGorev = new TextBox();
        Button btnGorevEkle = new Button();
        ListBox lstGorevler = new ListBox();
        Button btnGorevSil = new Button();
        Button btnYeni = new Button();
        Button btnKaydet = new Button();
        Button btnAktar = new Button();
        Button btnSil = new Button();
        Label lblTarih = new Label();

        // ===== YAN MENÜ ANİMASYONU =====
        System.Windows.Forms.Timer menuTimer = new System.Windows.Forms.Timer();
        const int menuGenislik = 390;   // menü açıkken genişliği
        int menuKonum = menuGenislik;   // başta AÇIK
        bool menuAcik = true;

        public Form1()
        {
            InitializeComponent();
            ArayuzuOlustur();

            menuTimer.Interval = 10;
            menuTimer.Tick += MenuTimer_Tick;
            Resize += (s, e) => YerlesimGuncelle();

            // Şimdilik görünüşü görmek için örnek görevler (sonra sileceğiz)
            lstGorevler.Items.Add(new Gorev { Metin = "Not sınıfını yaz", Tamamlandi = true });
            lstGorevler.Items.Add(new Gorev { Metin = "JSON kaydetme", Tamamlandi = true });
            lstGorevler.Items.Add(new Gorev { Metin = "README yaz", Tamamlandi = false });
            GorevDurumuGuncelle();
        }

        // Tüm ekranı oluşturur
        private void ArayuzuOlustur()
        {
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

            int w = pnlSag.Width - 50;       // içerideki genişlik
            int gorevW = 270;                // görevler kutusunun genişliği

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

            // İçerik (solda, büyük)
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

            // Görevler kutusu (sağda)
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

            // Alt butonlar
            int by = pnlSag.Height - 92;
            ButonStil(btnYeni, "+  Yeni not", arkaPlan, yaziKoyu, 25, by, 120, pnlSag);
            ButonStil(btnKaydet, "Kaydet", vurgu, Color.White, 155, by, 120, pnlSag);
            ButonStil(btnAktar, ".txt aktar", arkaPlan, yaziKoyu, 285, by, 120, pnlSag);
            ButonStil(btnSil, "Sil", Color.FromArgb(250, 228, 232), Color.FromArgb(176, 80, 95), 415, by, 120, pnlSag);
            foreach (Button b in new[] { btnYeni, btnKaydet, btnAktar, btnSil })
            {
                b.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
                b.BringToFront();   // butonlar her zaman en önde görünsün
            }

            lblTarih.SetBounds(25, pnlSag.Height - 38, w, 24);
            lblTarih.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            lblTarih.ForeColor = yaziSoluk;
            lblTarih.Font = new Font(yaziTipi, 9);
            lblTarih.Text = "Yeni not";
            pnlSag.Controls.Add(lblTarih);
        }

        // ===== GÖREVLER =====

        // Görev dairesine tıklanınca ✓ / ✕ arasında değiştir
        private void LstGorevler_MouseClick(object? sender, MouseEventArgs e)
        {
            int i = lstGorevler.IndexFromPoint(e.Location);

            // Sadece soldaki daireye tıklanınca değişsin (yazıya tıklamak sadece seçer)
            if (i >= 0 && e.X < 40 && lstGorevler.Items[i] is Gorev g)
            {
                g.Tamamlandi = !g.Tamamlandi;
                lstGorevler.Invalidate();
                GorevDurumuGuncelle();
            }
        }

        // "2 / 3 tamam" yazısını günceller
        private void GorevDurumuGuncelle()
        {
            int toplam = lstGorevler.Items.Count;
            int biten = lstGorevler.Items.Cast<Gorev>().Count(g => g.Tamamlandi);
            lblGorevDurum.Text = toplam == 0 ? "" : biten + " / " + toplam + " tamam";
        }

        // Her görevi çizer: renkli daire (✓ veya ✕) + yazı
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

                // Daire: yapıldıysa yeşil ✓, yapılmadıysa kırmızı ✕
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

                // Yazı: yapıldıysa üstü çizili ve soluk
                FontStyle stil = FontStyle.Regular;
                using (Font yf = new Font(yaziTipi, 10.5f, stil))
                using (Brush yb = new SolidBrush(g.Tamamlandi ? yaziSoluk : yaziKoyu))
                {
                    e.Graphics.DrawString(g.Metin, yf, yb, e.Bounds.X + 38, e.Bounds.Y + 9);
                }
            }
        }

        // ===== YAN MENÜ =====

        private void MenuAcKapat()
        {
            menuAcik = !menuAcik;
            menuTimer.Start();
        }

        // Menüyü her tıkta 30 piksel kaydırır (kayma animasyonu)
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

        // Menünün ve yazma alanının yerini hesaplar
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
            Yuvarlat(btn, 18);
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
            Yuvarlat(btn, 14);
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
    }
}