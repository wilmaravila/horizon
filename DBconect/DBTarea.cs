using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media;
using MySql.Data.MySqlClient;

namespace Horizon.models.DBconect
{
    public class DBTarea
    {
        string infoConect = "server=localhost; user=root; database=horizon; password=;port=3306";
        
        public  Boolean SetTareas(Tarea tarea)
        {
            string query = "insert into tareas (nombre_tarea,importancia_tarea,descripcion_tarea,estado,fecha_inicio,fecha_final,id_usuario,id_proyecto) values (@nombre_tarea,@importancia_tarea,@descripcion_tarea,@estado,@fecha_inicio,@fecha_final,@id_usuario,@id_proyecto)";
            using (MySqlConnection conn = new MySqlConnection(infoConect))
            {
                using (MySqlCommand command = new MySqlCommand(query,conn))
                {
                    command.Parameters.AddWithValue("@nombre_tarea",tarea.NombreTarea);
                    command.Parameters.AddWithValue("@importancia_tarea", tarea.ImpTarea);
                    command.Parameters.AddWithValue("@descripcion_tarea", tarea.DesTarea);
                    command.Parameters.AddWithValue("@estado", tarea.Estado);
                    command.Parameters.AddWithValue("@fecha_inicio", tarea.FechaInicio);
                    command.Parameters.AddWithValue("@fecha_final", tarea.FechaFinal);
                    command.Parameters.AddWithValue("@id_usuario", tarea.Usuario.Id);
                    command.Parameters.AddWithValue("@id_proyecto", tarea.Proyecto.IdProyecto);
                    conn.Open();
                    int result = command.ExecuteNonQuery();
                    if (result > 0)
                    {
                        return true;
                    }

                }
                return false;
            }

        }
        public Boolean UpdateTareaUsuario(Tarea tarea)
        {
            string query = "update tareas set estado=@estado where id_tarea=" + tarea.IdTarea;
            using (MySqlConnection conn = new MySqlConnection(infoConect))
            {

                using (MySqlCommand command = new MySqlCommand(query, conn))
                {

                    
                    command.Parameters.AddWithValue("@estado", tarea.Estado);
                   
                    conn.Open();
                    int result = command.ExecuteNonQuery();
                    if (result > 0)
                    {
                        return true;
                    }
                }
            } return false;
            }

        //Finaliza metodo setTarea

        public Boolean UpdateTarea(Tarea tarea)
        {
            string query = "update tareas set importancia_tarea=@importancia_tarea,descripcion_tarea =@descripcion_tarea,estado=@estado,fecha_inicio =@fecha_inicio,fecha_final=@fecha_final,id_usuario=@id_usuario, id_proyecto = @id_proyecto where id_tarea=" + tarea.IdTarea;
            using (MySqlConnection conn = new MySqlConnection(infoConect))
            {

                using (MySqlCommand command = new MySqlCommand(query, conn)) 
                {
                    
                    command.Parameters.AddWithValue("@importancia_tarea", tarea.ImpTarea);
                    command.Parameters.AddWithValue("@descripcion_tarea", tarea.DesTarea);
                    command.Parameters.AddWithValue("@estado", tarea.Estado);
                    command.Parameters.AddWithValue("@fecha_inicio", tarea.FechaInicio);
                    command.Parameters.AddWithValue("@fecha_final", tarea.FechaFinal);
                    command.Parameters.AddWithValue("@id_usuario", tarea.Usuario.Id);
                    command.Parameters.AddWithValue("@id_proyecto", tarea.Proyecto.IdProyecto);
                    conn.Open ();
                    int result = command.ExecuteNonQuery();
                    if (result > 0)
                    {
                        return true;
                    }
                }
                return false;
            }
        }
        public Boolean DeleteTarea(int id) {
            string query = "update tarea set activo = @activo where id_tarea=" + id;
            using (MySqlConnection conn = new MySqlConnection(infoConect))
            {

                using (MySqlCommand command = new MySqlCommand(query, conn))
                {
                    command.Parameters.AddWithValue("@activo", "0");
                    conn.Open();
                    int result = command.ExecuteNonQuery();
                    if (result > 0)
                    {
                        return true;
                    }
                }
                return false;
            }
        }
        public Tarea GetTareas(int id) {
            string query = "select * from tareas where id_tarea=" + id +" "+ "and activo = 1";
            Tarea tarea = new Tarea();
            using(MySqlConnection conn = new MySqlConnection(infoConect)) 
            {
                using(MySqlCommand command = new MySqlCommand( query, conn)) 
                {
                    conn.Open();
                    using (MySqlDataReader reader = command.ExecuteReader()) 
                    {
                        while (reader.Read())
                        {
                            Proyecto proyecto = new Proyecto()
                            {
                                IdProyecto = reader.GetInt32("id_proyecto")
                            };
                            Usuario usuario = new Usuario()
                            {
                                Id = reader.GetInt32("id_usuario")
                            };
                            tarea.IdTarea = reader.GetInt32("id_tarea");
                            tarea.NombreTarea = reader.GetString("nombre_tarea");
                            tarea.ImpTarea = reader.GetString("importancia_tarea");
                            tarea.DesTarea = reader.GetString("descripcion_tarea");
                            tarea.Estado = reader.GetString("estado");
                            tarea.FechaInicio = reader.GetDateTime("fecha_inicio");
                            tarea.FechaFinal = reader.GetDateTime("fecha_final");
                            tarea.Usuario = usuario;
                            tarea.Proyecto = proyecto;

                        }
                    }
                    return tarea;
                }
            }
        
        }
        public List<Tarea> GetTareaSolicitadas(int id)
        {
            string query = "select * from tareas where id_usuario=" + id +" "+ "and activo = 1";
            List<Tarea> tareas = new List<Tarea>();
            using (MySqlConnection conn = new MySqlConnection(infoConect))
            {
                using (MySqlCommand command = new MySqlCommand(query, conn))
                {
                    conn.Open();
                    using (MySqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Proyecto proyecto = new Proyecto()
                            {
                                IdProyecto = reader.GetInt32("id_proyecto")
                            };
                            Usuario usuario = new Usuario()
                            {
                                Id = reader.GetInt32("id_usuario")
                            };
                            Tarea tarea = new Tarea()
                            {
                                IdTarea = reader.GetInt32("id_tarea"),
                                NombreTarea = reader.GetString("nombre_tarea"),
                                ImpTarea = reader.GetString("importancia_tarea"),
                                DesTarea = reader.GetString("descripcion_tarea"),
                                Estado = reader.GetString("estado"),
                                FechaInicio = reader.GetDateTime("fecha_inicio"),
                                FechaFinal = reader.GetDateTime("fecha_final"),
                                Usuario = usuario,
                                Proyecto = proyecto



                            };
                            tareas.Add(tarea);

                        }
                    }
                    return tareas;
                }
            }

        }

        public List<Tarea> GetTareasList() { 

            List<Tarea> tareas = new List<Tarea>();
           
            string query = "select * from tareas where activo = 1";
            using (MySqlConnection conn = new MySqlConnection(infoConect)) 
            {
                using (MySqlCommand command = new MySqlCommand(query, conn))
                {
                    conn.Open();
                    using (MySqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Proyecto proyecto = new Proyecto() 
                            {
                                IdProyecto = reader.GetInt32("id_proyecto")
                            };
                            Usuario usuario = new Usuario()
                            {
                                Id = reader.GetInt32("id_usuario")
                            };
                            Tarea tarea = new Tarea() {
                                IdTarea = reader.GetInt32("id_tarea"),
                                NombreTarea = reader.GetString("nombre_tarea"),
                                ImpTarea = reader.GetString("importancia_tarea"),
                                DesTarea = reader.GetString("descripcion_tarea"),
                                Estado = reader.GetString("estado"),
                                FechaInicio = reader.GetDateTime("fecha_inicio"),
                                FechaFinal = reader.GetDateTime("fecha_final"),
                                Usuario = usuario,
                                Proyecto = proyecto
                                
                               
                                
                            };
                            tareas.Add(tarea);
                        }
                    }
                    return tareas;
                }
            }
        }


    }
}
