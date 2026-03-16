using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Pharmacynew.views.Admin
{
    public partial class Home : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadDashboardCounts();
            }
        }

        private void LoadDashboardCounts()
        {
            Models.Functions con = new Models.Functions();
            MedicineCountLbl.Text = con.GetData("SELECT COUNT(*) FROM MedicineTbl").Rows[0][0].ToString();
            SupplierCountLbl.Text = con.GetData("SELECT COUNT(*) FROM SupplierTb").Rows[0][0].ToString();
            OrderCountLbl.Text = con.GetData("SELECT COUNT(*) FROM PlaceorderTbl").Rows[0][0].ToString();
            KeeperCountLbl.Text = con.GetData("SELECT COUNT(*) FROM KeeperTbl").Rows[0][0].ToString();
        }

    }
}