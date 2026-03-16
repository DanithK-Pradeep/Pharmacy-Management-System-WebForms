<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="Pharmacynew.views.Stockkeeper.Login" %>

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
                          <h5 class="text-center">Pharmacy Management System</h5>
                            <div class="text-center mb-3">
                              <img src="../../Assets/images/3.png" height="100px"/>
                               </div>

                    <div class="mb-3">
                        <label for="EmailTb" class="form-label">Email address</label>
                          <input type="email"  runat="server" class="form-control" id="EmailTb" autocomplete="off" aria-describedby ="emailHelp" />
                            <div id="emailHelp" class="form-text">We'll never share your email with anyone else.</div>
                              </div>

                    <div class="mb-3">
                        <label for="PasswordTextBox" class="form-label">Password</label>
                          <input type="password"  runat="server" class="form-control" id="PasswordTb" autocomplete="off" />
                            </div>

                    <div class="d-grid mb-3">
                        <label id ="ErrMsg" class="table-danger" runat="server"></label>
                          <a href ="../Admin/Login.aspx" class="text-success">Admin</a>
                        <asp:Button ID="LoginBtn" runat="server" Text="Login" CssClass="btn btn-success btn-block" OnClick="LoginBtn_Click" />
                      </div>
                   </div>
                <div class="col-md-4"></div>
            </div>
        </div>
    </form>
  </body>
</html>
