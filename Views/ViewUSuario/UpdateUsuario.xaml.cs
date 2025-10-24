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
    /// Lógica de interacción para UpdateUsuario.xaml
    /// </summary>
    public partial class UpdateUsuario : Window
    {
        private static Usuario usuarioEjecutar;
        public UpdateUsuario(Usuario usuario)
        {
            InitializeComponent();
            usuarioEjecutar = usuario;
            Components();
        }
        public void Components()
        {
            ControllerUsuario controllerUsuario = new ControllerUsuario();
            Usuario usuario = new Usuario();
            usuario = controllerUsuario.GetUsuario(usuarioEjecutar.Id);
            if (usuario != null) 
            {
                comboAgregar.Text = usuario.Rol;
                usuarioName.Text = usuario.User;
                Password.Text = usuario.Password;
                NombreCombo.Text = usuario.Nombre;
            }

        }

        private void ActualizarInfo(object sender, RoutedEventArgs e)
        {
            ControllerUsuario controllerUsuario = new ControllerUsuario();

            string passwordEligido = Password.Text;
            Boolean respuesta =controllerUsuario.UpdateUsuarios(passwordEligido,usuarioEjecutar.Id);
            if (respuesta)
            {
                MessageBox.Show("Se a realizado el cambio de clave correctamente");
                TareasUsuarios tareasUsuarios = new TareasUsuarios();
                tareasUsuarios.SetComponents(usuarioEjecutar);
                tareasUsuarios.Show();
                this.Hide();

            }
        }

        private void Regresar(object sender, RoutedEventArgs e)
        {
            TareasUsuarios tareasUsuarios = new TareasUsuarios();
            tareasUsuarios.SetComponents(usuarioEjecutar);
            tareasUsuarios.Show();
            this.Hide();
        }
    }
}
