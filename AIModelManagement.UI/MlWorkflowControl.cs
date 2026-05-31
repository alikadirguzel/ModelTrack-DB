using System.Data;
using AIModelManagement.BL;
using AIModelManagement.Entities;

namespace AIModelManagement.UI;

public class MlWorkflowControl : UserControl
{
    private readonly TabControl _wizardTabs;
    private readonly DataGridView _gridOzet = Grid();
    private readonly DataGridView _gridMevcutModeller = Grid();

    private readonly ComboBox _cmbVeriSeti = new() { DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly ComboBox _cmbKayitliModel = new() { DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly Label _lblVeriSetiBilgi = new() { AutoSize = true, Dock = DockStyle.Top };
    private readonly Label _lblDbMetrik = new() { AutoSize = true, Dock = DockStyle.Top };
    private readonly Label _lblDurum = new() { Dock = DockStyle.Bottom, Height = 28, TextAlign = ContentAlignment.MiddleLeft, Padding = new Padding(12, 0, 0, 0) };

    private readonly TextBox _txtModelId = new();
    private readonly TextBox _txtModelAd = new();
    private readonly ComboBox _cmbMimari = new() { DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly ComboBox _cmbFramework = new() { DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly TextBox _txtVersiyon = new() { Text = "1.0" };
    private readonly TextBox _txtVeriBilimci = new() { Text = "K002" };

    private readonly TextBox _txtMetrikId = new();
    private readonly NumericUpDown _numAcc = new() { DecimalPlaces = 4, Maximum = 1, Minimum = 0, Increment = 0.01M, Value = 0.88M };
    private readonly NumericUpDown _numLoss = new() { DecimalPlaces = 4, Maximum = 10, Minimum = 0, Increment = 0.01M, Value = 0.25M };
    private readonly NumericUpDown _numF1 = new() { DecimalPlaces = 4, Maximum = 1, Minimum = 0, Increment = 0.01M, Value = 0.85M };
    private readonly NumericUpDown _numEpoch = new() { Maximum = 500, Minimum = 1, Value = 40 };

    private readonly Label _lblKalite = new() { AutoSize = true };
    private readonly ComboBox _cmbDonanim = new() { DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly TextBox _txtYayinId = new();
    private readonly CheckBox _chkAktif = new() { Text = "Canlı yayında aktif", Checked = true };

    private string? _seciliVeriSetiId;

    public event EventHandler? VeriDegisti;

    public MlWorkflowControl()
    {
        Dock = DockStyle.Fill;
        BackColor = AppTheme.Background;

        foreach (var m in Sabitler.Mimariler) _cmbMimari.Items.Add(m);
        foreach (var f in Sabitler.Frameworkler) _cmbFramework.Items.Add(f);
        if (_cmbMimari.Items.Count > 0) _cmbMimari.SelectedIndex = 0;
        if (_cmbFramework.Items.Count > 0) _cmbFramework.SelectedIndex = 0;
        AppTheme.StyleNumericUpDown(_numAcc, 220);
        AppTheme.StyleNumericUpDown(_numLoss, 220);
        AppTheme.StyleNumericUpDown(_numF1, 220);
        AppTheme.StyleNumericUpDown(_numEpoch, 180);
        _lblKalite.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold);
        _lblKalite.Dock = DockStyle.Top;
        _lblKalite.Margin = new Padding(0, 8, 0, 16);
        _lblVeriSetiBilgi.ForeColor = AppTheme.TextMuted;
        _lblDbMetrik.ForeColor = AppTheme.PrimaryDark;
        _lblDurum.ForeColor = AppTheme.TextMuted;
        _lblDurum.BackColor = AppTheme.Surface;

        _wizardTabs = AppTheme.CreateTabControl();
        _wizardTabs.Dock = DockStyle.Fill;
        _wizardTabs.TabPages.Add(OlusturOzetSekmesi());
        _wizardTabs.TabPages.Add(OlusturVeriSetiSekmesi());
        _wizardTabs.TabPages.Add(OlusturModelSekmesi());
        _wizardTabs.TabPages.Add(OlusturMetrikSekmesi());
        _wizardTabs.TabPages.Add(OlusturYayinSekmesi());
        foreach (TabPage tp in _wizardTabs.TabPages)
            AppTheme.StyleTabPage(tp);

        _lblDurum.Dock = DockStyle.Bottom;
        var root = new Panel { Dock = DockStyle.Fill, Padding = new Padding(8) };
        root.Controls.Add(_lblDurum);
        root.Controls.Add(_wizardTabs);
        Controls.Add(root);

        _cmbVeriSeti.SelectedIndexChanged += (_, _) => VeriSetiSecildi();
        _cmbKayitliModel.SelectedIndexChanged += (_, _) => KayitliModelSecildi();
        _numAcc.ValueChanged += (_, _) => KaliteGuncelle();
        _numLoss.ValueChanged += (_, _) => KaliteGuncelle();
        _gridMevcutModeller.SelectionChanged += (_, _) => GridModelSecildi();

        Load += (_, _) => Yenile();
    }

    private TabPage OlusturOzetSekmesi()
    {
        var page = new TabPage("Özet Panel");
        AppTheme.StyleTabPage(page);
        var panel = new Panel { Dock = DockStyle.Fill, Padding = new Padding(12) };
        var header = AppTheme.CreateHeaderPanel("Sistem özeti", "Tüm veri setleri, modeller, accuracy ve yayın durumu");
        header.Dock = DockStyle.Top;
        var body = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 2
        };
        body.RowStyles.Add(new RowStyle(SizeType.Percent, 55F));
        body.RowStyles.Add(new RowStyle(SizeType.Percent, 45F));
        body.Controls.Add(KartBaslikliGrid("ML süreç tablosu", _gridOzet), 0, 0);
        body.Controls.Add(KartBaslikliGrid("Seçili veri setindeki modeller", _gridMevcutModeller), 0, 1);
        panel.Controls.Add(body);
        panel.Controls.Add(header);
        page.Controls.Add(panel);
        return page;
    }

    private TabPage OlusturVeriSetiSekmesi()
    {
        var page = new TabPage("1 · Veri Seti");
        var form = FormLayoutHelper.TamSayfaFormPanel(
            FormLayoutHelper.BilgiBandi("Etiketlemesi tamamlanmış veri setlerinden birini seçin. Sonraki sekmelerde model eğitimi ve metrik kaydı yapılacaktır."),
            FormLayoutHelper.SatirTamGenislik("Veri seti", _cmbVeriSeti),
            _lblVeriSetiBilgi,
            OlusturNavCubugu(FormLayoutHelper.SecondaryButton("Sonraki: Model →", (_, _) => _wizardTabs.SelectedIndex = 2)));
        FormLayoutHelper.MountTamSayfaSekme(page, "Adım 1 — Veri seti seçimi", "Eğitime hazır etiketlenmiş veri setleri", form);
        return page;
    }

    private TabPage OlusturModelSekmesi()
    {
        var page = new TabPage("2 · Model");
        var form = FormLayoutHelper.TamSayfaFormPanel(
            FormLayoutHelper.BilgiBandi("Eğitilecek modelin mimari, framework ve sürüm bilgilerini girin."),
            FormLayoutHelper.SatirTamGenislik("Model ID", _txtModelId),
            FormLayoutHelper.SatirTamGenislik("Model adı", _txtModelAd),
            FormLayoutHelper.SatirTamGenislik("Mimari", _cmbMimari),
            FormLayoutHelper.SatirTamGenislik("Framework", _cmbFramework),
            FormLayoutHelper.SatirTamGenislik("Sürüm", _txtVersiyon),
            FormLayoutHelper.SatirTamGenislik("Veri bilimci ID", _txtVeriBilimci),
            OlusturNavCubugu(
                FormLayoutHelper.SecondaryButton("Yeni ID üret", (_, _) => YeniModelIdUret()),
                FormLayoutHelper.SecondaryButton("Sonraki: Metrikler →", (_, _) => _wizardTabs.SelectedIndex = 3)));
        FormLayoutHelper.MountTamSayfaSekme(page, "Adım 2 — Model tanımı", "Model kimliği ve mimari yapılandırma", form);
        return page;
    }

    private TabPage OlusturMetrikSekmesi()
    {
        var page = new TabPage("3 · Metrikler");
        var form = FormLayoutHelper.TamSayfaFormPanel(
            FormLayoutHelper.BilgiBandi("Eğitim sonrası accuracy, loss, F1 ve epoch değerlerini girin. Kayıt veritabanına stored procedure ile yazılır."),
            FormLayoutHelper.SatirTamGenislik("Metrik ID", _txtMetrikId),
            FormLayoutHelper.SatirTamGenislik("Accuracy (0–1)", _numAcc),
            FormLayoutHelper.SatirTamGenislik("Loss", _numLoss),
            FormLayoutHelper.SatirTamGenislik("F1 skoru", _numF1),
            FormLayoutHelper.SatirTamGenislik("Epoch sayısı", _numEpoch),
            _lblKalite,
            OlusturNavCubugu(
                OlusturKaydetButonu(),
                FormLayoutHelper.SecondaryButton("Sonraki: Canlıya Al →", (_, _) => _wizardTabs.SelectedIndex = 4)));
        FormLayoutHelper.MountTamSayfaSekme(page, "Adım 3 — Eğitim metrikleri", "Doğruluk ve kayıp değerlerini kaydedin", form);
        return page;
    }

    private TabPage OlusturYayinSekmesi()
    {
        var page = new TabPage("4 · Canlıya Al");
        var form = FormLayoutHelper.TamSayfaFormPanel(
            FormLayoutHelper.BilgiBandi("Kayıtlı modeli seçin. Canlıya alma, veritabanındaki gerçek metrikler ve kalite kuralları (accuracy ≥ %50, loss ≤ 0.80) ile doğrulanır."),
            FormLayoutHelper.SatirTamGenislik("Kayıtlı model", _cmbKayitliModel),
            _lblDbMetrik,
            FormLayoutHelper.SatirTamGenislik("Yayın ID", _txtYayinId),
            FormLayoutHelper.SatirTamGenislik("Donanım sunucusu", _cmbDonanim),
            OlusturCheckSatir(_chkAktif),
            OlusturNavCubugu(OlusturYayinButonu()));
        FormLayoutHelper.MountTamSayfaSekme(page, "Adım 4 — Canlıya alma", "Modeli üretim ortamına deploy edin", form);
        return page;
    }

    private static Panel OlusturCheckSatir(CheckBox chk)
    {
        chk.Dock = DockStyle.Top;
        chk.Margin = new Padding(200, 0, 0, 20);
        chk.AutoSize = true;
        var p = new Panel { Height = 40, Dock = DockStyle.Top, Margin = new Padding(0, 0, 0, 8) };
        p.Controls.Add(chk);
        return p;
    }

    private static Control OlusturNavCubugu(params Button[] butonlar)
    {
        var flow = FormLayoutHelper.ButonCubugu(butonlar);
        flow.Dock = DockStyle.Top;
        flow.Margin = new Padding(0, 24, 0, 0);
        flow.MinimumSize = new Size(400, 44);
        return flow;
    }

    private Button OlusturKaydetButonu()
    {
        var b = FormLayoutHelper.PrimaryButton("Eğitimi veritabanına kaydet", (_, _) => EgitimKaydet());
        return b;
    }

    private Button OlusturYayinButonu()
    {
        var b = FormLayoutHelper.PrimaryButton("Modeli canlıya al", (_, _) => CanliyaAl());
        b.BackColor = AppTheme.Accent;
        b.MouseEnter += (_, _) => b.BackColor = Color.FromArgb(5, 150, 105);
        b.MouseLeave += (_, _) => b.BackColor = AppTheme.Accent;
        return b;
    }

    private static Panel KartBaslikliGrid(string baslik, DataGridView grid)
    {
        var card = AppTheme.CreateCard();
        card.Dock = DockStyle.Fill;
        var lbl = new Label
        {
            Text = baslik,
            Dock = DockStyle.Top,
            Height = 32,
            Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold),
            ForeColor = Color.FromArgb(30, 41, 59)
        };
        card.Controls.Add(grid);
        card.Controls.Add(lbl);
        grid.Dock = DockStyle.Fill;
        return card;
    }

    public void Yenile()
    {
        try
        {
            var ozet = AppServices.Surec.SurecDashboard();
            GridHelper.Bind(_gridOzet, ozet);
            YukleVeriSetleri();
            YukleDonanimlar();
            if (!string.IsNullOrEmpty(_seciliVeriSetiId))
                SecVeriSeti(_seciliVeriSetiId);
            KaliteGuncelle();
            _lblDurum.Text = $"  Son güncelleme: {DateTime.Now:HH:mm:ss}  |  Özet kayıt: {ozet.Rows.Count}";
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Liste yenilenemedi:\n{ex.Message}", "Veritabanı",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void YukleVeriSetleri()
    {
        var table = AppServices.Surec.EgitimeHazirVerisetleri();
        _cmbVeriSeti.DataSource = null;
        _cmbVeriSeti.DisplayMember = "VeriSetiAdi";
        _cmbVeriSeti.ValueMember = "VeriSetiId";
        _cmbVeriSeti.DataSource = table;
    }

    private void YukleDonanimlar()
    {
        var table = AppServices.Donanimlar.Listele();
        _cmbDonanim.DataSource = null;
        _cmbDonanim.DisplayMember = "cihaz_adi";
        _cmbDonanim.ValueMember = "donanim_id";
        _cmbDonanim.DataSource = table;
        if (table.Rows.Count > 0) _cmbDonanim.SelectedIndex = 0;
    }

    private void SecVeriSeti(string verisetiId)
    {
        try { _cmbVeriSeti.SelectedValue = verisetiId; } catch { /* */ }
    }

    private void VeriSetiSecildi()
    {
        var id = _cmbVeriSeti.SelectedValue?.ToString();
        if (string.IsNullOrEmpty(id)) return;
        _seciliVeriSetiId = id;
        if (_cmbVeriSeti.SelectedItem is DataRowView row)
            _lblVeriSetiBilgi.Text = $"ID: {id}  ·  {row["VeriSetiAdi"]}  ·  {row["FormatTipi"]}  ·  {row["VeriSayisi"]} kayıt";
        YukleModeller(id);
        YeniModelIdUret();
    }

    private void YukleModeller(string verisetiId)
    {
        var modeller = AppServices.Surec.VerisetineGoreModeller(verisetiId);
        GridHelper.Bind(_gridMevcutModeller, modeller);
        _cmbKayitliModel.DataSource = null;
        if (modeller.Rows.Count == 0)
        {
            _cmbKayitliModel.Items.Clear();
            _cmbKayitliModel.Items.Add("(Önce metrik sekmesinden eğitim kaydedin)");
            _cmbKayitliModel.SelectedIndex = 0;
            _lblDbMetrik.Text = "Henüz model yok.";
            return;
        }
        _cmbKayitliModel.DisplayMember = "ModelAdi";
        _cmbKayitliModel.ValueMember = "ModelId";
        _cmbKayitliModel.DataSource = modeller.Copy();
        _cmbKayitliModel.SelectedIndex = modeller.Rows.Count - 1;
    }

    private void KayitliModelSecildi()
    {
        var modelId = _cmbKayitliModel.SelectedValue?.ToString();
        if (string.IsNullOrEmpty(modelId) || modelId.StartsWith('(')) return;
        _txtModelId.Text = modelId;
        MetrikleriVeritabanindanYukle(modelId);
    }

    private void GridModelSecildi()
    {
        if (_gridMevcutModeller.CurrentRow?.DataBoundItem is not DataRowView row) return;
        var modelId = row["ModelId"]?.ToString();
        if (string.IsNullOrEmpty(modelId)) return;
        _txtModelId.Text = modelId;
        try { _cmbKayitliModel.SelectedValue = modelId; } catch { /* */ }
        MetrikleriVeritabanindanYukle(modelId);
    }

    private void MetrikleriVeritabanindanYukle(string modelId)
    {
        try
        {
            var row = AppServices.Surec.ModelMetrikOzet(modelId);
            if (row is null) { _lblDbMetrik.Text = "Model bulunamadı."; return; }
            var acc = Convert.ToSingle(row["Accuracy"]);
            var loss = Convert.ToSingle(row["Loss"]);
            if (acc >= 0)
            {
                _numAcc.Value = (decimal)Math.Min(1, Math.Max(0, acc));
                _numLoss.Value = (decimal)Math.Max(0, loss);
                if (row["F1Skor"] != DBNull.Value)
                    _numF1.Value = (decimal)Math.Min(1, Math.Max(0, Convert.ToSingle(row["F1Skor"])));
            }
            var kalite = row["KaliteDurumu"]?.ToString() ?? "";
            var aktif = Convert.ToInt32(row["AktifYayinSayisi"]);
            _lblDbMetrik.Text = aktif > 0
                ? $"Veritabanı: Acc {acc:P1}, Loss {loss:F4} — {kalite} — Zaten canlıda"
                : $"Veritabanı: Acc {acc:P1}, Loss {loss:F4} — {kalite}";
            KaliteGuncelle();
        }
        catch (Exception ex) { _lblDbMetrik.Text = ex.Message; }
    }

    private void YeniModelIdUret()
    {
        var s = DateTime.Now.ToString("HHmmss");
        _txtModelId.Text = $"M{s}";
        _txtMetrikId.Text = $"EM{s}";
        _txtYayinId.Text = $"Y{s}";
        if (_cmbVeriSeti.SelectedItem is DataRowView row)
            _txtModelAd.Text = $"{row["VeriSetiAdi"]}-Model";
    }

    private void KaliteGuncelle()
    {
        var acc = (float)_numAcc.Value;
        var loss = (float)_numLoss.Value;
        _lblKalite.Text = SurecService.KaliteDurumuMetni(acc, loss);
        _lblKalite.ForeColor = EgitimMetrikService.YayinIcinUygun(acc, loss) ? AppTheme.Accent : AppTheme.Danger;
    }

    private void EgitimKaydet()
    {
        var verisetiId = _cmbVeriSeti.SelectedValue?.ToString();
        if (string.IsNullOrEmpty(verisetiId))
        {
            MessageBox.Show("Önce «1 · Veri Seti» sekmesinden veri seti seçin.", "Uyarı",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            _wizardTabs.SelectedIndex = 1;
            return;
        }

        var istek = new EgitimKayitIstegi
        {
            ModelId = _txtModelId.Text.Trim(),
            ModelAdi = _txtModelAd.Text.Trim(),
            Mimari = _cmbMimari.Text,
            Versiyon = _txtVersiyon.Text.Trim(),
            Framework = _cmbFramework.Text,
            VerisetiId = verisetiId,
            OlusturanId = _txtVeriBilimci.Text.Trim(),
            MetrikId = _txtMetrikId.Text.Trim(),
            Accuracy = (float)_numAcc.Value,
            Loss = (float)_numLoss.Value,
            F1Score = (float)_numF1.Value,
            EpochSayisi = (int)_numEpoch.Value
        };

        try
        {
            AppServices.Surec.EgitimKaydet(istek);
            _seciliVeriSetiId = verisetiId;
            var mid = istek.ModelId;
            Yenile();
            SecVeriSeti(verisetiId);
            try { _cmbKayitliModel.SelectedValue = mid; } catch { /* */ }
            MetrikleriVeritabanindanYukle(mid);
            _txtYayinId.Text = $"Y{DateTime.Now:HHmmss}";
            _wizardTabs.SelectedIndex = 0;
            MessageBox.Show("Kayıt tamam. «Özet Panel» sekmesinde görüntüleyebilirsiniz.",
                "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            VeriDegisti?.Invoke(this, EventArgs.Empty);
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.InnerException?.Message ?? ex.Message, "Hata",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void CanliyaAl()
    {
        var modelId = _cmbKayitliModel.SelectedValue?.ToString() ?? _txtModelId.Text.Trim();
        if (string.IsNullOrEmpty(modelId) || modelId.StartsWith('('))
        {
            MessageBox.Show("Önce eğitim kaydedin veya model seçin.", "Uyarı",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var donanimId = _cmbDonanim.SelectedValue?.ToString();
        if (string.IsNullOrEmpty(donanimId))
        {
            MessageBox.Show("Donanım seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        DataRow? dbRow;
        try { dbRow = AppServices.Surec.ModelMetrikOzet(modelId); }
        catch (Exception ex) { MessageBox.Show(ex.Message, "Hata"); return; }

        if (dbRow is null || dbRow["Accuracy"] == DBNull.Value || Convert.ToSingle(dbRow["Accuracy"]) < 0)
        {
            MessageBox.Show("Metrikler veritabanında yok. Önce «3 · Metrikler» sekmesinden kaydedin.",
                "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            _wizardTabs.SelectedIndex = 3;
            return;
        }

        var dbAcc = Convert.ToSingle(dbRow["Accuracy"]);
        var dbLoss = Convert.ToSingle(dbRow["Loss"]);
        if (!EgitimMetrikService.YayinIcinUygun(dbAcc, dbLoss))
        {
            MessageBox.Show($"Kalite yetersiz.\nAccuracy: {dbAcc:P1}\nLoss: {dbLoss:F4}",
                "Engellendi", MessageBoxButtons.OK, MessageBoxIcon.Stop);
            return;
        }

        if (Convert.ToInt32(dbRow["AktifYayinSayisi"]) > 0)
        {
            MessageBox.Show("Model zaten canlıda.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        var yayinId = string.IsNullOrWhiteSpace(_txtYayinId.Text) ? $"Y{DateTime.Now:HHmmss}" : _txtYayinId.Text.Trim();
        try
        {
            AppServices.Yayinlamalar.Ekle(new ModelYayinlama
            {
                YayinId = yayinId,
                ModelId = modelId,
                DonanimId = donanimId,
                YayinTarihi = DateTime.Now,
                AktifMi = _chkAktif.Checked
            });
            Yenile();
            SecVeriSeti(_seciliVeriSetiId ?? "");
            MetrikleriVeritabanindanYukle(modelId);
            YeniYayinId();
            _wizardTabs.SelectedIndex = 0;
            MessageBox.Show("Model canlıya alındı. Özet panelde «Canlıda» görünür.",
                "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            VeriDegisti?.Invoke(this, EventArgs.Empty);
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.InnerException?.Message ?? ex.Message, "Yayın hatası",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void YeniYayinId() => _txtYayinId.Text = $"Y{DateTime.Now:HHmmss}";

    private static DataGridView Grid()
    {
        var g = new DataGridView
        {
            ReadOnly = true,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            MultiSelect = false,
            AllowUserToAddRows = false
        };
        AppTheme.StyleGrid(g);
        return g;
    }
}
