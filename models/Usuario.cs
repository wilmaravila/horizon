using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Horizon.models
{
    public class Usuario
    {
        public int Id {  get; set; }
        public string Nombre { get; set; }
        public string User {  get; set; }
        public string Password { get; set; }
        public string Rol {  get; set; }


        public Usuario() { }
        public Usuario(int id, string nombre,string user ,string password, string rol)
        {
            this.Id = id;
            this.Nombre = nombre;
            this.User = user;
            this.Password = password;
            this.Rol = rol;
        }
        public Usuario( string nombre, string user, string password, string rol)
        {
            this.Nombre = nombre;
            this.User = user;
            this.Password = password;
            this.Rol = rol;
        }
        public Usuario(int id,string nombre, string rol)
        {
            this.Id = id;
            this.Nombre = nombre;
            this.Rol= rol;
        }

    }
}
