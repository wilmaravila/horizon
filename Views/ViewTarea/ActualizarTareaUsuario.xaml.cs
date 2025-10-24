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
    /// Lógica de interacción para ActualizarTareaUsuario.xaml
    /// </summary>
    public partial class ActualizarTareaUsuario : Window
    {
        private static Usuario usuarioEligir;
        public ActualizarTareaUsuario(Usuario usuario)
        {
            InitializeComponent();
            usuarioEligir = usuario;
            Components();
        }
        public void Components()
        {
            comboEstado.Items.Add("En Proceso");
            comboEstado.Items.Add("Completo");
            comboEstado.Items.Add("Pendiente");
            ControllerAction controllerAction = new ControllerAction();
            List<Tarea> lista = new List<Tarea>();
            lista =controllerAction.GetLisSolicitada(usuarioEligir);
            Nombre_tarea.ItemsSource = lista;
            Nombre_tarea.SelectedItem = lista[0];
        }

        private void Nombre_tarea_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            int tarea = (Int32)Nombre_tarea.SelectedValue;
            ControllerTarea controllerTarea = new ControllerTarea();
            Tarea tarea1 = new Tarea();
            tarea1 = controllerTarea.GetTarea(tarea);
            Descripcion_tarea.Text = tarea1.DesTarea;
            comboImportacia.Text = tarea1.ImpTarea;
            comboEstado.SelectedItem = tarea1.Estado;
             
            FechaInicial.Text = tarea1.FechaInicio.ToString();
            FechaFinal.Text = tarea1.FechaFinal.ToString();
            seleccionUsuario.Text = tarea1.Usuario.Nombre;
            seleccionProyecto.Text = tarea1.Proyecto.NombreProyecto;
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            int tarea = (Int32)Nombre_tarea.SelectedValue;
           string estado =(string) comboEstado.SelectedValue;
            ControllerTarea controllerTarea = new ControllerTarea();
           Boolean resultado= controllerTarea.UpdateTareaUsuario(tarea, estado);
            if (resultado)
            {
                MessageBox.Show("El estado a sido actualizado de la tarea");
                TareasUsuarios tareasUsuarios = new TareasUsuarios();
                tareasUsuarios.SetComponents(usuarioEligir);
                tareasUsuarios.Show();
                this.Hide();
            }
        }

        private void Regresar(object sender, RoutedEventArgs e)
        {
            TareasUsuarios tareasUsuarios = new TareasUsuarios();
            tareasUsuarios.SetComponents(usuarioEligir);
            tareasUsuarios.Show();
            this.Hide();
        }
    }
}
