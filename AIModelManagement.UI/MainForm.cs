using AIModelManagement.BL;
using AIModelManagement.DAL;
using AIModelManagement.Entities;

namespace AIModelManagement.UI;

public class MainForm : Form
{
    private readonly MenuStrip _menu = new();
    private readonly TabControl _tabs;
    private readonly StatusStrip _status = new();
    private readonly ToolStripStatusLabel _lblStatus = new();

    // Kullanıcı
    private DataGridView _gridKullanici = null!;
    private TextBox _kId = null!, _kAd = null!, _kSoyad = null!, _kMail = null!;
    private ComboBox _kRol = null!;
    private DateTimePicker _kTarih = null!;
    private TextBox _kFiltre = null!;

    // Veri seti
    private DataGridView _gridVeriSeti = null!;
    private TextBox _vId = null!, _vAd = null!, _vKat = null!, _vOlusturan = null!, _vFiltre = null!;
    private ComboBox _vFormat = null!;
    private NumericUpDown _vSayi = null!;

    // Etiketleme
    private DataGridView _gridGorev = null!;
    private TextBox _gId = null!, _gVs = null!, _gKid = null!;
    private ComboBox _gDurum = null!;
    private NumericUpDown _gSure = null!;

    // Model
    private DataGridView _gridModel = null!;
    private TextBox _mId = null!, _mAd = null!, _mMimari = null!, _mVersiyon = null!, _mFrm = null!, _mVs = null!, _mOid = null!;

    // Metrik
    private DataGridView _gridMetrik = null!;
    private TextBox _emId = null!, _emMid = null!;
    private NumericUpDown _emAcc = null!, _emLoss = null!, _emF1 = null!, _emEpoch = null!;

    // Donanım
    private DataGridView _gridDonanim = null!;
    private TextBox _dId = null!, _dAd = null!, _dBellek = null!;
    private ComboBox _dTip = null!;

    // Yayınlama
    private DataGridView _gridYayin = null!;
    private TextBox _yId = null!, _yMid = null!, _yDid = null!;
    private DateTimePicker _yTarih = null!;
    private CheckBox _yAktif = null!;

    // Rapor
    private TextBox _rVsId = null!, _rKid = null!;
    private Label _rSonuc = null!;

    private MlWorkflowControl _mlWorkflow = null!;

    public MainForm()
    {
        AppTheme.ApplyToForm(this);
        Text = "Yapay Zeka Eğitim Verisi ve Model Yönetim Sistemi | Ali Kadir GÜZEL - 23640310012";
        WindowState = FormWindowState.Maximized;
        MinimumSize = new Size(1100, 700);

        _tabs = AppTheme.CreateTabControl();
        _tabs.Dock = DockStyle.Fill;

        BuildMenu();
        BuildTabs();

        _lblStatus.Text = "Hazır — Tüm işlemler BL → DAL → Stored Procedure üzerinden yapılır.";
        _status.Items.Add(_lblStatus);
        _status.Dock = DockStyle.Bottom;
        _status.Font = new Font("Segoe UI", 9.5F);

        // WinForms: önce menü, sonra status, en son Fill alan
        Controls.Add(_menu);
        Controls.Add(_status);
        Controls.Add(_tabs);
        MainMenuStrip = _menu;

        Load += (_, _) => TumunuYenile();
    }

    private void BuildMenu()
    {
        var dosya = new ToolStripMenuItem("Dosya");
        dosya.DropDownItems.Add("Bağlantı Ayarları", null, (_, _) =>
        {
            using var f = new ConnectionForm(DatabaseConfig.ConnectionString);
            if (f.ShowDialog() == DialogResult.OK)
            {
                DatabaseConfig.ConnectionString = f.OlusturBaglantiDizesi();
                TumunuYenile();
            }
        });
        dosya.DropDownItems.Add(new ToolStripSeparator());
        dosya.DropDownItems.Add("Çıkış", null, (_, _) => Close());
        _menu.Items.Add(dosya);
        _menu.Items.Add(new ToolStripMenuItem("Yenile (Tümü)", null, (_, _) => TumunuYenile()));
        AppTheme.StyleMenuStrip(_menu);
    }

    private void BuildTabs()
    {
        _mlWorkflow = new MlWorkflowControl();
        _mlWorkflow.VeriDegisti += (_, _) => TumunuYenile();
        var surecPage = new TabPage("ML Süreç");
        AppTheme.StyleTabPage(surecPage);
        surecPage.Controls.Add(_mlWorkflow);
        _tabs.TabPages.Add(surecPage);

        _tabs.TabPages.Add(OlusturKullaniciTab());
        _tabs.TabPages.Add(OlusturVeriSetiTab());
        _tabs.TabPages.Add(OlusturGorevTab());
        _tabs.TabPages.Add(OlusturModelTab());
        _tabs.TabPages.Add(OlusturMetrikTab());
        _tabs.TabPages.Add(OlusturDonanimTab());
        _tabs.TabPages.Add(OlusturYayinTab());
        _tabs.TabPages.Add(OlusturRaporTab());
    }

    private TabPage OlusturKullaniciTab()
    {
        _gridKullanici = YeniGrid();
        _kId = new TextBox();
        _kAd = new TextBox();
        _kSoyad = new TextBox();
        _kMail = new TextBox();
        _kRol = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList };
        _kRol.Items.AddRange(Sabitler.Roller);
        _kTarih = new DateTimePicker { Value = DateTime.Now };
        _kFiltre = new TextBox();

        var form = OlusturForm([
            FormLayoutHelper.Satir("ID", _kId), FormLayoutHelper.Satir("Ad", _kAd), FormLayoutHelper.Satir("Soyad", _kSoyad),
            FormLayoutHelper.Satir("E-posta", _kMail), FormLayoutHelper.Satir("Rol", _kRol), FormLayoutHelper.Satir("Kayıt Tarihi", _kTarih),
            FormLayoutHelper.Satir("Arama", _kFiltre),
            CrudButonlar(
                ("Listele", (_, _) => YenileKullanici()),
                ("Ara", (_, _) => UiHelper.RunSafe(() => GridHelper.Bind(_gridKullanici, AppServices.Kullanicilar.Ara(_kFiltre.Text)), "Arama")),
                ("Ekle", (_, _) => UiHelper.RunSafe(() => {
                    AppServices.Kullanicilar.Ekle(new Kullanici {
                        KullaniciId = _kId.Text.Trim(), Ad = _kAd.Text.Trim(), Soyad = _kSoyad.Text.Trim(),
                        Eposta = _kMail.Text.Trim(), Rol = _kRol.Text, KayitTarihi = _kTarih.Value
                    }); YenileKullanici();
                }, "Ekle")),
                ("Güncelle", (_, _) => UiHelper.RunSafe(() => {
                    AppServices.Kullanicilar.Guncelle(new Kullanici {
                        KullaniciId = _kId.Text.Trim(), Ad = _kAd.Text.Trim(), Soyad = _kSoyad.Text.Trim(),
                        Eposta = _kMail.Text.Trim(), Rol = _kRol.Text, KayitTarihi = _kTarih.Value
                    }); YenileKullanici();
                }, "Güncelle")),
                ("Sil", (_, _) => UiHelper.RunSafe(() => { AppServices.Kullanicilar.Sil(_kId.Text.Trim()); YenileKullanici(); }, "Sil"))
            )
        ]);
        var page = new TabPage("Kullanıcılar");
        CrudPageLayout.Mount(page, _gridKullanici, form, "Kullanıcı Yönetimi", "Sistem kullanıcıları ve roller");
        _gridKullanici.SelectionChanged += (_, _) => {
            if (_gridKullanici.CurrentRow == null) return;
            var r = _gridKullanici.CurrentRow;
            _kId.Text = UiHelper.GridCell(r, "ID", 0);
            _kAd.Text = UiHelper.GridCell(r, "Adi", 1);
            _kSoyad.Text = UiHelper.GridCell(r, "Soyadi", 2);
            _kMail.Text = UiHelper.GridCell(r, "EPosta", 3);
            _kRol.Text = UiHelper.GridCell(r, "Rolu", 4);
        };
        return page;
    }

    private TabPage OlusturVeriSetiTab()
    {
        _gridVeriSeti = YeniGrid();
        _vId = new TextBox(); _vAd = new TextBox(); _vKat = new TextBox();
        _vFormat = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList };
        _vFormat.Items.AddRange(Sabitler.FormatTipleri);
        _vSayi = new NumericUpDown { Maximum = 100000000, Minimum = 0, Value = 1000 };
        _vOlusturan = new TextBox(); _vFiltre = new TextBox();

        var form = OlusturForm([
            FormLayoutHelper.Satir("ID", _vId), FormLayoutHelper.Satir("Ad", _vAd), FormLayoutHelper.Satir("Kategori", _vKat),
            FormLayoutHelper.Satir("Format", _vFormat), FormLayoutHelper.Satir("Veri Sayısı", _vSayi), FormLayoutHelper.Satir("Oluşturan ID", _vOlusturan),
            FormLayoutHelper.Satir("Arama", _vFiltre),
            CrudButonlar(
                ("Listele", (_, _) => YenileVeriSeti()),
                ("Ara", (_, _) => UiHelper.RunSafe(() => GridHelper.Bind(_gridVeriSeti, AppServices.VeriSetleri.Ara(_vFiltre.Text)), "Arama")),
                ("Ekle", (_, _) => UiHelper.RunSafe(() => {
                    AppServices.VeriSetleri.Ekle(new VeriSeti {
                        VerisetiId = _vId.Text.Trim(), Adi = _vAd.Text.Trim(), Kategori = _vKat.Text.Trim(),
                        FormatTipi = _vFormat.Text, VeriSayisi = (int)_vSayi.Value, OlusturanId = _vOlusturan.Text.Trim()
                    }); YenileVeriSeti();
                }, "Ekle")),
                ("Güncelle", (_, _) => UiHelper.RunSafe(() => {
                    AppServices.VeriSetleri.Guncelle(new VeriSeti {
                        VerisetiId = _vId.Text.Trim(), Adi = _vAd.Text.Trim(), Kategori = _vKat.Text.Trim(),
                        FormatTipi = _vFormat.Text, VeriSayisi = (int)_vSayi.Value, OlusturanId = _vOlusturan.Text.Trim()
                    }); YenileVeriSeti();
                }, "Güncelle")),
                ("Sil", (_, _) => UiHelper.RunSafe(() => { AppServices.VeriSetleri.Sil(_vId.Text.Trim()); YenileVeriSeti(); }, "Sil"))
            )
        ]);
        var page = new TabPage("Veri Setleri");
        CrudPageLayout.Mount(page, _gridVeriSeti, form, "Veri Seti Yönetimi", "Ham veri setleri ve format tipleri");
        _gridVeriSeti.SelectionChanged += (_, _) => SatirdanDoldur(_gridVeriSeti, _vId, _vAd, _vKat, _vFormat, _vSayi, _vOlusturan);
        return page;
    }

    private TabPage OlusturGorevTab()
    {
        _gridGorev = YeniGrid();
        _gId = new TextBox(); _gVs = new TextBox(); _gKid = new TextBox();
        _gDurum = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList };
        _gDurum.Items.AddRange(Sabitler.GorevDurumlari);
        _gSure = new NumericUpDown { Maximum = 100000, Minimum = 0 };

        var form = OlusturForm([
            FormLayoutHelper.Satir("Görev ID", _gId), FormLayoutHelper.Satir("Veri Seti ID", _gVs), FormLayoutHelper.Satir("Kullanıcı ID", _gKid),
            FormLayoutHelper.Satir("Durum", _gDurum), FormLayoutHelper.Satir("Süre (dk)", _gSure),
            CrudButonlar(
                ("Listele", (_, _) => YenileGorev()),
                ("Ekle", (_, _) => UiHelper.RunSafe(() => {
                    AppServices.EtiketlemeGorevleri.Ekle(new EtiketlemeGorevi {
                        GorevId = _gId.Text.Trim(), VerisetiId = _gVs.Text.Trim(), KullaniciId = _gKid.Text.Trim(),
                        Durum = _gDurum.Text, HarcananSure = (int)_gSure.Value
                    }); YenileGorev();
                }, "Ekle")),
                ("Güncelle", (_, _) => UiHelper.RunSafe(() => {
                    AppServices.EtiketlemeGorevleri.Guncelle(new EtiketlemeGorevi {
                        GorevId = _gId.Text.Trim(), VerisetiId = _gVs.Text.Trim(), KullaniciId = _gKid.Text.Trim(),
                        Durum = _gDurum.Text, HarcananSure = (int)_gSure.Value
                    }); YenileGorev();
                }, "Güncelle")),
                ("Sil", (_, _) => UiHelper.RunSafe(() => { AppServices.EtiketlemeGorevleri.Sil(_gId.Text.Trim()); YenileGorev(); }, "Sil"))
            )
        ]);
        var page = new TabPage("Etiketleme");
        CrudPageLayout.Mount(page, _gridGorev, form, "Etiketleme Görevleri", "Etiketleyici atamaları");
        return page;
    }

    private TabPage OlusturModelTab()
    {
        _gridModel = YeniGrid();
        _mId = new TextBox(); _mAd = new TextBox(); _mMimari = new TextBox();
        _mVersiyon = new TextBox(); _mFrm = new TextBox(); _mVs = new TextBox(); _mOid = new TextBox();

        var form = OlusturForm([
            FormLayoutHelper.Satir("Model ID", _mId), FormLayoutHelper.Satir("Ad", _mAd), FormLayoutHelper.Satir("Mimari", _mMimari),
            FormLayoutHelper.Satir("Versiyon", _mVersiyon), FormLayoutHelper.Satir("Framework", _mFrm),
            FormLayoutHelper.Satir("Veri Seti ID", _mVs), FormLayoutHelper.Satir("Oluşturan ID", _mOid),
            CrudButonlar(
                ("Detay", (_, _) => UiHelper.RunSafe(() => GridHelper.Bind(_gridModel, AppServices.Modeller.ListeleDetay()), "Listele")),
                ("Listele", (_, _) => YenileModel()),
                ("Ekle", (_, _) => UiHelper.RunSafe(() => {
                    AppServices.Modeller.Ekle(new MlModel {
                        ModelId = _mId.Text.Trim(), Adi = _mAd.Text.Trim(), Mimari = _mMimari.Text.Trim(),
                        Versiyon = _mVersiyon.Text.Trim(), Framework = _mFrm.Text.Trim(),
                        VerisetiId = _mVs.Text.Trim(), OlusturanId = _mOid.Text.Trim()
                    }); YenileModel();
                }, "Ekle")),
                ("Güncelle", (_, _) => UiHelper.RunSafe(() => {
                    AppServices.Modeller.Guncelle(new MlModel {
                        ModelId = _mId.Text.Trim(), Adi = _mAd.Text.Trim(), Mimari = _mMimari.Text.Trim(),
                        Versiyon = _mVersiyon.Text.Trim(), Framework = _mFrm.Text.Trim(),
                        VerisetiId = _mVs.Text.Trim(), OlusturanId = _mOid.Text.Trim()
                    }); YenileModel();
                }, "Güncelle")),
                ("Sil", (_, _) => UiHelper.RunSafe(() => { AppServices.Modeller.Sil(_mId.Text.Trim()); YenileModel(); }, "Sil"))
            )
        ]);
        var page = new TabPage("Modeller");
        CrudPageLayout.Mount(page, _gridModel, form, "Model Yönetimi", "Eğitilen yapay zeka modelleri");
        return page;
    }

    private TabPage OlusturMetrikTab()
    {
        _gridMetrik = YeniGrid();
        _emId = new TextBox(); _emMid = new TextBox();
        _emAcc = new NumericUpDown { DecimalPlaces = 4, Maximum = 1, Minimum = 0, Increment = 0.01M, Value = 0.85M };
        _emLoss = new NumericUpDown { DecimalPlaces = 4, Maximum = 10, Minimum = 0, Increment = 0.01M, Value = 0.20M };
        _emF1 = new NumericUpDown { DecimalPlaces = 4, Maximum = 1, Minimum = 0, Increment = 0.01M, Value = 0.80M };
        _emEpoch = new NumericUpDown { Maximum = 10000, Minimum = 1, Value = 50 };

        var form = OlusturForm([
            FormLayoutHelper.Satir("Metrik ID", _emId), FormLayoutHelper.Satir("Model ID", _emMid),
            FormLayoutHelper.Satir("Accuracy", _emAcc), FormLayoutHelper.Satir("Loss", _emLoss),
            FormLayoutHelper.Satir("F1", _emF1), FormLayoutHelper.Satir("Epoch", _emEpoch),
            CrudButonlar(
                ("Listele", (_, _) => YenileMetrik()),
                ("Ekle", (_, _) => UiHelper.RunSafe(() => {
                    AppServices.Metrikler.Ekle(new EgitimMetrik {
                        MetrikId = _emId.Text.Trim(), ModelId = _emMid.Text.Trim(),
                        Accuracy = (float)_emAcc.Value, Loss = (float)_emLoss.Value,
                        F1Score = (float)_emF1.Value, EpochSayisi = (int)_emEpoch.Value
                    }); YenileMetrik();
                }, "Ekle")),
                ("Güncelle", (_, _) => UiHelper.RunSafe(() => {
                    AppServices.Metrikler.Guncelle(new EgitimMetrik {
                        MetrikId = _emId.Text.Trim(), ModelId = _emMid.Text.Trim(),
                        Accuracy = (float)_emAcc.Value, Loss = (float)_emLoss.Value,
                        F1Score = (float)_emF1.Value, EpochSayisi = (int)_emEpoch.Value
                    }); YenileMetrik();
                }, "Güncelle")),
                ("Sil", (_, _) => UiHelper.RunSafe(() => { AppServices.Metrikler.Sil(_emId.Text.Trim()); YenileMetrik(); }, "Sil"))
            )
        ]);
        var page = new TabPage("Metrikler");
        CrudPageLayout.Mount(page, _gridMetrik, form, "Eğitim Metrikleri", "Accuracy, loss, F1 skorları");
        return page;
    }

    private TabPage OlusturDonanimTab()
    {
        _gridDonanim = YeniGrid();
        _dId = new TextBox(); _dAd = new TextBox();
        _dTip = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList };
        _dTip.Items.AddRange(Sabitler.DonanimTipleri);
        _dBellek = new TextBox();

        var form = OlusturForm([
            FormLayoutHelper.Satir("ID", _dId), FormLayoutHelper.Satir("Cihaz Adı", _dAd),
            FormLayoutHelper.Satir("Tip", _dTip), FormLayoutHelper.Satir("Bellek", _dBellek),
            CrudButonlar(
                ("Listele", (_, _) => YenileDonanim()),
                ("Ekle", (_, _) => UiHelper.RunSafe(() => {
                    AppServices.Donanimlar.Ekle(new Donanim {
                        DonanimId = _dId.Text.Trim(), CihazAdi = _dAd.Text.Trim(),
                        Tipi = _dTip.Text, BellekKapasitesi = _dBellek.Text.Trim()
                    }); YenileDonanim();
                }, "Ekle")),
                ("Güncelle", (_, _) => UiHelper.RunSafe(() => {
                    AppServices.Donanimlar.Guncelle(new Donanim {
                        DonanimId = _dId.Text.Trim(), CihazAdi = _dAd.Text.Trim(),
                        Tipi = _dTip.Text, BellekKapasitesi = _dBellek.Text.Trim()
                    }); YenileDonanim();
                }, "Güncelle")),
                ("Sil", (_, _) => UiHelper.RunSafe(() => { AppServices.Donanimlar.Sil(_dId.Text.Trim()); YenileDonanim(); }, "Sil"))
            )
        ]);
        var page = new TabPage("Donanım");
        CrudPageLayout.Mount(page, _gridDonanim, form, "Donanım Sunucuları", "GPU sunucu ve uç cihazlar");
        return page;
    }

    private TabPage OlusturYayinTab()
    {
        _gridYayin = YeniGrid();
        _yId = new TextBox(); _yMid = new TextBox(); _yDid = new TextBox();
        _yTarih = new DateTimePicker { Value = DateTime.Now };
        _yAktif = new CheckBox { Text = "Aktif", Checked = true };

        var form = OlusturForm([
            FormLayoutHelper.Satir("Yayın ID", _yId), FormLayoutHelper.Satir("Model ID", _yMid),
            FormLayoutHelper.Satir("Donanım ID", _yDid), FormLayoutHelper.Satir("Tarih", _yTarih),
            _yAktif,
            CrudButonlar(
                ("Listele", (_, _) => YenileYayin()),
                ("Yayınla", (_, _) => UiHelper.RunSafe(() => {
                    AppServices.Yayinlamalar.Ekle(new ModelYayinlama {
                        YayinId = _yId.Text.Trim(), ModelId = _yMid.Text.Trim(), DonanimId = _yDid.Text.Trim(),
                        YayinTarihi = _yTarih.Value, AktifMi = _yAktif.Checked
                    }); YenileYayin();
                }, "Yayınla")),
                ("Güncelle", (_, _) => UiHelper.RunSafe(() => {
                    AppServices.Yayinlamalar.Guncelle(new ModelYayinlama {
                        YayinId = _yId.Text.Trim(), ModelId = _yMid.Text.Trim(), DonanimId = _yDid.Text.Trim(),
                        YayinTarihi = _yTarih.Value, AktifMi = _yAktif.Checked
                    }); YenileYayin();
                }, "Güncelle")),
                ("Sil", (_, _) => UiHelper.RunSafe(() => { AppServices.Yayinlamalar.Sil(_yId.Text.Trim()); YenileYayin(); }, "Sil"))
            )
        ]);
        var page = new TabPage("Yayınlama");
        CrudPageLayout.Mount(page, _gridYayin, form, "Model Yayınlama", "Canlıya alma ve deploy kayıtları");
        return page;
    }

    private TabPage OlusturRaporTab()
    {
        _rVsId = new TextBox { Text = "VS001" };
        _rKid = new TextBox { Text = "K003" };
        _rSonuc = new Label { AutoSize = true, MaximumSize = new Size(800, 0) };

        var page = new TabPage("Raporlar");
        AppTheme.StyleTabPage(page);
        var outer = new Panel { Dock = DockStyle.Fill, Padding = new Padding(24) };
        var card = AppTheme.CreateCard();
        card.Dock = DockStyle.Top;
        card.AutoSize = true;
        card.MaximumSize = new Size(720, 0);

        var icerik = new FlowLayoutPanel { FlowDirection = FlowDirection.TopDown, AutoSize = true, Width = 640, Padding = new Padding(8) };
        icerik.Controls.Add(new Label { Text = "Kullanıcı tanımlı fonksiyon raporları", Font = AppTheme.TitleFont, AutoSize = true, Margin = new Padding(0, 0, 0, 16) });
        icerik.Controls.Add(FormLayoutHelper.Satir("Veri Seti ID", _rVsId));
        icerik.Controls.Add(FormLayoutHelper.Satir("Kullanıcı ID", _rKid));
        icerik.Controls.Add(FormLayoutHelper.ButonCubugu(
            FormLayoutHelper.PrimaryButton("Ortalama F1 Hesapla", (_, _) => UiHelper.RunSafe(() =>
            {
                var f1 = AppServices.Raporlar.VerisetiOrtalamaF1(_rVsId.Text.Trim());
                _rSonuc.Text = $"Veri seti {_rVsId.Text} için ortalama F1: {f1:F4}";
            }, "F1 raporu")),
            FormLayoutHelper.SecondaryButton("Toplam Etiketleme Süresi", (_, _) => UiHelper.RunSafe(() =>
            {
                var dk = AppServices.Raporlar.PersonelToplamSure(_rKid.Text.Trim());
                _rSonuc.Text = $"Kullanıcı {_rKid.Text} — tamamlanan görevler: {dk} dakika";
            }, "Süre raporu"))));
        _rSonuc.Font = new Font("Segoe UI Semibold", 11F);
        _rSonuc.ForeColor = AppTheme.PrimaryDark;
        _rSonuc.Margin = new Padding(0, 16, 0, 0);
        icerik.Controls.Add(_rSonuc);
        card.Controls.Add(icerik);
        outer.Controls.Add(card);
        page.Controls.Add(outer);
        return page;
    }

    private void TumunuYenile()
    {
        UiHelper.RunSafe(() =>
        {
            _mlWorkflow?.Yenile();
            YenileKullanici();
            YenileVeriSeti();
            YenileGorev();
            YenileModel();
            YenileMetrik();
            YenileDonanim();
            YenileYayin();
            _lblStatus.Text = $"Son yenileme: {DateTime.Now:HH:mm:ss}";
        }, "Yenileme");
    }

    private void YenileKullanici() => GridHelper.Bind(_gridKullanici, AppServices.Kullanicilar.Listele());
    private void YenileVeriSeti() => GridHelper.Bind(_gridVeriSeti, AppServices.VeriSetleri.Listele());
    private void YenileGorev() => GridHelper.Bind(_gridGorev, AppServices.EtiketlemeGorevleri.ListeleDetay());
    private void YenileModel() => GridHelper.Bind(_gridModel, AppServices.Modeller.ListeleDetay());
    private void YenileMetrik() => GridHelper.Bind(_gridMetrik, AppServices.Metrikler.ListeleDetay());
    private void YenileDonanim() => GridHelper.Bind(_gridDonanim, AppServices.Donanimlar.Listele());
    private void YenileYayin() => GridHelper.Bind(_gridYayin, AppServices.Yayinlamalar.ListeleDetay());

    private static DataGridView YeniGrid()
    {
        var g = new DataGridView
        {
            ReadOnly = true,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            MultiSelect = false,
            AllowUserToAddRows = false
        };
        AppTheme.StyleGrid(g);
        return g;
    }

    private static FlowLayoutPanel OlusturForm(Control[] controls)
    {
        var flow = new FlowLayoutPanel
        {
            FlowDirection = FlowDirection.TopDown,
            AutoSize = true,
            WrapContents = false,
            Width = 580,
            MinimumSize = new Size(580, 0)
        };
        foreach (var c in controls) flow.Controls.Add(c);
        return flow;
    }

    private static FlowLayoutPanel CrudButonlar(params (string text, EventHandler click)[] buttons)
    {
        var list = new List<Button>();
        for (var i = 0; i < buttons.Length; i++)
        {
            var (text, click) = buttons[i];
            var b = i == 0
                ? FormLayoutHelper.PrimaryButton(text, click)
                : FormLayoutHelper.SecondaryButton(text, click);
            list.Add(b);
        }
        return FormLayoutHelper.ButonCubugu(list.ToArray());
    }

    private static void SatirdanDoldur(DataGridView grid, params Control[] targets)
    {
        grid.SelectionChanged += (_, _) =>
        {
            if (grid.CurrentRow == null) return;
            for (var i = 0; i < targets.Length && i < grid.CurrentRow.Cells.Count; i++)
            {
                var val = grid.CurrentRow.Cells[i].Value;
                switch (targets[i])
                {
                    case TextBox tb: tb.Text = val?.ToString() ?? ""; break;
                    case ComboBox cb: cb.Text = val?.ToString() ?? ""; break;
                    case NumericUpDown nud when val != null: nud.Value = Math.Min(nud.Maximum, Math.Max(nud.Minimum, Convert.ToDecimal(val))); break;
                }
            }
        };
    }
}
