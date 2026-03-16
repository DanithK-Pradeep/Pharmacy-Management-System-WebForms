<%@ Page Title="" Language="C#" MasterPageFile="~/views/Admin/Adminmaster.Master" AutoEventWireup="true" CodeBehind="SearchDrugs.aspx.cs" Inherits="Pharmacynew.SearchDrugs" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="Mybody" runat="server">
    <div class="container-fluid">
        <div class="row mt-5">
            
            <div class="col-4">
                <div class="row mb-3">
                    <div class="col">
                        <input type="text" class="form-control" placeholder="Enter your search keyword" runat="server" id="SearchTb" />
                          </div>
                             </div>

             <div class="row mb-3">
                  <div class="col">
                        <asp:DropDownList ID="SearchTypeDd" runat="server" CssClass="form-control">
                            <asp:ListItem Text="Search by Name" Value="Name" />
                            <asp:ListItem Text="Search by Code" Value="Code" />
                            <asp:ListItem Text="Search by Category" Value="Category" />
                              </asp:DropDownList>
                                </div>
                                  </div>

                <div class="row">
                    <label class="text-danger" id="Errmsg" runat="server"></label>
                      <div class="col d-grid">
                        <asp:Button ID="SearchBtn" runat="server" Text="Search" CssClass="btn btn-primary btn-block" OnClick="SearchBtn_Click" />
                          </div>
                            <div class="col d-grid">
                              <asp:Button ID="ClearBtn" runat="server" Text="Clear" CssClass="btn btn-secondary btn-block" OnClick="ClearBtn_Click" />
                                </div>
                                  </div>
                                    </div>

            
                <div class="col-md-8">
                   <h2>Medicines List</h2>
                      <asp:GridView ID="DrugsGrid"
                              CssClass="table"
                              runat="server"
                              AutoGenerateColumns="False"
                              AutoGenerateSelectButton="False">
                    <Columns>
                        <asp:BoundField DataField="MedCode" HeaderText="Code" />
                        <asp:BoundField DataField="MedName" HeaderText="Name" />
                        <asp:BoundField DataField="MedPrice" HeaderText="Price" />
                        <asp:BoundField DataField="MedStock" HeaderText="Stock" />
                        <asp:BoundField DataField="MedExpDate" HeaderText="Expiry" />
                        <asp:BoundField DataField="Medcategory" HeaderText="Category" />
                    </Columns>
                </asp:GridView>
            </div>
        </div>
    </div>
</asp:Content>
