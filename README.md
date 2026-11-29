# YMH219 - Floppy Bird Oyunu

YMH219 Nesne Tabanlı Programlama dersi kapsamında geliştirilmiş, C# ve Windows Forms tabanlı nesne yönelimli Flappy Bird masaüstü oyunu.

## Teknolojiler

* C# / .NET
* Windows Forms, System.Drawing
* Windows Forms Timer

## Kurulum ve Çalıştırma

1. Depoyu indir veya klonla.
2. `YMH219-FloppyBird.slnx` dosyasını Visual Studio ile aç.
3. `YMH219-FloppyBird` projesini başlangıç projesi seçip **F5** ile çalıştır.

## Kontroller ve Özellikler

* **Zıplama / Başlatma:** Boşluk (`Space`), Yukarı Ok veya Fare Sol Tuşu
* **Yeniden Başlatma:** Oyun bittiğinde Boşluk (`Space`), Yukarı Ok veya Fare Sol Tuşu ile yeni oyuna başlama
* **Skor ve Zorluk:** Anlık skor takibi, en yüksek skor kaydı, borular arasından geçişle puan kazanma ve çarpışma kontrolü

## Sınıflar

| Sınıf | Sorumluluk |
| :--- | :--- |
| `Form1` | Oyun penceresi, kullanıcı girdileri, çizim/döngü olayları ve oyun ekranı akışı |
| `OyunDurumu` | Skor yönetimi, zorluk/hız ölçeklendirme ve en yüksek skor durumu |
| `Program` | Uygulamanın başlangıç noktası |

## Ekran Görüntüleri

### Oyun Esnasında
![Oyun Esnasında](YMH219-FloppyBird/Oyun%20Esnas%C4%B1nda.png)

### Oyun Sonunda
![Oyun Sonunda](YMH219-FloppyBird/Oyun%20Sonunda.png)

## Doğrulama ve Sınırlamalar

* `.gitignore` ile `bin/`, `obj/`, `.vs/` gibi derleme ve önbellek klasörleri hariç tutulmuştur.
* Windows masaüstü ortamı için geliştirilmiştir.
