using Examenunidad2_3Aplicacionesmobiles.ViewModels;
 

namespace Examenunidad2_3Aplicacionesmobiles.Views;

public partial class SaldoPage : ContentPage
{
    public SaldoPage()
    {
        InitializeComponent();
        BindingContext = new SaldoDispViewModel();
    }
}


