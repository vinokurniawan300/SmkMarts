using SmkMart.Models;
using SmkMart.Services;

namespace SmkMart.Tampilan;

public class LoginForm : DialogDasar
{
    private readonly DataStore _store;
    private readonly TextBox _username = new() { BorderStyle = BorderStyle.FixedSingle, PlaceholderText = "Masukkan username" };
    private readonly TextBox _password = new() { UseSystemPasswordChar = true, BorderStyle = BorderStyle.FixedSingle, PlaceholderText = "Masukkan password" };
    private readonly Label _galat = new() { ForeColor = Tema.Bahaya, AutoSize = true, UseMnemonic = false, BackColor = Color.Transparent };

    public Pengguna? PenggunaMasuk { get; private set; }

    public LoginForm(DataStore store) : base("Login - SMK MART", new Size(520, 500), "Masuk", "Keluar")
    {
        _store = store;
        StartPosition = FormStartPosition.CenterScreen;
        ShowInTaskbar = true;
        Shown += (s, e) =>
        {
            TopMost = true;
            TopMost = false;
            Activate();
            _username.Focus();
        };

        var judul = new KartuPanel { Dock = DockStyle.Fill, WarnaLatar = Tema.Utama, Radius = 32 };
        judul.Controls.Add(new Label
        {
            Text = "Sistem Informasi Kasir & Gudang",
            Dock = DockStyle.Fill,
            ForeColor = Tema.TeksPadaGelap,
            Font = new Font(Tema.HurufBiasa, 11.5f),
            TextAlign = ContentAlignment.TopCenter,
            Padding = new Padding(0, 6, 0, 0),
            BackColor = Color.Transparent,
            UseMnemonic = false
        });
        judul.Controls.Add(new Label
        {
            Text = "SMK MART",
            Dock = DockStyle.Top,
            Height = 78,
            ForeColor = Color.White,
            TextAlign = ContentAlignment.BottomCenter,
            Font = new Font(Tema.HurufJudul, 28f),
            BackColor = Color.Transparent,
            UseMnemonic = false
        });

        var hero = new Panel { Dock = DockStyle.Top, Height = 150, Padding = new Padding(24, 20, 24, 0), BackColor = Tema.Latar };
        hero.Controls.Add(judul);

        var form = Ui.Formulir(("Username", _username), ("Password", _password), ("", _galat));
        form.Font = new Font("Segoe UI", 12f);
        form.Padding = new Padding(20, 20, 20, 10);
        _galat.Font = new Font(Tema.HurufTebal, 10.5f);

        var kartu = Ui.Kartu(padding: 8, aksenAtas: Tema.Utama);
        kartu.Dock = DockStyle.Fill;
        kartu.Controls.Add(form);

        var wadah = new Panel { Dock = DockStyle.Fill, Padding = new Padding(24, 14, 24, 14), BackColor = Tema.Latar };
        wadah.Controls.Add(kartu);

        // Tombol Masuk/Keluar diperbesar
        PanelTombol.Height = 72;
        PanelTombol.Padding = new Padding(20, 12, 20, 12);
        foreach (var b in new[] { BtnOk, BtnBatal })
        {
            b.Font = new Font(Tema.HurufTebal, 11.5f);
            b.MinimumSize = new Size(135, 48);
        }

        var isi = new Panel { Dock = DockStyle.Fill, BackColor = Tema.Latar };
        isi.Controls.Add(wadah);
        isi.Controls.Add(hero);
        Isi(isi);
    }

    protected override bool Simpan()
    {
        var u = _store.Login(_username.Text, _password.Text);
        if (u == null)
        {
            _galat.Text = "Username atau password salah!";
            _password.Clear();
            _password.Focus();
            return false;
        }
        PenggunaMasuk = u;
        return true;
    }
}
