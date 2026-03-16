<%@ Page Title="" Language="C#" MasterPageFile="~/views/Stockkeeper/KeeperMaster.Master" AutoEventWireup="true" CodeBehind="Stock.aspx.cs" Inherits="Pharmacynew.views.Stockkeeper.Stock" %>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="container-fluid">
        
        <div class="row mt-5">
            <div class="col-md-4">
                      <div class="row mb-3">
                        <div class="col">
                            <input type="text" class="form-control" placeholder="Medicine Code" runat="server" id="MedCodeTb" autocomplete="off"/></div>
                               <div class="col">
                                  <input type="text" class="form-control" placeholder="Medicine Name" runat="server" id="MedNameTb" autocomplete="off"/></div>
                                     </div>

                      <div class="row mb-3">
                         <div class="col">
                            <input type="text" class="form-control" placeholder="Medicine Price" runat="server" id="PriceTb" autocomplete="off"/></div>
                              <div class="col">
                                 <input type="text" class="form-control" placeholder="Medicine Stock" runat="server" id="QtyTb" autocomplete="off"/></div>
                                   </div>

                       <div class="row mb-3">
                          <div class="col">
                             <input type="date" class="form-control" placeholder="ExpireDate" runat="server" id="ExpDate"/></div>
                               <div class="col">
                                 <asp:dropdownlist runat="server" Cssclass="form-control" id="CatCb" OnSelectedIndexChanged="CatCb_SelectedIndexChanged"> </asp:dropdownlist></div>
                                  </div> 

                        <div class="row">
                             <label class="text-danger" runat="server" id="Errmsg"></label>
                               <div class ="col d-grid">
                                 <asp:Button ID="Editbtn" runat="server" Text="Edit" Cssclass="btn btn-success btn-block" OnClick="Editbtn_Click" />
                                   </div>

                        <div class ="col d-grid">
                                 <asp:Button ID="SaveBtn" runat="server" Text="Save" Cssclass="btn btn-primary btn-block" OnClick="SaveBtn_Click"  />
                                   </div>

                         <div class ="col d-grid">
                                 <asp:Button ID="DeleteBtn" runat="server" Text="Delete" Cssclass="btn btn-danger btn-block" OnClick="DeleteBtn_Click"  />
                                   </div>
                                    </div>
                                      </div>

                                     <div class ="col-8">
                                  <h2> Medicines List</h2>
                               <asp:GridView ID="MedicineList" Cssclass="table" runat="server" AutoGenerateSelectButton="True" OnSelectedIndexChanged="MedicineList_SelectedIndexChanged"></asp:GridView>
                            </div>
                         </div>
                      </div>
        
</asp:Content>