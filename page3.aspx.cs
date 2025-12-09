using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Session_State
{
    public partial class page3 : System.Web.UI.Page
    {
        SqlConnection con=new SqlConnection("Data Source=LAPTOP-KO0QQ6V9;Initial Catalog=Session;Integrated Security=True");
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btn1_Click(object sender, EventArgs e)
        {
            string sid=Session.SessionID;
            string sname= Textbox1.Text;
            Session["uname"]=sname;
            SqlCommand cmd = new SqlCommand("Insert into Session2(sid,sname)Values(@sid,@sname)", con);
            cmd.Parameters.AddWithValue("@sid", sid);
            cmd.Parameters.AddWithValue("@sname", sname);
            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();
            Response.Redirect("page4.aspx");


        }
    }
}