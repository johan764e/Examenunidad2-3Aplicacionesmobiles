using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using Examenunidad2_3Aplicacionesmobiles.Models;

namespace Examenunidad2_3Aplicacionesmobiles.ViewModels
{
    internal class SaldoDispViewModel : INotifyPropertyChanged
    {
    
        public event PropertyChangedEventHandler? PropertyChanged;
        void OnPropertyChanged([CallerMemberName] string? n = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(n));

        string _IngresoMens = "", _GastosFig = "", _GastosVar = "", _rend = "", _nivel = "", _msg = "";
        public string IngresoMens { get => _IngresoMens; set { _IngresoMens = value; OnPropertyChanged(); } }
        public string GastosFig { get => _GastosFig; set { _GastosFig = value; OnPropertyChanged(); } }
        public string GastosVar { get => _GastosVar; set { _GastosVar = value; OnPropertyChanged(); } }
        public string Rendimiento { get => _rend; set { _rend = value; OnPropertyChanged(); } }
        public string Nivel { get => _nivel; set { _nivel = value; OnPropertyChanged(); } }
        public string Mensaje { get => _msg; set { _msg = value; OnPropertyChanged(); } }

        public ICommand CalcularCommand { get; }
        public SaldoDispViewModel() => CalcularCommand = new Command(Calcular);

        void Calcular()
        {
            Rendimiento = Nivel = Mensaje = "";

            if (!double.TryParse(IngresoMens, out double ingreso) || !double.TryParse(GastosFig, out double gastosFig) || !double.TryParse(GastosVar, out double gastosVar))
            {
                Mensaje = "Escribe números válidos.";
                return;
            }
            if (ingreso <= 0 || gastosFig <= 0 || gastosVar <= 0)
            {
                Mensaje = "Los datos deben ser mayores que cero.";
                return;
            }

            double r = new SaldoDisp { IngresoMens = ingreso, GastosFig = gastosFig, GastosVar = gastosVar }.Rendimiento();
            Rendimiento = "Rendimiento: " + r.ToString("F2") + " ";
            Nivel = "Nivel: " + (r < 0 ? "Deficiente" : r < 10 ? "Ajustado" : r < 20 ? "Estable" : "Holgado");
        }
    }
}

