using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Horizon.models
{
    public class Proyecto
    {
        public int IdProyecto { get; set; }
        public string NombreProyecto { get; set; }
        public string DesProyecto { get; set; }

        public Proyecto(int idProyecto, string nombreProyecto, string desProyecto)
        {
            this.IdProyecto = idProyecto;
            this.NombreProyecto = nombreProyecto;
            this.DesProyecto = desProyecto;
        }
        public Proyecto( string nombreProyecto, string desProyecto)
        {
            
            this.NombreProyecto = nombreProyecto;
            this.DesProyecto = desProyecto;
        }
        

        public Proyecto() { }
    }
}
