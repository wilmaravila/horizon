using Horizon.models;
using Horizon.models.Controller;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace Horizon.Views.ViewProyecto
{
    /// <summary>
    /// Lógica de interacción para AgregarProyecto.xaml
    /// </summary>
    public partial class AgregarProyecto : Window
    {
        private static Usuario usuarioEjecutar;
        public AgregarProyecto(Usuario usuario)
        {
            InitializeComponent();
            usuarioEjecutar = usuario;
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            if (NombreProyecto != null && DescripcionProyecto  != null)
            {
                string nombreProyecto = NombreProyecto.Text;
                string descripcionProyecto = DescripcionProyecto.Text;
                ControllerProyecto controllerProyecto = new ControllerProyecto();
                Boolean resultado =controllerProyecto.SetProyecto(nombreProyecto, descripcionProyecto);
                if (resultado) 
                {
                    MessageBox.Show("El Proyecto fue registrado");
                    AdminTareas adminTareas = new AdminTareas();
                    adminTareas.SetComponents(usuarioEjecutar);
                    adminTareas.Show();
                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Hubo un error al ingresar al proyecto");
                }
            }
            else
            {
                MessageBox.Show("Por favor ingrese todos los datos");
            }
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            AdminTareas adminTareas = new AdminTareas();
            adminTareas.SetComponents(usuarioEjecutar);
            adminTareas.Show();
            this.Hide();
        }
    }
}
