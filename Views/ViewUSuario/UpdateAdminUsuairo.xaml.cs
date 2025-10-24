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
    /// Lógica de interacción para UpdateAdminUsuairo.xaml
    /// </summary>
    public partial class UpdateAdminUsuairo : Window
    {
        private static Usuario usuarioEjecutar;
        public UpdateAdminUsuairo(Usuario usuario)
        {
            InitializeComponent();
            usuarioEjecutar = usuario;
            Componentes();
        }
        public void Componentes()
        {
            List<Usuario> usuarios = new List<Usuario>();
            ControllerUsuario controllerUsuario = new ControllerUsuario();
            usuarios =controllerUsuario.GetUsuarios();


            
            NombreCombo.ItemsSource = usuarios;
            NombreCombo.SelectedItem = usuarios[0];
            List<string> roles = new List<string> { "Admin", "Practicante", "Interno", "Externo" };
            comboAgregar.Items.Clear();
            comboAgregar.ItemsSource = roles;
            string respuesta =(string)comboAgregar.SelectedValue;
            Console.Write(respuesta);


        }

        private void Nombre_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            int id =(Int32)NombreCombo.SelectedValue;
            ControllerUsuario controllerUsuario = new ControllerUsuario();
            Usuario usuarioinfo = new Usuario();
            usuarioinfo =controllerUsuario.GetUsuario(id);
            usuario.Text = usuarioinfo.User;
            Password.Text = usuarioinfo.Password;
            comboAgregar.SelectedItem = usuarioinfo.Rol;


        }

        private void Regresar(object sender, RoutedEventArgs e)
        {
            AdminTareas adminTareas = new AdminTareas();
            adminTareas.SetComponents(usuarioEjecutar);
            adminTareas.Show();
            this.Hide();
        }

        private void ActualizarUsuarioAdmin(object sender, RoutedEventArgs e)
        {
            int id = (Int32)NombreCombo.SelectedValue;
            ControllerUsuario controllerUsuario = new ControllerUsuario();
            string user = usuario.Text;
            string password = Password.Text;
            string rol = comboAgregar.Text;
            Boolean respuesta = controllerUsuario.UpdateUsuarioAdmin(id, user, password, rol);
            if (respuesta)
            {
                MessageBox.Show("El usuario a sido actualizado");
                AdminTareas adminTareas = new AdminTareas();
                adminTareas.SetComponents(usuarioEjecutar);
                adminTareas.Show();
                this.Hide();
            }
        }
    }
}
