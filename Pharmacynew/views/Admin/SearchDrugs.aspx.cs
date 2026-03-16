using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Pharmacynew
{
    public partial class SearchDrugs : System.Web.UI.Page
    {
        Models.Functions Con;

        protected void Page_Load(object sender, EventArgs e)
        {
            Con = new Models.Functions();
            if (!IsPostBack)
            {
                ShowAllDrugs();
            }
        }

        private void ShowAllDrugs()
        {
            string query = "SELECT * FROM MedicineTbl";
            DrugsGrid.DataSource = Con.GetData(query);
            DrugsGrid.DataBind();
        }

        protected void SearchBtn_Click(object sender, EventArgs e)
        {
            string keyword = SearchTb.Value.Trim();
            string searchBy = SearchTypeDd.SelectedValue;

            if (string.IsNullOrEmpty(keyword))
            {
                Errmsg.InnerText = "Please enter a search keyword.";
                return;
            }

            string query = "SELECT * FROM MedicineTbl WHERE ";

            switch (searchBy)
            {
                case "Name":
                    query += $"MedName LIKE '%{keyword}%'";
                    break;
                case "Code":
                    query += $"MedCode LIKE '%{keyword}%'";
                    break;
                case "Category":
                    query += $"Medcategory LIKE '%{keyword}%'";
                    break;
                default:
                    Errmsg.InnerText = "Invalid search type.";
                    return;
            }

            DataTable dt = Con.GetData(query);

            if (dt.Rows.Count == 0)
            {
                Errmsg.InnerText = "No matching drugs found.";
            }
            else
            {
                Errmsg.InnerText = "";
            }

            DrugsGrid.DataSource = dt;
            DrugsGrid.DataBind();
        }

        protected void ClearBtn_Click(object sender, EventArgs e)
        {
            SearchTb.Value = "";
            Errmsg.InnerText = "";
            ShowAllDrugs();
        }
    }
}