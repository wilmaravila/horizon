using Horizon.Controller;
using Horizon.models;
using Horizon.Views.ViewProyecto;
using Horizon.Views.ViewsTarea;
using Horizon.Views.ViewTarea;
using Horizon.Views.ViewUSuario;
using System;
using System.Collections.Generic;
using System.Globalization;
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

namespace Horizon.Views
{
    /// <summary>
    /// Lógica de interacción para AdminTareas.xaml
    /// </summary>
     
    public partial class AdminTareas : Window
        
    {
        public static Usuario returnUsuario ;
        public AdminTareas()
        {
            InitializeComponent();

            
        }

        public void SetComponents(Usuario usuario)
        {
            InfoUsuario.Content = "Nombre del Usuario:" + " "+usuario.Nombre + "\n \n"+"Rol del Usuario:"+" "+usuario.Rol;
            List<Tarea> newlistado = new List<Tarea>();
             
            ControllerAction controllerAction = new ControllerAction();
            newlistado = controllerAction.GetLisSolicitada(usuario);

            returnUsuario = usuario;
            DataGridTabla.ItemsSource = newlistado;
            
        }

        //Usuario
        private void AgregarUsu(object sender, RoutedEventArgs e)
        {
            AgregarUsuario usu = new AgregarUsuario(returnUsuario);
            usu.Show();
            this.Hide();

        }
        private void EditarUsu(object sender, RoutedEventArgs e)
        {
            UpdateAdminUsuairo updateAdminUsuairo = new UpdateAdminUsuairo(returnUsuario);
            updateAdminUsuairo.Show();
            this.Hide();
        }
        public void EliminarUsu(object sender, RoutedEventArgs e)
        {
            ElimarUsuario el = new ElimarUsuario(returnUsuario);
            el.Show();
            this.Hide();
        }





        //proyecto
        private void AgregarProyect(object sender, RoutedEventArgs e)
        {
            AgregarProyecto agregarProyecto = new AgregarProyecto(returnUsuario);
            agregarProyecto.Show();
            this.Hide();

        }
        private void ActualizarProyect(object sender, RoutedEventArgs e)
        {
            ActualizarProyecto actualizarProyecto = new ActualizarProyecto(returnUsuario);
            actualizarProyecto.Show();
            this.Hide();
        }
        private void EliminarProyect(object sender, RoutedEventArgs e)
        {
            EliminarProyecto eliminarProyecto = new EliminarProyecto(returnUsuario);
            eliminarProyecto.Show();
            this.Hide();
        }
        //Tarea

        private void AgregarTareas(object sender, RoutedEventArgs e)
        {
            AsignacionTareas asignacionTareas = new AsignacionTareas(returnUsuario);
            asignacionTareas.Show();
            this.Hide();

        }
        private void ActualizarTareas(object sender, RoutedEventArgs e)
        {
            ActualizarTarea actualizarTarea = new ActualizarTarea(returnUsuario);
            actualizarTarea.Show();
            this.Hide();
        }
        public void EliminarTareas(object render, RoutedEventArgs e)
        {
            EliminarTarea eliminarTarea = new EliminarTarea(returnUsuario);
            eliminarTarea.Show();
            this.Hide();
        }
      

        private void AsingProyecto(object sender, RoutedEventArgs e)
        {
            ContextMenu menu = new ContextMenu();

            MenuItem option1 = new MenuItem { Header = "Agregar Proyecto" };
            option1.Click += AgregarProyect;
            MenuItem option2 = new MenuItem { Header = "Actualizar Proyecto" };
            option2.Click += ActualizarProyect;
            MenuItem option3 = new MenuItem { Header = "Eliminar Proyecto" };
            option3.Click += EliminarProyect;

            menu.Items.Add(option1);
            menu.Items.Add(option2);
            menu.Items.Add(option3);

            menu.PlacementTarget = (Button)sender;
            menu.IsOpen = true;

        }
        public void AsingTarea(object sender, RoutedEventArgs e)
        {
            ContextMenu menu = new ContextMenu();

            MenuItem option1 = new MenuItem { Header = "Agregar Tarea" };
            option1.Click += AgregarTareas;
            MenuItem option2 = new MenuItem { Header = "Actualizar Tarea" };
            option2.Click += ActualizarTareas;
            MenuItem option3 = new MenuItem { Header = "Eliminar Tarea" };
            option3.Click += EliminarTareas;

            menu.Items.Add(option1);
            menu.Items.Add(option2);
            menu.Items.Add(option3);

            menu.PlacementTarget = (Button)sender;
            menu.IsOpen = true;
        }

        private void AsingUsu(object sender, RoutedEventArgs e)
        {
            ContextMenu menu = new ContextMenu();

            MenuItem option1 = new MenuItem{Header="Agregar Usuario"};
            option1.Click += AgregarUsu ;
            MenuItem option2 = new MenuItem { Header = "Actualizar Usuario" };
            option2.Click += EditarUsu;
            MenuItem option3 = new MenuItem { Header = " Eliminar Usuario" };
            option3.Click += EliminarUsu;
            menu.Items.Add(option1);
            menu.Items.Add(option2);
            menu.Items.Add(option3);

            menu.PlacementTarget = (Button)sender;
            menu.IsOpen = true;
        }
    }
}
