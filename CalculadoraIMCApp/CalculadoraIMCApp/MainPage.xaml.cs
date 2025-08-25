using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xamarin.Forms;

namespace CalculadoraIMCApp
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
        }

        private void OnCalcularClicked(object sender, EventArgs e)
        {
            if (double.TryParse(PesoEntry.Text, out double peso) &&
                double.TryParse(AlturaEntry.Text, out double altura) &&
                altura > 0)
            {
                double imc = peso / (altura * altura);
                string clasificacion = ClasificarIMC(imc);
                ResultadoLabel.Text = $"Tu IMC es {imc:F2} ({clasificacion})";
            }
            else
            {
                ResultadoLabel.Text = "Por favor, ingresa valores válidos.";
            }
        }

        private string ClasificarIMC(double imc)
        {
            if (imc < 18.5) return "Bajo peso";
            else if (imc < 24.9) return "Normal";
            else if (imc < 29.9) return "Sobrepeso";
            else return "Obesidad";
        }

    }
}
