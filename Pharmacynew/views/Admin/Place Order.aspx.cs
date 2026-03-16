using System;
using System.Data;
using System.Web.UI.WebControls;

namespace Pharmacynew.views.Admin
{
    public partial class Order : System.Web.UI.Page
    {
        Models.Functions Con;
        protected void Page_Load(object sender, EventArgs e)
        {
            Con = new Models.Functions();
            if (!IsPostBack)
            {
                ShowMedicines();
                LoadSuppliers();

                DataTable dt = new DataTable();
                dt.Columns.AddRange(new DataColumn[7]
                {
            new DataColumn("ID"),
            new DataColumn("Code"),
            new DataColumn("Name"),
            new DataColumn("Category"),
            new DataColumn("Stock"),
            new DataColumn("Supplier"),
            new DataColumn("Order Date")
            
                });

                ViewState["Bill"] = dt;
                this.BindGrid();
            }

        }

        protected void SupCb_SelectedIndexChanged(object sender, EventArgs e)
        {
            int selectedId = Convert.ToInt32(SupCb.SelectedValue);
            string selectedName = SupCb.SelectedItem.Text;

            // You can use this data as needed
            ErrMsg.InnerText = "Selected Supplier: " + selectedName;
        }

        private void LoadSuppliers()
        {
            string query = "SELECT SupId, SupCom FROM SupplierTb";
            DataTable dt = Con.GetData(query);
            if (dt.Rows.Count > 0)
            {
                SupCb.DataSource = dt;
                SupCb.DataTextField = "SupCom";     // Supplier name shown
                SupCb.DataValueField = "SupId";     // Supplier ID used internally
                SupCb.DataBind();
                SupCb.Items.Insert(0, new ListItem("-- Select Supplier --", "0"));
            }
            else
            {
                ErrMsg.InnerText = "No suppliers found.";
            }
        }


        private void BindGrid()
        {
            BillDV.DataSource = (DataTable)ViewState["Bill"];
            BillDV.DataBind();
        }

        private void ShowMedicines()
        {
            string Query = "SELECT MedCode AS Code, MedName AS Medicine, Medcategory AS Category FROM MedicineTbl";
            MedicinesList.DataSource = Con.GetData(Query);
            MedicinesList.DataBind();
        }

        protected void MedicinesList_SelectedIndexChanged(object sender, EventArgs e)
        {

            MedCodeTb.Value = MedicinesList.SelectedRow.Cells[1].Text;
            MedNameTb.Value = MedicinesList.SelectedRow.Cells[2].Text;
            MedCatTb.Value = MedicinesList.SelectedRow.Cells[3].Text;


        }
         

        protected void AddToBillBtn_Click(object sender, EventArgs e)
        {
            if (MedNameTb.Value == "" || MedCodeTb.Value == "" || MedCatTb.Value == "")
            {
                ErrMsg.InnerText = "Missing Information!!!";
            }
            else
            {
                DataTable dt = (DataTable)ViewState["Bill"];
                dt.Rows.Add(
                    dt.Rows.Count + 1,
            MedCodeTb.Value.Trim(),
            MedNameTb.Value.Trim(),
            MedCatTb.Value.Trim(),
            MedQtyTb.Value.Trim(),                      // Stock/Quantity
            SupCb.SelectedItem.Text.Trim(),             // Supplier name
            OrderDate.Value.Trim()                    // Order Date
        );

                ViewState["Bill"] = dt;
                BindGrid();

                // Clear fields after adding
                MedCodeTb.Value = "";
                MedNameTb.Value = "";
                MedCatTb.Value = "";
                MedQtyTb.Value = "";
                SupCb.SelectedIndex = 0;
                OrderDate.Value = "";

            }
        }


        protected void ResetBtn_Click(object sender, EventArgs e)
        {
            MedNameTb.Value = "";
            MedCodeTb.Value = "";
            MedCatTb.Value = "";
        }

        protected void OrderBtn_Click(object sender, EventArgs e)
        {

            try
            {
                DataTable dt = (DataTable)ViewState["Bill"];
                if (dt.Rows.Count == 0)
                {
                    ErrMsg1.InnerText = "No items to place order.";
                    return;
                }

                foreach (DataRow row in dt.Rows)
                {
                    string query = @"INSERT INTO PlaceorderTbl (POmedcode, POmedname, POcat, POqty, POsup, POdate) 
                             VALUES ('{0}', '{1}', '{2}', '{3}', '{4}', '{5}')";
                    string finalQuery = string.Format(
                        query,
                        row["Code"].ToString(),
                        row["Name"].ToString(),
                        row["Category"].ToString(),
                        row["Stock"].ToString(),
                        row["Supplier"].ToString(),
                        row["Order Date"].ToString()
                        
                    );

                    Con.SetData(finalQuery); // Save each order row
                }

                ErrMsg1.InnerText = "Order placed successfully!";

                // Clear everything after placing order
                dt.Clear();
                ViewState["Bill"] = dt;
                BindGrid();
            }
            catch (Exception ex)
            {
                ErrMsg1.InnerText = "Error: " + ex.Message;
            }
        }

        protected void ClearBtn_Click(object sender, EventArgs e)
        {
            MedCodeTb.Value = "";
            MedCatTb.Value = "";
            MedNameTb.Value = "";
            MedQtyTb.Value = "";
            SupCb.SelectedIndex = 0;
            OrderDate.Value = "";


        }
    }
}
