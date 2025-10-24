
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Horizon.models.DBconect
{
    public class DBUsuario
    {
        string infoConect = "server=localhost; user=root; database=horizon; password=;port=3306";

        public Boolean SetUsuarios(Usuario usuario)
        {

            string query = "insert into usuarios (name,user_name,password,rol)  value (@name,@user_name,@password,@rol)";
            using(MySqlConnection conn = new MySqlConnection(infoConect))
                
            {
                using (MySqlCommand command = new MySqlCommand(query, conn))

                {
                    command.Parameters.AddWithValue("@name", usuario.Nombre);
                    command.Parameters.AddWithValue("@user_name", usuario.User);
                    command.Parameters.AddWithValue("@password", usuario.Password);
                    command.Parameters.AddWithValue("@rol", usuario.Rol);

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
        public Usuario GetUsuario(int id)
        {
            Usuario usuario = new Usuario();
            string query = "select * from usuarios where id_usuario=" + id +" " + "and activo = 1";
            using (MySqlConnection conn = new MySqlConnection(infoConect))
            {
                using(MySqlCommand command = new MySqlCommand(query,conn))
                {
                    conn.Open();
                    using(MySqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            usuario.Id = reader.GetInt32("id_usuario");
                            usuario.Nombre = reader.GetString("name");
                            usuario.Rol = reader.GetString("rol");
                        }
                    }

                }
                return usuario;
            }
                
        }
        public Usuario GetUsuarioCompleto(int id)
        {
            Usuario usuario = new Usuario();
            string query = "select * from usuarios where id_usuario=" + id + " " + "and activo = 1";
            using (MySqlConnection conn = new MySqlConnection(infoConect))
            {
                using (MySqlCommand command = new MySqlCommand(query, conn))
                {
                    conn.Open();
                    using (MySqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            usuario.Password = reader.GetString("password");
                            usuario.User = reader.GetString("user_name");
                            usuario.Id = reader.GetInt32("id_usuario");
                            usuario.Nombre = reader.GetString("name");
                            usuario.Rol = reader.GetString("rol");
                        }
                    }

                }
                return usuario;
            }

        }
        public Boolean DeleteUsuarios(int id)
        {
            string query = "update usuarios set activo = @activo where id_usuario = " + id;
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

        public List<Usuario> GetListUsuarios()
        {
            List<Usuario> usuarios = new List<Usuario>();
            

            string query = "select * from usuarios where activo = 1";
            using (MySqlConnection conn = new MySqlConnection(infoConect))
            {
                using (MySqlCommand command = new MySqlCommand(query, conn))
                {
                    conn.Open();
                    using(MySqlDataReader reader = command.ExecuteReader())
                    {

                        while (reader.Read())
                        {
                            Usuario user = new Usuario 
                            {
                                Id = reader.GetInt32("id_usuario"),
                                Nombre = reader.GetString("name"),
                                Rol = reader.GetString("rol")
                                
                            };
                            usuarios.Add(user);
                        }
                    } 
                    return usuarios;



                } 



            }

        }
        public List<Usuario> GetListUsuariosComplet()
        {
            List<Usuario> usuarios = new List<Usuario>();


            string query = "select * from usuarios where activo = 1";
            using (MySqlConnection conn = new MySqlConnection(infoConect))
            {
                using (MySqlCommand command = new MySqlCommand(query, conn))
                {
                    conn.Open();
                    using (MySqlDataReader reader = command.ExecuteReader())
                    {

                        while (reader.Read())
                        {
                            Usuario user = new Usuario
                            {
                                Id = reader.GetInt32("id_usuario"),
                                Nombre = reader.GetString("name"),
                                User = reader.GetString("user_name"),
                                Password = reader.GetString("password"),
                                Rol = reader.GetString("rol")

                            };
                            usuarios.Add(user);
                        }
                    }
                    return usuarios;



                }



            }
        }
        public Boolean UpdateUsuario(Usuario user)
        {
            string query = "update usuarios set password = @password where id_usuario = " + user.Id;
            using (MySqlConnection conn = new MySqlConnection(infoConect))
            {
                using (MySqlCommand command = new MySqlCommand(query, conn))
                {

                    command.Parameters.AddWithValue("@password", user.Password);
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
        public Boolean UpdateUsuarioAdmin(Usuario user)
        {
            string query = "update usuarios set user_name = @user_name, password = @password, rol = @rol where id_usuario = " + user.Id;
            using (MySqlConnection conn = new MySqlConnection(infoConect))
            {
                using (MySqlCommand command = new MySqlCommand(query, conn))
                {
                    command.Parameters.AddWithValue("@user_name", user.User);
                    command.Parameters.AddWithValue("@password", user.Password);
                    command.Parameters.AddWithValue("@rol", user.Rol);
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

    }
}
