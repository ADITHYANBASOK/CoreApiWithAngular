
using Microsoft.Data.SqlClient;
using System.Data;

namespace CoreApiWithAngular.Model
{
    public class UserDB
    {
        SqlConnection con = new SqlConnection(
           @"server=DESKTOP-UVHACAO\SQLEXPRESS;database=CoreApiWithAngular;Integrated Security=True;TrustServerCertificate=True");

        public string InsertDB(UserCls objcls)
        {
            SqlCommand cmd = new SqlCommand("sp_UserInsert", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@na", objcls.Name);
            cmd.Parameters.AddWithValue("@ag", objcls.Age);
            cmd.Parameters.AddWithValue("@addr", objcls.Address);
            cmd.Parameters.AddWithValue("@email", objcls.Email);
            cmd.Parameters.AddWithValue("@photo", objcls.Photo);
            cmd.Parameters.AddWithValue("@una", objcls.Username);
            cmd.Parameters.AddWithValue("@pw", objcls.Password);
            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();
            return ("Insert successfully");

        }

        public string LoginDb(UserCls objcls)
        {
            try
            {
                string cid = "";
                SqlCommand cmd = new SqlCommand("sp_login", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@una", objcls.Username);
                cmd.Parameters.AddWithValue("@pw", objcls.Password);
                con.Open();
                cid = cmd.ExecuteScalar().ToString();
                con.Close();
                return cid;

            }
            catch(Exception ex)
            {
                if(con.State== ConnectionState.Open)
                {
                    con.Close();
                }
                return ex.Message.ToString();
            }
        }

        public string GetUserID(UserCls objcls)
        {
            try
            {
                string id = "";
                SqlCommand cmd = new SqlCommand("sp_GetId", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@una", objcls.Username);
                cmd.Parameters.AddWithValue("@pw", objcls.Password);
                con.Open();
                id = cmd.ExecuteScalar().ToString();
                con.Close();
                return id;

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

        public UserCls SelectProfileDB(int id)
        {
            var getdata = new UserCls();
            try
            {
                SqlCommand cmd = new SqlCommand("sp_selectProcedure", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@UserId", id);
                con.Open();
                SqlDataReader sdr = cmd.ExecuteReader();
                while (sdr.Read())
                {
                    getdata = new UserCls
                    {
                        UserId = Convert.ToInt32(sdr["UserId"]),
                        Name = sdr["Name"].ToString(),
                        Age = Convert.ToInt32(sdr["Age"]),
                        Address = sdr["Address"].ToString(),
                        Email = sdr["Email"].ToString(),
                        Photo = sdr["Photo"].ToString(),
                    };
                }
                con.Close();
                return getdata;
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
    }
}
