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


namespace Horizon.Views.ViewUSuario
{
    /// <summary>
    /// Lógica de interacción para ElimarUsuario.xaml
    /// </summary>
    public partial class ElimarUsuario : Window
    {
        private static Usuario usuarioEjecutar;
        public ElimarUsuario(Usuario usuario)
        {
            InitializeComponent();
            DatosUsuarios();
            usuarioEjecutar= usuario;
        }

        public void DatosUsuarios()
        {
            ControllerUsuario CTUsu = new ControllerUsuario();
            List<Usuario> usus = new List<Usuario>();
            usus = CTUsu.GetUsuarios();

           ComboElimar.ItemsSource = usus;
            ComboElimar.SelectedItem = usus[0];
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            int info = (Int32)ComboElimar.SelectedValue;
            ControllerUsuario CTUsu = new ControllerUsuario();
            Boolean respuesta =CTUsu.DelateUsuario(info);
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
