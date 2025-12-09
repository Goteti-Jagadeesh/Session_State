using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Session_State
{
    public partial class page1 : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btn1_Click(object sender, EventArgs e)
        {
            Session["uname"]=txt.Text;
            Session["upass"]=txtpassword.Text;
            Session["uemail"]=txtemail.Text;
            Response.Redirect("page2.aspx");
        }
    }
}