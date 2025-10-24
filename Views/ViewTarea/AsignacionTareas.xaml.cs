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

namespace Horizon.Views.ViewsTarea
{
    /// <summary>
    /// Lógica de interacción para AsignacionTareas.xaml
    /// </summary>
    public partial class AsignacionTareas : Window
    {
        private static Usuario usuarioEjecutar;
        public AsignacionTareas(Usuario usuario)
        {
            InitializeComponent();
            GetInformacionComboBox();
            usuarioEjecutar = usuario;

        }

        public void GetInformacionComboBox()
        {
            comboEstado.Items.Add("Proceso");
            comboEstado.Items.Add("Completo");
            comboEstado.Items.Add("Pendiente");
            comboEstado.SelectedItem = "Pendiente";
            //combo box importancia
            comboImportacia.Items.Add("Alta");
            comboImportacia.Items.Add("Media");
            comboImportacia.Items.Add("Baja");
            comboImportacia.SelectedItem = "Alta";
            //Combo box usuarios
            ControllerUsuario CTUsu = new ControllerUsuario();
            List<Usuario> usus = new List<Usuario>();
            usus = CTUsu.GetUsuarios();

            seleccionUsuario.ItemsSource = usus;
            seleccionUsuario.SelectedItem = usus[0];

            
            //seleccionProyecto
            ControllerProyecto CTP = new ControllerProyecto();
            List<Proyecto> proyectos = new List<Proyecto>();
            proyectos = CTP.GetProyectos();
            seleccionProyecto.ItemsSource = proyectos;
            seleccionProyecto.SelectedItem = proyectos[0];
            
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            string nombreTarea = Nombre_tarea.Text;
            string descripcionTarea = Descripcion_tarea.Text;
            string comboBoxImportancia = (string)comboImportacia.SelectedItem;
            string comboBoxEstado = (string)comboEstado.SelectedItem;
            DateTime fechaInicial = (DateTime)FechaInicial.SelectedDate;
            DateTime fechaFinal = (DateTime)FechaFinal.SelectedDate;
            int comboBoxUsuario = (Int32)seleccionUsuario.SelectedValue;
            int comboBoxProyecto = (Int32)seleccionProyecto.SelectedValue;

            Console.Write(nombreTarea);
            Console.Write(descripcionTarea);
            Console.Write(comboBoxImportancia);
            Console.Write(comboBoxEstado);
            Console.Write(fechaInicial);
                
            Console.Write(fechaFinal);
            Console.Write(comboBoxUsuario);
            Console.Write(comboBoxProyecto);
            ControllerTarea controllerTarea = new ControllerTarea();
            Boolean resultado =controllerTarea.SetTarea(nombreTarea, descripcionTarea,comboBoxImportancia,comboBoxEstado,fechaInicial,fechaFinal,comboBoxUsuario,comboBoxProyecto);
            if(resultado)
            {
                MessageBox.Show("La tarea a sido asignada correctamente");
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
