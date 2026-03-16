<%@ Page Title="" Language="C#" MasterPageFile="~/views/Admin/Adminmaster.Master" AutoEventWireup="true" CodeBehind="Sellers.aspx.cs" Inherits="Pharmacynew.Sellers" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="Mybody" runat="server">
     <div class="container-fluid">
        <div class="row mt-5">
           <div class ="col-4">
              <div class="row mb-3">
                        <div class="col">
                           <input type="text" class="form-control" placeholder="Seller Name" runat="server" id="SNameTb"/>
                              </div>
                                 <div class="col">
                                   <input type="text" class="form-control" placeholder="Seller Email" runat="server" id="SEmailTb"/>
                                     </div>
                                       </div>
                                  

               <div class="row mb-3">
                        <div class="col">
                           <input type="text" class="form-control" placeholder="Seller Password" runat="server" id="PasswordTb"/>
                              </div>
                                 <div class="col">
                                    
                                      <input type="date" class="form-control" runat="server" id="SDOBTb"/>
                                         </div>
                                            </div>


                 <div class="row mb-3">
                        <div class="col">
                            <asp:dropdownlist runat="server" Cssclass="form-control" placeholder="Gender" ID="GenCb" >
                                <asp:ListItem Value="">Select Your Gender</asp:ListItem>
                                   <asp:ListItem>Male</asp:ListItem>
                                     <asp:ListItem>Female</asp:ListItem>
                                        </asp:dropdownlist>
                                           </div>


                        <div class="col">
                            
                                  <input type="text" class="form-control" placeholder="Seller Address" id="SAddressTb" runat="server"/>
                                     </div>
                                        </div> 

                         <div class="row">
                             <label class="text-danger" id="Errmsg" runat="server"></label>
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
                                      </div>


                        <div class ="col-md-8">
                           <h2> Sellers List</h2>
                              <asp:GridView ID="SellersList" Cssclass="table" runat="server" AutoGenerateSelectButton="True" OnSelectedIndexChanged="MedicineList_SelectedIndexChanged"></asp:GridView>
                                 </div>
                                   </div>
    
       
       
</asp:Content>
