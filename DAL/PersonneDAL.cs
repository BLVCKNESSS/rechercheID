using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;

namespace DAL
{
    public class PersonneDAL
    {
       
        private string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\user\documents\visual studio 2015\Projects\TDMiniApplyMulticouches\DAL\Results.mdf;Integrated Security=True";

        public DataTable GetAllPersonnes()
        {
            DataTable dt = new DataTable();

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "SELECT Id, name, surname FROM resultss";
                SqlDataAdapter da = new SqlDataAdapter(query, con);
                da.Fill(dt); 
            }

            return dt;
        }

       
        public DataTable SearchPersonnes(int id)
        {
            DataTable dt = new DataTable();

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "SELECT Id, name, surname FROM resultss WHERE Id = @id";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@id", id);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
            }

            return dt;
        }
    }
}