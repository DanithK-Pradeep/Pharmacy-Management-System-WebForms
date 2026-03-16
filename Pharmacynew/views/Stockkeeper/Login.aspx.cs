using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Pharmacynew.views.Stockkeeper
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
                string Query = "select KeepId,KeepName,KeepEmail,KeepPas from KeeperTbl where KeepEmail ='{0}' ";
                Query = string.Format(Query, EmailTb.Value, PasswordTb.Value);
                DataTable dt = Con.GetData(Query);
                if (dt.Rows.Count == 0)
                {
                    ErrMsg.InnerText = "Invalid User!!!";
                }
                else
                {
                    SID = Convert.ToInt32(dt.Rows[0][0].ToString());
                    SName = dt.Rows[0][0].ToString();
                    Response.Redirect("Stock.aspx");
                }
            }
            catch (Exception Ex)
            {
                ErrMsg.InnerText = Ex.Message;
            }

        }


    }
}