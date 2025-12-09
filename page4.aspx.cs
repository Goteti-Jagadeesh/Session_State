using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Session_State
{
    public partial class page4 : System.Web.UI.Page
    {
        SqlConnection con = new SqlConnection("Data Source=LAPTOP-KO0QQ6V9;Initial Catalog=Session; Integrated Security=True");

        protected void Page_Load(object sender, EventArgs e)
        {
            string sid = Session.SessionID;
            SqlCommand cmd = new SqlCommand("Select sname from Session2 where sid=@sid",con);
            cmd.Parameters.AddWithValue("@sid", sid);
            con.Open();
            object res=cmd.ExecuteScalar();
            if (res != null)
            {
                label1.Text="Welcome"+res.ToString();
            }
            else
            {
                label1.Text = "Session Expired";
            }


        }
    }
}