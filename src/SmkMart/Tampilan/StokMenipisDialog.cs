using SmkMart.Models;

namespace SmkMart.Tampilan;

public class StokMenipisDialog : FormDasar
{
    public StokMenipisDialog(List<Barang> daftar)
    {
        Text = "Peringatan Stok Barang Hampir Habis";
        BackColor = Tema.Latar;
        ClientSize = new Size(640, 420);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        StartPosition = FormStartPosition.CenterParent;
        MaximizeBox = false;
        MinimizeBox = false;
        ShowInTaskbar = false;

        var grid = Ui.BuatGrid();
        Ui.Kolom(grid, nameof(Barang.Kode), "Kode", bobot: 60);
        Ui.Kolom(grid, nameof(Barang.Nama), "Nama", bobot: 160);
        Ui.Kolom(grid, nameof(Barang.Stok), "Stok", JenisKolom.Angka, 50);
        Ui.Kolom(grid, nameof(Barang.StokMin), "Stok Min", JenisKolom.Angka, 60);
        Ui.TandaiStokMenipis(grid);
        grid.DataSource = daftar;

        var kartu = Ui.Kartu(padding: 12, aksenAtas: Tema.Bahaya);
        kartu.Dock = DockStyle.Fill;
        kartu.Controls.Add(grid);

        var wadah = new Panel { Dock = DockStyle.Fill, Padding = new Padding(14), BackColor = Tema.Latar };
        wadah.Controls.Add(kartu);

        var tutup = Ui.Tombol("Tutup", (s, e) => Close(), utama: true, lebar: 105);
        var bawah = new FlowLayoutPanel
        {
            Dock = DockStyle.Bottom,
            Height = 72,
            FlowDirection = FlowDirection.RightToLeft,
            Padding = new Padding(20, 12, 20, 12),
            BackColor = Tema.Kartu
        };
        bawah.Controls.Add(tutup);

        Controls.Add(wadah);
        Controls.Add(bawah);
        AcceptButton = tutup;
        CancelButton = tutup;
    }
}
