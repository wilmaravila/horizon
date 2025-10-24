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

namespace Horizon.Views.ViewTarea
{
    /// <summary>
    /// Lógica de interacción para ActualizarTarea.xaml
    /// </summary>
    public partial class ActualizarTarea : Window
    {
        private static Usuario usuarioEjecutar;
        public ActualizarTarea(Usuario usuario)
        {
            InitializeComponent();
            usuarioEjecutar = usuario;
            Components();
           
        }
        private void Regresar(object sender, RoutedEventArgs e)
        {
            AdminTareas adminTareas = new AdminTareas();
            adminTareas.SetComponents(usuarioEjecutar);
            adminTareas.Show();
            this.Hide();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            int tarea = (Int32)Nombre_tarea.SelectedValue;
            string descripcion = Descripcion_tarea.Text;
            string comboI =(string) comboImportacia.SelectedValue;
            string comboE = (string)comboEstado.SelectedValue;
            DateTime fInicial = (DateTime)FechaInicial.SelectedDate;
            DateTime fFinal = (DateTime)FechaFinal.SelectedDate;
            int usuario = (int)seleccionUsuario.SelectedValue;
            int proyecto = (int)seleccionProyecto.SelectedValue;
            ControllerTarea controllerTarea = new ControllerTarea();
            Boolean respuesta =controllerTarea.UpdateTarea(tarea, descripcion, comboI, comboE, fInicial, fFinal, usuario, proyecto);
            if (respuesta)
            {
                MessageBox.Show("La tarea a sido actualizado");
                AdminTareas adminTareas = new AdminTareas();
                adminTareas.SetComponents(usuarioEjecutar);
                adminTareas.Show();
                this.Hide();
            }
        }

        public void Components()
        {
            ControllerAction controllerAction = new ControllerAction();
            List<Tarea> tareas = new List<Tarea>();
            tareas = controllerAction.GetLisSolicitada(usuarioEjecutar);
            Nombre_tarea.ItemsSource = tareas;
            Nombre_tarea.SelectedItem = tareas[0];
            comboEstado.Items.Add("En Proceso");
            comboEstado.Items.Add("Completo");
            comboEstado.Items.Add("Pendiente");
            
            //combo box importancia
            comboImportacia.Items.Add("Alta");
            comboImportacia.Items.Add("Media");
            comboImportacia.Items.Add("Baja");


            ControllerUsuario controllerUsuario = new ControllerUsuario();
            List<Usuario> usuarios = controllerUsuario.GetUsuarios();
            seleccionUsuario.ItemsSource = usuarios;


            //seleccionProyecto


            ControllerProyecto controllerProyecto = new ControllerProyecto();
            List<Proyecto> proyectos = new List<Proyecto>();
            proyectos = controllerProyecto.GetProyectos();
            seleccionProyecto.ItemsSource = proyectos;
            Nombre_tarea_SelectionChanged(this, null);
        }
        private void Nombre_tarea_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            int tarea = (Int32)Nombre_tarea.SelectedValue;
            ControllerTarea controllerTarea = new ControllerTarea();
            Tarea tarea1 = new Tarea();
            tarea1 =controllerTarea.GetTarea(tarea);
            Descripcion_tarea.Text = tarea1.DesTarea;
            comboImportacia.SelectedItem = tarea1.ImpTarea;
            comboEstado.SelectedItem = tarea1.Estado;
            FechaInicial.SelectedDate = tarea1.FechaInicio;
            FechaFinal.SelectedDate = tarea1.FechaFinal;

           
           seleccionUsuario.SelectedItem = seleccionUsuario.Items.OfType<Usuario>().FirstOrDefault(u => u.Id == tarea1.Usuario.Id);
           seleccionProyecto.SelectedItem = seleccionProyecto.Items.OfType<Proyecto>().FirstOrDefault(p => p.IdProyecto == tarea1.Proyecto.IdProyecto);
        }
    }

    

        

        
}

