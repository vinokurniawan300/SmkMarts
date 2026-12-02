using System.Diagnostics;
using SmkMart.Models;
using SmkMart.Services;

namespace SmkMart.Tampilan;

public class MainForm : FormDasar
{
    private readonly DataStore _store;
    private readonly Pengguna _user;
    private readonly TabElegan _tab = new() { Dock = DockStyle.Fill };
    private readonly List<PanelDasar> _panel = new();
    private readonly Panel _bannerPanel = new() { Dock = DockStyle.Bottom, Height = 38, Cursor = Cursors.Hand };
    private readonly Label _banner = new()
    {
        Dock = DockStyle.Fill,
        TextAlign = ContentAlignment.MiddleLeft,
        Padding = new Padding(16, 0, 16, 0),
        Cursor = Cursors.Hand,
        Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
        UseMnemonic = false
    };
    private readonly Label _bannerAksi = new()
    {
        Dock = DockStyle.Right,
        AutoSize = true,
        TextAlign = ContentAlignment.MiddleRight,
        Padding = new Padding(0, 0, 16, 0),
        Cursor = Cursors.Hand,
        Font = new Font("Segoe UI", 9f, FontStyle.Bold),
        UseMnemonic = false
    };

    public bool Logout { get; private set; }

    public MainForm(DataStore store, Pengguna user)
    {
        _store = store;
        _user = user;

        Text = "SMK MART - Aplikasi Kasir & Gudang";
        Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath);
        MinimumSize = new Size(1020, 660);
        Size = new Size(1220, 740);
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = Tema.Latar;
        ShowInTaskbar = true;
        MinimizeBox = true;
        MaximizeBox = true;
        FormBorderStyle = FormBorderStyle.Sizable;

        _bannerPanel.Controls.Add(_banner);
        _bannerPanel.Controls.Add(_bannerAksi);
        _bannerPanel.Controls.Add(new Panel { Dock = DockStyle.Top, Height = 1, BackColor = Tema.Garis });
        _banner.Click += (s, e) => LihatStokMenipis();
        _bannerAksi.Click += (s, e) => LihatStokMenipis();
        _bannerPanel.Click += (s, e) => LihatStokMenipis();

        BuatTab();

        var wadahTab = new Panel { Dock = DockStyle.Fill, Padding = new Padding(12, 8, 12, 6), BackColor = Tema.Latar };
        wadahTab.Controls.Add(_tab);

        Controls.Add(wadahTab);
        Controls.Add(_bannerPanel);
        Controls.Add(new Panel { Dock = DockStyle.Top, Height = 3, BackColor = Tema.Emas });
        Controls.Add(BuatHeader());

        SegarkanSemua();
    }

    private Panel BuatHeader()
    {
        var header = new Panel { Dock = DockStyle.Top, Height = 86, BackColor = Tema.UtamaGelap };

        var kiri = new FlowLayoutPanel
        {
            Dock = DockStyle.Left,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            WrapContents = false,
            Padding = new Padding(18, 14, 0, 12),
            BackColor = Color.Transparent
        };

        var lencana = new KartuPanel
        {
            Size = new Size(46, 46),
            WarnaLatar = Tema.Emas,
            WarnaGaris = Tema.EmasGelap,
            Radius = 10,
            Margin = new Padding(0, 2, 14, 0)
        };
        lencana.Controls.Add(new Label
        {
            Text = "SM",
            Dock = DockStyle.Fill,
            ForeColor = Tema.UtamaGelap,
            Font = new Font("Segoe UI", 14f, FontStyle.Bold),
            TextAlign = ContentAlignment.MiddleCenter,
            BackColor = Color.Transparent,
            UseMnemonic = false
        });

        var judul = new FlowLayoutPanel
        {
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            Margin = new Padding(0),
            BackColor = Color.Transparent
        };

        judul.Controls.Add(new Label
        {
            Text = "SMK MART",
            ForeColor = Tema.EmasMuda,
            Font = new Font(Tema.HurufJudul, 19f, FontStyle.Bold),
            AutoSize = true,
            Margin = new Padding(0),
            UseMnemonic = false
        });
        judul.Controls.Add(new Label
        {
            Text = "Aplikasi Kasir & Gudang",
            ForeColor = Tema.TeksPadaGelap,
            Font = new Font("Segoe UI", 9.5f),
            AutoSize = true,
            Margin = new Padding(1, 0, 0, 0),
            UseMnemonic = false
        });

        kiri.Controls.Add(lencana);
        kiri.Controls.Add(judul);

        header.Controls.Add(kiri);
        header.Height = Math.Max(86, kiri.PreferredSize.Height + 6);

        var kanan = new FlowLayoutPanel
        {
            Dock = DockStyle.Right,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            WrapContents = false,
            Padding = new Padding(0, 22, 16, 0),
            BackColor = Color.Transparent
        };

        var pillUser = new KartuPanel
        {
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            WarnaLatar = Color.FromArgb(29, 80, 59),
            WarnaGaris = Color.FromArgb(72, 124, 98),
            Radius = 16,
            Padding = new Padding(14, 6, 14, 6),
            Margin = new Padding(0, 1, 14, 0)
        };
        var info = new Label
        {
            Text = $"{_user.Nama}  •  {_user.Role}",
            ForeColor = Tema.EmasMuda,
            Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
            AutoSize = true,
            BackColor = Color.Transparent,
            UseMnemonic = false
        };
        pillUser.Controls.Add(info);

        kanan.Controls.Add(pillUser);
        kanan.Controls.Add(Ui.TombolGelap("Stok Menipis", (s, e) => LihatStokMenipis(), lebar: 120));
        kanan.Controls.Add(Ui.TombolGelap("Folder Data", (s, e) => BukaFolderData(), lebar: 110));
        kanan.Controls.Add(Ui.TombolGelap("Keluar Akun", (s, e) => { Logout = true; DialogResult = DialogResult.OK; }, lebar: 115));

        header.Controls.Add(kanan);
        return header;
    }

    private void BuatTab()
    {
        switch (_user.Role)
        {
            case Peran.Admin:
                TambahTab("Penjualan", new PenjualanPanel(_store, _user));
                TambahTab("Barang", new BarangPanel(_store, bisaUbah: true));
                TambahTab("Gudang", new GudangPanel(_store, _user));
                TambahTab("Laporan", new LaporanPanel(_store, penjualan: true, stok: true));
                TambahTab("Pengguna", new PenggunaPanel(_store, _user));
                break;

            case Peran.Kasir:
                TambahTab("Penjualan", new PenjualanPanel(_store, _user));
                TambahTab("Daftar Barang", new BarangPanel(_store, bisaUbah: false));
                break;

            case Peran.Gudang:
                TambahTab("Gudang", new GudangPanel(_store, _user));
                TambahTab("Daftar Barang", new BarangPanel(_store, bisaUbah: false));
                TambahTab("Laporan Stok", new LaporanPanel(_store, penjualan: false, stok: true));
                break;
        }
    }

    private void TambahTab(string judul, PanelDasar panel)
    {
        var halaman = new TabPage(judul) { Padding = new Padding(0, 8, 0, 0) };
        halaman.Controls.Add(panel);
        _tab.TabPages.Add(halaman);
        _panel.Add(panel);
        panel.DataBerubah += SegarkanSemua;
    }

    private void SegarkanSemua()
    {
        foreach (var p in _panel) p.Segarkan();
        PerbaruiBanner();
    }

    private void PerbaruiBanner()
    {
        int n = _store.StokMenipis().Count;
        if (n == 0)
        {
            _bannerPanel.BackColor = Tema.AmanLatar;
            _banner.BackColor = Tema.AmanLatar;
            _banner.ForeColor = Tema.UtamaGelap;
            _banner.Text = "Semua stok barang dalam kondisi aman.";
            _bannerAksi.Visible = false;
        }
        else
        {
            _bannerPanel.BackColor = Tema.PeringatanLatar;
            _banner.BackColor = Tema.PeringatanLatar;
            _banner.ForeColor = Tema.Bahaya;
            _banner.Text = $"Peringatan: {n} jenis barang stoknya hampir habis.";
            _bannerAksi.BackColor = Tema.PeringatanLatar;
            _bannerAksi.ForeColor = Tema.Bahaya;
            _bannerAksi.Text = "Lihat Detail →";
            _bannerAksi.Visible = true;
        }
    }

    private void LihatStokMenipis()
    {
        var daftar = _store.StokMenipis();
        if (daftar.Count == 0)
        {
            Ui.Info("Semua stok barang dalam kondisi aman.");
            return;
        }
        using var d = new StokMenipisDialog(daftar);
        d.ShowDialog(this);
    }

    private void BukaFolderData()
    {
        try
        {
            Process.Start(new ProcessStartInfo { FileName = _store.Folder, UseShellExecute = true });
        }
        catch (Exception ex)
        {
            Ui.Peringatan("Tidak dapat membuka folder data:\n" + ex.Message);
        }
    }
}
