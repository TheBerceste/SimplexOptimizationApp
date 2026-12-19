# Big-M Simplex Optimization Solver (C# OOP)

![C#](https://img.shields.io/badge/C%23-OOP-512BD4?logo=csharp&logoColor=white)
![.NET](https://img.shields.io/badge/.NET-11.0-512BD4?logo=dotnet&logoColor=white)
![Algorithm](https://img.shields.io/badge/Algorithm-Big--M%20Simplex-2ea44f)
![PlantUML](https://img.shields.io/badge/UML-PlantUML-orange)
![Tests](https://img.shields.io/badge/Tests-4%2F4%20Passing-brightgreen)

Doğrusal programlama (Linear Programming) problemlerini **Big-M Simplex** yöntemiyle çözen, çözüm mantığı ile komut satırı girdi/çıktı katmanı tamamen ayrılmış nesne yönelimli (OOP) C# konsol uygulaması.

---

## Proje Kapsamı ve Özellikler

- [x] **Dinamik Problem Desteği:** Minimum gereksinim olan **5 değişken / 4 kısıt** (ve üstü/altı) tüm doğrusal optimizasyon problemlerini dinamik olarak çözer.
- [x] **Tam Big-M Simplex Motoru:** Hem **Maksimizasyon** hem **Minimizasyon** amaç fonksiyonlarını ve `<=`, `>=`, `=` kısıt türlerini destekler.
- [x] **Sembolik `BigMValue` Yapısı:** `Real + MCoeff * M` gösterimiyle büyük sayısal `M` yuvarlama hatalarını ortadan kaldırır; iterasyon tablolarında `-M-3`, `M-2` gibi gerçek sembolik katsayıları gösterir.
- [x] **Özel Durum Tespiti:** **Optimal**, **Sınırsız (`Unbounded`)** ve **Çözümsüz (`Infeasible`)** durumlarını otomatik algılar.
- [x] **Katmanlı OOP & UML Tasarımı:** `Models`, `Core`, `IO` ve `Testing` katmanlarına ayrılmış mimari ile uygulamayla birebir uyumlu PlantUML **Sınıf** ve **Sıralama** diyagramları.

---

## Doğrulama ve Test Sonuçları (4 Senaryo)

Tüm test senaryoları `dotnet run -- --test` komutuyla tekrarlanabilir şekilde çalıştırılır ve tam iterasyon tabloları `outputs/test_results.txt` dosyasına kaydedilir:

| Test ID | Senaryo | Beklenen Durum | Beklenen $Z^*$ | Gerçekleşen $Z^*$ | Sonuç |
| :--- | :--- | :---: | :---: | :---: | :---: |
| **TEST-1** | 2. Grup Elle Çözümlü Ana Örnek (5 Değişken, 4 Kısıt, Max) | `Optimal` | `26000/11` (`2363.6364`) | `2363.6364` | **PASS** |
| **TEST-2** | Big-M Minimizasyon (`>=` ve `=`, 5 Değişken, 4 Kısıt) | `Optimal` | `14` | `14` | **PASS** |
| **TEST-3** | Sınırsız Çözüm Kontrolü | `Unbounded` | `∞` | `Unbounded` | **PASS** |
| **TEST-4** | Çözümsüz Problem Kontrolü (Big-M Yapay Değişken) | `Infeasible` | — | `Infeasible` | **PASS** |

> **TEST-1 Doğrulama Notu:** `X1 = 180/11 (16.3636)`, `X2 = 210/11 (19.0909)`, `X3 = 250/11 (22.7273)`, `X4 = 0`, `X5 = 0`, `S4 = 100/11 (9.0909)` değerleri ve tüm ara pivot adımları Endüstri Mühendisliği ekibinin elle çözümüyle **%100 birebir örtüşmektedir**.

---

## Örnek Konsol Çıktısı (TEST-1 Final Tablosu)

```text
--- İterasyon 3 Tablosu ---
Temel           X1        X2        X3        X4        X5        S1        S2        S3        S4       RHS     Ratio
----------------------------------------------------------------------------------------------------------------------
Z                0         0         0      6.82      1.36     11.82      5.45      3.64         0   2363.64         -
X3               0         0         1      0.36      0.27      0.36      0.09     -0.27         0     22.73         -
X2               0         1         0      1.55     -0.09     -0.45      0.64      0.09         0     19.09         -
X1               1         0         0     -0.82      0.64      0.18     -0.45      0.36         0     16.36         -
S4               0         0         0      0.55      1.91     -0.45     -0.36      0.09         1      9.09         -
  Not: Z satırındaki tüm indirgenmiş maliyet katsayıları >= 0 -> Optimal çözüme ulaşıldı.
```

---

## Kurulum ve Çalıştırma

### 1. Repoyu Klonlayın
```powershell
git clone https://github.com/TheBerceste/SimplexOptimizationApp.git
cd SimplexOptimizationApp
```

### 2. Projeyi Derleyin
```powershell
dotnet build
```

### 3. Etkileşimli Konsol Uygulamasını Çalıştırın
```powershell
dotnet run
```

### 4. Otomatik Test Paketini veya Tek Bir Girdi Dosyasını Çalıştırın
```powershell
# Tüm doğrulama testlerini çalıştır ve outputs/test_results.txt dosyasına kaydet
dotnet run -- --test

# Belirli bir .txt girdi dosyasını çöz
dotnet run -- --file samples/group2_hand_solved_5var_4con.txt
```

---

## Klasör Yapısı

```text
SimplexOptimizationApp/
├── Core/                     # Saf Big-M Simplex çözüm motoru (ILinearProgramSolver, BigMValue, SimplexTableau, BigMSimplexSolver)
├── Models/                   # Kapsüllenmiş veri modelleri ve enum'lar (LinearProgram, Constraint, SimplexSolution, IterationSnapshot)
├── IO/                       # Konsol arayüzü (ConsoleInterface) ve dosya okuyucu (ProblemParser)
├── Testing/                  # Otomatik test koşucusu (TestRunner, TestCase)
├── samples/                  # Örnek girdi dosyaları (.txt)
├── outputs/                  # Kaydedilmiş doğrulama çıktıları (test_results.txt)
├── docs/                     # PlantUML diyagramları (class_diagram.puml, sequence_diagram.puml)
├── Program.cs
├── SimplexOptimizationApp.csproj
├── .gitignore
└── README.md
```

---

## Geliştirici

**İlayda Dinçer** – Samsun Üniversitesi, Yazılım Mühendisliği  
Ders: *YZM205 – Nesne Yönelimli Programlama Laboratuvarı & ENM301 – Operations Research II (2. Grup)*
