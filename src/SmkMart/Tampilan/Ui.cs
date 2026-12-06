using System.ComponentModel;
using System.Drawing.Drawing2D;
using SmkMart.Models;
using SmkMart.Services;

namespace SmkMart.Tampilan;

public enum JenisKolom { Teks, Angka, Rupiah }

public enum GayaTombol { Terisi, Tonal, Garis, Teks, Tersier }

public static class Tema
{
    public static readonly Color Utama = Color.FromArgb(35, 106, 74);
    public static readonly Color UtamaHover = Color.FromArgb(58, 130, 97);
    public static readonly Color UtamaTekan = Color.FromArgb(24, 88, 60);
    public static readonly Color UtamaGelap = Color.FromArgb(0, 82, 52);
    public static readonly Color UtamaMuda = Color.FromArgb(176, 240, 205);
    public static readonly Color PadaUtamaMuda = Color.FromArgb(0, 33, 19);

    public static readonly Color Sekunder = Color.FromArgb(78, 99, 86);
    public static readonly Color SekunderMuda = Color.FromArgb(209, 232, 216);
    public static readonly Color PadaSekunderMuda = Color.FromArgb(12, 31, 21);

    public static readonly Color Emas = Color.FromArgb(212, 168, 67);
    public static readonly Color EmasGelap = Color.FromArgb(122, 89, 0);
    public static readonly Color EmasMuda = Color.FromArgb(255, 222, 160);
    public static readonly Color EmasPudar = Color.FromArgb(255, 248, 232);
    public static readonly Color PadaEmasMuda = Color.FromArgb(38, 25, 0);

    public static readonly Color Latar = Color.FromArgb(236, 241, 235);
    public static readonly Color Kartu = Color.White;
    public static readonly Color KartuAlt = Color.White;
    public static readonly Color KartuTinggi = Color.FromArgb(229, 235, 228);
    public static readonly Color Garis = Color.FromArgb(218, 226, 219);
    public static readonly Color GarisGelap = Color.FromArgb(112, 121, 115);

    public static readonly Color Teks = Color.FromArgb(25, 29, 26);
    public static readonly Color TeksRedup = Color.FromArgb(64, 73, 67);
    public static readonly Color TeksPadaGelap = Color.FromArgb(205, 228, 215);

    public static readonly Color Bahaya = Color.FromArgb(186, 26, 26);
    public static readonly Color BahayaHover = Color.FromArgb(209, 48, 48);
    public static readonly Color BahayaTekan = Color.FromArgb(150, 15, 15);
    public static readonly Color PeringatanLatar = Color.FromArgb(255, 218, 214);
    public static readonly Color AmanLatar = Color.FromArgb(214, 243, 226);

    public const string HurufJudul = "Segoe UI Semibold";
    public const string HurufTebal = "Segoe UI Semibold";
    public const string HurufBiasa = "Segoe UI";

    public static Color Campur(Color dasar, Color atas, float alfa)
    {
        alfa = Math.Clamp(alfa, 0f, 1f);
        return Color.FromArgb(
            255,
            (int)Math.Round(dasar.R + (atas.R - dasar.R) * alfa),
            (int)Math.Round(dasar.G + (atas.G - dasar.G) * alfa),
            (int)Math.Round(dasar.B + (atas.B - dasar.B) * alfa));
    }
}

public static class GrafikUi
{
    public static GraphicsPath BuatRoundedRect(RectangleF bounds, float radius)
    {
        var path = new GraphicsPath();
        if (radius <= 0f || bounds.Width <= 0f || bounds.Height <= 0f)
        {
            path.AddRectangle(bounds);
            return path;
        }

        float d = Math.Min(radius * 2f, Math.Min(bounds.Width, bounds.Height));
        var arc = new RectangleF(bounds.Location, new SizeF(d, d));

        path.AddArc(arc, 180, 90);
        arc.X = bounds.Right - d;
        path.AddArc(arc, 270, 90);
        arc.Y = bounds.Bottom - d;
        path.AddArc(arc, 0, 90);
        arc.X = bounds.Left;
        path.AddArc(arc, 90, 90);
        path.CloseFigure();
        return path;
    }

    public static Color WarnaLatarInduk(Control? kontrol)
    {
        for (var p = kontrol?.Parent; p != null; p = p.Parent)
        {
            if (p.BackColor != Color.Empty && p.BackColor.A == 255)
                return p.BackColor;
        }
        return Tema.Latar;
    }
}

public class KartuPanel : Panel
{
    private Color _warnaLatar = Tema.Kartu;

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Color WarnaLatar
    {
        get => _warnaLatar;
        set
        {
            _warnaLatar = value;
            BackColor = value;
            Invalidate();
        }
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Color WarnaGaris { get; set; } = Color.Transparent;
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Color? WarnaAksenAtas { get; set; }
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public int Radius { get; set; } = 24;

    public KartuPanel()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                 ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        BackColor = Tema.Kartu;
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.Clear(GrafikUi.WarnaLatarInduk(this));
        g.SmoothingMode = SmoothingMode.AntiAlias;

        float skala = DeviceDpi / 96f;
        float r = Radius * skala;
        var rect = new RectangleF(0.5f, 0.5f, Width - 1.5f, Height - 1.5f);

        using var path = GrafikUi.BuatRoundedRect(rect, r);
        using (var bg = new SolidBrush(_warnaLatar))
            g.FillPath(bg, path);

        if (WarnaGaris.A > 0)
        {
            using var pen = new Pen(WarnaGaris, 1f);
            g.DrawPath(pen, path);
        }
    }
}

public class TombolBulat : Button
{
    private readonly System.Windows.Forms.Timer _anim = new() { Interval = 16 };
    private bool _hover;
    private bool _tekan;
    private float _morf;
    private float _lapis;
    private GayaTombol _gaya = GayaTombol.Terisi;

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Color WarnaGaris { get; set; } = Color.Transparent;
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public int TebalGaris { get; set; } = 0;
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public int Radius { get; set; } = 0;

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public GayaTombol Gaya
    {
        get => _gaya;
        set
        {
            _gaya = value;
            switch (value)
            {
                case GayaTombol.Terisi:
                    BackColor = Tema.Utama;
                    ForeColor = Color.White;
                    WarnaGaris = Color.Transparent;
                    TebalGaris = 0;
                    break;
                case GayaTombol.Tonal:
                    BackColor = Tema.SekunderMuda;
                    ForeColor = Tema.PadaSekunderMuda;
                    WarnaGaris = Color.Transparent;
                    TebalGaris = 0;
                    break;
                case GayaTombol.Garis:
                    BackColor = Tema.Kartu;
                    ForeColor = Tema.Utama;
                    WarnaGaris = Tema.GarisGelap;
                    TebalGaris = 1;
                    break;
                case GayaTombol.Teks:
                    BackColor = Tema.Kartu;
                    ForeColor = Tema.Utama;
                    WarnaGaris = Color.Transparent;
                    TebalGaris = 0;
                    break;
                case GayaTombol.Tersier:
                    BackColor = Tema.EmasMuda;
                    ForeColor = Tema.PadaEmasMuda;
                    WarnaGaris = Color.Transparent;
                    TebalGaris = 0;
                    break;
            }
            Invalidate();
        }
    }

    public TombolBulat()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                 ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        FlatStyle = FlatStyle.Flat;
        FlatAppearance.BorderSize = 0;
        Cursor = Cursors.Hand;
        UseVisualStyleBackColor = false;
        _anim.Tick += (s, e) => Langkah();
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing) _anim.Dispose();
        base.Dispose(disposing);
    }

    private void Langkah()
    {
        float tujuanMorf = _tekan ? 1f : 0f;
        float tujuanLapis = _hover ? 1f : 0f;
        _morf += (tujuanMorf - _morf) * 0.38f;
        _lapis += (tujuanLapis - _lapis) * 0.38f;
        if (Math.Abs(_morf - tujuanMorf) < 0.02f) _morf = tujuanMorf;
        if (Math.Abs(_lapis - tujuanLapis) < 0.02f) _lapis = tujuanLapis;
        Invalidate();
        if (_morf == tujuanMorf && _lapis == tujuanLapis) _anim.Stop();
    }

    private void Mulai()
    {
        if (!_anim.Enabled) _anim.Start();
    }

    protected override void OnMouseEnter(EventArgs e)
    {
        base.OnMouseEnter(e);
        _hover = true;
        Mulai();
    }

    protected override void OnMouseLeave(EventArgs e)
    {
        base.OnMouseLeave(e);
        _hover = false;
        _tekan = false;
        Mulai();
    }

    protected override void OnMouseDown(MouseEventArgs mevent)
    {
        base.OnMouseDown(mevent);
        if (mevent.Button == MouseButtons.Left)
        {
            _tekan = true;
            Mulai();
        }
    }

    protected override void OnMouseUp(MouseEventArgs mevent)
    {
        base.OnMouseUp(mevent);
        _tekan = false;
        Mulai();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        var induk = GrafikUi.WarnaLatarInduk(this);
        g.Clear(induk);
        g.SmoothingMode = SmoothingMode.AntiAlias;

        float skala = DeviceDpi / 96f;
        var rect = new RectangleF(0.5f, 0.5f, Width - 1.5f, Height - 1.5f);
        float pil = Math.Min(rect.Width, rect.Height) / 2f;
        float kotak = Math.Min(pil, 12f * skala);
        float r = Radius > 0 ? Radius * skala : pil + (kotak - pil) * _morf;

        bool ikutInduk = _gaya == GayaTombol.Garis || _gaya == GayaTombol.Teks;
        Color dasar = ikutInduk ? induk : BackColor;
        Color fg = ForeColor;

        if (!Enabled)
        {
            dasar = ikutInduk ? induk : Tema.Campur(induk, Tema.Teks, 0.12f);
            fg = Tema.Campur(dasar, Tema.Teks, 0.38f);
        }

        float lapis = Enabled ? 0.08f * _lapis + 0.04f * _morf : 0f;
        Color isi = Tema.Campur(dasar, ForeColor, lapis);

        using var path = GrafikUi.BuatRoundedRect(rect, r);
        if (!(ikutInduk && lapis <= 0f))
        {
            using var bg = new SolidBrush(isi);
            g.FillPath(bg, path);
        }

        if (TebalGaris > 0 && WarnaGaris.A > 0)
        {
            var warnaGaris = Enabled ? WarnaGaris : Tema.Campur(induk, Tema.Teks, 0.12f);
            using var pen = new Pen(warnaGaris, TebalGaris);
            g.DrawPath(pen, path);
        }

        if (Focused && ShowFocusCues)
        {
            var dalam = RectangleF.Inflate(rect, -3f * skala, -3f * skala);
            using var fokus = GrafikUi.BuatRoundedRect(dalam, Math.Max(2f, r - 3f * skala));
            using var pena = new Pen(Tema.Campur(isi, ForeColor, 0.7f), 1.5f);
            g.DrawPath(pena, fokus);
        }

        TextRenderer.DrawText(
            g, Text, Font, ClientRectangle, fg,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter |
            TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine);
    }
}

public class TabElegan : TabControl
{
    private int _hoverIndex = -1;

    public TabElegan()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                 ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        SizeMode = TabSizeMode.Fixed;
        ItemSize = new Size(130, 48);
        Font = new Font(Tema.HurufTebal, 10f);
    }

    private void HitungUkuranTab()
    {
        double skala = DeviceDpi / 96.0;
        int tinggi = (int)Math.Round(52 * skala);
        int lebar = (int)Math.Round(112 * skala);
        foreach (TabPage h in TabPages)
            lebar = Math.Max(lebar, TextRenderer.MeasureText(h.Text, Font).Width + (int)Math.Round(56 * skala));
        SizeMode = TabSizeMode.Fixed;
        ItemSize = new Size(lebar, tinggi);
        Invalidate();
    }

    protected override void OnHandleCreated(EventArgs e)
    {
        base.OnHandleCreated(e);
        HitungUkuranTab();
    }

    protected override void OnFontChanged(EventArgs e)
    {
        base.OnFontChanged(e);
        HitungUkuranTab();
    }

    protected override void OnDpiChangedAfterParent(EventArgs e)
    {
        base.OnDpiChangedAfterParent(e);
        HitungUkuranTab();
    }

    protected override void ScaleControl(SizeF factor, BoundsSpecified specified)
    {
        base.ScaleControl(factor, specified);
        HitungUkuranTab();
    }

    protected override void OnMouseMove(MouseEventArgs e)
    {
        base.OnMouseMove(e);
        int idx = -1;
        for (int i = 0; i < TabCount; i++)
        {
            if (GetTabRect(i).Contains(e.Location))
            {
                idx = i;
                break;
            }
        }
        if (idx != _hoverIndex)
        {
            _hoverIndex = idx;
            Cursor = idx >= 0 ? Cursors.Hand : Cursors.Default;
            Invalidate();
        }
    }

    protected override void OnMouseLeave(EventArgs e)
    {
        base.OnMouseLeave(e);
        if (_hoverIndex != -1)
        {
            _hoverIndex = -1;
            Cursor = Cursors.Default;
            Invalidate();
        }
    }

    protected override void OnControlAdded(ControlEventArgs e)
    {
        base.OnControlAdded(e);
        if (e.Control is TabPage halaman)
        {
            if (IsHandleCreated) BeginInvoke(new Action(HitungUkuranTab));
            halaman.UseVisualStyleBackColor = false;
            halaman.BackColor = Tema.Latar;
        }
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.Clear(Tema.Latar);
        g.SmoothingMode = SmoothingMode.AntiAlias;
        if (TabCount == 0) return;

        float skala = DeviceDpi / 96f;

        for (int i = 0; i < TabCount; i++)
        {
            var r = GetTabRect(i);
            bool aktif = i == SelectedIndex;
            bool hover = i == _hoverIndex && !aktif;

            var pil = new RectangleF(r.Left + 3 * skala, r.Top + 5 * skala, r.Width - 6 * skala, r.Height - 10 * skala);

            if (aktif || hover)
            {
                using var path = GrafikUi.BuatRoundedRect(pil, pil.Height / 2f);
                using var bg = new SolidBrush(aktif ? Tema.UtamaMuda : Tema.Campur(Tema.Latar, Tema.Teks, 0.08f));
                g.FillPath(bg, path);
            }

            TextRenderer.DrawText(g, TabPages[i].Text, Font, r,
                aktif ? Tema.PadaUtamaMuda : Tema.TeksRedup,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter |
                TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine);
        }
    }
}

/// <summary>
/// Bilah alat horizontal: semua isinya (kotak cari, label, pilihan, tombol) otomatis
/// dipusatkan secara vertikal dengan jarak seragam, dan tinggi bilah selalu sama.
/// </summary>
public sealed class BilahPanel : FlowLayoutPanel
{
    public BilahPanel()
    {
        Dock = DockStyle.Top;
        AutoSize = true;
        AutoSizeMode = AutoSizeMode.GrowAndShrink;
        WrapContents = false;
        Padding = new Padding(0, 4, 0, 10);
        MinimumSize = new Size(0, 56);
        BackColor = Color.Transparent;
    }

    protected override void OnControlAdded(ControlEventArgs e)
    {
        base.OnControlAdded(e);
        if (e.Control == null) return;
        e.Control.Anchor = AnchorStyles.Left;
        e.Control.Margin = new Padding(0, 0, 10, 0);
    }
}

public static class Ui
{
    public static Button Tombol(string teks, EventHandler? klik, bool utama = false, bool bahaya = false, int lebar = 130, GayaTombol? gaya = null)
    {
        var b = new TombolBulat
        {
            Text = teks,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            MinimumSize = new Size(lebar, 40),
            Padding = new Padding(18, 0, 18, 0),
            Margin = new Padding(0, 0, 8, 0),
            Font = new Font(Tema.HurufTebal, 9.5f)
        };
        b.Gaya = gaya ?? (utama || bahaya ? GayaTombol.Terisi : GayaTombol.Tonal);
        if (bahaya)
        {
            b.BackColor = Tema.Bahaya;
            b.ForeColor = Color.White;
        }
        if (klik != null) b.Click += klik;
        return b;
    }

    public static Button TombolGelap(string teks, EventHandler? klik, int lebar = 120)
    {
        var b = new TombolBulat
        {
            Text = teks,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            MinimumSize = new Size(lebar, 40),
            Padding = new Padding(16, 0, 16, 0),
            Margin = new Padding(0, 0, 8, 0),
            Font = new Font(Tema.HurufTebal, 9.5f)
        };
        b.Gaya = GayaTombol.Tonal;
        if (klik != null) b.Click += klik;
        return b;
    }

    public static Button TombolEmas(string teks, EventHandler? klik, int lebar = 130)
    {
        var b = new TombolBulat
        {
            Text = teks,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            MinimumSize = new Size(lebar, 48),
            Padding = new Padding(20, 0, 20, 0),
            Margin = new Padding(0, 0, 8, 0),
            Font = new Font(Tema.HurufTebal, 11f)
        };
        b.Gaya = GayaTombol.Tersier;
        if (klik != null) b.Click += klik;
        return b;
    }

    public static Label Lbl(string teks, bool tebal = false, float ukuran = 0)
    {
        var l = new Label
        {
            Text = teks,
            AutoSize = true,
            Anchor = AnchorStyles.Left,
            UseMnemonic = false,
            BackColor = Color.Transparent
        };
        if (tebal || ukuran > 0)
            l.Font = new Font(l.Font.FontFamily, ukuran > 0 ? ukuran : l.Font.Size, tebal ? FontStyle.Bold : FontStyle.Regular);
        return l;
    }

    public static KartuPanel Kartu(int padding = 14, Color? aksenAtas = null) => new()
    {
        Padding = new Padding(padding + 6)
    };

    private static (Color Latar, Color Judul) KontainerKpi(Color aksen)
    {
        if (aksen == Tema.Emas) return (Tema.EmasMuda, Tema.PadaEmasMuda);
        if (aksen == Tema.UtamaGelap) return (Tema.SekunderMuda, Tema.PadaSekunderMuda);
        if (aksen == Tema.Bahaya) return (Tema.KartuTinggi, Tema.TeksRedup);
        if (aksen == Tema.UtamaHover) return (Color.FromArgb(196, 233, 211), Tema.PadaUtamaMuda);
        return (Tema.UtamaMuda, Tema.PadaUtamaMuda);
    }

    public static KartuPanel KartuKpi(string judul, out Label nilaiLabel, Color aksen, Color? nilaiWarna = null)
    {
        var (latar, warnaJudul) = KontainerKpi(aksen);

        var kartu = new KartuPanel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(20, 16, 20, 14),
            Margin = new Padding(0, 0, 12, 0),
            WarnaLatar = latar,
            Radius = 28
        };

        var lblJudul = new Label
        {
            Text = judul,
            Dock = DockStyle.Top,
            AutoSize = true,
            ForeColor = warnaJudul,
            Font = new Font(Tema.HurufTebal, 9f),
            UseMnemonic = false,
            BackColor = Color.Transparent
        };

        nilaiLabel = new Label
        {
            Text = "-",
            Dock = DockStyle.Fill,
            ForeColor = nilaiWarna ?? Tema.PadaUtamaMuda,
            Font = new Font(Tema.HurufTebal, 17f),
            TextAlign = ContentAlignment.MiddleLeft,
            Padding = new Padding(0, 4, 0, 0),
            UseMnemonic = false,
            BackColor = Color.Transparent
        };

        kartu.Controls.Add(nilaiLabel);
        kartu.Controls.Add(lblJudul);
        return kartu;
    }

    public static NumericUpDown Angka(int nilai = 0, int max = 1_000_000_000) => new()
    {
        Minimum = 0,
        Maximum = max,
        ThousandsSeparator = true,
        Value = nilai,
        BorderStyle = BorderStyle.FixedSingle
    };

    public static DateTimePicker Tanggal() => new()
    {
        Format = DateTimePickerFormat.Custom,
        CustomFormat = "yyyy-MM-dd",
        Width = 160
    };

    public static BilahPanel Bilah() => new();

    public static TableLayoutPanel Formulir(params (string Label, Control Kontrol)[] baris)
    {
        var t = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            ColumnCount = 2,
            Padding = new Padding(18, 16, 18, 6),
            BackColor = Color.Transparent
        };
        t.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        t.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

        foreach (var (label, kontrol) in baris)
        {
            var l = new Label
            {
                Text = label,
                AutoSize = true,
                Anchor = AnchorStyles.Left,
                ForeColor = Tema.Teks,
                Margin = new Padding(0, 9, 16, 9),
                UseMnemonic = false,
                BackColor = Color.Transparent
            };
            if (kontrol is Label)
            {
                // Label (mis. total & kembalian) dibiarkan seukuran teksnya dan dipusatkan vertikal,
                // bukan ditarik penuh, supaya sejajar dengan label kirinya.
                kontrol.Dock = DockStyle.None;
                kontrol.Anchor = AnchorStyles.Left;
            }
            else
            {
                kontrol.Dock = DockStyle.Fill;
                if (kontrol is TextBox tb && tb.BorderStyle == BorderStyle.Fixed3D)
                    tb.BorderStyle = BorderStyle.FixedSingle;
            }
            kontrol.Margin = new Padding(0, 5, 0, 5);
            t.Controls.Add(l);
            t.Controls.Add(kontrol);
        }
        return t;
    }

    public static DataGridView BuatGrid()
    {
        var g = new DataGridView
        {
            Dock = DockStyle.Fill,
            ReadOnly = true,
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            AllowUserToResizeRows = false,
            MultiSelect = false,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            AutoGenerateColumns = false,
            RowHeadersVisible = false,
            BackgroundColor = Tema.Kartu,
            BorderStyle = BorderStyle.None,
            CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal,
            ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None,
            GridColor = Tema.Garis,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            EnableHeadersVisualStyles = false,
            ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing,
            ColumnHeadersHeight = 46
        };
        g.RowTemplate.Height = 42;

        var headerLatar = Tema.Campur(Tema.Kartu, Tema.SekunderMuda, 0.7f);
        g.ColumnHeadersDefaultCellStyle.BackColor = headerLatar;
        g.ColumnHeadersDefaultCellStyle.ForeColor = Tema.PadaSekunderMuda;
        g.ColumnHeadersDefaultCellStyle.SelectionBackColor = headerLatar;
        g.ColumnHeadersDefaultCellStyle.SelectionForeColor = Tema.PadaSekunderMuda;
        g.ColumnHeadersDefaultCellStyle.Padding = new Padding(12, 0, 12, 0);
        g.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
        g.ColumnHeadersDefaultCellStyle.Font = new Font(Tema.HurufTebal, 9.5f);

        g.DefaultCellStyle.ForeColor = Tema.Teks;
        g.DefaultCellStyle.BackColor = Tema.Kartu;
        g.DefaultCellStyle.Padding = new Padding(12, 0, 12, 0);
        g.DefaultCellStyle.Font = new Font(Tema.HurufBiasa, 10f);
        g.AlternatingRowsDefaultCellStyle.BackColor = Tema.KartuAlt;
        g.DefaultCellStyle.SelectionBackColor = Tema.UtamaMuda;
        g.DefaultCellStyle.SelectionForeColor = Tema.PadaUtamaMuda;

        g.CellFormatting += (s, e) =>
        {
            if (e.ColumnIndex < 0 || s is not DataGridView dg) return;
            if (dg.Columns[e.ColumnIndex].Tag as string == "rp" && e.Value is int v)
            {
                e.Value = Fmt.Rupiah(v);
                e.FormattingApplied = true;
            }
        };
        return g;
    }

    public static void Kolom(DataGridView g, string properti, string judul, JenisKolom jenis = JenisKolom.Teks, float bobot = 100)
    {
        var c = new DataGridViewTextBoxColumn
        {
            DataPropertyName = properti,
            HeaderText = judul,
            Name = properti,
            FillWeight = bobot,
            SortMode = DataGridViewColumnSortMode.NotSortable
        };
        // Judul kolom diratakan sama dengan isinya supaya selaras (angka & Rupiah rata kanan, teks rata kiri).
        var rataKanan = jenis != JenisKolom.Teks;
        var rata = rataKanan ? DataGridViewContentAlignment.MiddleRight : DataGridViewContentAlignment.MiddleLeft;
        c.DefaultCellStyle.Alignment = rata;
        c.HeaderCell.Style.Alignment = rata;
        if (jenis == JenisKolom.Rupiah) c.Tag = "rp";
        g.Columns.Add(c);
    }

    public static T? Terpilih<T>(DataGridView g) where T : class => g.CurrentRow?.DataBoundItem as T;

    public static void TandaiStokMenipis(DataGridView g)
    {
        g.DataBindingComplete += (s, e) =>
        {
            foreach (DataGridViewRow r in g.Rows)
            {
                if (r.DataBoundItem is Barang b && b.Stok <= b.StokMin)
                {
                    r.DefaultCellStyle.BackColor = Tema.PeringatanLatar;
                    r.DefaultCellStyle.ForeColor = Tema.Bahaya;
                }
            }
        };
    }

    public static void Info(string pesan) =>
        MessageBox.Show(pesan, "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information);

    public static void Peringatan(string pesan) =>
        MessageBox.Show(pesan, "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);

    public static bool Konfirmasi(string pesan) =>
        MessageBox.Show(pesan, "Konfirmasi", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;

    public static bool Coba(Action aksi)
    {
        try
        {
            aksi();
            return true;
        }
        catch (AturanException ex)
        {
            Peringatan(ex.Message);
            return false;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            MessageBox.Show("Gagal mengakses file data:\n" + ex.Message, "Kesalahan",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
            return false;
        }
    }
}
