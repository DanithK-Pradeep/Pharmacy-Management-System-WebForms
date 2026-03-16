using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Pharmacynew
{
    public partial class Sellers : System.Web.UI.Page
    {

        Models.Functions Con;
        protected void Page_Load(object sender, EventArgs e)
        {
            Con = new Models.Functions();
            if (!IsPostBack)
            {
                ShowSellers();
            }
        }
             private void ShowSellers()
        {
            string Query = "Select *from SellerTbl";
            SellersList.DataSource = Con.GetData(Query);
            SellersList.DataBind();
        }

        protected void SaveBtn_Click(object sender, EventArgs e)
        {
            try
            {
                if (SAddressTb.Value == "" || SEmailTb.Value=="" || PasswordTb.Value=="")
                {
                    Errmsg.InnerText = "Missing Data!!!";
                }
                else
                {
                    string SName = SNameTb.Value;
                    string SEmail = SEmailTb.Value;
                    string SPass = PasswordTb.Value;
                    string SDOB = SDOBTb.Value;
                    string SGen = GenCb.SelectedItem.Value;
                    string SAdd = SAddressTb.Value;
                    string Query = "insert into SellerTbl values ('{0}' ,'{1}' ,'{2}' ,'{3}' ,'{4}' ,'{5}')";
                    Query = string.Format(Query, SName, SEmail, SPass, SDOB, SGen, SAdd);
                    Con.SetData(Query);
                    ShowSellers();
                    Errmsg.InnerText = "Seller Added!!!";
                    SNameTb.Value ="";
                    SEmailTb.Value="";
                    PasswordTb.Value="";
                    SDOBTb.Value="";
                    GenCb.SelectedIndex = -1;
                    SAddressTb.Value = "";
                }

            }
            catch (Exception Ex)
            {
                Errmsg.InnerText = Ex.Message;
            }
        }
        int Key = 0;
        protected void MedicineList_SelectedIndexChanged(object sender, EventArgs e)
        {
            Key = Convert.ToInt32 (SellersList.SelectedRow.Cells[1].Text);
            SNameTb.Value = SellersList.SelectedRow.Cells[2].Text;
            SEmailTb.Value = SellersList.SelectedRow.Cells[3].Text;
            PasswordTb.Value = SellersList.SelectedRow.Cells[4].Text;
            SDOBTb.Value = SellersList.SelectedRow.Cells[5].Text;
            GenCb.SelectedValue = SellersList.SelectedRow.Cells[6].Text;
            SAddressTb.Value = SellersList.SelectedRow.Cells[7].Text;

        }

        protected void Editbtn_Click(object sender, EventArgs e)
        {
            try
            {
                if (SAddressTb.Value == "" || SEmailTb.Value == "" || PasswordTb.Value == "")
                {
                    Errmsg.InnerText = "Missing Data!!!";
                }
                else
                {
                    string SName = SNameTb.Value;
                    string SEmail = SEmailTb.Value;
                    string SPass = PasswordTb.Value;
                    string SDOB = SDOBTb.Value;
                    string SGen = GenCb.SelectedItem.Value;
                    string SAdd = SAddressTb.Value;
                    string Query = "update SellerTbl set SelName='{0}' , SelEmail='{1}' , SelPas='{2}' ,SelDOB='{3}' ,SelGen='{4}' ,SelAdd='{5}' where SelId= {6}";
                    Query = string.Format(Query, SName, SEmail, SPass, SDOB, SGen, SAdd , SellersList.SelectedRow.Cells[1].Text);
                    Con.SetData(Query);
                    ShowSellers();
                    Errmsg.InnerText = "Seller Updated!!!";
                    SNameTb.Value = "";
                    SEmailTb.Value = "";
                    PasswordTb.Value = "";
                    SDOBTb.Value = "";
                    GenCb.SelectedIndex = -1;
                    SAddressTb.Value = "";
                }

            }
            catch (Exception Ex)
            {
                Errmsg.InnerText = Ex.Message;
            }
        }

        protected void DeleteBtn_Click(object sender, EventArgs e)
        {
            if (SNameTb.Value == "" || SAddressTb.Value == "" || SEmailTb.Value == "")
            {
                Errmsg.InnerText = "Missing Data!!!";
            }
            else
            {
                string SName = SNameTb.Value;
                string SEmail = SEmailTb.Value;
                string SPass = PasswordTb.Value;
                string SDOB = SDOBTb.Value;
                string SGen = GenCb.SelectedItem.Value;
                string SAdd = SAddressTb.Value;
                string Query = "delete from  SellerTbl where SelId = {0}";
                Query = string.Format(Query, SellersList.SelectedRow.Cells[1].Text);
                Con.SetData(Query);
                ShowSellers();
                Errmsg.InnerText = "Seller Deleted!!!";
                SNameTb.Value = "";
                SEmailTb.Value = "";
                PasswordTb.Value = "";
                SDOBTb.Value = "";
                GenCb.SelectedIndex = -1;
                SAddressTb.Value = "";
            }
        }
    }
   }
