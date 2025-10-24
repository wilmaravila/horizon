using Horizon.Controller;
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
    /// Lógica de interacción para EliminarProyecto.xaml
    /// </summary>
    public partial class EliminarProyecto : Window
    {
        private static Usuario usuarioEjecutar;
        public EliminarProyecto( Usuario usuario)
        {
            InitializeComponent();
            usuarioEjecutar = usuario;
            Informacion();
        }


        public void Informacion() 
        {
            List<Proyecto> proyectos = new List<Proyecto>();
            ControllerProyecto controllerProyecto = new ControllerProyecto();

            proyectos = controllerProyecto.GetProyectos();
            ListaProyectos.ItemsSource = proyectos;
            ListaProyectos.SelectedItem = proyectos[0];
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            AdminTareas adminTareas = new AdminTareas();
            adminTareas.SetComponents(usuarioEjecutar);
            adminTareas.Show();
            this.Hide();
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            int info = (Int32)ListaProyectos.SelectedValue;
            ControllerProyecto CTUsu = new ControllerProyecto();
            Boolean respuesta = CTUsu.DelateProyecto(info);
            if (respuesta)
            {
                MessageBox.Show("El Usuario seleccionado fue eliminado correctamente");
                AdminTareas adminTareas = new AdminTareas();
                adminTareas.SetComponents(usuarioEjecutar);
                adminTareas.Show();
                this.Hide();
            }
        }
    }
}
