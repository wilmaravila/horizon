using Horizon.Controller;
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

namespace Horizon.Views.ViewTarea
{
    /// <summary>
    /// Lógica de interacción para EliminarTarea.xaml
    /// </summary>
    public partial class EliminarTarea : Window
    {
        private static Usuario usuarioEjecutar;
        public EliminarTarea(Usuario usuario)
        {
            InitializeComponent();
            usuarioEjecutar = usuario;
            info();
        } 

        public void info()
        {
            
            ControllerTarea controllerTarea = new ControllerTarea();
            List<Tarea> tareas = new List<Tarea>();
            tareas = controllerTarea.GetTareas();
            ComboElimar.ItemsSource = tareas;
            ComboElimar.SelectedItem = tareas[0];
        }
        private void Button_Click(object sender, RoutedEventArgs e)
        {
            int info = (Int32)ComboElimar.SelectedValue;
            ControllerTarea CTUsu = new ControllerTarea();
            Boolean respuesta = CTUsu.DelateTarea(info);
            if (respuesta)
            {
                MessageBox.Show("El Usuario seleccionado fue eliminado correctamente");
                AdminTareas adminTareas = new AdminTareas();
                adminTareas.SetComponents(usuarioEjecutar);
                adminTareas.Show();
                this.Hide();
            }
        }
        private void Regresar(object sender, RoutedEventArgs e) 
        {
            AdminTareas adminTareas = new AdminTareas();
            adminTareas.SetComponents(usuarioEjecutar);
            adminTareas.Show();
            this.Hide();
        }
    }
}
