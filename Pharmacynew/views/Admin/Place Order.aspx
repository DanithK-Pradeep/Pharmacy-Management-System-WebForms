<%@ Page Title="" Language="C#" MasterPageFile="~/views/Admin/Adminmaster.Master" AutoEventWireup="true" CodeBehind="Place Order.aspx.cs" Inherits="Pharmacynew.views.Admin.Order" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="Mybody" runat="server">
    
        <div class="container-fluid">
          <div class="row">
            
            <div class="col-md-6">
                <h4 class="text-success">Place Orders</h4>

                   <div class="row mb-3">
                    <div class="col">
                        <label class="h6 text-success">Medicine Code</label>
                          <input type="text" class="form-control" placeholder="Medicine Code" runat="server" id="MedCodeTb" autocomplete="off" />
                           </div>
                    <div class="col">
                        <label class="h6 text-success">Medicine Name</label>
                        <input type="text" class="form-control" placeholder="Medicine Name" runat="server" id="MedNameTb" autocomplete="off" />
                    </div>
                </div>

                <div class="row mb-3">
                    <div class="col">
                        <label class="h6 text-success">Medicine Category</label>
                        <input type="text" class="form-control" placeholder="Medicine Category" runat="server" id="MedCatTb" autocomplete="off" />
                    </div>
                    <div class="col">
                        <label class="h6 text-success">Medicine Quantity</label>
                        <input type="text" class="form-control" placeholder="Medicine Quantity" runat="server" id="MedQtyTb" autocomplete="off" />
                    </div>
                </div>

                <div class="row mb-3">
                    <div class="col">
                        <label class="h6 text-success">Supplier Company</label>
                          <asp:DropDownList runat="server" CssClass="form-control" ID="SupCb" AutoPostBack="true" OnSelectedIndexChanged="SupCb_SelectedIndexChanged"></asp:DropDownList>
                           </div>
                             <div class="col">
                               <label class="h6 text-success">Billing Date</label>
                                 <input type="date" class="form-control" runat="server" id="OrderDate" />
                                   </div>
                                     </div>

                <div class="row mt-3">
                    <label class="text-danger text-center" id="ErrMsg" runat="server"></label>
                       <div class="col d-grid">
                         <asp:Button ID="AddToBillBtn" runat="server" Text="Add To Bill" CssClass="btn btn-success btn-block" OnClick="AddToBillBtn_Click" />
                           </div>
                             <div class="col d-grid">
                               <asp:Button ID="ResetBtn" runat="server" Text="Reset" CssClass="btn btn-danger btn-block" OnClick="ResetBtn_Click" />
                                 </div>
                                   </div>

                <div class="row mt-4">
                    <div class="col">
                        <h2>Category List</h2>
                         <asp:GridView ID="MedicinesList" CssClass="table table-success" runat="server" AutoGenerateSelectButton="True" OnSelectedIndexChanged="MedicinesList_SelectedIndexChanged"></asp:GridView>
                          </div>
                            </div>
                              </div>

            
            <div class="col-md-6">
                <h4 class="text-success text-center">Order Details</h4>
                   <asp:GridView ID="BillDV" runat="server" CssClass="table table-success" AutoGenerateColumns="true"></asp:GridView>

                 <div class="row mt-3">
                    <div class="col-12 text-center">
                        <label class="h5 text-danger text-center" id="Label1" runat="server"></label>
                          <label class="h5 text-danger text-center" id="GrdTotalTb" runat="server"></label>
                           </div>
                              </div>

                <div class="row mt-3">
                    
                        <label class="text-danger text-center" id="ErrMsg1" runat="server"></label>
                          <div class="col d-grid">
                           <asp:Button ID="OrderBtn" runat="server" Text="Place Order" CssClass="btn btn-success btn-block" OnClick="OrderBtn_Click" />
                             </div>
                             <div class="col d-grid">
                        <asp:Button ID="ClearBtn" runat="server" Text="Clear" CssClass="btn text-white btn-warning btn-block" OnClick="ClearBtn_Click" />
                    </div>
                </div>
            </div>
        </div> 
    </div> 
</asp:Content>
