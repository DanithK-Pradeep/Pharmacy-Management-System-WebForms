using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Pharmacynew.views.Admin
{
    public partial class Categories : System.Web.UI.Page
    {
        Models.Functions Con;
        protected void Page_Load(object sender, EventArgs e)
        {
            Con = new Models.Functions();
            if(!IsPostBack)
            {
                ShowCategories();
            }
            


        }
        private void ShowCategories()
        {
            string Query = "Select CatId as Number ,CatName as[Category names] from CategoryTbl";
            CategoryList.DataSource = Con.GetData(Query);
            CategoryList.DataBind();
        }
        protected void SaveBtn_Click(object sender, EventArgs e)
        {
            try
            {
                if (CatNameTb.Value == "")
                {
                    Errmsg.InnerText = "Missing Data!!!";
                }
                else
                {
                    string Catname = CatNameTb.Value;
                    string Query = "insert into categoryTbl values ('{0}')";
                    Query = string.Format(Query, Catname);
                    Con.SetData(Query);
                    ShowCategories();
                    Errmsg.InnerText = "Category Added!!!";
                    CatNameTb.Value = "";
                }

            }
            catch(Exception Ex)
            {
                Errmsg.InnerText = Ex.Message;
            }
        
        }

        protected void CategoryList_SelectedIndexChanged(object sender, EventArgs e)
        {
            CatNameTb.Value = CategoryList.SelectedRow.Cells[2].Text;
        }

        protected void Editbtn_Click(object sender, EventArgs e)
        {
            try
            {
                if (CatNameTb.Value == "")
                {
                    Errmsg.InnerText = "Missing Data!!!";
                }
                else
                {
                    string Catname = CatNameTb.Value;
                    string Query = "update categoryTbl set CatName = '{0}' where CatId = '{1}'";
                    Query = string.Format(Query, Catname, CategoryList.SelectedRow.Cells[1].Text);
                    Con.SetData(Query);
                    ShowCategories();
                    Errmsg.InnerText = "Category Updated!!!";
                    CatNameTb.Value = "";
                }

            }
            catch (Exception Ex)
            {
                Errmsg.InnerText = Ex.Message;
            }
        }

        protected void DeleteBtn_Click(object sender, EventArgs e)
        {
            try
            {
                if (CatNameTb.Value == "")
                {
                    Errmsg.InnerText = "Missing Data!!!";
                }
                else
                {
                    string Catname = CatNameTb.Value;
                    string Query = "delete from CategoryTbl  where CatId = '{0}'";
                    Query = string.Format(Query, CategoryList.SelectedRow.Cells[1].Text);
                    Con.SetData(Query);
                    ShowCategories();
                    Errmsg.InnerText = "Category Deleted!!!";
                    CatNameTb.Value = "";
                }

            }
            catch (Exception Ex)
            {
                Errmsg.InnerText = Ex.Message;
            }
        }
    }
}