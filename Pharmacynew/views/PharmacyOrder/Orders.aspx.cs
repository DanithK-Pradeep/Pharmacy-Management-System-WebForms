using System;
using System.Data;

namespace Pharmacynew.views.PharmacyOrder
{
    public partial class Orders : System.Web.UI.Page
    {
        Models.Functions Con;
        protected void Page_Load(object sender, EventArgs e)
        {
            Con = new Models.Functions();
            if (!IsPostBack)
            {
                ShowMedicines();
                DataTable dt = new DataTable();
                dt.Columns.AddRange(
                    new DataColumn[5]
                    { new DataColumn("ID"),
                      new DataColumn("Product"),
                      new DataColumn("Price"),
                      new DataColumn("Quantity"),
                      new DataColumn("Total"),
                    });
                ViewState["Bill"] = dt;
                this.BindGrid();
            }

        }

        private void BindGrid()
        {
            BillDV.DataSource = (DataTable)ViewState["Bill"];
            BillDV.DataBind();
        }

        private void ShowMedicines()
        {
            string Query = "Select MedCode as Code, MedName as Medicine,MedPrice as Price ,MedStock as Stock from MedicineTbl";
            MedicinesList.DataSource = Con.GetData(Query);
            MedicinesList.DataBind();
        }
        string MCode;
        int Stock;
        protected void MedicinesList_SelectedIndexChanged(object sender, EventArgs e)
        {
            MCode = MedicinesList.SelectedRow.Cells[1].Text;
            MedNameTb.Value = MedicinesList.SelectedRow.Cells[2].Text;
            MedPriceTb.Value = MedicinesList.SelectedRow.Cells[3].Text;
            Stock = Convert.ToInt32(MedicinesList.SelectedRow.Cells[4].Text);

        }
        
        private void InsertBill()
        {
            try
            {
                int Seller = 0;
                if (Session["SID"] != null)
                {
                    Seller = Convert.ToInt32(Session["SID"]);
                }
                else
                {
                    Response.Redirect("~/views/Admin/Login.aspx");
                    return;
                }

                string Query = "Insert into BilllingTbl values('{0}', '{1}', '{2}')";
                Query = string.Format(Query, BillingDate.Value, Seller, Amount);
                Con.SetData(Query);
                ErrMsg.InnerText = "Bill Inserted!!!";
            }
            catch (Exception Ex)
            {
                ErrMsg.InnerText = Ex.Message;
            }
        }

        private void UpdateStock()
        {
            int newQty;
            newQty = Convert.ToInt32(MedicinesList.SelectedRow.Cells[4].Text) - Convert.ToInt32(MedQtyTb.Value);
            string Query = "Update MedicineTbl set MedStock = {0} where MedCode = '{1}' ";
            Query = string.Format(Query, newQty, MedicinesList.SelectedRow.Cells[1].Text);
            Con.SetData(Query);
            ShowMedicines();
            ErrMsg.InnerText = "Stock Updated!!!";
        }
        int GrdTotal = 0;
        public static int Amount;
        protected void AddToBillBtn_Click(object sender, EventArgs e)
        {
            if (MedNameTb.Value == "" || MedPriceTb.Value == "" || MedQtyTb.Value == "")
            {
                ErrMsg.InnerText = "Missing Information!!!";
            }
            else
            {
                int Total = Convert.ToInt32(MedPriceTb.Value) * Convert.ToInt32(MedQtyTb.Value);
                DataTable dt = (DataTable)ViewState["Bill"];
                dt.Rows.Add(BillDV.Rows.Count + 1,
                    MedNameTb.Value.Trim(),
                    MedPriceTb.Value.Trim(),
                    MedQtyTb.Value.Trim(),
                    Total);
                ViewState["Bill"] = dt;
                this.BindGrid();
                UpdateStock();
                ErrMsg.InnerText = "Medicine Add To The Bill!!!";
                
                {
                    GrdTotal = 0;
                    for (int i = 0; i < BillDV.Rows.Count; i++)
                    {
                        GrdTotal += Convert.ToInt32(((DataTable)ViewState["Bill"]).Rows[i]["Total"]);
                    }
;
                }
                Amount = GrdTotal;
                GrdTotalTb.InnerText = "Rs : " + GrdTotal + ".00";
                MedNameTb.Value = "";
                MedPriceTb.Value = "";
                MedQtyTb.Value = "";
            }


        }

        protected void ResetBtn_Click(object sender, EventArgs e)
        {
            MedNameTb.Value = "";
            MedPriceTb.Value = "";
            MedQtyTb.Value = "";
        }

        protected void PrintBtn_Click(object sender, EventArgs e)
        {
            try
            {
                // Get Seller ID from session or use default 0
                int Seller = 0;
                if (Session["SID"] != null)
                {
                    Seller = Convert.ToInt32(Session["SID"]);
                }
                else
                {
                    // No redirect — just use default or show warning
                    ErrMsg.InnerText = " Seller not found! Saving with Seller ID = 0.";
                }

                // Validate BillingDate
                if (string.IsNullOrEmpty(BillingDate.Value))
                {
                    ErrMsg.InnerText = " Please select a billing date!";
                    return;
                }

                // Insert query
                string Query = "INSERT INTO BilllingTbl (BDate, Seller, Amount) VALUES ('{0}', {1}, {2})";
                Query = string.Format(Query, BillingDate.Value, Seller, Amount);

                // Save the data
                Con.SetData(Query);
                ErrMsg.InnerText = "Bill Inserted Successfully!";

                // Optional: Reset UI after printing
                ViewState["Bill"] = null;
                BillDV.DataSource = null;
                BillDV.DataBind();
                GrdTotalTb.InnerText = "";
                MedNameTb.Value = "";
                MedPriceTb.Value = "";
                MedQtyTb.Value = "";
            }
            catch (Exception ex)
            {
                ErrMsg.InnerText = " Error saving bill: " + ex.Message;
            }
        
    }
   }
}