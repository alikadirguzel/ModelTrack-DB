# Yapay Zeka Eğitim Verisi ve Model Yönetim Sistemi

**Öğrenci:** Ali Kadir GÜZEL — 23640310012  
**Ders:** BSM303 Veritabanı Yönetim Sistemleri — Final Ek Ödevi

## Mimari (N-Katmanlı)

| Katman | Proje | Görev |
|--------|-------|--------|
| Sunum (UI) | `AIModelManagement.UI` | WinForms arayüz |
| İş (BL) | `AIModelManagement.BL` | Doğrulama, iş kuralları |
| Veri Erişim (DAL) | `AIModelManagement.DAL` | **Yalnızca stored procedure** çağrıları |
| Varlıklar | `AIModelManagement.Entities` | POCO modeller |

**Kural:** Hiçbir katmanda doğrudan `SELECT` / `INSERT` / `UPDATE` / `DELETE` SQL metni yoktur.

## Kurulum

### 1. MySQL veritabanı

MySQL Workbench veya komut satırında şu dosyayı çalıştırın:

`Database/ai_model_management_full.sql`

Bu script tabloları, örnek verileri, stored procedure’leri, trigger’ları ve UDF’leri oluşturur.

### 2. Bağlantı ayarı

`AIModelManagement.UI/appsettings.json` içindeki bağlantı dizesini düzenleyin:

```json
"AiDb": "Server=localhost;Port=3306;Database=ai_model_management;User ID=root;Password=SIFRENIZ;Charset=utf8mb4;"
```

Uygulama açılışında bağlantı penceresi de sunulur.

### 3. Uygulamayı çalıştırma

Visual Studio ile `AIModelManagement.sln` dosyasını açın, başlangıç projesi olarak **AIModelManagement.UI** seçin ve F5 ile çalıştırın.

veya:

```powershell
cd "c:\Users\Ali Kadir Güzel\OneDrive\Masaüstü\VeriTabanı_FinalÖdevi"
dotnet build
dotnet run --project AIModelManagement.UI
```

## ★ ML Süreç sekmesi (gösterim / demo)

İlk sekme uçtan uca MLOps akışını gösterir:

1. **Eğitime hazır veri seti** seçilir (etiketleme tamamlanmış setler).
2. **Model + metrikler** tek tıkla `ai_EgitimKaydet` SP ile kaydedilir (accuracy, loss, F1, epoch).
3. Kalite durumu anlık gösterilir (accuracy ≥ 0.50, loss ≤ 0.80).
4. **Canlıya al** ile `ai_YayinlamaEkle` + trigger çalışır.
5. Sağ panelde **sistem özeti** tablosu: veri seti → model → accuracy → yayın durumu.

**Demo:** `VS003` (Ses) seçin → Accuracy 0.88 → Kaydet → Canlıya al.  
**Başarısız yayın testi:** `M002` model ID ile düşük accuracy ile deneyin.

Veritabanını daha önce kurduysanız `Database/ai_model_management_full.sql` dosyasını yeniden çalıştırın (yeni SP’ler için).

## Modüller

- Kullanıcı yönetimi (roller: Yönetici, Veri Bilimci, Etiketleyici)
- Veri seti yönetimi (format: Görüntü, Metin, Ses, Tabular)
- Etiketleme görevleri (trigger: sadece Etiketleyici)
- Model ve eğitim metrikleri
- Donanım ve model yayınlama (trigger: accuracy ≥ 0.50, loss ≤ 0.80)
- Raporlar: `fn_VerisetiOrtalamaF1`, `fn_PersonelToplamSure` (SP üzerinden)

## Demo senaryoları

1. **Başarılı yayın:** Model `M001` (acc=0.92) → Yayınlama sekmesinde `Y001`, `M001`, `D001` ile ekleme.
2. **Engellenen yayın:** Model `M002` (acc=0.45) → Trigger hata verir.
3. **Etiketleyici kontrolü:** Göreve `K002` (Veri Bilimci) atanırsa trigger engeller; `K003` kabul edilir.
