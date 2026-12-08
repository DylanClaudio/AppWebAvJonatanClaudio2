using System;
using System.Data;
using System.Data.SqlClient;

namespace DAL.ProdAlquiler
{
    public class PropiedadDAL
    {
        private string connectionString;

        public PropiedadDAL(string connString)
        {
            connectionString = connString;
        }

        public DataTable Read()
        {
            DataTable dt = new DataTable();
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand("SELECT id, direccion, tipo_propiedad, numero_habitaciones, precio_mensual, disponible FROM TBL_PROPIEDAD", con))
                {
                    using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                    {
                        sda.Fill(dt);
                    }
                }
            }
            return dt;
        }

        public int Save(EntityLayer.ProdAlquiler.Propiedad p)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "INSERT INTO TBL_PROPIEDAD (direccion, tipo_propiedad, numero_habitaciones, precio_mensual, disponible) VALUES (@dir, @tipo, @hab, @precio, @disp)";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@dir", p.Direccion);
                    cmd.Parameters.AddWithValue("@tipo", p.TipoPropiedad);
                    cmd.Parameters.AddWithValue("@hab", p.NumeroHabitaciones);
                    cmd.Parameters.AddWithValue("@precio", p.PrecioMensual);
                    cmd.Parameters.AddWithValue("@disp", p.Disponible);
                    con.Open();
                    return cmd.ExecuteNonQuery();
                }
            }
        }

        public int Update(EntityLayer.ProdAlquiler.Propiedad p)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "UPDATE TBL_PROPIEDAD SET direccion=@dir, tipo_propiedad=@tipo, numero_habitaciones=@hab, precio_mensual=@precio, disponible=@disp WHERE id=@id";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@id", p.Id);
                    cmd.Parameters.AddWithValue("@dir", p.Direccion);
                    cmd.Parameters.AddWithValue("@tipo", p.TipoPropiedad);
                    cmd.Parameters.AddWithValue("@hab", p.NumeroHabitaciones);
                    cmd.Parameters.AddWithValue("@precio", p.PrecioMensual);
                    cmd.Parameters.AddWithValue("@disp", p.Disponible);
                    con.Open();
                    return cmd.ExecuteNonQuery();
                }
            }
        }

        public int Delete(int id)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "DELETE FROM TBL_PROPIEDAD WHERE id=@id";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    con.Open();
                    return cmd.ExecuteNonQuery();
                }
            }
        }
    }
}