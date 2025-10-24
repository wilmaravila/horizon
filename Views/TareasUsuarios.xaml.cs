using Horizon.Controller;
using Horizon.models;
using Horizon.Views.ViewProyecto;
using Horizon.Views.ViewTarea;
using Horizon.Views.ViewUSuario;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Forms;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using Button = System.Windows.Controls.Button;
using ContextMenu = System.Windows.Controls.ContextMenu;
using MenuItem = System.Windows.Controls.MenuItem;


namespace Horizon.Views
{
    /// <summary>
    /// Lógica de interacción para TareasUsuarios.xaml
    /// </summary>
    public partial class TareasUsuarios : Window
    {
        List<Tarea> newlistado;
        private static Usuario usuarioEjecutar;
        public TareasUsuarios()
        {
            InitializeComponent();
            
        }

        public void SetComponents(Usuario usuario)
        {
            InfoUsuario.Content = usuario.Nombre + "\n" + usuario.Rol;
             newlistado = new List<Tarea>();

            ControllerAction controllerAction = new ControllerAction();
            newlistado = controllerAction.GetLisSolicitada(usuario);

            usuarioEjecutar = usuario;
            
            

            DataGridTabla.ItemsSource = newlistado;

            

            
          

        }
        public void ActualizarUsuario(object sender, RoutedEventArgs e)
        {
            UpdateUsuario updateUsuario = new UpdateUsuario(usuarioEjecutar);
            updateUsuario.Show();
            this.Hide();
        }
        public void ActualizarTarea(object sender, RoutedEventArgs e)
        {
            ActualizarTareaUsuario actualizarTareaUsuario = new ActualizarTareaUsuario(usuarioEjecutar);
            actualizarTareaUsuario.Show();
            this.Hide();
        }


        private void Button_Click(object sender, RoutedEventArgs e)
        {
            ContextMenu menu = new ContextMenu();

            MenuItem option1 = new MenuItem { Header = "Actualizar Usuario" };
            option1.Click += ActualizarUsuario;
            MenuItem option2 = new MenuItem { Header = "Actualizar Tarea" };
            option2.Click += ActualizarTarea;
            

            menu.Items.Add(option1);
            menu.Items.Add(option2);
            

            menu.PlacementTarget = (Button)sender;
            menu.IsOpen = true;

        }
    }
}
