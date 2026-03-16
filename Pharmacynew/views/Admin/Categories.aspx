<%@ Page Title="" Language="C#" MasterPageFile="~/views/Admin/Adminmaster.Master" AutoEventWireup="true" CodeBehind="Categories.aspx.cs" Inherits="Pharmacynew.views.Admin.Categories" %>
    <asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
     </asp:Content>
       <asp:Content ID="Content2" ContentPlaceHolderID="Mybody" runat="server">
         <div>
           <div class="row mt-5">
             <div class ="col-6">
               <div class="row mb-3">
                  <div class="col">
                     <input type="text" class="form-control" autocomplete="off" placeholder="Category Name" id="CatNameTb" runat="server"/>
                       </div>
                          </div>  

                             <div class="row">
                               <label id="Errmsg" class="text-danger" runat="server"></label>
                                 <div class ="col d-grid">
                                   <asp:Button ID="Editbtn" runat="server" Text="Edit" Cssclass="btn btn-success btn-block" OnClick="Editbtn_Click" /></div>

                              <div class ="col d-grid">
                                 <asp:Button ID="SaveBtn" runat="server" Text="Save"  CssClass="btn btn-primary btn-block" OnClick="SaveBtn_Click"  /> </div>

                              <div class ="col d-grid">
                                 <asp:Button ID="DeleteBtn" runat="server" Text="Delete" Cssclass="btn btn-danger btn-block" OnClick="DeleteBtn_Click"  /></div>
                               </div>                
                             </div> 
                           </div>
                         <div class ="col-md-8">
                       <h2> Category List</h2>
                     <asp:GridView ID="CategoryList" Cssclass="table table-success" runat="server" AutoGenerateSelectButton="True" OnSelectedIndexChanged="CategoryList_SelectedIndexChanged"></asp:GridView>
                   </div>
                 </div>
             </asp:Content>
