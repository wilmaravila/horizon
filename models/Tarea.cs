using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media.Animation;

namespace Horizon.models
{
    public class Tarea
    {
        public int IdTarea {  get; set; }
        public string NombreTarea { get; set; }
        public string ImpTarea {  get; set; }
        public string DesTarea {  get; set; }
        public string Estado {  get; set; }
        public DateTime FechaInicio { get; set; }
        public DateTime FechaFinal {  get; set; }

        public Usuario Usuario { get; set; }
        public Proyecto Proyecto { get; set; }


        public Tarea() { }

        public Tarea(int idTarea, string nombreTarea, string impTarea, string desTarea, string estado, DateTime fechaInicio, DateTime fechaFinal)
        {
            this.Estado = estado;
            this.IdTarea = idTarea;
            this.NombreTarea = nombreTarea;
            this.ImpTarea = impTarea;
            this.DesTarea = desTarea;
            this.FechaInicio = fechaInicio;
            this.FechaFinal = fechaFinal;
            
        }
        public Tarea(string nombreTarea, string impTarea, string desTarea, string estado, DateTime fechaInicio, DateTime fechaFinal)
        {
            this.Estado = estado;
            this.NombreTarea = nombreTarea;
            this.ImpTarea = impTarea;
            this.DesTarea = desTarea;
            this.FechaInicio = fechaInicio;
            this.FechaFinal = fechaFinal;
        }
        public Tarea(int idTarea, string impTarea, string desTarea, string estado, DateTime fechaInicio, DateTime fechaFinal)
        {
            this.Estado = estado;
            this.IdTarea = idTarea;
            
            this.ImpTarea = impTarea;
            this.DesTarea = desTarea;
            this.FechaInicio = fechaInicio;
            this.FechaFinal = fechaFinal;
        }
        public Tarea(int idTarea,  string estado)
        {
            this.IdTarea = idTarea;
            this.Estado = estado;
        }
    }
}
