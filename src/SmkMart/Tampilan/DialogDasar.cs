namespace SmkMart.Tampilan;

public abstract class DialogDasar : FormDasar
{
    protected readonly Button BtnOk;
    protected readonly Button BtnBatal;
    protected readonly FlowLayoutPanel PanelTombol;

    protected DialogDasar(string judul, Size ukuranKlien, string okTeks = "Simpan", string batalTeks = "Batal")
    {
        Text = judul;
        Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath);
        BackColor = Tema.Latar;
        ClientSize = ukuranKlien;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        StartPosition = FormStartPosition.CenterParent;
        MaximizeBox = false;
        MinimizeBox = false;
        ShowInTaskbar = false;

        BtnOk = Ui.Tombol(okTeks, (s, e) => Konfirmasi(), utama: true, lebar: 115);
        BtnBatal = Ui.Tombol(batalTeks, (s, e) => DialogResult = DialogResult.Cancel, lebar: 105, gaya: GayaTombol.Teks);

        PanelTombol = new FlowLayoutPanel
        {
            Dock = DockStyle.Bottom,
            Height = 72,
            FlowDirection = FlowDirection.RightToLeft,
            Padding = new Padding(20, 12, 20, 12),
            BackColor = Tema.Kartu
        };
        PanelTombol.Controls.Add(BtnBatal);
        PanelTombol.Controls.Add(BtnOk);

        Controls.Add(PanelTombol);

        AcceptButton = BtnOk;
        CancelButton = BtnBatal;
    }

    protected void Isi(Control isi)
    {
        Controls.Add(isi);
        isi.BringToFront();
    }

    protected abstract bool Simpan();

    private void Konfirmasi()
    {
        if (Simpan()) DialogResult = DialogResult.OK;
    }
}
