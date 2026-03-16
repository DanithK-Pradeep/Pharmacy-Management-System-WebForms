using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Pharmacynew.views.PharmacyOrder
{
    public partial class Login : System.Web.UI.Page
    {
        Models.Functions Con;
        protected void Page_Load(object sender, EventArgs e)
        {
            Con = new Models.Functions();
        }

        public static string SName, SelEmail;
        public static int SID;



        protected void LoginBtn_Click(object sender, EventArgs e)
        {
            try
            {
                string query = "SELECT SelId, SelName, SelEmail, SelPas FROM SellerTbl WHERE SelEmail = '{0}' AND SelPas = '{1}'";
                query = string.Format(query, EmailTb.Value.Trim(), PasswordTb.Value.Trim());
                DataTable dt = Con.GetData(query);

                if (dt.Rows.Count == 0)
                {
                    ErrMsg.InnerText = " Invalid Email or Password!";
                }
                else
                {
                    // ✅ Store in Session (per-user, safe)
                    Session["SID"] = Convert.ToInt32(dt.Rows[0]["SelId"]);
                    Session["SName"] = dt.Rows[0]["SelName"];
                    Session["SEmail"] = dt.Rows[0]["SelEmail"];

                    Response.Redirect("~/views/PharmacyOrder/Orders.aspx");
                }
            }
            catch (Exception ex)
            {
                ErrMsg.InnerText = "❌ " + ex.Message;
            }
        }
    }
}
    