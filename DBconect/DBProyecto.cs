using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.AccessControl;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Schema;
using MySql.Data.MySqlClient;

namespace Horizon.models.DBconect
{
    public class DBProyecto
    {
        string infoConect = "server=localhost; user=root; database=horizon; password=;port=3306"; 
        public Boolean SetProyecto(Proyecto proyecto)
        {
            string query = "insert into proyectos (nombre_proyecto,descrip_proyecto) values(@nombre_proyecto,descrip_proyecto)";
            using (MySqlConnection conn = new MySqlConnection(infoConect))
            {
                using (MySqlCommand command = new MySqlCommand(query, conn))
                {
                    command.Parameters.AddWithValue("@nombre_proyecto", proyecto.NombreProyecto);
                    command.Parameters.AddWithValue("@descrip_proyecto", proyecto.DesProyecto);
                    conn.Open();
                    int restul = command.ExecuteNonQuery();
                    if (restul > 0)
                    {
                        return true;
                    }

                }
                return false;
            }
        }
        public Boolean UpdateProyecto(Proyecto proyecto)
        {
            string query = "update proyectos set descrip_proyecto = @descrip_proyecto where id_proyecto = "+proyecto.IdProyecto;
            using (MySqlConnection conn = new MySqlConnection(infoConect)) 
            {
                using (MySqlCommand command = new MySqlCommand(query, conn))
                {
                    
                    command.Parameters.AddWithValue("@descrip_proyecto", proyecto.DesProyecto);
                    conn.Open();
                    int restul = command.ExecuteNonQuery();
                    if(restul > 0)
                    {
                        return true ;
                    }


                }
                return false ;
            } 
        }
        public Boolean DeleteProyecto(int id) {
            string query = "update proyectos set activo = @activo where id= " +id;
            using (MySqlConnection conn = new MySqlConnection(infoConect))
            {
                using (MySqlCommand command = new MySqlCommand(query, conn))
                {
                    command.Parameters.AddWithValue("@activo", 0);
                    conn.Open();
                    int restul = command.ExecuteNonQuery();
                    if (restul > 0)
                    {
                        return true ;
                    }
                }
                return false ;
            }
        }
        public Proyecto GetProyecto(int id)
        {
            Proyecto proyecto = new Proyecto();
            string query = "select * from proyectos where id_proyecto=" + id + " "+ "and activo = 1";
            using (MySqlConnection conn = new MySqlConnection(infoConect))
            {
                using (MySqlCommand command = new MySqlCommand(query, conn))
                {
                    conn.Open();
                    using (MySqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            proyecto.IdProyecto = reader.GetInt32("id_proyecto");
                            proyecto.NombreProyecto = reader.GetString("nombre_proyecto");
                            proyecto.DesProyecto = reader.GetString("descrip_proyecto");
                        }
                    }
                    return proyecto;
                }
            }
        }
        public List<Proyecto> GetProyectoList() 
        {
                
                string query = "select * from proyectos where activo = 1";
                List<Proyecto> proyectos = new List<Proyecto>();
            using (MySqlConnection conn = new MySqlConnection(infoConect)) 
            {
                using (MySqlCommand command = new MySqlCommand(query, conn))
                {
                    conn.Open();
                    using(MySqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Proyecto proyecto = new Proyecto()
                            {
                                IdProyecto = reader.GetInt32("id_proyecto"),
                                NombreProyecto = reader.GetString("nombre_proyecto"),
                                DesProyecto = reader.GetString("descrip_proyecto")
                            };
                            
                            proyectos.Add(proyecto);
                        }
                    }
                }
                return proyectos;
            
            }



        }
       
    }
}
