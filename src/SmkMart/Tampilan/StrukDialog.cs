namespace SmkMart.Tampilan;

public class StrukDialog : FormDasar
{
    public StrukDialog(string teks, string judul = "Struk")
    {
        Text = judul;
        BackColor = Tema.Latar;
        ClientSize = new Size(460, 580);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        StartPosition = FormStartPosition.CenterParent;
        MaximizeBox = false;
        MinimizeBox = false;
        ShowInTaskbar = false;

        var kotak = new TextBox
        {
            Multiline = true,
            ReadOnly = true,
            Dock = DockStyle.Fill,
            Font = new Font("Consolas", 10f),
            Text = teks,
            ForeColor = Tema.Teks,
            BackColor = Color.White,
            BorderStyle = BorderStyle.None,
            ScrollBars = ScrollBars.Vertical
        };

        var kartu = Ui.Kartu(padding: 14, aksenAtas: Tema.Utama);
        kartu.Dock = DockStyle.Fill;
        kartu.Controls.Add(kotak);

        var wadah = new Panel { Dock = DockStyle.Fill, Padding = new Padding(14), BackColor = Tema.Latar };
        wadah.Controls.Add(kartu);

        var tutup = Ui.Tombol("Tutup", (s, e) => Close(), utama: true, lebar: 105);
        var salin = Ui.Tombol("Salin Struk", (s, e) => { Clipboard.SetText(teks); Ui.Info("Struk disalin ke clipboard."); }, lebar: 120);

        var bawah = new FlowLayoutPanel
        {
            Dock = DockStyle.Bottom,
            Height = 62,
            FlowDirection = FlowDirection.RightToLeft,
            Padding = new Padding(16, 12, 16, 10),
            BackColor = Tema.Kartu
        };
        bawah.Controls.Add(tutup);
        bawah.Controls.Add(salin);

        Controls.Add(wadah);
        Controls.Add(new Panel { Dock = DockStyle.Bottom, Height = 1, BackColor = Tema.Garis });
        Controls.Add(bawah);
        AcceptButton = tutup;
        CancelButton = tutup;

        Shown += (s, e) => { kotak.SelectionStart = 0; kotak.SelectionLength = 0; };
    }
}
