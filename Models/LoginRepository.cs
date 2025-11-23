using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using System.Configuration;
using System.Data.SqlClient;
using System.Diagnostics.Eventing.Reader;
using System.ComponentModel.DataAnnotations;
using System.CodeDom;

namespace WebApplication1.Models
{
    public class LoginRepository
    {
        string constr = ConfigurationManager.ConnectionStrings["getconn"].ToString();
        public  void AddUser(LoginModel obj)
        {
            SqlConnection con=new SqlConnection(constr);
            SqlCommand cmd = new SqlCommand("sp_add", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@UserId", obj.UserId);
            cmd.Parameters.AddWithValue("@UserName",obj.UserName);
            cmd.Parameters.AddWithValue("@Password",obj.Password);
            cmd.Parameters.AddWithValue("@Email",obj.Email);
            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();
        }
        public List<LoginModel> GetAll()
        {
            SqlConnection con = new SqlConnection(constr);
            List<LoginModel> obj = new List<LoginModel>();
            SqlCommand cmd=new SqlCommand("sp_view",con);
            cmd.CommandType=CommandType.StoredProcedure;
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            con.Open();
            da.Fill(dt);
            con.Close();
            foreach(DataRow dr in dt.Rows)
            {
                obj.Add(new LoginModel()
                    {
                    UserId = Convert.ToInt32(dr["UserId"]),
                    UserName = Convert.ToString(dr["UserName"]),
                    Password = Convert.ToString(dr["Password"]),
                    Email = Convert.ToString(dr["Email"])
                });
            }
            return obj;

            
        }
        public void Update(LoginModel obj)
        {
            SqlConnection con = new SqlConnection(constr);
            SqlCommand cmd = new SqlCommand("sp_Update", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@UserId", obj.UserId);
            cmd.Parameters.AddWithValue("@UserName", obj.UserName);
            cmd.Parameters.AddWithValue("@Password", obj.Password);
            cmd.Parameters.AddWithValue("@Email", obj.Email);
            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();

        }
        public void Delete(int id)
        {
            SqlConnection con=new SqlConnection(constr);
            SqlCommand cmd = new SqlCommand("sp_Delete", con);
            cmd.CommandType=CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@UserId", id);
            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();
        }
        public bool CheckUser(string UserName, string Password)
        {
            SqlConnection con=new SqlConnection (constr);
            SqlCommand cmd=new SqlCommand("sp_checkuser", con);
            bool flag=false;
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@UserName",UserName);
            cmd.Parameters.AddWithValue("@Password", Password);
            con.Open();
            flag=Convert.ToBoolean(cmd.ExecuteScalar());
            con.Close();
            return flag;
        }
    }
}