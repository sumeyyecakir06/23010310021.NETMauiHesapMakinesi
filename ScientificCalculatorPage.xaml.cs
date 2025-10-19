using System.Data;
using System.Globalization;

namespace MauiCalculator;

public partial class ScientificCalculatorPage : ContentPage
{
    // Hesap Makinesinin Bellek ve Mod Bilgileri
    private string currentExpression = "";          // Geçerli matematiksel ifade
    private double memory = 0;                      // Bellek değeri
    private bool memoryUsed = false;                // Bellek kullanım durumu
    private bool isDegreeMode = true;               // Derece/Radyan modu (true: Derece)
    private bool isSecondFunction = false;          // 2nd fonksiyon modu
    private bool waitingForSecondOperand = false;   // İkinci operand bekleniyor mu?
    private double firstOperand = 0;                // İlk operand (üs işlemleri için)
    private string currentOperator = "";            // Geçerli operatör

    // Sayfa Başlangıç İşlemleri
    public ScientificCalculatorPage()
    {
        InitializeComponent();           
        InitializeEventHandlers();      
        UpdateMemoryDisplay();           
        UpdateDegreeButton();          
    }

    //Tüm Butonlara Click Event'leri Ekleme
    private void InitializeEventHandlers()
    {
        // Rakamların butonları
        SciZeroButton.Clicked += (s, e) => AppendToExpression("0");
        SciOneButton.Clicked += (s, e) => AppendToExpression("1");
        SciTwoButton.Clicked += (s, e) => AppendToExpression("2");
        SciThreeButton.Clicked += (s, e) => AppendToExpression("3");
        SciFourButton.Clicked += (s, e) => AppendToExpression("4");
        SciFiveButton.Clicked += (s, e) => AppendToExpression("5");
        SciSixButton.Clicked += (s, e) => AppendToExpression("6");
        SciSevenButton.Clicked += (s, e) => AppendToExpression("7");
        SciEightButton.Clicked += (s, e) => AppendToExpression("8");
        SciNineButton.Clicked += (s, e) => AppendToExpression("9");

        // Aritmetik operatörler
        SciAddButton.Clicked += (s, e) => AppendToExpression("+");
        SciSubtractButton.Clicked += (s, e) => AppendToExpression("-");
        SciMultiplyButton.Clicked += (s, e) => AppendToExpression("*");
        SciDivideButton.Clicked += (s, e) => AppendToExpression("/");
        SciEqualsButton.Clicked += (s, e) => CalculateExpression();  // Hesaplama tetikleyici

        //  2nd Mod Desteği ile Çift İşlevli Butonlar
        SciSquareButton.Clicked += (s, e) =>
        {
            if (isSecondFunction)
                CalculateSquareRoot();   // 2nd mod: Karekök
            else
                CalculateSquare();       // Normal mod: Kare alma
        };

        PowerButton.Clicked += (s, e) =>
        {
            if (isSecondFunction)
                CalculateNthRoot();      // 2nd mod: n. derece kök
            else
                PrepareForPowerOperation(); // Normal mod: Üs alma hazırlığı
        };

        // TEK İŞLEVLİ BİLİMSEL FONKSİYONLAR
        InverseFractionButton.Clicked += (s, e) => CalculateInverse();   // Ters (1/x)
        AbsButton.Clicked += (s, e) => CalculateAbsolute();              // Mutlak değer
        ExpButton.Clicked += (s, e) => CalculateExponential();           // e^x
        ModButton.Clicked += (s, e) => AppendToExpression("%");          // Modül
        FactorialButton.Clicked += (s, e) => CalculateFactorial();       // Faktoriyel

        // LOGARITMIK FONKSIYONLAR - 2nd Mod Desteği
        Power10Button.Clicked += (s, e) =>
        {
            if (isSecondFunction)
                CalculateNthRoot();      // 2nd mod: Kök
            else
                CalculatePower10();      // Normal mod: 10^x
        };

        LogButton.Clicked += (s, e) =>
        {
            if (isSecondFunction)
                CalculatePower10();      // 2nd mod: 10^x
            else
                CalculateLogarithm();    // Normal mod: Logaritma
        };

        LnButton.Clicked += (s, e) =>
        {
            if (isSecondFunction)
                CalculateExponential();  // 2nd mod: e^x
            else
                CalculateNaturalLog();   // Normal mod: Doğal logaritma
        };

        // Sabitler
        PiButton.Clicked += (s, e) => AppendConstant(Math.PI);   // π 
        EButton.Clicked += (s, e) => AppendConstant(Math.E);     // e 

        //  İşlem önceliği için parantez işlemleri
        OpenParenButton.Clicked += (s, e) => AppendToExpression("(");
        CloseParenButton.Clicked += (s, e) => AppendToExpression(")");

        // YARDIMCI BUTONLAR
        SciDecimalButton.Clicked += (s, e) => AppendToExpression(",");     // Ondalık
        SciPlusMinusButton.Clicked += (s, e) => ToggleSign();              // İşaret değiştir
        SecondFunctionButton.Clicked += (s, e) => ToggleSecondFunction();  // 2nd mod değiştir
        DegButton.Clicked += (s, e) => ToggleDegreeMode();                 // Derece/Radyan
        TrigButton.Clicked += (s, e) => ShowTrigFunctions();               // Trigonometri menüsü

        // TEMİZLEME BUTONLARI
        SciCButton.Clicked += (s, e) => ClearAll();        // Tümünü temizle
        SciBackspaceButton.Clicked += (s, e) => Backspace(); // Geri sil

        // Profesyonel hesap makinelerindeki standart işlevler
        SciMCButton.Clicked += (s, e) => MemoryClear();    // Belleği temizle
        SciMRButton.Clicked += (s, e) => MemoryRecall();   // Bellekten oku
        SciMPlusButton.Clicked += (s, e) => MemoryAdd();   // Belleğe ekle
        SciMMinusButton.Clicked += (s, e) => MemorySubtract(); // Bellekten çıkar
        SciMSButton.Clicked += (s, e) => MemoryStore();    // Belleğe kaydet
        SciMVButton.Clicked += (s, e) => MemoryShow();     // Belleği göster
    }

    //  Kullanıcı girişlerini işleme
    private void AppendToExpression(string text)
    {
        //  Özel işlemler için
        if (waitingForSecondOperand)
        {
            if (currentOperator == "^")
            {
                SciDisplayEntry.Text = text;
                currentExpression = text;
                waitingForSecondOperand = false;
                CalculatePower();  // Üs işlemini hemen hesapla
            }
            return;
        }

        // EKRAN SIFIR VEYA HATA DURUMUNDA - Yeni girişle başlat
        if (SciDisplayEntry.Text == "0" || SciDisplayEntry.Text == "Hata")
        {
            SciDisplayEntry.Text = text;
            currentExpression = text;
        }
        else
        {
            // MEVCUT İFADEYE EKLE - Normal giriş
            SciDisplayEntry.Text += text;
            currentExpression += text;
        }
    }

    // Sabit ekleme
    private void AppendConstant(double constant)
    {
        SciDisplayEntry.Text = FormatNumber(constant);
        currentExpression = constant.ToString(CultureInfo.InvariantCulture);
    }

    // Matematiksel ifadeyi değerlendirme
    private void CalculateExpression()
    {
        try
        {
            // ÜS İŞLEMİ BEKLENİYORSA - Özel işlem
            if (waitingForSecondOperand && currentOperator == "^")
            {
                CalculatePower();
                return;
            }

            if (string.IsNullOrEmpty(currentExpression))
                return;

            // Operatör ve sabit dönüşümleri
            string expression = currentExpression
                .Replace(",", ".")        // Ondalık
                .Replace("×", "*")        //  Çarpma
                .Replace("÷", "/")        // Bölme
                .Replace("pi", Math.PI.ToString(CultureInfo.InvariantCulture))  // π 
                .Replace("e", Math.E.ToString(CultureInfo.InvariantCulture));   // e 

            double result = EvaluateExpression(expression);  // İfadeyi hesapla
            SciDisplayEntry.Text = FormatNumber(result);     // Sonucu göster
            currentExpression = result.ToString(CultureInfo.InvariantCulture);
            SciOperationLabel.Text = "";  // İşlem etiketini temizle
        }
        catch (Exception ex)
        {
            DisplayError("Hesaplama hatası!");  // Hata yönetimi
        }
    }

    //  DataTable ile matematiksel ifade çözümleme
    private double EvaluateExpression(string expression)
    {
        try
        {
            var table = new DataTable();
            table.Columns.Add("expression", typeof(string), expression);  // Hesaplanabilir sütun
            DataRow row = table.NewRow();
            table.Rows.Add(row);
            return double.Parse(row["expression"].ToString());  // Sonucu döndür
        }
        catch
        {
            throw new InvalidOperationException("Geçersiz ifade");  // Hata fırlat
        }
    }

    //  Ekrandaki değeri double'a dönüştürme
    private double GetCurrentNumber()
    {
        try
        {
            if (double.TryParse(SciDisplayEntry.Text.Replace(",", "."),
                NumberStyles.Any, CultureInfo.InvariantCulture, out double number))
            {
                return number;  // Başarılı parsing
            }
            return 0;  // Varsayılan değer
        }
        catch
        {
            return 0;  // Hata durumunda varsayılan
        }
    }

    //Sayının karesini alma
    private void CalculateSquare()
    {
        try
        {
            double currentValue = GetCurrentNumber();
            double result = currentValue * currentValue;
            SciDisplayEntry.Text = FormatNumber(result);
            currentExpression = result.ToString(CultureInfo.InvariantCulture);
        }
        catch (Exception ex)
        {
            DisplayError("Kare hesaplama hatası!");
        }
    }

    // Sayının karekökünü alma
    private void CalculateSquareRoot()
    {
        try
        {
            double currentValue = GetCurrentNumber();
            if (currentValue < 0)
                throw new InvalidOperationException("Negatif sayının karekökü alınamaz!");

            double result = Math.Sqrt(currentValue);
            SciDisplayEntry.Text = FormatNumber(result);
            currentExpression = result.ToString(CultureInfo.InvariantCulture);
        }
        catch (InvalidOperationException ex)
        {
            DisplayError(ex.Message);  // Özel hata mesajı
        }
        catch (Exception ex)
        {
            DisplayError("Karekök hesaplama hatası!");
        }
    }

    // ÜS İŞLEMİ HAZIRLIK - İlk operandı kaydetme
    private void PrepareForPowerOperation()
    {
        try
        {
            firstOperand = GetCurrentNumber();
            currentOperator = "^";
            waitingForSecondOperand = true;  // İkinci operand bekleniyor
            currentExpression = "";
            SciOperationLabel.Text = $"{FormatNumber(firstOperand)} ^";  // İşlem gösterimi
            SciDisplayEntry.Text = "0";  // İkinci operand için hazır
        }
        catch (Exception ex)
        {
            DisplayError("Üs işlemi hazırlama hatası!");
        }
    }

    //  x^y işlemi
    private void CalculatePower()
    {
        try
        {
            double secondOperand = GetCurrentNumber();
            double result = Math.Pow(firstOperand, secondOperand);  // Üs alma
            SciDisplayEntry.Text = FormatNumber(result);
            currentExpression = result.ToString(CultureInfo.InvariantCulture);
            SciOperationLabel.Text = "";
            waitingForSecondOperand = false;  // Bekleme durumu sona erdi
            currentOperator = "";
        }
        catch (Exception ex)
        {
            DisplayError("Üs hesaplama hatası!");
        }
    }

    // n. DERECEDEN KÖK - Genel kök hesaplama
    private void CalculateNthRoot()
    {
        try
        {
            double currentValue = GetCurrentNumber();
            if (currentValue < 0)
                throw new InvalidOperationException("Negatif sayının n. dereceden kökü alınamaz!");

            // Basit karekök uygulaması
            double result = Math.Sqrt(currentValue);
            SciDisplayEntry.Text = FormatNumber(result);
            currentExpression = result.ToString(CultureInfo.InvariantCulture);
        }
        catch (InvalidOperationException ex)
        {
            DisplayError(ex.Message);
        }
        catch (Exception ex)
        {
            DisplayError("n. dereceden kök hesaplama hatası!");
        }
    }

    // TERS HESAPLAMA - 1/x işlemi
    private void CalculateInverse()
    {
        try
        {
            double currentValue = GetCurrentNumber();
            if (currentValue == 0)
                throw new DivideByZeroException("Sıfırın tersi alınamaz!");

            double result = 1 / currentValue;
            SciDisplayEntry.Text = FormatNumber(result);
            currentExpression = result.ToString(CultureInfo.InvariantCulture);
        }
        catch (DivideByZeroException ex)
        {
            DisplayError(ex.Message);  // Matematiksel hata
        }
        catch (Exception ex)
        {
            DisplayError("Ters hesaplama hatası!");
        }
    }

    // |x| 
    private void CalculateAbsolute()
    {
        try
        {
            double currentValue = GetCurrentNumber();
            double result = Math.Abs(currentValue);
            SciDisplayEntry.Text = FormatNumber(result);
            currentExpression = result.ToString(CultureInfo.InvariantCulture);
        }
        catch (Exception ex)
        {
            DisplayError("Mutlak değer hesaplama hatası!");
        }
    }

    //  e^x 
    private void CalculateExponential()
    {
        try
        {
            double currentValue = GetCurrentNumber();
            double result = Math.Exp(currentValue);
            SciDisplayEntry.Text = FormatNumber(result);
            currentExpression = result.ToString(CultureInfo.InvariantCulture);
        }
        catch (Exception ex)
        {
            DisplayError("Üstel fonksiyon hatası!");
        }
    }

    //  n!
    private void CalculateFactorial()
    {
        try
        {
            double currentValue = GetCurrentNumber();
            if (currentValue < 0 || currentValue != Math.Floor(currentValue))
                throw new InvalidOperationException("Faktoriyel yalnızca pozitif tam sayılar için tanımlıdır!");

            double result = 1;
            for (int i = 2; i <= currentValue; i++)
            {
                result *= i;  // Iteratif faktoriyel hesaplama
            }
            SciDisplayEntry.Text = FormatNumber(result);
            currentExpression = result.ToString(CultureInfo.InvariantCulture);
        }
        catch (InvalidOperationException ex)
        {
            DisplayError(ex.Message);
        }
        catch (Exception ex)
        {
            DisplayError("Faktoriyel hesaplama hatası!");
        }
    }

    //  10^x
    private void CalculatePower10()
    {
        try
        {
            double currentValue = GetCurrentNumber();
            double result = Math.Pow(10, currentValue);
            SciDisplayEntry.Text = FormatNumber(result);
            currentExpression = result.ToString(CultureInfo.InvariantCulture);
        }
        catch (Exception ex)
        {
            DisplayError("10 üzeri x hesaplama hatası!");
        }
    }

    // LOGARITMA - 10 tabanlı logaritma
    private void CalculateLogarithm()
    {
        try
        {
            double currentValue = GetCurrentNumber();
            if (currentValue <= 0)
                throw new InvalidOperationException("Logaritma yalnızca pozitif sayılar için tanımlıdır!");

            double result = Math.Log10(currentValue);
            SciDisplayEntry.Text = FormatNumber(result);
            currentExpression = result.ToString(CultureInfo.InvariantCulture);
        }
        catch (InvalidOperationException ex)
        {
            DisplayError(ex.Message);
        }
        catch (Exception ex)
        {
            DisplayError("Logaritma hesaplama hatası!");
        }
    }

    // DOĞAL LOGARITMA - e tabanlı logaritma
    private void CalculateNaturalLog()
    {
        try
        {
            double currentValue = GetCurrentNumber();
            if (currentValue <= 0)
                throw new InvalidOperationException("Doğal logaritma yalnızca pozitif sayılar için tanımlıdır!");

            double result = Math.Log(currentValue);
            SciDisplayEntry.Text = FormatNumber(result);
            currentExpression = result.ToString(CultureInfo.InvariantCulture);
        }
        catch (InvalidOperationException ex)
        {
            DisplayError(ex.Message);
        }
        catch (Exception ex)
        {
            DisplayError("Doğal logaritma hesaplama hatası!");
        }
    }

    // 2nd FONKSİYON MOD DEĞİŞTİRME - Buton işlevlerini değiştir
    private void ToggleSecondFunction()
    {
        isSecondFunction = !isSecondFunction;
        UpdateButtonLabels();  // Buton metinlerini güncelle
    }

    // DERECE/RADYAN MOD DEĞİŞTİRME - Açı birimi ayarı
    private void ToggleDegreeMode()
    {
        isDegreeMode = !isDegreeMode;
        UpdateDegreeButton();  // Buton metnini güncelle
    }

    // DERECE BUTON METNİ GÜNCELLE - DEG/RAD görünümü
    private void UpdateDegreeButton()
    {
        DegButton.Text = isDegreeMode ? "DEG" : "RAD";
    }

    // BUTON ETİKETLERİNİ GÜNCELLE - 2nd moda göre metin değişimi
    private void UpdateButtonLabels()
    {
        if (isSecondFunction)
        {
            // 2nd MOD ETİKETLERİ - İkincil işlevler
            SciSquareButton.Text = "√x";    // Karekök
            PowerButton.Text = "ʸ√x";       // n. derece kök
            LogButton.Text = "10ˣ";         // 10 üzeri x
            LnButton.Text = "eˣ";           // e üzeri x
        }
        else
        {
            // NORMAL MOD ETİKETLERİ - Birincil işlevler
            SciSquareButton.Text = "x²";    // Kare
            PowerButton.Text = "x^y";       // Üs alma
            LogButton.Text = "log";         // Logaritma
            LnButton.Text = "ln";           // Doğal logaritma
        }
    }

    // TRIGONOMETRİK FONKSİYONLAR MENÜSÜ 
    private async void ShowTrigFunctions()
    {
        string action = await DisplayActionSheet("Trigonometrik Fonksiyonlar", "İptal", null,
            "sin", "cos", "tan", "asin", "acos", "atan");

        if (!string.IsNullOrEmpty(action) && action != "İptal")
        {
            CalculateTrigFunction(action);  // Seçilen fonksiyonu hesapla
        }
    }

    // TRIGONOMETRİK FONKSİYON HESAPLAMA 
    private void CalculateTrigFunction(string function)
    {
        try
        {
            double angle = GetCurrentNumber();
            double result = 0;

            // DERECE MODUNDA RADYANA DÖNÜŞTÜR - Gerekliyse
            if (isDegreeMode && !function.StartsWith("a"))
            {
                angle = angle * Math.PI / 180;  // Derece -> Radyan
            }

            // FONKSİYON SEÇİMİ - 6 farklı trigonometrik fonksiyon
            switch (function)
            {
                case "sin":
                    result = Math.Sin(angle);
                    break;
                case "cos":
                    result = Math.Cos(angle);
                    break;
                case "tan":
                    result = Math.Tan(angle);
                    break;
                case "asin":  // Ters sinüs
                    result = Math.Asin(angle);
                    if (isDegreeMode) result = result * 180 / Math.PI;  // Radyan -> Derece
                    break;
                case "acos":  // Ters kosinüs
                    result = Math.Acos(angle);
                    if (isDegreeMode) result = result * 180 / Math.PI;
                    break;
                case "atan":  // Ters tanjant
                    result = Math.Atan(angle);
                    if (isDegreeMode) result = result * 180 / Math.PI;
                    break;
            }

            SciDisplayEntry.Text = FormatNumber(result);
            currentExpression = result.ToString(CultureInfo.InvariantCulture);
        }
        catch (Exception ex)
        {
            DisplayError($"{function} hesaplama hatası!");
        }
    }

    // BELLEK FONKSİYONLARI - MC, MR, M+, M-, MS, M↓

    private void MemoryClear()
    {
        memory = 0;
        memoryUsed = false;
        UpdateMemoryDisplay();
    }

    private void MemoryRecall()
    {
        SciDisplayEntry.Text = FormatNumber(memory);
        currentExpression = memory.ToString(CultureInfo.InvariantCulture);
    }

    private void MemoryAdd()
    {
        memory += GetCurrentNumber();
        memoryUsed = true;
        UpdateMemoryDisplay();
    }

    private void MemorySubtract()
    {
        memory -= GetCurrentNumber();
        memoryUsed = true;
        UpdateMemoryDisplay();
    }

    private void MemoryStore()
    {
        memory = GetCurrentNumber();
        memoryUsed = true;
        UpdateMemoryDisplay();
    }

    private void MemoryShow()
    {
        SciDisplayEntry.Text = FormatNumber(memory);
        currentExpression = memory.ToString(CultureInfo.InvariantCulture);
    }

    // BELLEK GÖSTERGESİ GÜNCELLE - M işareti görünümü
    private void UpdateMemoryDisplay()
    {
        SciMemoryLabel.Text = memoryUsed ? "M" : "";  // Bellek kullanılıyorsa "M" göster
    }

    // SAYI BİÇİMLENDİRME - Double değeri kullanıcı dostu formata dönüştür
    private string FormatNumber(double number)
    {
        if (double.IsInfinity(number) || double.IsNaN(number))
            return "Hata";  // Geçersiz sayı durumu

        string formatted = number.ToString("G15", CultureInfo.InvariantCulture);  // Bilimsel format
        return formatted.Replace('.', ',');  // Uluslararası -> Türkçe ondalık
    }

    // HATA GÖSTERİMİ - Kullanıcı dostu hata mesajı
    private void DisplayError(string message)
    {
        SciDisplayEntry.Text = "Hata";
        SciOperationLabel.Text = message;  // Detaylı hata mesajı
        currentExpression = "";
        MainThread.BeginInvokeOnMainThread(async () =>
        {
            await Task.Delay(2000);  // 2 saniye gösterim
            SciOperationLabel.Text = "";  // Mesajı temizle
        });
    }

    // TÜMÜNÜ TEMİZLE - Hesap makinesini sıfırla
    private void ClearAll()
    {
        currentExpression = "";
        SciDisplayEntry.Text = "0";
        SciOperationLabel.Text = "";
        waitingForSecondOperand = false;
        currentOperator = "";
    }

    // GERİ SİL - Son karakteri silme
    private void Backspace()
    {
        if (SciDisplayEntry.Text.Length > 1 && SciDisplayEntry.Text != "0" && SciDisplayEntry.Text != "Hata")
        {
            SciDisplayEntry.Text = SciDisplayEntry.Text.Substring(0, SciDisplayEntry.Text.Length - 1);
            currentExpression = currentExpression.Length > 1 ?
                currentExpression.Substring(0, currentExpression.Length - 1) : "";
        }
        else
        {
            SciDisplayEntry.Text = "0";
            currentExpression = "";
        }
    }

    // İŞARET DEĞİŞTİR - Pozitif/Negatif dönüşümü
    private void ToggleSign()
    {
        try
        {
            double currentValue = GetCurrentNumber();
            double result = -currentValue;  // İşaret değiştir
            SciDisplayEntry.Text = FormatNumber(result);
            currentExpression = result.ToString(CultureInfo.InvariantCulture);
        }
        catch (Exception ex)
        {
            DisplayError("İşaret değiştirme hatası!");
        }
    }
}