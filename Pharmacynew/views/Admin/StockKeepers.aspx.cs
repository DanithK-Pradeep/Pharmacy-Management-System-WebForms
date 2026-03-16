using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Pharmacynew
{
    public partial class StockKeepers : System.Web.UI.Page
    {
        Models.Functions Con;
        int Key = 0;

        protected void Page_Load(object sender, EventArgs e)
        {
            Con = new Models.Functions();
            if (!IsPostBack)
            {
                ShowKeepers();
            }
        }

        private void ShowKeepers()
        {
            string Query = "SELECT * FROM KeeperTbl";
            KeepersList.DataSource = Con.GetData(Query);
            KeepersList.DataBind();
        }

        protected void SaveBtn_Click(object sender, EventArgs e)
        {
            try
            {
                if (KeepNameTb.Value == "" || KeepEmailTb.Value == "" || KeepPasTb.Value == "")
                {
                    Errmsg.InnerText = "Missing Data!";
                }
                else
                {
                    string Name = KeepNameTb.Value;
                    string Email = KeepEmailTb.Value;
                    string Pass = KeepPasTb.Value;

                    string Query = "INSERT INTO KeeperTbl (KeepName, KeepEmail, KeepPas) VALUES ('{0}', '{1}', '{2}')";
                    Query = string.Format(Query, Name, Email, Pass);

                    Con.SetData(Query);
                    ShowKeepers();
                    Errmsg.InnerText = "Stock Keeper Added!";
                    ClearFields();
                }
            }
            catch (Exception ex)
            {
                Errmsg.InnerText = ex.Message;
            }
        }

        protected void KeepersList_SelectedIndexChanged(object sender, EventArgs e)
        {
            KeepNameTb.Value = KeepersList.SelectedRow.Cells[2].Text;
            KeepEmailTb.Value = KeepersList.SelectedRow.Cells[3].Text;
            KeepPasTb.Value = KeepersList.SelectedRow.Cells[4].Text;

            Key = Convert.ToInt32(KeepersList.SelectedRow.Cells[1].Text);
        }

        protected void EditBtn_Click(object sender, EventArgs e)
        {
            try
            {
                if (KeepNameTb.Value == "" || KeepEmailTb.Value == "" || KeepPasTb.Value == "")
                {
                    Errmsg.InnerText = "Missing Data!";
                }
                else
                {
                    string Name = KeepNameTb.Value;
                    string Email = KeepEmailTb.Value;
                    string Pass = KeepPasTb.Value;

                    string Query = "UPDATE KeeperTbl SET KeepName='{0}', KeepEmail='{1}', KeepPas='{2}' WHERE KeepId={3}";
                    Query = string.Format(Query, Name, Email, Pass, Key);

                    Con.SetData(Query);
                    ShowKeepers();
                    Errmsg.InnerText = "Stock Keeper Updated!";
                    ClearFields();
                }
            }
            catch (Exception ex)
            {
                Errmsg.InnerText = ex.Message;
            }
        }

        protected void DeleteBtn_Click(object sender, EventArgs e)
        {
            try
            {
                if (Key == 0)
                {
                    Errmsg.InnerText = "Select a Stock Keeper to delete.";
                }
                else
                {
                    string Query = "DELETE FROM KeeperTbl WHERE KeepId={0}";
                    Query = string.Format(Query, Key);

                    Con.SetData(Query);
                    ShowKeepers();
                    Errmsg.InnerText = "Stock Keeper Deleted!";
                    ClearFields();
                }
            }
            catch (Exception ex)
            {
                Errmsg.InnerText = ex.Message;
            }
        }

        private void ClearFields()
        {
            KeepNameTb.Value = "";
            KeepEmailTb.Value = "";
            KeepPasTb.Value = "";
            Key = 0;
        }
    }
}