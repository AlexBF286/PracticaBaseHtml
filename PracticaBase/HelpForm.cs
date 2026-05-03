using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using PracticaEvaluable2;
using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.WinForms;
using System.Web;

namespace PracticaBase
{
    public partial class HelpForm : Form

    {
        public HelpForm()
        {
            InitializeComponent();

        }


        private async void HelpForm_Load_1(object sender, EventArgs e)
        {
            string manualPath = Path.Combine(Application.StartupPath, "documentacion.html");
           
           // string manualPath2 = new Uri(manualPath).AbsoluteUri;

            Webview.Source = new Uri(manualPath);
            
            //Acá estoy haciendo la conversión. 
            //La línea string manualPath = Path.Combine(Application.StartupPath, "documentacion.html"); construye la ruta completa
            //del archivo Documentacion.html, ubicándolo en el mismo directorio donde se ejecuta la aplicación
            //(Application.StartupPath). Luego, new Uri(manualPath) entiendo que convierte esa ruta en un objeto Uri,
            //que es el formato que necesito para el HTML.
            //El WebView.Source = new Uri(manualPath); es la propiedad y lo que hace es asignar Uri al webView,
            //porque esto me va a mostrar el contenido del archivo HTML dentro de la aplicación en lugar de abrirlo en un navegador externo.
            MessageBox.Show("Cargando: " + manualPath);



            if (File.Exists(manualPath)) // si existe el archivo o la ruta indicada me lo enseña.
            {

                Webview.Source = new Uri(manualPath);
            }
            else
            {

                MessageBox.Show("Error File Not Found");
            }
        }
    }
}



