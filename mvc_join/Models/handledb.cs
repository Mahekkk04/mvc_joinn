using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data.SqlClient;
using System.Configuration;
using System.Data;
using System.Drawing;

namespace mvc_join.Models
{
    public class handledb
    {
        public List<structure> Getemp()
        {
            string constr = ConfigurationManager.ConnectionStrings["constr"].ConnectionString;
            SqlConnection con = new SqlConnection(constr);
            List<structure> emplist = new List<structure>();

            SqlCommand cmd = new SqlCommand("showdata", con);
            cmd.CommandType = CommandType.StoredProcedure;
            SqlDataAdapter sd = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();

            con.Open();
            sd.Fill(dt);
            con.Close();

            foreach (DataRow dr in dt.Rows)
            {
                emplist.Add(
                    new structure
                    {
                        emp_id = Convert.ToInt32(dr["emp_id"]),
                        emp_name = Convert.ToString(dr["emp_name"]),
                        emp_salary = Convert.ToString(dr["emp_salary"]),
                        dept_name = Convert.ToString(dr["dept_name"])
                    });
            }
            return emplist;
        }
    }
}