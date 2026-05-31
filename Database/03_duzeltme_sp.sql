-- Daha önce kurulum yaptıysanız bu dosyayı MySQL'de çalıştırın (yeni SP + dashboard düzeltmesi)
USE ai_model_management;

DELIMITER $$

DROP PROCEDURE IF EXISTS ai_ModelMetrikOzet$$
CREATE PROCEDURE ai_ModelMetrikOzet(IN mid VARCHAR(64))
BEGIN
    SELECT m.model_id AS ModelId,
           m.model_ad AS ModelAdi,
           m.veriseti_id AS VeriSetiId,
           IFNULL(em.accuracy, -1) AS Accuracy,
           IFNULL(em.loss, -1) AS Loss,
           IFNULL(em.f1_score, -1) AS F1Skor,
           CASE
               WHEN em.model_id IS NULL THEN 'Metrik yok'
               WHEN em.accuracy >= 0.50 AND em.loss <= 0.80 THEN 'Yayına hazır'
               ELSE 'Yetersiz'
           END AS KaliteDurumu,
           (SELECT COUNT(*) FROM ai_model_yayinlama y WHERE y.model_id = mid AND y.aktif_mi = 1) AS AktifYayinSayisi
    FROM ai_modeller m
    LEFT JOIN ai_egitim_metrikleri em ON m.model_id = em.model_id
    WHERE m.model_id = mid;
END$$

DROP PROCEDURE IF EXISTS ai_MlSurecDashboard$$
CREATE PROCEDURE ai_MlSurecDashboard()
BEGIN
    SELECT vs.veriseti_id AS VeriSetiId,
           vs.veriseti_ad AS VeriSetiAdi,
           vs.format_tipi AS FormatTipi,
           m.model_id AS ModelId,
           m.model_ad AS ModelAdi,
           m.model_mimari AS Mimari,
           em.accuracy AS Accuracy,
           em.loss AS Loss,
           em.f1_score AS F1Skor,
           em.epoch_sayisi AS Epoch,
           CASE
               WHEN em.model_id IS NULL THEN 'Model yok'
               WHEN em.accuracy >= 0.50 AND em.loss <= 0.80 THEN 'Yayına hazır'
               ELSE 'Yetersiz'
           END AS KaliteDurumu,
           CASE
               WHEN y.aktif_mi = 1 THEN 'Canlıda'
               WHEN IFNULL(y.yayin_sayisi, 0) > 0 THEN 'Pasif yayın'
               ELSE 'Yayınlanmadı'
           END AS YayinDurumu
    FROM ai_verisetleri vs
    LEFT JOIN ai_modeller m ON vs.veriseti_id = m.veriseti_id
    LEFT JOIN ai_egitim_metrikleri em ON m.model_id = em.model_id
    LEFT JOIN (
        SELECT model_id, MAX(aktif_mi) AS aktif_mi, COUNT(*) AS yayin_sayisi
        FROM ai_model_yayinlama
        GROUP BY model_id
    ) y ON m.model_id = y.model_id
    ORDER BY vs.veriseti_id, m.model_id;
END$$

DELIMITER ;
