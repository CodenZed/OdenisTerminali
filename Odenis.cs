namespace OdenisTerminali;

// Bir ödənişin məlumatlarını saxlayan sinif
public class Odenis
{
    public int CekNo;
    public string Kateqoriya = "";
    public string Provayder = "";
    public string Nomre = "";
    public decimal Mebleg;
    public decimal Komissiya;
    public DateTime Tarix = DateTime.Now;

    // Hesaba çatacaq pul
    public decimal Catacaq()
    {
        return Mebleg - Komissiya;
    }

    // \r\n - TextBox-da yeni sətrə keçmək üçündür
    public string CekMetni()
    {
        return "====== ÖDƏNİŞ ÇEKİ ======\r\n" +
               "Çek №:     " + CekNo + "\r\n" +
               "Tarix:     " + Tarix.ToString("dd.MM.yyyy HH:mm") + "\r\n" +
               "Xidmət:    " + Kateqoriya + "\r\n" +
               "Provayder: " + Provayder + "\r\n" +
               "Nömrə:     " + Nomre + "\r\n" +
               "-------------------------\r\n" +
               "Ödənilib:  " + Mebleg.ToString("0.00") + " AZN\r\n" +
               "Komissiya: " + Komissiya.ToString("0.00") + " AZN\r\n" +
               "Çatacaq:   " + Catacaq().ToString("0.00") + " AZN\r\n" +
               "====== TƏŞƏKKÜRLƏR ======";
    }

    public string Setir()
    {
        return "№" + CekNo + "  " + Provayder + "  " + Nomre + "  " + Mebleg.ToString("0.00") + " AZN";
    }
}
