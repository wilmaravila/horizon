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

namespace Horizon.Views
{
    /// <summary>
    /// Lógica de interacción para Login.xaml
    /// </summary>
    public partial class Login : Window
    {
        public Login()
        {
            InitializeComponent();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            string user = usuario.Text;
            
            string pass = passwordBoxs.Password;
            ControllerAction action = new ControllerAction();
            Usuario usu = new Usuario();
            usu = action.GetComparation(user, pass);
            if (usu != null)
            {
                if (usu.Rol == "Admin")
                {
                    AdminTareas At = new AdminTareas();
                    At.SetComponents(usu);
                    
                    At.Show();
                    this.Hide();

                }
                else
                {
                    TareasUsuarios usuario = new TareasUsuarios();
                    usuario.SetComponents(usu);
                    
                    usuario.Show();
                    this.Hide();
                }

            }
            else
            {
                MessageBox.Show("El usuario o contraseña son incorrectos");
            }
            
        }
    }
}
