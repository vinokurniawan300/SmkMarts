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

        var judul = new Panel { Dock = DockStyle.Top, Height = 136, BackColor = Tema.UtamaGelap };
        judul.Controls.Add(new Label
        {
            Text = "Sistem Informasi Kasir & Gudang",
            Dock = DockStyle.Fill,
            ForeColor = Tema.TeksPadaGelap,
            Font = new Font("Segoe UI", 11.5f),
            TextAlign = ContentAlignment.TopCenter,
            Padding = new Padding(0, 6, 0, 0),
            UseMnemonic = false
        });
        judul.Controls.Add(new Panel { Dock = DockStyle.Bottom, Height = 3, BackColor = Tema.Emas });
        judul.Controls.Add(new Label
        {
            Text = "SMK MART",
            Dock = DockStyle.Top,
            Height = 78,
            ForeColor = Tema.EmasMuda,
            TextAlign = ContentAlignment.BottomCenter,
            Font = new Font(Tema.HurufJudul, 28f, FontStyle.Bold),
            UseMnemonic = false
        });

        var form = Ui.Formulir(("Username", _username), ("Password", _password), ("", _galat));
        form.Font = new Font("Segoe UI", 12f);
        form.Padding = new Padding(20, 20, 20, 10);
        _galat.Font = new Font("Segoe UI", 10.5f, FontStyle.Bold);

        var kartu = Ui.Kartu(padding: 8, aksenAtas: Tema.Utama);
        kartu.Dock = DockStyle.Fill;
        kartu.Controls.Add(form);

        var wadah = new Panel { Dock = DockStyle.Fill, Padding = new Padding(24, 20, 24, 18), BackColor = Tema.Latar };
        wadah.Controls.Add(kartu);

        // Tombol Masuk/Keluar diperbesar
        PanelTombol.Height = 72;
        PanelTombol.Padding = new Padding(20, 12, 20, 12);
        foreach (var b in new[] { BtnOk, BtnBatal })
        {
            b.Font = new Font("Segoe UI", 11.5f, FontStyle.Bold);
            b.MinimumSize = new Size(135, 46);
        }

        var isi = new Panel { Dock = DockStyle.Fill, BackColor = Tema.Latar };
        isi.Controls.Add(wadah);
        isi.Controls.Add(judul);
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
