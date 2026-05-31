-- Daha önce ai_model_management_full.sql çalıştırdıysanız SADECE bu dosyayı çalıştırın.
USE ai_model_management;

INSERT IGNORE INTO ai_verisetleri VALUES
('VS003','Ses Komut Tanıma','ASR','Ses',8000,'K002');

INSERT IGNORE INTO ai_etiketleme_gorevleri VALUES
('G003','VS003','K003','Tamamlandı',120);

INSERT IGNORE INTO ai_model_yayinlama VALUES
('Y001','M001','D001','2026-03-01 10:00:00',1);

-- Aşağıdaki prosedürler ai_model_management_full.sql ile aynıdır (güncelleme paketi)
