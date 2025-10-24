using Horizon.models.DBconect;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace Horizon.models.Controller
{
    public class ControllerProyecto
    {
        
        public Boolean SetProyecto(string nombre, string descripcion)
        {

            Proyecto usu = new Proyecto(nombre,descripcion);

            DBProyecto DBUsu = new DBProyecto();
            Boolean resultado = DBUsu.SetProyecto(usu);
            if (resultado)
            {
                return true;
            }
            return false;
        }
        public List<Proyecto> GetProyectos()
        {
            List<Proyecto> proyecto = new List<Proyecto>();
            DBProyecto dBProyecto = new DBProyecto();
            proyecto = dBProyecto.GetProyectoList();
            return proyecto;
        }
        public Boolean DelateProyecto(int id)
        {
            DBProyecto DBPro = new DBProyecto();
            Boolean respuesta = DBPro.DeleteProyecto(id);

            return respuesta;
        }
        public Proyecto GetProyecto(int id) 
        {
            DBProyecto dBProyecto = new DBProyecto();
            Proyecto proyecto = new Proyecto();
             proyecto =dBProyecto.GetProyecto(id);
            return proyecto;  
        }
        public Boolean UpdateProyecto(int id,  string descripcion)
        {

            Proyecto proyecto = new Proyecto();
            proyecto.IdProyecto = id;
            proyecto.DesProyecto = descripcion;
           
            DBProyecto dBProyecto = new DBProyecto();
            Boolean respuesta = dBProyecto.UpdateProyecto(proyecto);
            return respuesta;

        }
    }
}
