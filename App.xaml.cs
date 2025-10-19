namespace MauiCalculator;


public partial class App : Application
{
    public App()
    {
       // <!-- XAML bileşenlerini başlatır -->
        InitializeComponent();
        
        // - App.xaml'deki kaynakları ve stilleri yükler
      
       
        MainPage = new MainPage();
      
        // - Standart ve Bilimsel mod geçişlerini sağlayan ana sayfa
       
    }

    
}

