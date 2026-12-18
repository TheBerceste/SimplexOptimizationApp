# ENM301 / YZM205 — Disiplinler Arası Optimizasyon Projesi (2. Grup)

**Konu 2:** Doğrusal Optimizasyon Problemi — **Big-M Simplex Algoritması** (C# OOP Komut Satırı Uygulaması)  
**Üniversite:** Samsun Üniversitesi — Endüstri Mühendisliği (`ENM301`) & Yazılım Mühendisliği (`YZM205`)

---

## Proje Özeti ve Özellikler

Bu uygulama, doğrusal programlama (LP) problemlerini **Big-M Simplex** yöntemiyle çözen nesne yönelimli (OOP) bir C# konsol uygulamasıdır:

- **Dinamik boyut:** Minimum gereksinim olan **5 değişken / 4 kısıt** (ve üstü/altı) tüm doğrusal programlama problemlerini çözer.
- **Tam Big-M desteği:** Hem **Maksimizasyon** hem **Minimizasyon** amaç fonksiyonlarını ve `<=`, `>=`, `=` kısıt türlerini destekler.
- **Sembolik `BigMValue` yapısı:** `Real + MCoeff * M` gösterimiyle büyük `M` değerlerinden kaynaklanan sayısal yuvarlama hatalarını ortadan kaldırır ve tablolarda `M-2`, `-M-3` gibi gerçek sembolik katsayıları gösterir.
- **Özel durum tespiti:** **Optimal**, **Sınırsız (Unbounded)** ve **Çözümsüz (Infeasible)** durumlarını otomatik algılar.
- **Katmanlı OOP Mimarisi:** Çözüm mantığı (`Core/`) girdi–çıktı (`IO/`) katmanından tamamen ayrıdır; `ILinearProgramSolver` arayüzü ile gevşek bağlı (low coupling) tasarlanmıştır.

---

## Klasör ve Mimari Yapısı

```text
SimplexOptimizationApp/
├── Program.cs                        # Komut satırı giriş noktası (etkileşimli menü / --test / --file)
├── Models/                           # Domain modelleri ve enum'lar (kapsüllenmiş veri sınıfları)
│   ├── ObjectiveType.cs
│   ├── ConstraintRelation.cs
│   ├── SolutionStatus.cs
│   ├── Constraint.cs
│   ├── LinearProgram.cs
│   ├── IterationSnapshot.cs
│   └── SimplexSolution.cs
├── Core/                             # Saf matematiksel çözüm katmanı (Console I/O içermez)
│   ├── ILinearProgramSolver.cs
│   ├── BigMValue.cs
│   ├── SimplexTableau.cs
│   └── BigMSimplexSolver.cs
├── IO/                               # Girdi/Çıktı katmanı (Dosya okuma + Konsol arayüzü)
│   ├── ProblemParser.cs
│   └── ConsoleInterface.cs
├── Testing/                          # Tekrarlanabilir otomatik test ve doğrulama katmanı
│   ├── TestCase.cs
│   └── TestRunner.cs
├── samples/                          # Örnek problem girdi dosyaları (.txt)
├── outputs/                          # Kaydedilmiş test çıktıları (test_results.txt)
└── docs/                             # PlantUML diyagramları (class_diagram.puml, sequence_diagram.puml)
```

---

## Derleme ve Çalıştırma

### Gereksinimler
- .NET SDK (`dotnet --version` ile kontrol edilebilir)

### 1) Derleme
```powershell
dotnet build
```

### 2) Etkileşimli Konsol Modu
```powershell
dotnet run
```
Açılan menüden:
- `[1]` 2. Grup 5 değişken / 4 kısıtlı ana örneğini çöz
- `[2]` Manuel yeni problem gir
- `[3]` `.txt` dosyasından problem yükle ve çöz
- `[4]` Tüm otomatik testleri çalıştır ve `outputs/test_results.txt` dosyasına kaydet

### 3) Otomatik Test Paketini Tek Komutla Çalıştırma
```powershell
dotnet run -- --test
```
Bu komut `samples/` klasöründeki 4 test senaryosunu çalıştırır, beklenen ve gerçekleşen sonuçları karşılaştırır ve tam raporu `outputs/test_results.txt` dosyasına kaydeder.

### 4) Tek Bir Girdi Dosyasını Çözme
```powershell
dotnet run -- --file samples/group2_hand_solved_5var_4con.txt
```

---

## Örnek Girdi Formatı (`samples/group2_hand_solved_5var_4con.txt`)

```text
NAME: 2. Grup Ana Örneği (5 Değişken, 4 Kısıt)
OBJ: MAX 40 30 50 25 35
CON: 2 1 3 1 2 <= 120
CON: 1 2 2 3 1 <= 100
CON: 3 2 1 1 2 <= 110
CON: 1 1 2 2 3 <= 90
```

---

## Doğrulama ve Test Sonuçları Özeti

| Test ID | Senaryo | Beklenen Durum | Beklenen $Z^*$ | Gerçekleşen $Z^*$ | Sonuç |
| :--- | :--- | :--- | :---: | :---: | :---: |
| **TEST-1** | 2. Grup Elle Çözümlü Ana Örnek (5 Değişken, 4 Kısıt, Max) | `Optimal` | `26000/11` (`2363.6364`) | `2363.6364` | **PASS** |
| **TEST-2** | Big-M Minimizasyon (`>=` ve `=`, 5 Değişken, 4 Kısıt) | `Optimal` | `14` | `14` | **PASS** |
| **TEST-3** | Sınırsız Çözüm Örneği | `Unbounded` | `∞` | `Unbounded` | **PASS** |
| **TEST-4** | Çözümsüz Problem (Big-M Yapay Değişken) | `Infeasible` | — | `Infeasible` | **PASS** |

- **TEST-1 Karar Değişkenleri Doğrulaması:** `X1 = 180/11 (16.3636)`, `X2 = 210/11 (19.0909)`, `X3 = 250/11 (22.7273)`, `X4 = 0`, `X5 = 0`, `S4 = 100/11 (9.0909)` — Endüstri Mühendisliği ekibinin elle çözdüğü 3 iterasyonluk tablo ile **%100 birebir örtüşmektedir.**

---

## UML Diyagramları

`docs/` klasöründe uygulamayla birebir uyumlu iki PlantUML diyagramı yer alır:
- `docs/class_diagram.puml` — UML Sınıf Diyagramı
- `docs/sequence_diagram.puml` — UML Sıralama (Sequence) Diyagramı

Görsel olarak görüntülemek için VS Code PlantUML eklentisi (`Alt + D`) veya [PlantUML Web Server](https://www.plantuml.com/plantuml/uml) kullanılabilir.
