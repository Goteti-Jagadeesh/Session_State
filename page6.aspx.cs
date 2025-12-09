using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Session_State
{
    public partial class page6 : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            lbl3.Text = Session["na"].ToString();
            lbl4.Text = Session["em"].ToString();
            if(Session != null)
            {
                lbl3.Text = "Welcome" + Session["na"].ToString();
                if(Session != null)
                {
                    lbl4.Text = "Email" + Session["em"].ToString();
                }
            }
            else
            {
                lbl3.Text = "Session Expired";
            }
        }
    }
}