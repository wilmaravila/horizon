using Horizon.models.Controller;
using Horizon.models;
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
    /// Lógica de interacción para ActualizarProyecto.xaml
    /// </summary>
    public partial class ActualizarProyecto : Window
    {
        private static Usuario usuarioEjecutar;
        public ActualizarProyecto( Usuario usuario)
        {
            InitializeComponent();
            Componest();
            usuarioEjecutar = usuario;
        }
        public void Componest()
        {
            List<Proyecto> proyectos = new List<Proyecto>();
            ControllerProyecto controllerProyecto = new ControllerProyecto();

            proyectos = controllerProyecto.GetProyectos();
            NombreProyecto.ItemsSource = proyectos;
            NombreProyecto.SelectedValue = proyectos[0];

        }

        private void NombreProyecto_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            int respuesta =(Int32)NombreProyecto.SelectedValue;
            ControllerProyecto controllerProyecto = new ControllerProyecto();
            Proyecto proyecto = controllerProyecto.GetProyecto(respuesta);
            DescripcionProyecto.Text = proyecto.DesProyecto;

        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            string descripcion = DescripcionProyecto.Text;
            int id = (Int32)NombreProyecto.SelectedValue;

            ControllerProyecto controllerProyecto = new ControllerProyecto();
            Boolean respuesta =controllerProyecto.UpdateProyecto(id, descripcion);
            if (respuesta)
            {
                MessageBox.Show("El proyecto a sido actualizado");
                AdminTareas adminTareas = new AdminTareas();
                adminTareas.SetComponents(usuarioEjecutar);
                adminTareas.Show();
                this.Hide();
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
