using System.Data;
using System.Data.SqlClient;
namespace CoreAPI.Models
{
    public class EmployeeDB
    {
        SqlConnection con = new SqlConnection(@"server=LAPTOP-OAINUTHC\SQLEXPRESS;database=ASP_Core;Integrated Security=True");

        public string InsertDB(EmployeeDTO objcls)
        {
            try
            {
                SqlCommand cmd = new SqlCommand("sp_DBInsert", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@empna", objcls.ename);
                cmd.Parameters.AddWithValue("@empaddr", objcls.eaddr);
                cmd.Parameters.AddWithValue("@empsal", objcls.esal);
                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();
                return ("Inserted Successfully");

            }
            catch (Exception ex)
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
                return ex.Message.ToString();

            }
        }

        public string UpdateDB(Employee objcls)
        {
            string retVal = "";
            try
            {
                SqlCommand cmd = new SqlCommand("sp_update", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@eid", objcls.eid);
                cmd.Parameters.AddWithValue("@eaddr", objcls.eaddr);
                cmd.Parameters.AddWithValue("@esal", objcls.esal);
                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();
                retVal = "Updated Successfully";

            }
            catch (Exception ex)
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
                return (ex.Message);

            }
            return (retVal);
        }
        public List<Employee> SelectDB()
        {
            var list = new List<Employee>();
            try
            {
                SqlCommand cmd = new SqlCommand("sp_selectAll", con);
                cmd.CommandType = CommandType.StoredProcedure;
                con.Open();
                SqlDataReader sdr = cmd.ExecuteReader();//dataset
                while (sdr.Read())
                {
                    var obj = new Employee
                    {
                        eid = Convert.ToInt32(sdr["Emp_id"]),
                        ename = sdr["Emp_Name"].ToString(),
                        eaddr = sdr["Emp_Address"].ToString(),
                        esal = sdr["Emp_Salary"].ToString(),

                    };
                    list.Add(obj);
                }
                con.Close();
                return list;
            }
            catch (Exception)
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
                throw;
            }
        }
        public string DeleteDB(int id)
        {
            try
            {
                SqlCommand cmd = new SqlCommand("sp_delete", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@id",id);
                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();
                return ("OK....");

            }
            catch (Exception ex)
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
                return ex.Message.ToString();

            }
        }

    }
}
