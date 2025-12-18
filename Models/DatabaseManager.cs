using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace Tour_Travels.Models
{
    public class DatabaseManager
    {
            static SqlCommand cmd = null;
            static SqlDataAdapter sa = null;
            static DataTable dt = null;

            static SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["dbcs"].ConnectionString);

            //code for insert update and delete
            static public bool Insert_Update_Delete(string command)
            {
                cmd = new SqlCommand(command, con);
                if (con.State == ConnectionState.Closed)
                    con.Open();
                int n = cmd.ExecuteNonQuery();
                if (n > 0)
                    return true;
                else
                    return false;
            }
            //code for display all results:
            public static DataTable DisplayAllRecords(string command)
            {
                dt = new DataTable();
                sa = new SqlDataAdapter(command, con);
                sa.Fill(dt);
                return dt;
            }
        

    }
}