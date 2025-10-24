using Horizon.models;
using Horizon.models.DBconect;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Horizon.Controller
{
    public class ControllerUsuario
    {


        public Boolean SetUsuario(string nombre,string usuario,string password,string rol) 
        {
            
            Usuario usu = new Usuario(nombre,usuario,password,rol);

            DBUsuario DBUsu = new DBUsuario();
           Boolean respuesta = DBUsu.SetUsuarios(usu);
            if (respuesta)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        public Usuario GetUsuario(int id) 
        { 
            DBUsuario dBUsuario = new DBUsuario();
            Usuario usuario = new Usuario();
            usuario =dBUsuario.GetUsuarioCompleto(id);
            return usuario;


        }
        public List<Usuario> GetUsuarios() 
        {
            List<Usuario> usuarios = new List<Usuario>();
            DBUsuario dBUsuario = new DBUsuario();
            usuarios = dBUsuario.GetListUsuarios();
            return usuarios;
        }
        public Boolean DelateUsuario(int id) 
        {
            DBUsuario DBUsu = new DBUsuario();
            Boolean respuesta=DBUsu.DeleteUsuarios(id);

            return respuesta;
        }
        public Boolean UpdateUsuarios(string password,int id)
        {
            Usuario usuario = new Usuario();
            DBUsuario dBUsuario = new DBUsuario();
            usuario.Id = id;
            usuario.Password = password;
            if (password != null) 
            {
                Boolean respuesta =dBUsuario.UpdateUsuario(usuario);
                if (respuesta)
                {
                    return true;
                }
                
            }
            return false;

        }
        public Boolean UpdateUsuarioAdmin(int id,string user,string password,string rol)
        {
            Usuario usuario = new Usuario();
            DBUsuario dBUsuario = new DBUsuario();
            usuario.Id = id;
            usuario.Password = password;
            usuario.User = user;
            usuario.Rol = rol;
            if (password != null)
            {
                Boolean respuesta = dBUsuario.UpdateUsuario(usuario);
                if (respuesta)
                {
                    return true;
                }

            }
            return false;
        }
    }
}
