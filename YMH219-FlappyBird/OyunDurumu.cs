using System;
using System.IO;

namespace YMH219_FlappyBird
{
    public class OyunDurumu
    {
        public int Skor { get; private set; }
        public int EnYuksekSkor { get; private set; }
        public int YerCekimi { get; set; } = 6;
        public int BoruHizi { get; private set; } = 8;
        public bool OyunBitti { get; private set; }
        public bool OyunBasladi { get; private set; }

        private readonly string _skorDosyaYolu = "highscore.txt";

        public OyunDurumu()
        {
            EnYuksekSkoruYukle();
        }

        public void OyunuBaslat()
        {
            Skor = 0;
            BoruHizi = 8;
            YerCekimi = 6;
            OyunBitti = false;
            OyunBasladi = true;
        }

        public void SkorArtir()
        {
            Skor++;
            if (Skor % 5 == 0 && BoruHizi < 18)
            {
                BoruHizi += 2;
            }

            if (Skor > EnYuksekSkor)
            {
                EnYuksekSkor = Skor;
                EnYuksekSkoruKaydet();
            }
        }

        public void OyunuBitir()
        {
            OyunBitti = true;
            OyunBasladi = false;
        }

        private void EnYuksekSkoruYukle()
        {
            try
            {
                if (File.Exists(_skorDosyaYolu) &&
                    int.TryParse(File.ReadAllText(_skorDosyaYolu), out int kayitliSkor))
                {
                    EnYuksekSkor = kayitliSkor;
                }
            }
            catch
            {
                EnYuksekSkor = 0;
            }
        }

        private void EnYuksekSkoruKaydet()
        {
            try
            {
                File.WriteAllText(_skorDosyaYolu, EnYuksekSkor.ToString());
            }
            catch
            {
                // Dosya yazma hatasi oyunun akisini bozmamali
            }
        }
    }
}