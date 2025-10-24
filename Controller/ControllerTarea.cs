using Horizon.models.DBconect;
using Horizon.models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Documents;
using Horizon.models.Controller;

namespace Horizon.Controller
{
    public class ControllerTarea
    {
        public Boolean SetTarea(string nombreTarea,string descripcionTarea,string importancia,string estado,DateTime fechaInicial,DateTime fechaFinal,int usuario , int proyecto)
        {
            Tarea nuevaTarea = new Tarea(nombreTarea,importancia,descripcionTarea,estado,fechaInicial,fechaFinal);
            DBUsuario dBUsuario = new DBUsuario();
            DBProyecto dBProyecto = new DBProyecto();

            nuevaTarea.Usuario = dBUsuario.GetUsuario(usuario);
            nuevaTarea.Proyecto = dBProyecto.GetProyecto(proyecto);

            DBTarea DBUsu = new DBTarea();
            Boolean resultado = DBUsu.SetTareas(nuevaTarea);
            if (resultado) {
                return true;
            }
             return false;

        }
        public List<Tarea> GetTareas()
        {
            List<Tarea> tarea = new List<Tarea>();
            DBTarea dBTarea = new DBTarea();
            tarea = dBTarea.GetTareasList();

            return tarea;
        }
        public Boolean DelateTarea(int id)
        {
            DBTarea dBTarea = new DBTarea();
            Boolean respuesta = dBTarea.DeleteTarea(id);

            return respuesta;
        }
        public Tarea GetTarea(int id)
        {
            DBTarea tarea = new DBTarea();
            Tarea tarea1 = new Tarea();
            tarea1 = tarea.GetTareas(id);
            ControllerUsuario usuario = new ControllerUsuario();
           tarea1.Usuario = usuario.GetUsuario(tarea1.Usuario.Id);
            ControllerProyecto controllerProyecto = new ControllerProyecto();
            tarea1.Proyecto = controllerProyecto.GetProyecto(tarea1.Proyecto.IdProyecto);
            return tarea1;

        }
        public Boolean UpdateTarea(int tarea, string descripcionTarea, string importancia, string estado, DateTime fechaInicial, DateTime fechaFinal, int usuario, int proyecto)
        {
            Tarea nuevaTarea = new Tarea(tarea, importancia, descripcionTarea, estado, fechaInicial, fechaFinal);
            DBUsuario dBUsuario = new DBUsuario();
            DBProyecto dBProyecto = new DBProyecto();

            nuevaTarea.Usuario = dBUsuario.GetUsuario(usuario);
            nuevaTarea.Proyecto = dBProyecto.GetProyecto(proyecto);

            DBTarea DBUsu = new DBTarea();
            Boolean resultado = DBUsu.UpdateTarea(nuevaTarea);
            if (resultado)
            {
                return true;
            }
            return false;
        }
        public Boolean UpdateTareaUsuario(int tarea,string estado)
        {
            Tarea nuevaTarea = new Tarea(tarea,  estado);
            DBTarea dBTarea = new DBTarea();
            Boolean respuesta = dBTarea.UpdateTareaUsuario(nuevaTarea);
            if(respuesta)
            {
                return true ;

            }return false;
        }
    }
}
