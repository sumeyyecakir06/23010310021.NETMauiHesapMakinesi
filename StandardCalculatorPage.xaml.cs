using System.Data;
using System.Globalization;

namespace MauiCalculator;

public partial class StandardCalculatorPage : ContentPage
{
    //  Hesap Makinesinin Temel Bellek Yönetimi
    private string currentExpression = "";      // Geçerli matematiksel ifade
    private double memory = 0;                  // Bellek deðeri (MC, MR, M+, M- için)
    private bool memoryUsed = false;            // Bellek kullaným durumu göstergesi

    public StandardCalculatorPage()
    {
        InitializeComponent();           
        InitializeEventHandlers();       
        UpdateMemoryDisplay();
    }

    // OLAY YÖNETÝCÝLERÝNÝ BAÞLATMA - 26 Buton için Click Event'leri
    private void InitializeEventHandlers()
    {
        // SAYI BUTONLARI - 0-9 arasý rakamlar için temel giriþ
        ZeroButton.Clicked += (s, e) => AppendToExpression("0");
        OneButton.Clicked += (s, e) => AppendToExpression("1");
        TwoButton.Clicked += (s, e) => AppendToExpression("2");
        ThreeButton.Clicked += (s, e) => AppendToExpression("3");
        FourButton.Clicked += (s, e) => AppendToExpression("4");
        FiveButton.Clicked += (s, e) => AppendToExpression("5");
        SixButton.Clicked += (s, e) => AppendToExpression("6");
        SevenButton.Clicked += (s, e) => AppendToExpression("7");
        EightButton.Clicked += (s, e) => AppendToExpression("8");
        NineButton.Clicked += (s, e) => AppendToExpression("9");

        // Aritmetik operatörler
        AddButton.Clicked += (s, e) => AppendToExpression("+");
        SubtractButton.Clicked += (s, e) => AppendToExpression("-");
        MultiplyButton.Clicked += (s, e) => AppendToExpression("*");
        DivideButton.Clicked += (s, e) => AppendToExpression("/");

        // Özel matematiksel iþlemler
        EqualsButton.Clicked += (s, e) => CalculateExpression();
        DecimalButton.Clicked += (s, e) => AppendToExpression(",");
        PlusMinusButton.Clicked += (s, e) => ToggleSign();
        PercentButton.Clicked += (s, e) => CalculatePercentage();
        SquareButton.Clicked += (s, e) => CalculateSquare();
        SqrtButton.Clicked += (s, e) => CalculateSquareRoot();

        // TERS BUTONU
        InverseButton.Clicked += (s, e) => CalculateInverse();

        // TEMÝZLEME BUTONLARI
        CButton.Clicked += (s, e) => ClearAll();
        CEButton.Clicked += (s, e) => ClearEntry();
        BackspaceButton.Clicked += (s, e) => Backspace();

        // BELLEK BUTONLARI
        MCButton.Clicked += (s, e) => MemoryClear();
        MRButton.Clicked += (s, e) => MemoryRecall();
        MPlusButton.Clicked += (s, e) => MemoryAdd();
        MMinusButton.Clicked += (s, e) => MemorySubtract();
        MSButton.Clicked += (s, e) => MemoryStore();
        MVButton.Clicked += (s, e) => MemoryShow();
    }

    // Kullanýcý giriþlerini iþleme
    private void AppendToExpression(string text)
    {
        // EKRAN SIFIR VEYA HATA DURUMUNDA - Yeni giriþle baþlat
        if (DisplayEntry.Text == "0" || DisplayEntry.Text == "Hata")
        {
            DisplayEntry.Text = text;
            currentExpression = text;
        }
        else
        {
            // MEVCUT ÝFADEYE EKLE - Normal giriþ iþlemi
            DisplayEntry.Text += text;
            currentExpression += text;
        }
    }

    //  Matematiksel ifadeyi deðerlendirme
    private void CalculateExpression()
    {
        try
        {
            if (string.IsNullOrEmpty(currentExpression))
                return;

            //  Operatör ve format dönüþümleri
            string expression = currentExpression
                .Replace(",", ".")        // Türkçe ondalýk -> uluslararasý format
                .Replace("×", "*")        // Görsel çarpma -> programatik çarpma
                .Replace("÷", "/");       // Görsel bölme -> programatik bölme

            // DATA TABLE 
            using var table = new DataTable();
            table.Columns.Add("expression", typeof(string), expression);
            var row = table.NewRow();
            table.Rows.Add(row);
            double result = Convert.ToDouble(row["expression"]);

            // SONUÇ 
            DisplayEntry.Text = FormatNumber(result);
            currentExpression = result.ToString(CultureInfo.InvariantCulture);
            OperationLabel.Text = "";  // Ýþlem etiketini temizle
        }
        catch (Exception ex)
        {
            DisplayError("Hesaplama hatasý!");  // Hata yönetimi
        }
    }

    // MEVCUT SAYIYI ALMA - Ekrandaki deðeri double'a dönüþtürme
    private double GetCurrentNumber()
    {
        try
        {
            // GÜVENLÝ SAYI DÖNÜÞÜMÜ 
            if (double.TryParse(DisplayEntry.Text.Replace(",", "."),
                NumberStyles.Any, CultureInfo.InvariantCulture, out double number))
            {
                return number;
            }
            return 0;  // Varsayýlan deðer
        }
        catch
        {
            return 0;  // Hata durumunda güvenli dönüþ
        }
    }

    // YÜZDE HESAPLAMA - Sayýnýn yüzdesini alma
    private void CalculatePercentage()
    {
        try
        {
            double currentValue = GetCurrentNumber();
            double result = currentValue / 100;  // %100'e bölme
            DisplayEntry.Text = FormatNumber(result);
            currentExpression = result.ToString(CultureInfo.InvariantCulture);
        }
        catch (Exception ex)
        {
            DisplayError("Yüzde hesaplama hatasý!");
        }
    }

    // KARE HESAPLAMA - Sayýnýn karesini alma
    private void CalculateSquare()
    {
        try
        {
            double currentValue = GetCurrentNumber();
            double result = currentValue * currentValue;  // Kendisiyle çarpma
            DisplayEntry.Text = FormatNumber(result);
            currentExpression = result.ToString(CultureInfo.InvariantCulture);
        }
        catch (Exception ex)
        {
            DisplayError("Kare hesaplama hatasý!");
        }
    }

    // KAREKÖK HESAPLAMA - Sayýnýn karekökünü alma
    private void CalculateSquareRoot()
    {
        try
        {
            double currentValue = GetCurrentNumber();
            // NEGATÝF SAYI KONTROLÜ - Matematiksel kýsýtlama
            if (currentValue < 0)
                throw new InvalidOperationException("Negatif sayýnýn karekökü alýnamaz!");

            double result = Math.Sqrt(currentValue);  // Matematik kütüphanesi
            DisplayEntry.Text = FormatNumber(result);
            currentExpression = result.ToString(CultureInfo.InvariantCulture);
        }
        catch (InvalidOperationException ex)
        {
            DisplayError(ex.Message);  // Özel matematiksel hata
        }
        catch (Exception ex)
        {
            DisplayError("Karekök hesaplama hatasý!");  // Genel hata
        }
    }

    // TERS HESAPLAMA - 1/x iþlemi
    private void CalculateInverse()
    {
        try
        {
            double currentValue = GetCurrentNumber();
            // SIFIRA BÖLME KONTROLÜ - Matematiksel hata önleme
            if (currentValue == 0)
                throw new DivideByZeroException("Sýfýrýn tersi alýnamaz!");

            double result = 1 / currentValue;  // Matematiksel ters
            DisplayEntry.Text = FormatNumber(result);
            currentExpression = result.ToString(CultureInfo.InvariantCulture);
        }
        catch (DivideByZeroException ex)
        {
            DisplayError(ex.Message);  // Spesifik matematik hatasý
        }
        catch (Exception ex)
        {
            DisplayError("Ters hesaplama hatasý!");  // Genel hata
        }
    }

    // ÝÞARET DEÐÝÞTÝRME - Pozitif/Negatif dönüþümü
    private void ToggleSign()
    {
        try
        {
            double currentValue = GetCurrentNumber();
            double result = -currentValue;  // Ýþaret ters çevirme
            DisplayEntry.Text = FormatNumber(result);
            currentExpression = result.ToString(CultureInfo.InvariantCulture);
        }
        catch (Exception ex)
        {
            DisplayError("Ýþaret deðiþtirme hatasý!");
        }
    }

    // TÜMÜNÜ TEMÝZLEME - Hesap makinesini tamamen sýfýrlama
    private void ClearAll()
    {
        currentExpression = "";
        DisplayEntry.Text = "0";
        OperationLabel.Text = "";
    }

    // GÝRÝÞÝ TEMÝZLEME - Sadece mevcut giriþi sýfýrlama
    private void ClearEntry()
    {
        currentExpression = "";
        DisplayEntry.Text = "0";
    }

    // GERÝ SÝLME - Son karakteri silme iþlemi
    private void Backspace()
    {
        if (DisplayEntry.Text.Length > 1 && DisplayEntry.Text != "0" && DisplayEntry.Text != "Hata")
        {
            // SON KARAKTERÝ SÝL - Substring ile güvenli silme
            DisplayEntry.Text = DisplayEntry.Text.Substring(0, DisplayEntry.Text.Length - 1);
            currentExpression = currentExpression.Length > 1 ?
                currentExpression.Substring(0, currentExpression.Length - 1) : "";
        }
        else
        {
            // EKRANI SIFIRLA - Minimum uzunlukta sýfýrlama
            DisplayEntry.Text = "0";
            currentExpression = "";
        }
    }

    // BELLEK FONKSÝYONLARI - Profesyonel hesap makinesi standartlarý

    private void MemoryClear()
    {
        memory = 0;
        memoryUsed = false;
        UpdateMemoryDisplay();
    }

    private void MemoryRecall()
    {
        DisplayEntry.Text = FormatNumber(memory);
        currentExpression = memory.ToString(CultureInfo.InvariantCulture);
    }

    private void MemoryAdd()
    {
        memory += GetCurrentNumber();  // Belleðe toplama
        memoryUsed = true;
        UpdateMemoryDisplay();
    }

    private void MemorySubtract()
    {
        memory -= GetCurrentNumber();  // Bellekten çýkarma
        memoryUsed = true;
        UpdateMemoryDisplay();
    }

    private void MemoryStore()
    {
        memory = GetCurrentNumber();  // Belleðe kaydetme
        memoryUsed = true;
        UpdateMemoryDisplay();
    }

    private void MemoryShow()
    {
        DisplayEntry.Text = FormatNumber(memory);
        currentExpression = memory.ToString(CultureInfo.InvariantCulture);
    }

    // BELLEK GÖSTERGESÝ GÜNCELLE - "M" iþareti görünümü
    private void UpdateMemoryDisplay()
    {
        MemoryLabel.Text = memoryUsed ? "M" : "";  // Bellek kullanýlýyorsa göster
    }

    // SAYI BÝÇÝMLENDÝRME - Double deðeri kullanýcý dostu formata dönüþtür
    private string FormatNumber(double number)
    {
        // GEÇERSÝZ SAYI KONTROLÜ - Sonsuzluk ve NaN durumlarý
        if (double.IsInfinity(number) || double.IsNaN(number))
            return "Hata";

        // BÝLÝMSEL FORMAT - 15 anlamlý basamak
        string formatted = number.ToString("G15", CultureInfo.InvariantCulture);
        return formatted.Replace('.', ',');  // Uluslararasý -> Türkçe ondalýk
    }

    // HATA GÖSTERÝMÝ 
    private void DisplayError(string message)
    {
        DisplayEntry.Text = "Hata";
        OperationLabel.Text = message;  // Detaylý hata mesajý
        currentExpression = "";

        // OTOMATÝK MESAJ TEMÝZLEME 
        MainThread.BeginInvokeOnMainThread(async () =>
        {
            await Task.Delay(2000);  // 2 saniye bekle
            OperationLabel.Text = "";  // Mesajý temizle
        });
    }
}