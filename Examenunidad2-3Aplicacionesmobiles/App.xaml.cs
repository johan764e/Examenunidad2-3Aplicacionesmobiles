namespace Examenunidad2_3Aplicacionesmobiles
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
        }

        protected override Window CreateWindow(IActivationState? activationState)
      => new Window(new Views.SaldoPage());
    }
}