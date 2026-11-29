using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Media;
using System.Windows.Forms;

namespace YMH219_FlappyBird
{
    public partial class Form1 : Form
    {
        private readonly OyunDurumu _oyunDurumu;
        private readonly System.Windows.Forms.Timer _oyunZamanlayici;
        private readonly Random _rastgele = new Random();

        private Rectangle _kus;
        private Rectangle _ustBoru;
        private Rectangle _altBoru;
        private Rectangle _zemin;

        private const int BoruGenisligi = 75;
        private const int BoruBoslugu = 155;
        private bool _boruGecildi;
        private int _kanatSayaci;

        public Form1()
        {
            InitializeComponent();

            Text = "YMH219 - Flappy Bird";
            ClientSize = new Size(480, 640);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            DoubleBuffered = true;
            KeyPreview = true;

            _oyunDurumu = new OyunDurumu();

            _oyunZamanlayici = new System.Windows.Forms.Timer
            {
                Interval = 20 // ~50 FPS
            };
            _oyunZamanlayici.Tick += OyunDongusu_Tick;

            KeyDown += Form1_KeyDown;
            KeyUp += Form1_KeyUp;
            MouseDown += Form1_MouseDown;

            SahneyiHazirla();
        }

        private void SahneyiHazirla()
        {
            int zeminYuksekligi = 80;
            _zemin = new Rectangle(0, ClientSize.Height - zeminYuksekligi, ClientSize.Width, zeminYuksekligi);
            _kus = new Rectangle(95, ClientSize.Height / 2 - 20, 38, 28);
            BorulariKonumlandir(ClientSize.Width + 120);
        }

        private void BorulariKonumlandir(int xKonumu)
        {
            int minUstYukseklik = 70;
            int maxUstYukseklik = _zemin.Top - BoruBoslugu - 70;
            int ustYukseklik = _rastgele.Next(minUstYukseklik, maxUstYukseklik);

            _ustBoru = new Rectangle(xKonumu, 0, BoruGenisligi, ustYukseklik);
            int altY = ustYukseklik + BoruBoslugu;
            _altBoru = new Rectangle(xKonumu, altY, BoruGenisligi, _zemin.Top - altY);
            _boruGecildi = false;
        }

        private void OyunuYenidenBaslat()
        {
            SahneyiHazirla();
            _oyunDurumu.OyunuBaslat();
            _oyunZamanlayici.Start();
            Invalidate();
        }

        private void Zipla()
        {
            if (!_oyunDurumu.OyunBasladi)
            {
                OyunuYenidenBaslat();
            }

            _oyunDurumu.YerCekimi = -11;
            SystemSounds.Asterisk.Play();
        }

        private void OyunDongusu_Tick(object? sender, EventArgs e)
        {
            if (!_oyunDurumu.OyunBasladi || _oyunDurumu.OyunBitti)
                return;

            _kanatSayaci++;

            // Yerçekimi ve kuş hareketi
            _kus.Y += _oyunDurumu.YerCekimi;
            if (_oyunDurumu.YerCekimi < 10)
            {
                _oyunDurumu.YerCekimi += 1;
            }

            // Üst sınırdan taşmayı engelle
            if (_kus.Top < 0)
            {
                _kus.Y = 0;
            }

            // Boru hareketi
            _ustBoru.X -= _oyunDurumu.BoruHizi;
            _altBoru.X -= _oyunDurumu.BoruHizi;

            // Boru geçildiğinde skor artır
            if (!_boruGecildi && _ustBoru.Right < _kus.Left)
            {
                _boruGecildi = true;
                _oyunDurumu.SkorArtir();
            }

            // Ekrandan çıkan boruyu sağdan yeniden getir
            if (_ustBoru.Right < 0)
            {
                BorulariKonumlandir(ClientSize.Width + 40);
            }

            // Çarpışma kontrolü
            Rectangle kusCarpismaAlani = Rectangle.Inflate(_kus, -4, -4);
            if (kusCarpismaAlani.IntersectsWith(_ustBoru) ||
                kusCarpismaAlani.IntersectsWith(_altBoru) ||
                kusCarpismaAlani.IntersectsWith(_zemin))
            {
                _oyunDurumu.OyunuBitir();
                _oyunZamanlayici.Stop();
                SystemSounds.Hand.Play();
            }

            Invalidate();
        }

        private void Form1_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Space || e.KeyCode == Keys.Up)
            {
                Zipla();
                e.Handled = true;
            }
            else if (e.KeyCode == Keys.R && _oyunDurumu.OyunBitti)
            {
                OyunuYenidenBaslat();
                e.Handled = true;
            }
        }

        private void Form1_KeyUp(object? sender, KeyEventArgs e)
        {
            if ((e.KeyCode == Keys.Space || e.KeyCode == Keys.Up) && _oyunDurumu.OyunBasladi)
            {
                if (_oyunDurumu.YerCekimi < 0)
                {
                    _oyunDurumu.YerCekimi = 3;
                }
            }
        }

        private void Form1_MouseDown(object? sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                Zipla();
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            // Pudra pembesi gökyüzü arka planı
            using (LinearGradientBrush gokyuzuBrush = new LinearGradientBrush(
                ClientRectangle, Color.FromArgb(248, 200, 220), Color.FromArgb(255, 238, 244), 90f))
            {
                g.FillRectangle(gokyuzuBrush, ClientRectangle);
            }

            // Yumuşak krem-beyaz bulutlar
            BulutCiz(g, 55, 85, 85);
            BulutCiz(g, 290, 60, 105);
            BulutCiz(g, 190, 150, 70);

            // Gül kurusu / pastel mürdüm borular
            BoruCiz(g, _ustBoru, true);
            BoruCiz(g, _altBoru, false);

            // Sıcak pudra-bej zemin ve koyu gül şeridi
            using (SolidBrush zeminAltBrush = new SolidBrush(Color.FromArgb(243, 214, 224)))
            using (SolidBrush zeminUstBrush = new SolidBrush(Color.FromArgb(219, 138, 168)))
            using (Pen zeminSinir = new Pen(Color.FromArgb(168, 92, 122), 3))
            {
                g.FillRectangle(zeminAltBrush, _zemin);
                g.FillRectangle(zeminUstBrush, _zemin.X, _zemin.Y, _zemin.Width, 18);
                g.DrawLine(zeminSinir, 0, _zemin.Y, ClientSize.Width, _zemin.Y);
            }

            // Mavi kuş çizimi
            KusCiz(g);

            // Üst Skor Paneli
            using (Font skorFont = new Font("Segoe UI", 14, FontStyle.Bold))
            using (SolidBrush golgeBrush = new SolidBrush(Color.FromArgb(90, 130, 60, 90)))
            using (SolidBrush yaziBrush = new SolidBrush(Color.FromArgb(128, 48, 82)))
            {
                string skorMetni = $"Skor: {_oyunDurumu.Skor}   |   En Yüksek: {_oyunDurumu.EnYuksekSkor}";
                g.DrawString(skorMetni, skorFont, golgeBrush, 17, 17);
                g.DrawString(skorMetni, skorFont, yaziBrush, 15, 15);
            }

            // Başlangıç veya Oyun Bitti ekranı
            if (!_oyunDurumu.OyunBasladi)
            {
                DurumKartiCiz(g);
            }
        }

        private void BulutCiz(Graphics g, int x, int y, int genislik)
        {
            using (SolidBrush bulutBrush = new SolidBrush(Color.FromArgb(225, 255, 250, 252)))
            {
                g.FillEllipse(bulutBrush, x, y, genislik * 0.6f, 32);
                g.FillEllipse(bulutBrush, x + genislik * 0.2f, y - 12, genislik * 0.55f, 40);
                g.FillEllipse(bulutBrush, x + genislik * 0.45f, y + 2, genislik * 0.55f, 30);
            }
        }

        private void BoruCiz(Graphics g, Rectangle boru, bool ustMu)
        {
            if (boru.Height <= 0) return;

            using (LinearGradientBrush boruBrush = new LinearGradientBrush(
                boru, Color.FromArgb(214, 132, 166), Color.FromArgb(176, 96, 132), 0f))
            using (Pen kenarKalemi = new Pen(Color.FromArgb(128, 58, 90), 2))
            {
                g.FillRectangle(boruBrush, boru);
                g.DrawRectangle(kenarKalemi, boru);

                int baslikYuksekligi = 24;
                int baslikY = ustMu ? boru.Bottom - baslikYuksekligi : boru.Top;
                Rectangle baslik = new Rectangle(boru.X - 5, baslikY, boru.Width + 10, baslikYuksekligi);

                g.FillRectangle(boruBrush, baslik);
                g.DrawRectangle(kenarKalemi, baslik);
            }
        }

        private void KusCiz(Graphics g)
        {
            using (LinearGradientBrush govdeBrush = new LinearGradientBrush(
                _kus, Color.FromArgb(115, 200, 255), Color.FromArgb(46, 134, 222), 90f))
            using (SolidBrush kanatBrush = new SolidBrush(Color.FromArgb(196, 235, 255)))
            using (Pen disCizgi = new Pen(Color.FromArgb(27, 79, 138), 2))
            {
                // Gövde (Canlı gök mavisi)
                g.FillEllipse(govdeBrush, _kus);
                g.DrawEllipse(disCizgi, _kus);

                // Kanat animasyonu (Açık buz mavisi)
                int kanatY = (_kanatSayaci % 10 < 5) ? _kus.Y + 12 : _kus.Y + 7;
                Rectangle kanat = new Rectangle(_kus.X + 7, kanatY, 15, 10);
                g.FillEllipse(kanatBrush, kanat);
                g.DrawEllipse(disCizgi, kanat);

                // Göz
                Rectangle goz = new Rectangle(_kus.Right - 14, _kus.Y + 5, 9, 9);
                g.FillEllipse(Brushes.White, goz);
                g.DrawEllipse(disCizgi, goz);
                g.FillEllipse(Brushes.MidnightBlue, goz.X + 4, goz.Y + 2, 4, 4);

                // Gaga (Pastel mercan-turuncu)
                Point[] gaga =
                {
                    new Point(_kus.Right - 2, _kus.Y + 13),
                    new Point(_kus.Right + 9, _kus.Y + 16),
                    new Point(_kus.Right - 2, _kus.Y + 20)
                };
                using (SolidBrush gagaBrush = new SolidBrush(Color.FromArgb(255, 148, 112)))
                {
                    g.FillPolygon(gagaBrush, gaga);
                    g.DrawPolygon(disCizgi, gaga);
                }
            }
        }

        private void DurumKartiCiz(Graphics g)
        {
            Rectangle kart = new Rectangle(55, ClientSize.Height / 2 - 95, ClientSize.Width - 110, 175);
            using (SolidBrush arkaPlan = new SolidBrush(Color.FromArgb(242, 255, 245, 249)))
            using (Pen cerceve = new Pen(Color.FromArgb(176, 96, 132), 3))
            using (Font baslikFont = new Font("Segoe UI", 18, FontStyle.Bold))
            using (Font bilgiFont = new Font("Segoe UI", 10.5f, FontStyle.Regular))
            using (SolidBrush baslikBrush = new SolidBrush(Color.FromArgb(148, 52, 94)))
            using (SolidBrush metinBrush = new SolidBrush(Color.FromArgb(85, 35, 58)))
            {
                g.FillRectangle(arkaPlan, kart);
                g.DrawRectangle(cerceve, kart);

                StringFormat merkez = new StringFormat
                {
                    Alignment = StringAlignment.Center,
                    LineAlignment = StringAlignment.Center
                };

                if (_oyunDurumu.OyunBitti)
                {
                    g.DrawString("OYUN BİTTİ!", baslikFont, Brushes.Crimson,
                        new Rectangle(kart.X, kart.Y + 15, kart.Width, 40), merkez);

                    string ozet = $"Skorunuz: {_oyunDurumu.Skor}   |   En Yüksek: {_oyunDurumu.EnYuksekSkor}\n\n" +
                                  "Tekrar oynamak için SPACE, YUKARI OK\nveya FARE SOL TUŞUNA basın.";
                    g.DrawString(ozet, bilgiFont, metinBrush,
                        new Rectangle(kart.X + 10, kart.Y + 55, kart.Width - 20, 105), merkez);
                }
                else
                {
                    g.DrawString("FLAPPY BIRD", baslikFont, baslikBrush,
                        new Rectangle(kart.X, kart.Y + 15, kart.Width, 40), merkez);

                    string talimat = "Borulara ve zemine çarpmadan ilerleyin.\n\n" +
                                     "Başlamak ve zıplamak için SPACE, YUKARI OK\nveya FARE SOL TUŞUNA basın.";
                    g.DrawString(talimat, bilgiFont, metinBrush,
                        new Rectangle(kart.X + 10, kart.Y + 55, kart.Width - 20, 105), merkez);
                }
            }
        }
    }
}