-- Yapay Zeka Eğitim Verisi ve Model Yönetim Sistemi
-- MySQL 8.x | BSM303 Final Ek Ödevi

CREATE DATABASE IF NOT EXISTS ai_model_management
  CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;

USE ai_model_management;

DROP TABLE IF EXISTS ai_model_yayinlama;
DROP TABLE IF EXISTS ai_egitim_metrikleri;
DROP TABLE IF EXISTS ai_etiketleme_gorevleri;
DROP TABLE IF EXISTS ai_modeller;
DROP TABLE IF EXISTS ai_verisetleri;
DROP TABLE IF EXISTS ai_donanimlar;
DROP TABLE IF EXISTS ai_kullanicilar;

CREATE TABLE ai_kullanicilar (
    kullanici_id    VARCHAR(64)  NOT NULL,
    kullanici_ad    VARCHAR(64)  NOT NULL,
    kullanici_soyad VARCHAR(64)  NOT NULL,
    kullanici_mail  VARCHAR(250) NOT NULL,
    kullanici_rol   VARCHAR(32)  NOT NULL,
    kayit_tarih     DATETIME     NOT NULL,
    PRIMARY KEY (kullanici_id)
);

CREATE TABLE ai_verisetleri (
    veriseti_id     VARCHAR(64)  NOT NULL,
    veriseti_ad     VARCHAR(250) NOT NULL,
    veriseti_kat    VARCHAR(250) NOT NULL,
    format_tipi     VARCHAR(64)  NOT NULL,
    veri_sayisi     INT          NOT NULL,
    olusturan_id    VARCHAR(64)  NOT NULL,
    PRIMARY KEY (veriseti_id),
    FOREIGN KEY (olusturan_id) REFERENCES ai_kullanicilar(kullanici_id)
        ON DELETE CASCADE ON UPDATE CASCADE
);

CREATE TABLE ai_etiketleme_gorevleri (
    gorev_id        VARCHAR(64) NOT NULL,
    veriseti_id     VARCHAR(64) NOT NULL,
    kullanici_id    VARCHAR(64) NOT NULL,
    gorev_durum     VARCHAR(32) NOT NULL,
    harcanan_sure   INT         NOT NULL,
    PRIMARY KEY (gorev_id),
    FOREIGN KEY (veriseti_id) REFERENCES ai_verisetleri(veriseti_id)
        ON DELETE CASCADE ON UPDATE CASCADE,
    FOREIGN KEY (kullanici_id) REFERENCES ai_kullanicilar(kullanici_id)
        ON DELETE CASCADE ON UPDATE CASCADE
);

CREATE TABLE ai_modeller (
    model_id        VARCHAR(64)  NOT NULL,
    model_ad        VARCHAR(250) NOT NULL,
    model_mimari    VARCHAR(128) NOT NULL,
    model_versiyon  VARCHAR(32)  NOT NULL,
    framework       VARCHAR(64)  NOT NULL,
    veriseti_id     VARCHAR(64)  NOT NULL,
    olusturan_id    VARCHAR(64)  NOT NULL,
    PRIMARY KEY (model_id),
    FOREIGN KEY (veriseti_id) REFERENCES ai_verisetleri(veriseti_id)
        ON DELETE CASCADE ON UPDATE CASCADE,
    FOREIGN KEY (olusturan_id) REFERENCES ai_kullanicilar(kullanici_id)
        ON DELETE CASCADE ON UPDATE CASCADE
);

CREATE TABLE ai_egitim_metrikleri (
    metrik_id       VARCHAR(64) NOT NULL,
    model_id        VARCHAR(64) NOT NULL,
    accuracy        FLOAT       NOT NULL,
    loss            FLOAT       NOT NULL,
    f1_score        FLOAT       NOT NULL,
    epoch_sayisi    INT         NOT NULL,
    PRIMARY KEY (metrik_id),
    UNIQUE (model_id),
    FOREIGN KEY (model_id) REFERENCES ai_modeller(model_id)
        ON DELETE CASCADE ON UPDATE CASCADE
);

CREATE TABLE ai_donanimlar (
    donanim_id      VARCHAR(64)  NOT NULL,
    cihaz_adi       VARCHAR(250) NOT NULL,
    cihaz_tipi      VARCHAR(64)  NOT NULL,
    bellek_kapasite VARCHAR(64)  NOT NULL,
    PRIMARY KEY (donanim_id)
);

CREATE TABLE ai_model_yayinlama (
    yayin_id        VARCHAR(64) NOT NULL,
    model_id        VARCHAR(64) NOT NULL,
    donanim_id      VARCHAR(64) NOT NULL,
    yayin_tarih     DATETIME    NOT NULL,
    aktif_mi        TINYINT     NOT NULL,
    PRIMARY KEY (yayin_id),
    FOREIGN KEY (model_id) REFERENCES ai_modeller(model_id)
        ON DELETE CASCADE ON UPDATE CASCADE,
    FOREIGN KEY (donanim_id) REFERENCES ai_donanimlar(donanim_id)
        ON DELETE CASCADE ON UPDATE CASCADE
);

-- Örnek veriler
INSERT INTO ai_kullanicilar VALUES
('K001','Ali','Güzel','ali@firma.com','Yönetici','2026-01-15 09:00:00'),
('K002','Ayşe','Yılmaz','ayse@firma.com','Veri Bilimci','2026-02-01 10:00:00'),
('K003','Mehmet','Demir','mehmet@firma.com','Etiketleyici','2026-02-10 11:00:00');

INSERT INTO ai_verisetleri VALUES
('VS001','Görüntü Sınıflandırma Seti','Nesne Tanıma','Görüntü',5000,'K002'),
('VS002','Metin Duygu Analizi','NLP','Metin',12000,'K002');

INSERT INTO ai_etiketleme_gorevleri VALUES
('G001','VS001','K003','Tamamlandı',180),
('G002','VS002','K003','Devam Ediyor',45);

INSERT INTO ai_modeller VALUES
('M001','ResNet50-Siniflandirici','ResNet50','1.0','PyTorch','VS001','K002'),
('M002','BERT-Duygu','BERT','2.1','PyTorch','VS002','K002');

INSERT INTO ai_egitim_metrikleri VALUES
('EM001','M001',0.92,0.15,0.89,50),
('EM002','M002',0.45,0.95,0.40,30);

INSERT INTO ai_donanimlar VALUES
('D001','GPU-Server-01','GPU Server','32 GB VRAM'),
('D002','Edge-Cihaz-01','Uç Cihaz (Edge)','8 GB RAM');

-- VS003: henüz modeli yok — süreç sekmesinde yeni eğitim demosu için
INSERT INTO ai_verisetleri VALUES
('VS003','Ses Komut Tanıma','ASR','Ses',8000,'K002');

INSERT INTO ai_etiketleme_gorevleri VALUES
('G003','VS003','K003','Tamamlandı',120);

-- M001 başarılı model canlıda (süreç özeti demosu)
INSERT INTO ai_model_yayinlama VALUES
('Y001','M001','D001','2026-03-01 10:00:00',1);

DELIMITER $$

DROP PROCEDURE IF EXISTS ai_KullanicilarHepsi$$
CREATE PROCEDURE ai_KullanicilarHepsi()
BEGIN
    SELECT kullanici_id AS ID, kullanici_ad AS Adi, kullanici_soyad AS Soyadi,
           kullanici_mail AS EPosta, kullanici_rol AS Rolu, kayit_tarih AS KayitTarihi
    FROM ai_kullanicilar;
END$$

DROP PROCEDURE IF EXISTS ai_KullaniciEkle$$
CREATE PROCEDURE ai_KullaniciEkle(
    IN id VARCHAR(64), IN ad VARCHAR(64), IN soy VARCHAR(64),
    IN mail VARCHAR(250), IN rol VARCHAR(32), IN tarih DATETIME)
BEGIN
    INSERT INTO ai_kullanicilar VALUES (id, ad, soy, mail, rol, tarih);
END$$

DROP PROCEDURE IF EXISTS ai_KullaniciGuncelle$$
CREATE PROCEDURE ai_KullaniciGuncelle(
    IN id VARCHAR(64), IN ad VARCHAR(64), IN soy VARCHAR(64),
    IN mail VARCHAR(250), IN rol VARCHAR(32))
BEGIN
    UPDATE ai_kullanicilar
    SET kullanici_ad = ad, kullanici_soyad = soy, kullanici_mail = mail, kullanici_rol = rol
    WHERE kullanici_id = id;
END$$

DROP PROCEDURE IF EXISTS ai_KullaniciSil$$
CREATE PROCEDURE ai_KullaniciSil(IN id VARCHAR(64))
BEGIN
    DELETE FROM ai_kullanicilar WHERE kullanici_id = id;
END$$

DROP PROCEDURE IF EXISTS ai_KullaniciBul$$
CREATE PROCEDURE ai_KullaniciBul(IN filtre VARCHAR(250))
BEGIN
    SELECT * FROM ai_kullanicilar
    WHERE kullanici_id LIKE CONCAT('%', filtre, '%') OR kullanici_ad LIKE CONCAT('%', filtre, '%')
       OR kullanici_soyad LIKE CONCAT('%', filtre, '%') OR kullanici_mail LIKE CONCAT('%', filtre, '%')
       OR kullanici_rol LIKE CONCAT('%', filtre, '%');
END$$

DROP PROCEDURE IF EXISTS ai_VerisetleriHepsi$$
CREATE PROCEDURE ai_VerisetleriHepsi()
BEGIN
    SELECT * FROM ai_verisetleri;
END$$

DROP PROCEDURE IF EXISTS ai_VerisetiEkle$$
CREATE PROCEDURE ai_VerisetiEkle(
    IN id VARCHAR(64), IN ad VARCHAR(250), IN kat VARCHAR(250),
    IN ftipi VARCHAR(64), IN sayi INT, IN ouid VARCHAR(64))
BEGIN
    INSERT INTO ai_verisetleri VALUES (id, ad, kat, ftipi, sayi, ouid);
END$$

DROP PROCEDURE IF EXISTS ai_VerisetiGuncelle$$
CREATE PROCEDURE ai_VerisetiGuncelle(
    IN id VARCHAR(64), IN ad VARCHAR(250), IN kat VARCHAR(250),
    IN ftipi VARCHAR(64), IN sayi INT)
BEGIN
    UPDATE ai_verisetleri
    SET veriseti_ad = ad, veriseti_kat = kat, format_tipi = ftipi, veri_sayisi = sayi
    WHERE veriseti_id = id;
END$$

DROP PROCEDURE IF EXISTS ai_VerisetiSil$$
CREATE PROCEDURE ai_VerisetiSil(IN id VARCHAR(64))
BEGIN
    DELETE FROM ai_verisetleri WHERE veriseti_id = id;
END$$

DROP PROCEDURE IF EXISTS ai_VerisetiBul$$
CREATE PROCEDURE ai_VerisetiBul(IN filtre VARCHAR(250))
BEGIN
    SELECT * FROM ai_verisetleri
    WHERE veriseti_id LIKE CONCAT('%', filtre, '%') OR veriseti_ad LIKE CONCAT('%', filtre, '%')
       OR veriseti_kat LIKE CONCAT('%', filtre, '%') OR format_tipi LIKE CONCAT('%', filtre, '%');
END$$

DROP PROCEDURE IF EXISTS ai_EtiketlemeGoreviEkle$$
CREATE PROCEDURE ai_EtiketlemeGoreviEkle(
    IN gid VARCHAR(64), IN vsid VARCHAR(64), IN kid VARCHAR(64),
    IN durum VARCHAR(32), IN sure INT)
BEGIN
    INSERT INTO ai_etiketleme_gorevleri VALUES (gid, vsid, kid, durum, sure);
END$$

DROP PROCEDURE IF EXISTS ai_EtiketlemeGoreviSil$$
CREATE PROCEDURE ai_EtiketlemeGoreviSil(IN id VARCHAR(64))
BEGIN
    DELETE FROM ai_etiketleme_gorevleri WHERE gorev_id = id;
END$$

DROP PROCEDURE IF EXISTS ai_EtiketlemeGoreviGuncelle$$
CREATE PROCEDURE ai_EtiketlemeGoreviGuncelle(
    IN gid VARCHAR(64), IN vsid VARCHAR(64), IN kid VARCHAR(64),
    IN durum VARCHAR(32), IN sure INT)
BEGIN
    UPDATE ai_etiketleme_gorevleri
    SET veriseti_id = vsid, kullanici_id = kid, gorev_durum = durum, harcanan_sure = sure
    WHERE gorev_id = gid;
END$$

DROP PROCEDURE IF EXISTS ai_EtiketlemeGoreviDetay$$
CREATE PROCEDURE ai_EtiketlemeGoreviDetay()
BEGIN
    SELECT eg.gorev_id, vs.veriseti_ad AS VeriSeti,
           CONCAT(k.kullanici_ad, ' ', k.kullanici_soyad) AS Etiketleyici,
           eg.gorev_durum AS Durum, eg.harcanan_sure AS HarcananSureDk
    FROM ai_etiketleme_gorevleri eg
    INNER JOIN ai_verisetleri vs ON eg.veriseti_id = vs.veriseti_id
    INNER JOIN ai_kullanicilar k ON eg.kullanici_id = k.kullanici_id;
END$$

DROP PROCEDURE IF EXISTS ai_ModellerHepsi$$
CREATE PROCEDURE ai_ModellerHepsi()
BEGIN
    SELECT * FROM ai_modeller;
END$$

DROP PROCEDURE IF EXISTS ai_ModelEkle$$
CREATE PROCEDURE ai_ModelEkle(
    IN mid VARCHAR(64), IN ad VARCHAR(250), IN mimari VARCHAR(128),
    IN versiyon VARCHAR(32), IN frm VARCHAR(64), IN vsid VARCHAR(64), IN ouid VARCHAR(64))
BEGIN
    INSERT INTO ai_modeller VALUES (mid, ad, mimari, versiyon, frm, vsid, ouid);
END$$

DROP PROCEDURE IF EXISTS ai_ModelGuncelle$$
CREATE PROCEDURE ai_ModelGuncelle(
    IN mid VARCHAR(64), IN ad VARCHAR(250), IN mimari VARCHAR(128),
    IN versiyon VARCHAR(32), IN frm VARCHAR(64))
BEGIN
    UPDATE ai_modeller
    SET model_ad = ad, model_mimari = mimari, model_versiyon = versiyon, framework = frm
    WHERE model_id = mid;
END$$

DROP PROCEDURE IF EXISTS ai_ModelSil$$
CREATE PROCEDURE ai_ModelSil(IN id VARCHAR(64))
BEGIN
    DELETE FROM ai_modeller WHERE model_id = id;
END$$

DROP PROCEDURE IF EXISTS ai_ModelDetay$$
CREATE PROCEDURE ai_ModelDetay()
BEGIN
    SELECT m.model_id, m.model_ad AS ModelAdi, m.model_mimari AS Mimari,
           m.model_versiyon AS Surum, m.framework AS Framework,
           vs.veriseti_ad AS KullanilanVeriSeti,
           CONCAT(k.kullanici_ad, ' ', k.kullanici_soyad) AS Gelistirici
    FROM ai_modeller m
    INNER JOIN ai_verisetleri vs ON m.veriseti_id = vs.veriseti_id
    INNER JOIN ai_kullanicilar k ON m.olusturan_id = k.kullanici_id;
END$$

DROP PROCEDURE IF EXISTS ai_MetrikEkle$$
CREATE PROCEDURE ai_MetrikEkle(
    IN mtid VARCHAR(64), IN mid VARCHAR(64), IN acc FLOAT, IN loss FLOAT,
    IN f1 FLOAT, IN epoch INT)
BEGIN
    INSERT INTO ai_egitim_metrikleri VALUES (mtid, mid, acc, loss, f1, epoch);
END$$

DROP PROCEDURE IF EXISTS ai_MetrikSil$$
CREATE PROCEDURE ai_MetrikSil(IN id VARCHAR(64))
BEGIN
    DELETE FROM ai_egitim_metrikleri WHERE metrik_id = id;
END$$

DROP PROCEDURE IF EXISTS ai_MetrikGuncelle$$
CREATE PROCEDURE ai_MetrikGuncelle(
    IN mtid VARCHAR(64), IN acc FLOAT, IN loss FLOAT, IN f1 FLOAT, IN epoch INT)
BEGIN
    UPDATE ai_egitim_metrikleri
    SET accuracy = acc, loss = loss, f1_score = f1, epoch_sayisi = epoch
    WHERE metrik_id = mtid;
END$$

DROP PROCEDURE IF EXISTS ai_MetrikDetay$$
CREATE PROCEDURE ai_MetrikDetay()
BEGIN
    SELECT em.metrik_id, m.model_ad AS ModelAdi, em.accuracy AS Dogruluk,
           em.loss AS Kayip, em.f1_score AS F1Skor, em.epoch_sayisi AS Epoch
    FROM ai_egitim_metrikleri em
    INNER JOIN ai_modeller m ON em.model_id = m.model_id;
END$$

DROP PROCEDURE IF EXISTS ai_DonanimlarHepsi$$
CREATE PROCEDURE ai_DonanimlarHepsi()
BEGIN
    SELECT * FROM ai_donanimlar;
END$$

DROP PROCEDURE IF EXISTS ai_DonanimEkle$$
CREATE PROCEDURE ai_DonanimEkle(
    IN id VARCHAR(64), IN ad VARCHAR(250), IN tipi VARCHAR(64), IN bkapasite VARCHAR(64))
BEGIN
    INSERT INTO ai_donanimlar VALUES (id, ad, tipi, bkapasite);
END$$

DROP PROCEDURE IF EXISTS ai_DonanimGuncelle$$
CREATE PROCEDURE ai_DonanimGuncelle(
    IN id VARCHAR(64), IN ad VARCHAR(250), IN tipi VARCHAR(64), IN bkapasite VARCHAR(64))
BEGIN
    UPDATE ai_donanimlar
    SET cihaz_adi = ad, cihaz_tipi = tipi, bellek_kapasite = bkapasite
    WHERE donanim_id = id;
END$$

DROP PROCEDURE IF EXISTS ai_DonanimSil$$
CREATE PROCEDURE ai_DonanimSil(IN id VARCHAR(64))
BEGIN
    DELETE FROM ai_donanimlar WHERE donanim_id = id;
END$$

DROP PROCEDURE IF EXISTS ai_YayinlamaEkle$$
CREATE PROCEDURE ai_YayinlamaEkle(
    IN yid VARCHAR(64), IN mid VARCHAR(64), IN did VARCHAR(64),
    IN tarih DATETIME, IN aktif TINYINT)
BEGIN
    INSERT INTO ai_model_yayinlama VALUES (yid, mid, did, tarih, aktif);
END$$

DROP PROCEDURE IF EXISTS ai_YayinlamaSil$$
CREATE PROCEDURE ai_YayinlamaSil(IN id VARCHAR(64))
BEGIN
    DELETE FROM ai_model_yayinlama WHERE yayin_id = id;
END$$

DROP PROCEDURE IF EXISTS ai_YayinlamaGuncelle$$
CREATE PROCEDURE ai_YayinlamaGuncelle(
    IN yid VARCHAR(64), IN mid VARCHAR(64), IN did VARCHAR(64), IN aktif TINYINT)
BEGIN
    UPDATE ai_model_yayinlama
    SET model_id = mid, donanim_id = did, aktif_mi = aktif
    WHERE yayin_id = yid;
END$$

DROP PROCEDURE IF EXISTS ai_YayinlamaDetay$$
CREATE PROCEDURE ai_YayinlamaDetay()
BEGIN
    SELECT y.yayin_id, m.model_ad AS Model, d.cihaz_adi AS DonanimSunucusu,
           y.yayin_tarih AS YayinTarihi, y.aktif_mi AS AktifDurumu
    FROM ai_model_yayinlama y
    INNER JOIN ai_modeller m ON y.model_id = m.model_id
    INNER JOIN ai_donanimlar d ON y.donanim_id = d.donanim_id;
END$$

DROP FUNCTION IF EXISTS fn_VerisetiOrtalamaF1$$
CREATE FUNCTION fn_VerisetiOrtalamaF1(vs_id VARCHAR(64))
RETURNS FLOAT DETERMINISTIC
BEGIN
    DECLARE ort_f1 FLOAT;
    SELECT AVG(em.f1_score) INTO ort_f1
    FROM ai_egitim_metrikleri em
    INNER JOIN ai_modeller m ON em.model_id = m.model_id
    WHERE m.veriseti_id = vs_id;
    RETURN IFNULL(ort_f1, 0.0);
END$$

DROP FUNCTION IF EXISTS fn_PersonelToplamSure$$
CREATE FUNCTION fn_PersonelToplamSure(k_id VARCHAR(64))
RETURNS INT DETERMINISTIC
BEGIN
    DECLARE toplam_sure INT;
    SELECT SUM(harcanan_sure) INTO toplam_sure
    FROM ai_etiketleme_gorevleri
    WHERE kullanici_id = k_id AND gorev_durum = 'Tamamlandı';
    RETURN IFNULL(toplam_sure, 0);
END$$

DROP PROCEDURE IF EXISTS ai_EgitimeHazirVerisetleri$$
CREATE PROCEDURE ai_EgitimeHazirVerisetleri()
BEGIN
    SELECT vs.veriseti_id AS VeriSetiId,
           vs.veriseti_ad AS VeriSetiAdi,
           vs.format_tipi AS FormatTipi,
           vs.veri_sayisi AS VeriSayisi,
           SUM(CASE WHEN eg.gorev_durum = 'Tamamlandı' THEN 1 ELSE 0 END) AS TamamlananGorev
    FROM ai_verisetleri vs
    INNER JOIN ai_etiketleme_gorevleri eg ON vs.veriseti_id = eg.veriseti_id
    GROUP BY vs.veriseti_id, vs.veriseti_ad, vs.format_tipi, vs.veri_sayisi
    HAVING TamamlananGorev > 0;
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

DROP PROCEDURE IF EXISTS ai_VerisetineGoreModeller$$
CREATE PROCEDURE ai_VerisetineGoreModeller(IN vs_id VARCHAR(64))
BEGIN
    SELECT m.model_id AS ModelId,
           m.model_ad AS ModelAdi,
           m.model_mimari AS Mimari,
           em.accuracy AS Accuracy,
           em.loss AS Loss,
           em.f1_score AS F1Skor
    FROM ai_modeller m
    LEFT JOIN ai_egitim_metrikleri em ON m.model_id = em.model_id
    WHERE m.veriseti_id = vs_id;
END$$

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

DROP PROCEDURE IF EXISTS ai_EgitimKaydet$$
CREATE PROCEDURE ai_EgitimKaydet(
    IN mid VARCHAR(64), IN mad VARCHAR(250), IN mimari VARCHAR(128),
    IN versiyon VARCHAR(32), IN frm VARCHAR(64), IN vsid VARCHAR(64), IN ouid VARCHAR(64),
    IN mtid VARCHAR(64), IN acc FLOAT, IN loss FLOAT, IN f1 FLOAT, IN epoch INT)
BEGIN
    DECLARE hazir INT DEFAULT 0;
    SELECT COUNT(*) INTO hazir
    FROM ai_etiketleme_gorevleri
    WHERE veriseti_id = vsid AND gorev_durum = 'Tamamlandı';

    IF hazir = 0 THEN
        SIGNAL SQLSTATE '45000'
        SET MESSAGE_TEXT = 'Bu veri seti henuz etiketlenmedi. Once etiketleme gorevi tamamlanmali.';
    END IF;

    START TRANSACTION;
    INSERT INTO ai_modeller (model_id, model_ad, model_mimari, model_versiyon, framework, veriseti_id, olusturan_id)
    VALUES (mid, mad, mimari, versiyon, frm, vsid, ouid);
    INSERT INTO ai_egitim_metrikleri (metrik_id, model_id, accuracy, loss, f1_score, epoch_sayisi)
    VALUES (mtid, mid, acc, loss, f1, epoch);
    COMMIT;
END$$

DROP PROCEDURE IF EXISTS ai_FnVerisetiOrtalamaF1$$
CREATE PROCEDURE ai_FnVerisetiOrtalamaF1(IN vs_id VARCHAR(64))
BEGIN
    SELECT fn_VerisetiOrtalamaF1(vs_id) AS OrtalamaF1;
END$$

DROP PROCEDURE IF EXISTS ai_FnPersonelToplamSure$$
CREATE PROCEDURE ai_FnPersonelToplamSure(IN k_id VARCHAR(64))
BEGIN
    SELECT fn_PersonelToplamSure(k_id) AS ToplamSureDk;
END$$

DELIMITER ;

DROP TRIGGER IF EXISTS tg_etiketleyici_rol_kontrol;
DROP TRIGGER IF EXISTS tg_yayinlama_kalite_kontrol;

DELIMITER //
CREATE TRIGGER tg_etiketleyici_rol_kontrol
BEFORE INSERT ON ai_etiketleme_gorevleri FOR EACH ROW
BEGIN
    DECLARE p_rol VARCHAR(32);
    SELECT kullanici_rol INTO p_rol FROM ai_kullanicilar WHERE kullanici_id = NEW.kullanici_id;
    IF p_rol <> 'Etiketleyici' THEN
        SIGNAL SQLSTATE '45000'
        SET MESSAGE_TEXT = 'Gorevler sadece Etiketleyici rolundeki kullanicilara atanabilir.';
    END IF;
END//

CREATE TRIGGER tg_yayinlama_kalite_kontrol
BEFORE INSERT ON ai_model_yayinlama FOR EACH ROW
BEGIN
    DECLARE v_acc FLOAT;
    DECLARE v_loss FLOAT;
    SELECT accuracy, loss INTO v_acc, v_loss
    FROM ai_egitim_metrikleri WHERE model_id = NEW.model_id;
    IF v_acc IS NULL OR v_acc < 0.50 OR v_loss > 0.80 THEN
        SIGNAL SQLSTATE '45000'
        SET MESSAGE_TEXT = 'Yayinlama engellendi: model performansi yetersiz (acc>=0.50, loss<=0.80).';
    END IF;
END//
DELIMITER ;
