<%@ Page Title="" Language="C#" MasterPageFile="~/views/Admin/Adminmaster.Master" AutoEventWireup="true" CodeBehind="StockKeepers.aspx.cs" Inherits="Pharmacynew.StockKeepers" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="Mybody" runat="server">
    <div class="container-fluid">
        <div class="row mt-5">
            <div class="col-4">
                
                <div class="row mb-3">
                    <div class="col">
                        <input type="text" class="form-control" placeholder="Keeper Name" runat="server" id="KeepNameTb" />
                           </div>
                             <div class="col">
                                <input type="text" class="form-control" placeholder="Keeper Email" runat="server" id="KeepEmailTb" />
                                   </div>
                                      </div>

                <div class="row mb-3">
                    <div class="col">
                        <input type="text" class="form-control" placeholder="Keeper Password" runat="server" id="KeepPasTb" />
                          </div>
                            </div>

                
                <div class="row mb-3">
                    <label class="text-danger" id="Errmsg" runat="server"></label>
                       <div class="col d-grid">
                        <asp:Button ID="EditBtn" runat="server" Text="Edit" CssClass="btn btn-success btn-block" OnClick="EditBtn_Click" />
                          </div>
                            <div class="col d-grid">
                               <asp:Button ID="SaveBtn" runat="server" Text="Save" CssClass="btn btn-primary btn-block" OnClick="SaveBtn_Click" />
                                 </div>
                                   <div class="col d-grid">
                                      <asp:Button ID="DeleteBtn" runat="server" Text="Delete" CssClass="btn btn-danger btn-block" OnClick="DeleteBtn_Click" />
                                        </div>
                                          </div>
                                             </div>

            
                        <div class="col-md-8">
                    <h2>Stock Keeper List</h2>
                <asp:GridView ID="KeepersList" CssClass="table" runat="server" AutoGenerateSelectButton="True" OnSelectedIndexChanged="KeepersList_SelectedIndexChanged"></asp:GridView>
            </div>
        </div>
    </div>
</asp:Content>
