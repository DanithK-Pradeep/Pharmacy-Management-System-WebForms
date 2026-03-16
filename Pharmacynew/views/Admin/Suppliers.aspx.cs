using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Pharmacynew
{
    public partial class Suppliers : System.Web.UI.Page
    {
        Models.Functions Con;
        int Key = 0;

        protected void Page_Load(object sender, EventArgs e)
        {
            Con = new Models.Functions();
            if (!IsPostBack)
            {
                ShowSuppliers();
            }
        }

        private void ShowSuppliers()
        {
            string query = "SELECT * FROM SupplierTb";
            SuppliersList.DataSource = Con.GetData(query);
            SuppliersList.DataBind();
        }

        protected void SaveBtn_Click(object sender, EventArgs e)
        {
            if (SupNameTb.Value == "" || SupComTb.Value == "" || SupEmailTb.Value == "" || SupPassTb.Value == "")
            {
                Errmsg.InnerText = "Missing Data!!!";
                return;
            }

            try
            {
                string name = SupNameTb.Value;
                string company = SupComTb.Value;
                string dob = SupDOBTb.Value;
                string address = SupAddTb.Value;
                string email = SupEmailTb.Value;
                string pass = SupPassTb.Value;

                string query = "INSERT INTO SupplierTb (SupName, SupCom,SupAdd, SupDOB,  SupEmail, SupPass) " +
                               "VALUES ('{0}', '{1}', '{2}', '{3}', '{4}', '{5}')";
                query = string.Format(query, name, company, address, dob,  email, pass);

                Con.SetData(query);
                ShowSuppliers();
                Errmsg.InnerText = "Supplier Added Successfully!";
                ClearFields();
            }
            catch (Exception ex)
            {
                Errmsg.InnerText = ex.Message;
            }
        }

        protected void EditBtn_Click(object sender, EventArgs e)
        {
            if ( Key ==0 || SupNameTb.Value == "" || SupComTb.Value == "")
            {
                Errmsg.InnerText = "Select a supplier to edit.";
                return;
            }

            try
            {
                string name = SupNameTb.Value;
                string company = SupComTb.Value;
                string address = SupAddTb.Value;
                string dob = SupDOBTb.Value;
                string email = SupEmailTb.Value;
                string pass = SupPassTb.Value;

                string Query = "update SupplierTb set SupName='{0}', SupCom='{1}', SupAdd='{2}', SupDOB='{3}', SupEmail='{4}', SupPass='{5}' where SupId='{6}'";
                Query = string.Format(Query, name, company, address, dob, email, pass, Key);

                Con.SetData(Query);
                ShowSuppliers();
                Errmsg.InnerText = "Supplier Updated Successfully!";
                ClearFields();
            }
            catch (Exception ex)
            {
                Errmsg.InnerText = ex.Message;
            }
        }

        protected void DeleteBtn_Click(object sender, EventArgs e)
        {
            if (Key == 0)
            {
                Errmsg.InnerText = "Select a supplier to delete.";
                return;
            }

            try
            {
                string query = "DELETE FROM SupplierTb WHERE SupId = {0}";
                query = string.Format(query, Key);
                Con.SetData(query);
                ShowSuppliers();
                Errmsg.InnerText = "Supplier Deleted!";
                ClearFields();
            }
            catch (Exception ex)
            {
                Errmsg.InnerText = ex.Message;
            }
        }

        protected void SuppliersList_SelectedIndexChanged(object sender, EventArgs e)
        {
            
            Key = Convert.ToInt32(SuppliersList.DataKeys[SuppliersList.SelectedIndex].Value);

            SupNameTb.Value = SuppliersList.SelectedRow.Cells[2].Text;
            SupComTb.Value = SuppliersList.SelectedRow.Cells[3].Text;
            SupAddTb.Value = SuppliersList.SelectedRow.Cells[4].Text;
            SupDOBTb.Value = SuppliersList.SelectedRow.Cells[5].Text;
            SupEmailTb.Value = SuppliersList.SelectedRow.Cells[6].Text;
            SupPassTb.Value = SuppliersList.SelectedRow.Cells[7].Text;
        }

        private void ClearFields()
        {
            SupNameTb.Value = "";
            SupComTb.Value = "";
            SupDOBTb.Value = "";
            SupAddTb.Value = "";
            SupEmailTb.Value = "";
            SupPassTb.Value = "";
            Key = 0;
        }
    }
}