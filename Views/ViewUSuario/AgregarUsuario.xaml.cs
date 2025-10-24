
using Horizon.Controller;
using Horizon.models;
using Org.BouncyCastle.Pqc.Crypto.NtruPrime;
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
    /// Lógica de interacción para AgregarUsuario.xaml
    /// </summary>
    public partial class AgregarUsuario : Window
    {
        public static Usuario usuarioEjecutar;
        public AgregarUsuario(Usuario usuario)
        {
            InitializeComponent();
            listaBox();
            usuarioEjecutar = usuario;
        }

       public void listaBox()
        {
            
            comboAgregar.Items.Add("Practicante");
            comboAgregar.Items.Add("Admin");
            comboAgregar.Items.Add("externo");
            comboAgregar.SelectedItem = "Practicante";
        }

        private void ComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {

        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            // boton
            string nombre = Nombre.Text;
            string user = Usuario.Text;
            string pass = Password.Text;
            string rol = comboAgregar.SelectedItem.ToString();
            ControllerUsuario controller = new ControllerUsuario();
            Boolean respuesta = controller.SetUsuario(nombre, user, pass, rol);
            if (respuesta) 
            {
                MessageBox.Show("El Usuario a sido registrado");
                if (usuarioEjecutar != null&& usuarioEjecutar.Rol =="Admin")
                {
                    AdminTareas adminTareas = new AdminTareas();
                    adminTareas.SetComponents(usuarioEjecutar);
                    adminTareas.Show();
                    this.Hide();

                }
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
