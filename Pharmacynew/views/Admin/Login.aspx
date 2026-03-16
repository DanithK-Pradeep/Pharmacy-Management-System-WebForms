<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="Pharmacynew.views.Admin.Login" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
       <link rel="stylesheet" href="../../Assets/Lib/css/bootstrap.min.css" />
          <style>
              body{
                   font-family:'Segoe UI', Tahoma, Geneva, Verdana, sans-serif;
                  }
          </style>
          </head>
          <body class="bg-success">
            <form id="form1" runat="server">
               <div class="container-fluid">
                  <div class="mb-3"></div>
                     <div class="row mt-5 mb-3">
                        <div class="col-md-4"></div>
                           <div class="col-md-4 bg-white p-4 rounded shadow">
                             <h5 class="text-center">SPC Management System</h5>
                               <div class="text-center mb-3">
                                <img src="../../Assets/images/3.png" height="90px" />
                              </div>

                             <div class="mb-3">
                                <label for="EmailTextBox" class="form-label">Email address</label>
                                  <asp:TextBox ID="EmailTb" runat="server" CssClass="form-control" />
                                    <div id="emailHelp" class="form-text">We'll never share your email with anyone else.</div>
                                 </div>

                             <div class="mb-3">
                                <label for="PasswordTextBox" class="form-label">Password</label>
                                  <asp:TextBox ID="PasswordTb" runat="server" TextMode="Password" CssClass="form-control" Text="Password" />
                                </div>

                             <div class="d-grid mb-3">
                                <div class="dropdown">
                                   <a class="btn btn-success dropdown-toggle" href="#" role="button" id="loginDropdown" data-bs-toggle="dropdown" aria-expanded="false">
                                      Select Other Users</a>          
                                      <ul class="dropdown-menu" aria-labelledby="loginDropdown">
                                         <li><a class="dropdown-item text-success" href="../PharmacyOrder/Login.aspx">Pharmacy Login</a></li>
                                            <li><a class="dropdown-item text-success" href="../Stockkeeper/Login.aspx">Stockkeeper Login</a></li>
                                         </ul>
                                       </div>
                                    </div>
                                        <div class="d-grid mb-3">
                                            <label id ="ErrMsg"  runat="server"></label>
                                        <asp:Button ID="LoginBtn" runat="server" Text="Login" CssClass="btn btn-success btn-block"  OnClick="LoginBtn_Click" />
                                     </div>
                        
                                 </div>
                              <div class="col-md-4"></div>
                           </div>
                         </div>
                      </form>
                    <script src="https://cdn.jsdelivr.net/npm/bootstrap@5.3.0/dist/js/bootstrap.bundle.min.js"></script>
                  </body>
                </html>
