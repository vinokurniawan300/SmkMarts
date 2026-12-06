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
    private readonly Panel _bannerPanel = new() { Dock = DockStyle.Bottom, Height = 46, Cursor = Cursors.Hand };
    private readonly Label _banner = new()
    {
        Dock = DockStyle.Fill,
        TextAlign = ContentAlignment.MiddleLeft,
        Padding = new Padding(24, 0, 16, 0),
        Cursor = Cursors.Hand,
        Font = new Font(Tema.HurufTebal, 9.5f),
        UseMnemonic = false
    };
    private readonly Label _bannerAksi = new()
    {
        Dock = DockStyle.Right,
        AutoSize = true,
        TextAlign = ContentAlignment.MiddleRight,
        Padding = new Padding(0, 0, 24, 0),
        Cursor = Cursors.Hand,
        Font = new Font(Tema.HurufTebal, 9f),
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
        _banner.Click += (s, e) => LihatStokMenipis();
        _bannerAksi.Click += (s, e) => LihatStokMenipis();
        _bannerPanel.Click += (s, e) => LihatStokMenipis();

        BuatTab();

        var wadahTab = new Panel { Dock = DockStyle.Fill, Padding = new Padding(16, 6, 16, 8), BackColor = Tema.Latar };
        wadahTab.Controls.Add(_tab);

        Controls.Add(wadahTab);
        Controls.Add(_bannerPanel);
        Controls.Add(BuatHeader());

        SegarkanSemua();
    }

    private Panel BuatHeader()
    {
        var header = new KartuPanel
        {
            Dock = DockStyle.Fill,
            WarnaLatar = Tema.Utama,
            Radius = 32
        };

        var kiri = new FlowLayoutPanel
        {
            Dock = DockStyle.Left,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            WrapContents = false,
            Padding = new Padding(24, 14, 0, 12),
            BackColor = Color.Transparent
        };

        var lencana = new KartuPanel
        {
            Size = new Size(50, 50),
            WarnaLatar = Tema.EmasMuda,
            Radius = 18,
            Margin = new Padding(0, 2, 14, 0)
        };
        lencana.Controls.Add(new Label
        {
            Text = "SM",
            Dock = DockStyle.Fill,
            ForeColor = Tema.PadaEmasMuda,
            Font = new Font(Tema.HurufTebal, 14f),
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
            ForeColor = Color.White,
            Font = new Font(Tema.HurufJudul, 19f),
            AutoSize = true,
            Margin = new Padding(0),
            UseMnemonic = false
        });
        judul.Controls.Add(new Label
        {
            Text = "Aplikasi Kasir & Gudang",
            ForeColor = Tema.TeksPadaGelap,
            Font = new Font(Tema.HurufBiasa, 9.5f),
            AutoSize = true,
            Margin = new Padding(1, 0, 0, 0),
            UseMnemonic = false
        });

        kiri.Controls.Add(lencana);
        kiri.Controls.Add(judul);

        header.Controls.Add(kiri);

        var kanan = new FlowLayoutPanel
        {
            Dock = DockStyle.Right,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            WrapContents = false,
            Padding = new Padding(0, 22, 22, 0),
            BackColor = Color.Transparent
        };

        var pillUser = new KartuPanel
        {
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            WarnaLatar = Tema.UtamaTekan,
            Radius = 20,
            Padding = new Padding(16, 8, 16, 8),
            Margin = new Padding(0, 0, 14, 0)
        };
        var info = new Label
        {
            Text = $"{_user.Nama}  •  {_user.Role}",
            ForeColor = Color.White,
            Font = new Font(Tema.HurufTebal, 9.5f),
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

        var wadah = new Panel
        {
            Dock = DockStyle.Top,
            BackColor = Tema.Latar,
            Padding = new Padding(16, 14, 16, 6),
            Height = Math.Max(86, kiri.PreferredSize.Height + 6) + 20
        };
        wadah.Controls.Add(header);
        return wadah;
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
