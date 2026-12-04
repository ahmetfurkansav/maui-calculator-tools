# MAUI Hesaplama Araçları — Kredi · VKİ · Renk Seçici

![C#](https://img.shields.io/badge/C%23-512BD4?logo=dotnet&logoColor=white)
![.NET MAUI](https://img.shields.io/badge/.NET%20MAUI-512BD4?logo=dotnet&logoColor=white)

**BSM322 Görsel Programlama — Ödev 2.** .NET MAUI ile geliştirilmiş, üç araçtan oluşan çok sayfalı uygulama.

*Multi-page .NET MAUI app: loan installment calculator, BMI calculator and color picker.*

## Sayfalar
| Sayfa | Açıklama |
|---|---|
| **Kredi Hesaplama** | Tutar, yıllık faiz ve vade (slider) girilir; aylık taksit annüite formülüyle hesaplanır: `T = P·r / (1 − (1+r)^−n)`, `r = yıllık faiz / 12 / 100`. Toplam geri ödeme ve toplam faiz gösterilir. |
| **VKİ Hesaplama** | Boy ve kilo slider'ları değiştikçe Vücut Kitle İndeksi anlık hesaplanır ve kategori (Zayıf / Normal / Fazla kilolu / Obez) gösterilir. |
| **Renk Seçici** | Açılır listeden (Picker) seçilen renge göre sayfa arka planı anlık değişir. |

## Yapı
```
Sayfalar/AnaSayfa.xaml              → navigasyon menüsü
Sayfalar/KrediHesaplamaSayfasi.xaml → kredi hesaplayıcı
Sayfalar/VkiHesaplamaSayfasi.xaml   → VKİ hesaplayıcı
Sayfalar/RenkSeciciSayfasi.xaml     → renk seçici
```

## Çalıştırma
`BSM322Odev2.sln` dosyasını Visual Studio 2022 (.NET MAUI iş yükü kurulu) ile açın ve hedef platformu seçerek çalıştırın.

---
Ahmet Furkan SAV · Bartın Üniversitesi Bilgisayar Mühendisliği
