namespace OdenisTerminali;

public partial class Form1 : Form
{
    // Bu dəyərləri dəyişə bilərsiniz
    decimal xidmetHaqqi = 0.20m;   // mobil olmayan xidmətlər üçün
    decimal maxMebleg = 500m;

    decimal daxilEdilen = 0;
    decimal cemi = 0;
    int cekNo = 1001;

    public Form1()
    {
        InitializeComponent();
    }

    private void Form1_Load(object sender, EventArgs e)
    {
        cmbKateqoriya.Items.Add("Mobil operator");
        cmbKateqoriya.Items.Add("Kommunal");
        cmbKateqoriya.Items.Add("İnternet");
        cmbKateqoriya.SelectedIndex = 0;
    }

    // Kateqoriya dəyişəndə provayderlər də dəyişir
    private void cmbKateqoriya_SelectedIndexChanged(object sender, EventArgs e)
    {
        cmbProvayder.Items.Clear();
        txtNomre.Clear();

        if (cmbKateqoriya.Text == "Mobil operator")
        {
            cmbProvayder.Items.AddRange(new string[] { "Azercell", "Bakcell", "Nar" });
            lblNomre.Text = "Telefon nömrəsi (9 rəqəm, 0-sız):\nməs: 501234567";
            txtNomre.MaxLength = 9;
        }
        else
        {
            if (cmbKateqoriya.Text == "Kommunal")
            {
                cmbProvayder.Items.AddRange(new string[] { "Azərişıq", "Azəriqaz", "Azərsu" });
            }
            else
            {
                cmbProvayder.Items.AddRange(new string[] { "Baktelecom", "KATV1" });
            }
            lblNomre.Text = "Abunə kodu (5-12 rəqəm):";
            txtNomre.MaxLength = 12;
        }
        cmbProvayder.SelectedIndex = 0;
        Hesabla();
    }

    // Kompüter klaviaturasında yalnız rəqəm yazmaq olar
    private void txtNomre_KeyPress(object sender, KeyPressEventArgs e)
    {
        if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
        {
            e.Handled = true;
        }
    }

    // Ekran klaviaturası
    private void btnReqem_Click(object sender, EventArgs e)
    {
        Button duyme = (Button)sender;

        if (duyme.Text == "C")
        {
            txtNomre.Clear();
        }
        else if (duyme.Text == "⌫")
        {
            if (txtNomre.Text.Length > 0)
            {
                txtNomre.Text = txtNomre.Text.Remove(txtNomre.Text.Length - 1);
            }
        }
        else if (txtNomre.Text.Length < txtNomre.MaxLength)
        {
            txtNomre.Text += duyme.Text;
        }
    }

    // Əskinas düymələri: məbləğ üst-üstə toplanır
    private void btnPul_Click(object sender, EventArgs e)
    {
        Button duyme = (Button)sender;
        decimal pul = Convert.ToDecimal(duyme.Tag);

        if (daxilEdilen + pul > maxMebleg)
        {
            Xeberdarliq("Ən çox " + maxMebleg + " AZN ödəmək olar.");
            return;
        }
        daxilEdilen += pul;
        Hesabla();
    }

    decimal KomissiyaTap()
    {
        if (daxilEdilen > 0 && cmbKateqoriya.Text != "Mobil operator")
        {
            return xidmetHaqqi;
        }
        return 0;
    }

    void Hesabla()
    {
        lblDaxil.Text = "Daxil edilib: " + daxilEdilen.ToString("0.00") + " AZN";
        lblKomissiya.Text = "Komissiya: " + KomissiyaTap().ToString("0.00") + " AZN";
        lblCatacaq.Text = "Hesaba çatacaq: " + (daxilEdilen - KomissiyaTap()).ToString("0.00") + " AZN";
    }

    private void btnOde_Click(object sender, EventArgs e)
    {
        bool reqemdir = txtNomre.Text.All(char.IsDigit);

        if (cmbKateqoriya.Text == "Mobil operator")
        {
            if (!reqemdir || txtNomre.Text.Length != 9 || txtNomre.Text.StartsWith("0"))
            {
                Xeberdarliq("Nömrə 9 rəqəm olmalı və 0 ilə başlamamalıdır.");
                return;
            }
        }
        else if (!reqemdir || txtNomre.Text.Length < 5)
        {
            Xeberdarliq("Abunə kodu ən azı 5 rəqəm olmalıdır.");
            return;
        }

        if (daxilEdilen == 0)
        {
            Xeberdarliq("Əskinas daxil edin.");
            return;
        }

        Odenis odenis = new Odenis();
        odenis.CekNo = cekNo;
        odenis.Kateqoriya = cmbKateqoriya.Text;
        odenis.Provayder = cmbProvayder.Text;
        odenis.Nomre = txtNomre.Text;
        odenis.Mebleg = daxilEdilen;
        odenis.Komissiya = KomissiyaTap();

        txtCek.Text = odenis.CekMetni();
        lstTarixce.Items.Add(odenis.Setir());
        cemi += odenis.Mebleg;
        lblCemi.Text = "Cəmi: " + cemi.ToString("0.00") + " AZN";
        cekNo++;

        Sifirla();
        MessageBox.Show("Ödəniş uğurla tamamlandı.", "Ödəniş");
    }

    private void btnLegv_Click(object sender, EventArgs e)
    {
        if (daxilEdilen > 0)
        {
            MessageBox.Show(daxilEdilen.ToString("0.00") + " AZN geri qaytarılır.", "Ləğv edildi");
        }
        Sifirla();
    }

    private void btnSaxla_Click(object sender, EventArgs e)
    {
        if (txtCek.Text == "")
        {
            Xeberdarliq("Hələ çek yoxdur.");
            return;
        }
        string fayl = "cek_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".txt";
        File.WriteAllText(fayl, txtCek.Text);
        MessageBox.Show("Çek saxlanıldı: " + Path.GetFullPath(fayl));
    }

    void Sifirla()
    {
        txtNomre.Clear();
        daxilEdilen = 0;
        Hesabla();
    }

    void Xeberdarliq(string mesaj)
    {
        MessageBox.Show(mesaj, "Diqqət", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }
}
