<%@ Page Title="" Language="C#" MasterPageFile="~/Master/WebIPM.Master" AutoEventWireup="true" CodeBehind="CarbonFootPrint.aspx.cs" 
    Inherits="WebIPM.CFPT.CarbonFootPrint" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <title>carbon footprint</title>
      <meta charset="utf-8">
      <meta name="viewport" content="width=device-width, initial-scale=1">
      <link rel="stylesheet" href="../CFPT/css/bootstrap.min.css">
      <link rel="stylesheet" href="../CFPT/css/style.css">
      <script src="../CFPT/js/jquery.min.js"></script>
      <script src="../CFPT/js/popper.min.js"></script>
      <script src="../CFPT/js/bootstrap.min.js"></script>

    <style>
        label {
            display: inline-block;
            margin-bottom: 0.5rem;
            text-align: left !important;
            color: #000000bf;
            font-weight: normal;
        }

        .nopaddig_1 {
            padding-left: 0px;
            padding-right: 0px;
        }

        .mrgn_top {
            margin-top: 4px;
        }

        .form-group {
            margin-bottom: 1rem;
            /* border: 1px solid #777; */
            border-radius: 10px;
            padding: 0.25rem 1rem;
            box-shadow: 0 0 15px 0 rgb(0 0 0 / 25%);
            background: #ffff;
            margin-right: 1rem;
            align-items: center;
        }

        .body_bg {
            background-image: linear-gradient(to right bottom, #6cbf49, #4da345, #32873f, #196c37, #02522d);
            background-repeat: no-repeat;
            background-size: cover;
            background-attachment: fixed;
        }

        .image_center {
            margin: 0 auto;
            display: flex;
            justify-content: center;
        }

        .shadow_web {
            -moz-box-shadow: none !important;
            -webkit-box-shadow: none !important;
            box-shadow: none !important;
            background: #fff;
        }

        .btn_center {
            margin: 0 auto;
            text-align: center;
            display: block;
        }

        .form-control {
            border: 1px solid #6cbf49;
        }

        .bg1 {
            display: none;
        }

        #mnuNavigationipm {
            display: none;
        }
    </style>

<script>
    function validatedata() {
        debugger;
        var fmem = document.getElementById("<%=txtfmembers.ClientID%>").value;
        var lpg= document.getElementById("<%=txtLPG.ClientID%>").value;
        var disl = document.getElementById("<%=txtDisel.ClientID%>").value;
        var ptrl = document.getElementById("<%=txtPetrol.ClientID%>").value;
        var elec = document.getElementById("<%=txtElectric.ClientID%>").value;
        var bus = document.getElementById("<%=txtBus.ClientID%>").value;
        var auto = document.getElementById("<%=txtAuto.ClientID%>").value;
        var trn = document.getElementById("<%=txtMetro.ClientID%>").value;
        
        if (fmem == "") {
            alert("Enter family members value");
            document.getElementById("<%=txtfmembers.ClientID%>").focus();
            return false;
        }

        if (lpg == "" && elec == "" && disl == "" && ptrl == "" && bus == "" && auto == "" && trn == "") {
            alert("Please enter any value..");
            document.getElementById("<%=txtElectric.ClientID%>").focus();
            return false;
        }
        return true;
    }
    function isNumber(evt) {
        evt = (evt) ? evt : window.event;
        var charCode = (evt.which) ? evt.which : evt.keyCode;
        if (charCode > 31 && (charCode < 48 || charCode > 57)) {
            return false;
        }
        return true;
    }
    function validate() {
        if (validatedata()) {
            if (confirm('Do you want to Save this record?') == true) { }
            else {
                return false;
            }
        }
        else {
            return false;
        }
    }

</script>

</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
     <asp:UpdatePanel ID="uppnl1" runat="server">
          <ContentTemplate>
    <div class="body_bg">
   <div class="container shadow_web con_top">
        
         <div class="row body_bg mt-4">
            <div class="col-sm-6">
               <img class="img-fluid px-5 image_center" src="../CFPT/images/new.jpg" alt="carbon-footprint">
            </div>
             <div class="col-sm-6">
                 <div class="form-group row">
                     <span class="col-sm-2 nopaddig_1">
                         <img src="images/family.png" /></span>
                     <label for="" class="col-sm-6 col-form-label nopaddig_1">
                         Number of family members
                     </label>
                     <div class="row col-sm-4 mrgn_top">
                         <div class="col-sm-12 nopaddig_1">
                             <asp:TextBox ID="txtfmembers" class="form-control" MaxLength="3" autocomplete="off" TabIndex="1" onkeypress="return isNumber(event)" placeholder="Number" runat="server"></asp:TextBox>
                         </div>
                     </div>
                 </div>
                 <div class="form-group row">
                     <span class="col-sm-2 nopaddig_1">
                         <img src="images/electricity.png" /></span>
                     <label for="" class="col-sm-6 col-form-label nopaddig_1">
                         Electricity consumption per month(Kwh)
                     </label>
                     <div class="row col-sm-4 mrgn_top">
                         <div class="col-sm-12 nopaddig_1">
                             <asp:TextBox ID="txtElectric" class="form-control" MaxLength="3" autocomplete="off" TabIndex="1" onkeypress="return isNumber(event)" placeholder="Number" runat="server"></asp:TextBox>
                         </div>
                     </div>
                 </div>
                 <div class="form-group row">
                     <span class="col-sm-2 nopaddig_1">
                         <img src="images/cylinder.png" /></span>
                     <label for="" class="col-sm-6 col-form-label nopaddig_1">
                         Number of LPG cylinders used per month(Kgs)
                     </label>
                     <div class="row col-sm-4 mrgn_top">
                         <div class="col-sm-12 nopaddig_1">
                             <asp:TextBox ID="txtLPG" class="form-control" MaxLength="3" autocomplete="off" TabIndex="1" onkeypress="return isNumber(event)" placeholder="Number" runat="server"></asp:TextBox>
                         </div>
                     </div>
                 </div>
                 <div class="form-group row">
                     <span class="col-sm-2 nopaddig_1">
                         <img src="images/fuel.png" /></span>
                     <label for="" class="col-sm-6 col-form-label nopaddig_1">
                         Diesel consumption per month(Lts)
                     </label>
                     <div class="row col-sm-4 mrgn_top">
                         <div class="col-sm-12 nopaddig_1">
                             <asp:TextBox ID="txtDisel" class="form-control" MaxLength="3" autocomplete="off" TabIndex="1" onkeypress="return isNumber(event)" placeholder="Number" runat="server"></asp:TextBox>
                             <asp:DropDownList class="form-control" runat="server" ID="ddldisFm">
                                <asp:ListItem Text="1" Value="1"></asp:ListItem>
                                 <asp:ListItem Text="2">2</asp:ListItem>
                                 <asp:ListItem Text="3">3</asp:ListItem>
                                 <asp:ListItem Text="4">4</asp:ListItem>
                             </asp:DropDownList>
                         </div>
                     </div>
                 </div>
                 <div class="form-group row">
                     <span class="col-sm-2 nopaddig_1">
                         <img src="images/fuel.png" /></span>
                     <label for="" class="col-sm-6 col-form-label nopaddig_1">
                         Petrol consumption per month(Lts)
                     </label>
                     <div class="row col-sm-4 mrgn_top">
                         <div class="col-sm-12 nopaddig_1">
                             <asp:TextBox ID="txtPetrol" class="form-control" MaxLength="3" autocomplete="off" TabIndex="1" onkeypress="return isNumber(event)" placeholder="Number" runat="server"></asp:TextBox>
                             <asp:DropDownList class="form-control" runat="server" ID="ddlPetFM">
                                <asp:ListItem Text="1" Value="1"></asp:ListItem>
                                 <asp:ListItem Text="2">2</asp:ListItem>
                                 <asp:ListItem Text="3">3</asp:ListItem>
                                 <asp:ListItem Text="4">4</asp:ListItem>
                             </asp:DropDownList>
                         </div>
                     </div>
                 </div>
                 <div class="form-group row">
                     <span class="col-sm-2 nopaddig_1">
                         <img src="images/bus.png" /></span>
                     <label for="" class="col-sm-6 col-form-label nopaddig_1">
                         Average distance travelled daily by bus(Kms)
                     </label>
                     <div class="row col-sm-4 mrgn_top">
                         <div class="col-sm-12 nopaddig_1">
                             <asp:TextBox ID="txtBus" class="form-control" MaxLength="3" autocomplete="off" TabIndex="1" onkeypress="return isNumber(event)" placeholder="Number" runat="server"></asp:TextBox>
                             <asp:DropDownList class="form-control" runat="server" ID="ddlbusFM">
                               <asp:ListItem Text="1" Value="1"></asp:ListItem>
                                 <asp:ListItem Text="2">2</asp:ListItem>
                                 <asp:ListItem Text="3">3</asp:ListItem>
                                 <asp:ListItem Text="4">4</asp:ListItem>
                             </asp:DropDownList>
                         </div>
                     </div>
                 </div>
                 <div class="form-group row">
                     <span class="col-sm-2 nopaddig_1">
                         <img src="images/auto.png" /></span>
                     <label for="" class="col-sm-6 col-form-label nopaddig_1">
                         Average distance travelled daily by Auto(Kms)
                     </label>
                     <div class="row col-sm-4 mrgn_top">
                         <div class="col-sm-12 nopaddig_1">
                             <asp:TextBox ID="txtAuto" class="form-control" MaxLength="3" autocomplete="off" TabIndex="1" onkeypress="return isNumber(event)" placeholder="Number" runat="server"></asp:TextBox>
                             <asp:DropDownList class="form-control" runat="server" ID="ddlAutoFM">
                                 <asp:ListItem Text="1" Value="1"></asp:ListItem>
                                 <asp:ListItem Text="2">2</asp:ListItem>
                                 <asp:ListItem Text="3">3</asp:ListItem>
                                 <asp:ListItem Text="4">4</asp:ListItem>
                             </asp:DropDownList>
                         </div>
                     </div>
                 </div>
                 <div class="form-group row">
                     <span class="col-sm-2 nopaddig_1">
                         <img src="images/train.png" /></span>
                     <label for="" class="col-sm-6 col-form-label nopaddig_1">
                         Average distance travelled daily by Train(Kms)
                     </label>
                     <div class="row col-sm-4 mrgn_top">
                         <div class="col-sm-12 nopaddig_1">
                             <asp:TextBox ID="txtMetro" class="form-control" MaxLength="3" autocomplete="off" TabIndex="1" onkeypress="return isNumber(event)" placeholder="Number" runat="server"></asp:TextBox>
                             <asp:DropDownList class="form-control" runat="server" ID="ddltrnFM">
                                 <asp:ListItem Text="1" Value="1"></asp:ListItem>
                                 <asp:ListItem Text="2">2</asp:ListItem>
                                 <asp:ListItem Text="3">3</asp:ListItem>
                                 <asp:ListItem Text="4">4</asp:ListItem>
                             </asp:DropDownList>
                         </div>
                     </div>
                 </div>

                 <div class="col-sm-12 text-center mt-3 mb-3" id="divSave" runat="server">
                     <asp:Button ID="btnSave" class="btn btn-success ml-2" runat="server" TabIndex="2" Text="Calculate" OnClick="btnSave_Click" OnClientClick="return validate();" />
                     <asp:Button ID="btnClear" class="btn btn-secondary ml-2" runat="server" TabIndex="3" OnClick="btnClear_Click" Text="Cancel" />
                 <asp:Button ID="btnViewChart" class="btn btn-primary ml-2" runat="server" TabIndex="3" OnClick="btnViewChart_Click" Text="View Chart" />

                     </div>
                 <div class="col-sm-12 text-center mt-3" id="divUpdate" runat="server" visible="false">
                     <asp:Button ID="btnUpdate" class="btn btn-success ml-2" runat="server" Text="Calculate" OnClick="btnUpdate_Click" OnClientClick="return validate();" />
                     <asp:Button ID="btnCancel" class="btn btn-secondary ml-2" runat="server" Text="Cancel" OnClick="btnCancel_Click" />
                 </div>
             </div>
         </div>               
      </div>
        </div>
              </ContentTemplate>
         </asp:UpdatePanel>
</asp:Content>
