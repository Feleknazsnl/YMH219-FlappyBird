# YMH219 - Flappy Bird Oyunu

**Ders:** YMH219 - Nesne Tabanlı Programlama / Görsel Programlama  
**Öğrenci:** Feleknaz Şenel  
**Geliştirme Ortamı:** C# / .NET Windows Forms (Visual Studio 2026)

---

## Proje Hakkında
C# Windows Forms ve GDI+ (`DoubleBuffered`) kullanılarak geliştirilmiş, pudra pembesi ve mavi kuş temalı masaüstü Flappy Bird oyunudur. Oyun; nesne tabanlı durum yönetimi (`OyunDurumu`), yerçekimi/zıplama fiziği, rastgele yükseklikte üretilen engeller, çarpışma algılama, ilerledikçe artan hız zorluğu ve kalıcı en yüksek skor kaydı özelliklerini içerir.

## Özellikler
- **Nesne Tabanlı Mimari:** Oyun durumu, skor takibi, zorluk seviyesi artışı ve dosya tabanlı en yüksek skor kaydı `OyunDurumu` sınıfı ile arayüzden ayrıştırılmıştır.
- **Akıcı GDI+ Çizim Motoru:** `DoubleBuffered = true` ve `Timer` (~50 FPS) döngüsü ile titreşimsiz (flicker-free) özel çizim arayüzü.
- **Çoklu Kontrol Desteği:** `SPACE`, `Yukarı Ok` tuşları ve `Fare Sol Tık` ile zıplama; oyun bitiminde `R` veya zıplama tuşlarıyla anında yeniden başlatma.
- **Kalıcı En Yüksek Skor:** Kırılan rekorlar yerel olarak `highscore.txt` dosyasına kaydedilir.

## Kurulum ve Çalıştırma
1. Depoyu bilgisayarınıza klonlayın:
   ```bash
   git clone https://github.com/Feleknazsnl/YMH219-FlappyBird.git