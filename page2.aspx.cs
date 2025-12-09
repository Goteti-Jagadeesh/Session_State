using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Session_State
{
    public partial class page2 : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["uname"]!=null)
            {
                lab1.Text = "Welcome" + Session["uname"].ToString();
            }
            if (Session["upass"]!=null)
            {
                lab2.Text = "Password:" + Session["upass"].ToString();
            }
            if (Session["uemail"]!=null)
            {
                lab3.Text = "Email:" + Session["uemail"].ToString();
            }
            else
            {
                lab1.Text = "session expired";
            }

        }
    }
}