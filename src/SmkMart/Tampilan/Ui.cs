using System.ComponentModel;
using System.Drawing.Drawing2D;
using SmkMart.Models;
using SmkMart.Services;

namespace SmkMart.Tampilan;

public enum JenisKolom { Teks, Angka, Rupiah }

public static class Tema
{
    public static readonly Color Utama = Color.FromArgb(30, 107, 75);
    public static readonly Color UtamaHover = Color.FromArgb(38, 130, 91);
    public static readonly Color UtamaTekan = Color.FromArgb(22, 82, 57);
    public static readonly Color UtamaGelap = Color.FromArgb(20, 61, 44);
    public static readonly Color UtamaMuda = Color.FromArgb(232, 243, 237);

    public static readonly Color Emas = Color.FromArgb(212, 168, 67);
    public static readonly Color EmasGelap = Color.FromArgb(184, 142, 46);
    public static readonly Color EmasMuda = Color.FromArgb(242, 220, 155);
    public static readonly Color EmasPudar = Color.FromArgb(251, 246, 232);

    public static readonly Color Latar = Color.FromArgb(245, 247, 244);
    public static readonly Color Kartu = Color.White;
    public static readonly Color KartuAlt = Color.FromArgb(249, 251, 248);
    public static readonly Color Garis = Color.FromArgb(222, 228, 219);
    public static readonly Color GarisGelap = Color.FromArgb(196, 206, 192);

    public static readonly Color Teks = Color.FromArgb(30, 41, 35);
    public static readonly Color TeksRedup = Color.FromArgb(107, 122, 112);
    public static readonly Color TeksPadaGelap = Color.FromArgb(212, 226, 216);

    public static readonly Color Bahaya = Color.FromArgb(201, 59, 59);
    public static readonly Color BahayaHover = Color.FromArgb(223, 76, 76);
    public static readonly Color BahayaTekan = Color.FromArgb(170, 45, 45);
    public static readonly Color PeringatanLatar = Color.FromArgb(253, 240, 238);
    public static readonly Color AmanLatar = Color.FromArgb(232, 244, 236);

    public const string HurufJudul = "Segoe UI";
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
    public Color WarnaGaris { get; set; } = Tema.Garis;
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Color? WarnaAksenAtas { get; set; }
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public int Radius { get; set; } = 10;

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

        if (WarnaAksenAtas.HasValue)
        {
            var prevClip = g.Clip;
            g.SetClip(path);
            using var aksen = new SolidBrush(WarnaAksenAtas.Value);
            g.FillRectangle(aksen, 0, 0, Width, Math.Max(3f, 4f * skala));
            g.Clip = prevClip;
        }

        using var pen = new Pen(WarnaGaris, 1f);
        g.DrawPath(pen, path);
    }
}

public class TombolBulat : Button
{
    private bool _hover;
    private bool _tekan;

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Color WarnaHover { get; set; } = Tema.UtamaHover;
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Color WarnaTekan { get; set; } = Tema.UtamaTekan;
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Color WarnaGaris { get; set; } = Color.Transparent;
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public int TebalGaris { get; set; } = 0;
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public int Radius { get; set; } = 8;

    public TombolBulat()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                 ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        FlatStyle = FlatStyle.Flat;
        FlatAppearance.BorderSize = 0;
        Cursor = Cursors.Hand;
        UseVisualStyleBackColor = false;
    }

    protected override void OnMouseEnter(EventArgs e)
    {
        base.OnMouseEnter(e);
        _hover = true;
        Invalidate();
    }

    protected override void OnMouseLeave(EventArgs e)
    {
        base.OnMouseLeave(e);
        _hover = false;
        _tekan = false;
        Invalidate();
    }

    protected override void OnMouseDown(MouseEventArgs mevent)
    {
        base.OnMouseDown(mevent);
        if (mevent.Button == MouseButtons.Left)
        {
            _tekan = true;
            Invalidate();
        }
    }

    protected override void OnMouseUp(MouseEventArgs mevent)
    {
        base.OnMouseUp(mevent);
        _tekan = false;
        Invalidate();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.Clear(GrafikUi.WarnaLatarInduk(this));
        g.SmoothingMode = SmoothingMode.AntiAlias;

        float skala = DeviceDpi / 96f;
        float r = Radius * skala;
        var rect = new RectangleF(0.5f, 0.5f, Width - 1.5f, Height - 1.5f);

        Color fill = !Enabled
            ? Tema.Garis
            : _tekan
                ? WarnaTekan
                : _hover
                    ? WarnaHover
                    : BackColor;

        using var path = GrafikUi.BuatRoundedRect(rect, r);
        using (var bg = new SolidBrush(fill))
            g.FillPath(bg, path);

        if (TebalGaris > 0 && WarnaGaris != Color.Transparent)
        {
            using var pen = new Pen(WarnaGaris, TebalGaris);
            g.DrawPath(pen, path);
        }

        Color fg = Enabled ? ForeColor : Tema.TeksRedup;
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
        ItemSize = new Size(130, 42);
        Font = new Font("Segoe UI", 10f, FontStyle.Bold);
    }

    // Lebar tab dihitung dari teks terpanjang (+ jarak) dan tinggi diskalakan mengikuti DPI,
    // supaya judul tab tidak terpotong / tumpang tindih di skala layar berapa pun.
    private void HitungUkuranTab()
    {
        double skala = DeviceDpi / 96.0;
        int tinggi = (int)Math.Round(42 * skala);
        int lebar = (int)Math.Round(120 * skala);
        foreach (TabPage h in TabPages)
            lebar = Math.Max(lebar, TextRenderer.MeasureText(h.Text, Font).Width + (int)Math.Round(52 * skala));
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
        int tebalGaris = Math.Max(3, (int)Math.Round(3 * skala));
        int inset = (int)Math.Round(12 * skala);
        int dasar = GetTabRect(0).Bottom;

        using (var pena = new Pen(Tema.Garis, 1f))
            g.DrawLine(pena, 0, dasar, Width, dasar);

        for (int i = 0; i < TabCount; i++)
        {
            var r = GetTabRect(i);
            bool aktif = i == SelectedIndex;
            bool hover = i == _hoverIndex && !aktif;

            if (aktif)
            {
                var pill = new RectangleF(r.Left + 4 * skala, r.Top + 4 * skala, r.Width - 8 * skala, r.Height - 8 * skala);
                using var path = GrafikUi.BuatRoundedRect(pill, 7 * skala);
                using var bg = new SolidBrush(Tema.Kartu);
                g.FillPath(bg, path);
                using var border = new Pen(Tema.Garis, 1f);
                g.DrawPath(border, path);
            }
            else if (hover)
            {
                var pill = new RectangleF(r.Left + 4 * skala, r.Top + 4 * skala, r.Width - 8 * skala, r.Height - 8 * skala);
                using var path = GrafikUi.BuatRoundedRect(pill, 7 * skala);
                using var bg = new SolidBrush(Tema.UtamaMuda);
                g.FillPath(bg, path);
            }

            TextRenderer.DrawText(g, TabPages[i].Text, Font, r,
                aktif ? Tema.UtamaGelap : hover ? Tema.Utama : Tema.TeksRedup,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter |
                TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine);

            if (aktif)
            {
                using var kuas = new SolidBrush(Tema.Emas);
                g.FillRectangle(kuas, r.Left + inset, dasar - tebalGaris, r.Width - 2 * inset, tebalGaris);
            }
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
        Padding = new Padding(0, 4, 0, 8);
        MinimumSize = new Size(0, 52);
        BackColor = Color.Transparent;
    }

    protected override void OnControlAdded(ControlEventArgs e)
    {
        base.OnControlAdded(e);
        if (e.Control == null) return;
        e.Control.Anchor = AnchorStyles.Left;          // tanpa Top/Bottom = rata tengah vertikal
        e.Control.Margin = new Padding(0, 0, 10, 0);
    }
}

public static class Ui
{
    public static Button Tombol(string teks, EventHandler? klik, bool utama = false, bool bahaya = false, int lebar = 130)
    {
        var b = new TombolBulat
        {
            Text = teks,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            MinimumSize = new Size(lebar, 38),
            Padding = new Padding(14, 0, 14, 0),
            Margin = new Padding(0, 0, 8, 0),
            Font = new Font("Segoe UI", 9.5f, utama || bahaya ? FontStyle.Bold : FontStyle.Regular)
        };
        if (utama || bahaya)
        {
            b.BackColor = utama ? Tema.Utama : Tema.Bahaya;
            b.ForeColor = Color.White;
            b.WarnaHover = utama ? Tema.UtamaHover : Tema.BahayaHover;
            b.WarnaTekan = utama ? Tema.UtamaTekan : Tema.BahayaTekan;
        }
        else
        {
            b.BackColor = Color.White;
            b.ForeColor = Tema.UtamaGelap;
            b.WarnaGaris = Tema.GarisGelap;
            b.TebalGaris = 1;
            b.WarnaHover = Tema.EmasPudar;
            b.WarnaTekan = Tema.EmasMuda;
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
            MinimumSize = new Size(lebar, 36),
            Padding = new Padding(12, 0, 12, 0),
            Margin = new Padding(0, 0, 8, 0),
            BackColor = Color.FromArgb(29, 80, 59),
            ForeColor = Tema.EmasMuda,
            WarnaGaris = Color.FromArgb(72, 124, 98),
            TebalGaris = 1,
            WarnaHover = Tema.Utama,
            WarnaTekan = Tema.UtamaGelap,
            Font = new Font("Segoe UI", 9.5f, FontStyle.Regular)
        };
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
            MinimumSize = new Size(lebar, 42),
            Padding = new Padding(14, 0, 14, 0),
            Margin = new Padding(0, 0, 8, 0),
            BackColor = Tema.Emas,
            ForeColor = Tema.UtamaGelap,
            WarnaHover = Tema.EmasGelap,
            WarnaTekan = Color.FromArgb(156, 118, 34),
            Font = new Font("Segoe UI", 10.5f, FontStyle.Bold)
        };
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
        Padding = new Padding(padding),
        WarnaAksenAtas = aksenAtas
    };

    public static KartuPanel KartuKpi(string judul, out Label nilaiLabel, Color aksen, Color? nilaiWarna = null)
    {
        var kartu = new KartuPanel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(14, 14, 14, 12),
            Margin = new Padding(0, 0, 10, 0),
            WarnaAksenAtas = aksen
        };

        var lblJudul = new Label
        {
            Text = judul,
            Dock = DockStyle.Top,
            AutoSize = true,
            ForeColor = Tema.TeksRedup,
            Font = new Font("Segoe UI", 9f, FontStyle.Bold),
            UseMnemonic = false,
            BackColor = Color.Transparent
        };

        nilaiLabel = new Label
        {
            Text = "-",
            Dock = DockStyle.Fill,
            ForeColor = nilaiWarna ?? Tema.UtamaGelap,
            Font = new Font("Segoe UI", 15f, FontStyle.Bold),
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
            BackgroundColor = Color.White,
            BorderStyle = BorderStyle.None,
            CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal,
            ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None,
            GridColor = Tema.Garis,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            EnableHeadersVisualStyles = false,
            ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing,
            ColumnHeadersHeight = 40
        };
        g.RowTemplate.Height = 36;
        g.ColumnHeadersDefaultCellStyle.BackColor = Tema.UtamaGelap;
        g.ColumnHeadersDefaultCellStyle.ForeColor = Tema.EmasMuda;
        g.ColumnHeadersDefaultCellStyle.SelectionBackColor = Tema.UtamaGelap;
        g.ColumnHeadersDefaultCellStyle.SelectionForeColor = Tema.EmasMuda;
        g.ColumnHeadersDefaultCellStyle.Padding = new Padding(10, 0, 10, 0);
        g.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
        g.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);

        g.DefaultCellStyle.ForeColor = Tema.Teks;
        g.DefaultCellStyle.BackColor = Color.White;
        g.DefaultCellStyle.Padding = new Padding(10, 0, 10, 0);
        g.DefaultCellStyle.Font = new Font("Segoe UI", 9.5f);
        g.AlternatingRowsDefaultCellStyle.BackColor = Tema.KartuAlt;
        g.DefaultCellStyle.SelectionBackColor = Tema.EmasPudar;
        g.DefaultCellStyle.SelectionForeColor = Tema.UtamaGelap;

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
