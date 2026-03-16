<%@ Page Title="" Language="C#" MasterPageFile="~/views/Admin/Adminmaster.Master" AutoEventWireup="true" CodeBehind="Home.aspx.cs" Inherits="Pharmacynew.views.Admin.Home" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .dashboard-card {
            border-radius: 15px;
            box-shadow: 0 4px 10px rgba(0, 0, 0, 0.1);
            transition: 0.3s;
        }

        .dashboard-card:hover {
            transform: translateY(-5px);
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="Mybody" runat="server">
    <div class="container mt-5">
        <div class="text-center mb-4">
            <h2 class="text-success">Welcome to the SPC Management System</h2>
            <p class="text-muted">Manage medicines, suppliers, stockkeepers, and place orders with ease.</p>
        </div>

        
        <div class="row mb-4">
            <div class="col-md-3">
                <div class="card dashboard-card bg-light">
                    <div class="card-body text-center">
                        <i class="fas fa-pills fa-2x text-success mb-2"></i>
                        <h5 class="card-title">Add Medicines</h5>
                        <a href="Medicine.aspx" class="btn btn-success btn-sm">Go</a>
                    </div>
                </div>
            </div>
            <div class="col-md-3">
                <div class="card dashboard-card bg-light">
                    <div class="card-body text-center">
                        <i class="fas fa-truck fa-2x text-primary mb-2"></i>
                        <h5 class="card-title">Suppliers</h5>
                        <a href="Suppliers.aspx" class="btn btn-primary btn-sm">Manage</a>
                    </div>
                </div>
            </div>
            <div class="col-md-3">
                <div class="card dashboard-card bg-light">
                    <div class="card-body text-center">
                        <i class="fas fa-shopping-cart fa-2x text-warning mb-2"></i>
                        <h5 class="card-title">Place Orders</h5>
                        <a href="Place Order.aspx" class="btn btn-warning btn-sm">Order</a>
                    </div>
                </div>
            </div>
            
        </div>

        
        <div class="row text-center">
            <div class="col-md-3">
                <div class="card text-white bg-success mb-3">
                    <div class="card-body">
                        <h5 class="card-title">Total Medicines</h5>
                        <asp:Label ID="MedicineCountLbl" runat="server" CssClass="h3"></asp:Label>
                    </div>
                </div>
            </div>
            <div class="col-md-3">
                <div class="card text-white bg-primary mb-3">
                    <div class="card-body">
                        <h5 class="card-title">Suppliers</h5>
                        <asp:Label ID="SupplierCountLbl" runat="server" CssClass="h3"></asp:Label>
                    </div>
                </div>
            </div>
            <div class="col-md-3">
                <div class="card text-white bg-warning mb-3">
                    <div class="card-body">
                        <h5 class="card-title">Orders Placed</h5>
                        <asp:Label ID="OrderCountLbl" runat="server" CssClass="h3"></asp:Label>
                    </div>
                </div>
            </div>
            <div class="col-md-3">
                <div class="card text-white bg-dark mb-3">
                    <div class="card-body">
                        <h5 class="card-title">Stock Keepers</h5>
                        <asp:Label ID="KeeperCountLbl" runat="server" CssClass="h3"></asp:Label>
                    </div>
                </div>
            </div>
        </div>
    </div>
</asp:Content>

