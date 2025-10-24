using Horizon.models;
using Horizon.models.DBconect;
using Horizon.Views;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Horizon.Controller
{
    public class ControllerAction
    {

        public Usuario GetComparation(string usuario, string password) 
        {
            DBUsuario dBUsuario = new DBUsuario();
            List<Usuario> usuarios = new List<Usuario>();
            usuarios = dBUsuario.GetListUsuariosComplet();

            foreach(Usuario usuar in usuarios)
            {
                if(usuar.User == usuario && usuar.Password ==password)
                {
                    Usuario usuarioNew = new Usuario(usuar.Id,usuar.Nombre,usuar.Rol);
                    return usuarioNew;
                }
            }
        
            return null;
        }
       
        public List<Tarea> GetLisSolicitada(Usuario usuario) 

        {
            List<Tarea> tareas = new List<Tarea>();
            DBTarea dBTarea = new DBTarea();
            DBUsuario usuarioNew = new DBUsuario();
            DBProyecto dBProyecto = new DBProyecto();
            if (usuario != null && usuario.Rol == "Admin") 
            {

               tareas = dBTarea.GetTareasList();
                foreach(Tarea tarea in tareas)
                {
                   tarea.Usuario= usuarioNew.GetUsuario(tarea.Usuario.Id);
                   tarea.Proyecto = dBProyecto.GetProyecto(tarea.Proyecto.IdProyecto);
                   

                }

                Console.WriteLine(tareas);
                return tareas;
            }
            else
            {
                tareas = dBTarea.GetTareaSolicitadas(usuario.Id);
                foreach (Tarea tarea in tareas)
                {
                    tarea.Usuario = usuarioNew.GetUsuario(tarea.Usuario.Id);
                    tarea.Proyecto = dBProyecto.GetProyecto(tarea.Proyecto.IdProyecto);


                }
                return tareas;

            }
            
        }
    }
}
