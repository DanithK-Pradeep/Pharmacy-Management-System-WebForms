using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Pharmacynew.views.Admin

{
    public partial class Login : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void LoginBtn_Click(object sender, EventArgs e)
        {
            try
            { 

            string username = EmailTb.Text.Trim();
            string password = PasswordTb.Text.Trim();
            


                if (username == "Admin" && password == "1234")
                {
                    // Redirect to medicine page on successful login
                    Response.Redirect("~/views/Admin/Home.aspx");
                }
                else
                {
                    ErrMsg.InnerText = "Invalid Username Or Password!!!";
                }
            }
        
                catch (Exception ex)
            {
                ErrMsg.InnerText = ex.Message;
            }

        }

    }
}


    
