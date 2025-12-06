<%@ Page Title="" Language="C#" AutoEventWireup="true" CodeBehind="CFP.aspx.cs" Inherits="WebIPM.CFPT.CFP" %>
 

<!DOCTYPE html>
<html lang="en">
   <head>
   <title>carbon footprint</title>
      <meta charset="utf-8">
      <meta name="viewport" content="width=device-width, initial-scale=1">
      <link rel="stylesheet" href="../CFPT/css/bootstrap.min.css">
      <link rel="stylesheet" href="../CFPT/css/style.css">
      <script src="../CFPT/js/jquery.min.js"></script>
      <script src="../CFPT/js/popper.min.js"></script>
      <script src="../CFPT/js/bootstrap.min.js"></script>
     
       <style>
         body {
         background-image: url("images/background_bg.jpg");
         }
         label {
         display: inline-block;
         margin-bottom: 0.5rem;
         text-align: left !important;
         color: #000000bf;
         font-weight: normal;
         }
         .form-group {
         margin-bottom: 1rem;
         /* border: 1px solid #777; */
         border-radius: 10px;
        
         box-shadow: 0 0 15px 0 rgb(0 0 0 / 25%);
         background: #ffff;
         margin-right: 1rem;
         align-items: center;
         }
         .body_bg{
         background-image: linear-gradient(to right bottom, #6cbf49, #4da345, #32873f, #196c37, #02522d);
         background-repeat: no-repeat;
         background-size: cover;
         background-attachment: fixed;
         }
         .image_center{
         margin: 0 auto;
         display: flex;
         justify-content: center;
         }
         .shadow_web {
         -moz-box-shadow:none !important;
         -webkit-box-shadow: none !important;
         box-shadow: none !important;
         background: rgba(255, 255, 255, .75);
         } 
         .btn_center{
         margin: 0 auto;
         text-align: center;
         display: block;
         }
         .form-control{
         border: 1px solid #6cbf49;
         width: 83px;
         }
         .pad{
         padding-left:20px;
         }
          .bg1 {
              display: none;
          }
          #mnuNavigationipm {
              display: none;
          }
    .row.bg-dark.p-2.mt-3 {
    display: none;
}
    input#ContentPlaceHolder1_chkEdit {
    width: 25px;
    height: 25px;
    position:relative;
    top:2px;
}
     input#ContentPlaceHolder1_chkOfficeCFP {
    width: 20px;
    height: 20px;
    position:relative;
    top:4px;
}
     .imgsze{
         width:36px;
         height:36px;
       
     }
      fieldset.scheduler-border {
         border: 1px groove #198754 !important;
         padding: 0 1.4em 1.4em 1.4em !important;
         margin: 0 0 1.5em 0 !important;
         -webkit-box-shadow: 0px 0px 0px 0px #000;
         box-shadow: 0px 0px 0px 0px #000;
         margin-top: 30px !important;
         }
         legend.scheduler-border {
         font-size: 1.2em !important;
         font-weight: bold !important;
         text-align: left !important;
         width: auto;
         padding: 0 10px;
         border-bottom: none;
         margin-top: -15px;
         background-color: white;
         color: #198754;
         }
         .nopadding{
         padding-left:0px;
         padding-right:0px;
         }
         .row{
             margin-right: 0px;
         }
          input#chkEdit {
              width: 25px;
              height: 25px;
          }
          input#chkOfficeCFP {
              width: 25px;
              height: 25px;
          }
          .fldfnt {
              font-size: 13px;
          }
          .imgpd {
              padding-right: 8px;
              padding-left: 6px;
          }
          .col-sm-1{
              padding-right: 15px;
    padding-left: 15px;
          }
    </style>
       
       <script>
           function DataLoad() {
               var mnt = document.getElementById("<%=ddlMonth.ClientID%>").value;
               var user = document.getElementById("<%=ddlUser.ClientID%>").value;
               if (mnt == "---Select---") {
                   alert("Please Select Month-Year");
                   document.getElementById("<%=ddlMonth.ClientID%>").focus();
                   return false;
               }
               if (user== "---Select---") {
                   alert("Please Select UserID");
                   document.getElementById("<%=ddlUser.ClientID%>").focus();
                   return false;
               }
               return true;
           }

       function validatedata() {
            debugger;
            var fmem = document.getElementById("<%=txtfmembers.ClientID%>").value;
            //var lpg = document.getElementById("<%=txtLPG.ClientID%>").value;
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
            if (elec == "" && disl == "" && ptrl == "" && bus == "" && auto == "" && trn == "") {
                alert("Please enter any value..");
                document.getElementById("<%=txtElectric.ClientID%>").focus();
                return false;
            }
            return true;
        }
        function validPetrol() {
            debugger;
            var dd = document.getElementById("<%=txtPetrol.ClientID%>").value;
            //var curVal = document.activeElement.value;
            if (dd > 120) {
                alert("Please enter value below 120Ltrs");
                document.getElementById("<%=txtPetrol.ClientID%>").value = '';
                document.getElementById("<%=txtPetrol.ClientID%>").focus();
                return false;
            }
            return true;
        }
        function isNumber(evt) {
            //debugger;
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
        function validCheck(e) {
            var keyCode = (e.which) ? e.which : e.keyCode;
            if ((keyCode >= 48 && keyCode <= 57) || (keyCode == 8))
                return true;
            else if (keyCode == 46) {
                var curVal = document.activeElement.value;
                if (curVal != null && curVal.trim().indexOf('.') == -1)
                    return true;
                else
                    return false;
            }
            else
                return false;
        }
        
       </script>
 </head>
   <body>
       <form runat="server">
           <asp:ScriptManager runat="server" ID="scpmngr"></asp:ScriptManager>
           <asp:UpdatePanel ID="uppnl1" runat="server">
               <ContentTemplate>
                   <div class="container-fluid shadow_web con_top">
                       <div class="row">
                           <div class="col-sm-12 p-2" style="border-bottom: 1px solid red;">
                               <img src="images/iiclogo.png" class="float-left img-fluid" alt="iiclogo" style="margin-top: 6px;">
                               <img src="images/Iso.png" class="m-right float-right img-fluid" alt="Iso">
                           </div>
                       </div>

                       <div class="clearfix mt-3">
                           <span class="float-left">
                               <asp:Button ID="btnHome" class="btn btn-danger ml-4" runat="server" Text="Home" OnClick="btnHome_Click" />
                               <span class="form-check ml-4 mt-3" id="divofc" runat="server" visible="false">
                                   <asp:CheckBox class="form-check-input" runat="server" ID="chkOfficeCFP" AutoPostBack="true" OnCheckedChanged="chkOfficeCFP_CheckedChanged" />
                                   <label class="form-check-label ml-3" style="position: relative; top: 4px;">Office CFP</label>
                               </span>
                           </span>
                           <span class="" style="color: green; font-weight: bold; margin-left: 35% !important; position: relative; top: 5px; font-size: 25px;">Carbon FootPrint</span>
                           <%--<span class="float-center" style="color:green; font-weight:bold;">Carbon FootPrint</span>--%>
                           <span class="float-right">
                               <asp:Button ID="btnViewAll" class="btn btn-danger ml-2 mr-3" runat="server" Text="View All" OnClick="btnViewAll_Click" /></span>
                           <span class="float-right">
                               <img src="../Images/beta.png" />
                               Beta version</span>
                       </div>

                       <div id="divedit" visible="false" runat="server" style="margin-right: 0px; margin-left: 0px; height: 50px;" 
                           class="row mt-4 mb-3 justify-content-center  form-group">
                           <div class="form-inline">
                            
                               <label for="year" class="ml-2">Edit Month-Year:</label>
                               <asp:DropDownList class="form-control ml-2" AutoPostBack="true" OnSelectedIndexChanged="ddlMonth_SelectedIndexChanged"
                                   runat="server" ID="ddlMonth">
                               </asp:DropDownList>                            
                               <label for="" class="mt-2 ml-3">Department: </label>
                               <asp:DropDownList class="form-control ml-2" AutoPostBack="true" OnSelectedIndexChanged="ddlDepartment_SelectedIndexChanged"
                                   Style="margin-bottom: 7px;" runat="server" ID="ddlDepartment">
                               </asp:DropDownList>
                               <label for="month" class="ml-2">Emp ID:</label>
                               <asp:DropDownList class="form-control ml-2" runat="server" ID="ddlUser"></asp:DropDownList>
                               <asp:Button ID="btnLoadData" runat="server" CssClass="btn btn-secondary ml-4" 
                                   Text="Get Data" OnClick="btnLoadData_Click" OnClientClick="return DataLoad();" />                             
                           </div>
                       </div>
                     <div id="diveditUser" visible="false" runat="server" style="margin-right: 0px; margin-left: 0px; height: 50px;" 
                           class="row mt-4 mb-3 justify-content-center  form-group">
                           <div class="form-inline">                            
                               <label for="year" class="ml-2">Edit Month-Year:</label>
                               <asp:DropDownList class="form-control ml-2" AutoPostBack="true" OnSelectedIndexChanged="ddlMonth1_SelectedIndexChanged"
                                   runat="server" ID="ddlMonth1">
                               </asp:DropDownList>                           
                           </div>
                       </div>

                       <asp:HiddenField ID="hdnslno" runat="server" />
                       <div class="row mt-1">
                          <%-- official cfp--%>
                           <div class="col-sm-6 pad">
                               <fieldset class="scheduler-border fldfnt">
                                   <legend class="scheduler-border">Official Carbon Footprint </legend>
                                   <div class="form-group row mt-3" style="height: 45px;">
                                       <span class="col-sm-1">
                                           <img class="imgsze" src="../CFPT/images/family.png" /></span>
                                       <label for="" class="col-sm-4 col-form-label">
                                           Number of family members
                                       </label>
                                       <div class="row col-sm-7">
                                           <div class="col-sm-4">
                                               <asp:TextBox ID="txtfmembers" class="form-control" MaxLength="3" autocomplete="off" TabIndex="1" onkeypress="return isNumber(event)" placeholder="Number" runat="server"></asp:TextBox>
                                           </div>
                                           <div class="col-sm-2">
                                           </div>
                                       </div>
                                   </div>
                                   <div class="form-group row mt-2">
                                       <span class="col-sm-1">
                                           <img class="imgsze" src="images/electricity.png" /></span>
                                       <label for="" class="col-sm-4 col-form-label">
                                           Electricity consumption per month (kwh)
                                       </label>
                                       <div class="row col-sm-7">
                                           <div class="col-sm-4">
                                               <asp:TextBox ID="txtElectric" readonly class="form-control" MaxLength="3" autocomplete="off" TabIndex="1" onkeypress="return isNumber(event)" placeholder="Number" runat="server"></asp:TextBox>                                        
                                           </div>
                                           <div class="col-sm-8 mt-2">
                                                <asp:CheckBox id="chkwfhuser" OnCheckedChanged="chkwfhuser_CheckedChanged" AutoPostBack="true" runat="server" style="height: 20px;width: 20px;" />
                                                <label class="form-check-label" style="position: relative;">If working from home</label>
                                           </div>                                          
                                       </div>
                                   </div>
                                   <div class="form-group row" style="display:none;">
                                       <span class="col-sm-1">
                                           <img class="imgsze" src="images/cylinder.png" /></span>
                                       <label for="" class="col-sm-4 col-form-label">
                                           Number of LPG cylinders used per month
                                       </label>
                                       <div class="row col-sm-7">
                                           <div class="col-sm-4">
                                               <asp:TextBox ID="txtLPG" class="form-control" MaxLength="4" AutoPostBack="true" OnTextChanged="txtLPG_TextChanged" autocomplete="off" TabIndex="1" onkeypress="return validCheck(event)" placeholder="Number" runat="server"></asp:TextBox>
                                           </div>
                                           <div class="col-sm-2">
                                           </div>
                                       </div>
                                   </div>
                                   <div class="form-group row mt-2">
                                       <span class="col-sm-1">
                                           <img class="imgsze" src="images/petrol.png" /></span>
                                       <label for="" class="col-sm-4 col-form-label">
                                           Petrol consumption per month (Ltr)
                                       </label>
                                       <div class="row col-sm-7 align-items-center">
                                           <div class="col-sm-4">
                                               <asp:TextBox ID="txtPetrol" class="form-control" autocomplete="off" TabIndex="1" AutoPostBack="true" OnTextChanged="txtPetrol_TextChanged" onkeypress="return isNumber(event)" placeholder="Number" runat="server"></asp:TextBox>
                                           </div>
                                           <div class="col-sm-5">
                                               <label for="" class="col-form-label">
                                                   No of Persons
                                               </label>
                                           </div>
                                           <div class="col-sm-3" style="margin-left: -10px;">
                                               <asp:DropDownList class="form-control" runat="server" ID="ddlPetFM" Style="height: 35px;">
                                                   <asp:ListItem Text="1">1</asp:ListItem>
                                                   <asp:ListItem Text="2">2</asp:ListItem>
                                                   <asp:ListItem Text="3">3</asp:ListItem>
                                                   <asp:ListItem Text="4">4</asp:ListItem>
                                                   <asp:ListItem Text="5">5</asp:ListItem>
                                                   <asp:ListItem Text="6">6</asp:ListItem>
                                                   <asp:ListItem Text="7">7</asp:ListItem>
                                                   <asp:ListItem Text="8">8</asp:ListItem>
                                                   <asp:ListItem Text="9">9</asp:ListItem>
                                                   <asp:ListItem Text="10">10</asp:ListItem>
                                                   <asp:ListItem Text="0">0</asp:ListItem>
                                               </asp:DropDownList>
                                           </div>
                                       </div>
                                   </div>
                                   <div class="form-group row mt-2">
                                       <span class="col-sm-1">
                                           <img class="imgsze" src="images/fuel.png" /></span>
                                       <label for="" class="col-sm-4 col-form-label">
                                           Diesel consumption per month (Ltr)
                                       </label>
                                       <div class="row col-sm-7 align-items-center">
                                           <div class="col-sm-4">
                                               <asp:TextBox ID="txtDisel" class="form-control" autocomplete="off" TabIndex="1" AutoPostBack="true" OnTextChanged="txtDisel_TextChanged" onkeypress="return isNumber(event)" placeholder="Number" runat="server"></asp:TextBox>
                                           </div>
                                           <div class="col-sm-5">
                                               <label for="" class="col-form-label">
                                                   No of Persons
                                               </label>
                                           </div>
                                           <div class="col-sm-3" style="margin-left: -10px;">
                                               <asp:DropDownList class="form-control" runat="server" ID="ddldisFm" Style="height: 35px;">
                                                   <asp:ListItem Text="1" Value="1"></asp:ListItem>
                                                   <asp:ListItem Text="2">2</asp:ListItem>
                                                   <asp:ListItem Text="3">3</asp:ListItem>
                                                   <asp:ListItem Text="4">4</asp:ListItem>
                                                   <asp:ListItem Text="5">5</asp:ListItem>
                                                   <asp:ListItem Text="6">6</asp:ListItem>
                                                   <asp:ListItem Text="7">7</asp:ListItem>
                                                   <asp:ListItem Text="8">8</asp:ListItem>
                                                   <asp:ListItem Text="9">9</asp:ListItem>
                                                   <asp:ListItem Text="10">10</asp:ListItem>
                                                   <asp:ListItem Text="0">0</asp:ListItem>
                                               </asp:DropDownList>
                                           </div>
                                       </div>
                                   </div>
                                   <div class="form-group row mt-2">
                                       <span class="col-sm-1">
                                           <img class="imgsze" src="images/bus.png" /></span>
                                       <label for="" class="col-sm-4 col-form-label">
                                           Average distance travelled by bus per month (Kms)
                                       </label>
                                       <div class="row col-sm-7 align-items-center">
                                           <div class="col-sm-4">
                                               <asp:TextBox ID="txtBus" class="form-control" autocomplete="off" TabIndex="1" onkeypress="return isNumber(event)" placeholder="Number" runat="server"></asp:TextBox>
                                           </div>
                                           <div class="col-sm-5" style="display: none;">
                                               <label for="" class="col-form-label">
                                                   Number of Persons
                                               </label>
                                           </div>
                                           <div class="col-sm-3" style="display: none;">
                                               <asp:DropDownList class="form-control" runat="server" ID="ddlbusFM" Style="height: 35px;">
                                                   <asp:ListItem Text="1" Value="1"></asp:ListItem>
                                                   <asp:ListItem Text="2">2</asp:ListItem>
                                                   <asp:ListItem Text="3">3</asp:ListItem>
                                                   <asp:ListItem Text="4">4</asp:ListItem>
                                                   <asp:ListItem Text="5">5</asp:ListItem>
                                                   <asp:ListItem Text="6">6</asp:ListItem>
                                                   <asp:ListItem Text="7">7</asp:ListItem>
                                                   <asp:ListItem Text="8">8</asp:ListItem>
                                                   <asp:ListItem Text="9">9</asp:ListItem>
                                                   <asp:ListItem Text="10">10</asp:ListItem>
                                                   <asp:ListItem Text="0" Value="0"></asp:ListItem>
                                               </asp:DropDownList>
                                           </div>
                                       </div>
                                   </div>
                                   <div class="form-group row mt-2">
                                       <span class="col-sm-1">
                                           <img class="imgsze" src="images/train.png" /></span>
                                       <label for="" class="col-sm-4 col-form-label">
                                           Average distance travelled by Train per month (Kms)
                                       </label>
                                       <div class="row col-sm-7 align-items-center">
                                           <div class="col-sm-4">
                                               <asp:TextBox ID="txtMetro" class="form-control" autocomplete="off" TabIndex="1" onkeypress="return isNumber(event)" placeholder="Number" runat="server"></asp:TextBox>
                                           </div>
                                           <div class="col-sm-5" style="display: none;">
                                               <label for="" class="col-form-label">
                                                   Number of Persons
                                               </label>
                                           </div>
                                           <div class="col-sm-3" style="display: none;">
                                               <asp:DropDownList class="form-control" runat="server" ID="ddltrnFM" Style="height: 35px;">
                                                   <asp:ListItem Text="1" Value="1"></asp:ListItem>
                                                   <asp:ListItem Text="2">2</asp:ListItem>
                                                   <asp:ListItem Text="3">3</asp:ListItem>
                                                   <asp:ListItem Text="4">4</asp:ListItem>
                                                   <asp:ListItem Text="5">5</asp:ListItem>
                                                   <asp:ListItem Text="6">6</asp:ListItem>
                                                   <asp:ListItem Text="7">7</asp:ListItem>
                                                   <asp:ListItem Text="8">8</asp:ListItem>
                                                   <asp:ListItem Text="9">9</asp:ListItem>
                                                   <asp:ListItem Text="10">10</asp:ListItem>
                                                   <asp:ListItem Text="0" Value="0"></asp:ListItem>
                                               </asp:DropDownList>
                                           </div>
                                       </div>
                                   </div>
                                   <div class="form-group row mt-2">
                                       <span class="col-sm-1">
                                           <img class="imgsze" src="images/auto.png" /></span>
                                       <label for="" class="col-sm-4 col-form-label">
                                           Average distance travelled by Auto per month (Kms)
                                       </label>
                                       <div class="row col-sm-7 align-items-center">
                                           <div class="col-sm-4">
                                               <asp:TextBox ID="txtAuto" class="form-control" autocomplete="off" TabIndex="1" onkeypress="return isNumber(event)" placeholder="Number" runat="server"></asp:TextBox>
                                           </div>
                                           <div class="col-sm-5" style="display: none;">
                                               <label for="" class="col-form-label">
                                                   Number of Persons 
                                               </label>
                                           </div>
                                           <div class="col-sm-3" style="display: none;">
                                               <asp:DropDownList class="form-control" runat="server" ID="ddlAutoFM" Style="height: 35px;">
                                                   <asp:ListItem Text="1" Value="1"></asp:ListItem>
                                                   <asp:ListItem Text="2">2</asp:ListItem>
                                                   <asp:ListItem Text="3">3</asp:ListItem>
                                                   <asp:ListItem Text="4">4</asp:ListItem>
                                                   <asp:ListItem Text="5">5</asp:ListItem>
                                                   <asp:ListItem Text="6">6</asp:ListItem>
                                                   <asp:ListItem Text="7">7</asp:ListItem>
                                                   <asp:ListItem Text="8">8</asp:ListItem>
                                                   <asp:ListItem Text="9">9</asp:ListItem>
                                                   <asp:ListItem Text="10">10</asp:ListItem>
                                                   <asp:ListItem Text="0" Value="0"></asp:ListItem>
                                               </asp:DropDownList>
                                           </div>
                                       </div>
                                   </div>
                               </fieldset>
                           </div>
                         
                           <%-- Personal cfp--%>
                           <div class="col-sm-6 pad fldfnt">
                               <fieldset class="scheduler-border">
                                   <legend class="scheduler-border">Personal Carbon Footprint </legend>
                                   <div class="form-group row mt-3" style="height: 45px;">
                                       <span class="col-sm-1">
                                           <img class="imgsze" src="../CFPT/images/family.png" /></span>
                                       <label for="" class="col-sm-4 col-form-label">
                                           Number of family members
                                       </label>
                                       <div class="row col-sm-7">
                                           <div class="col-sm-4">
                                               <asp:TextBox ID="txtfmembers_off" class="form-control" MaxLength="3" autocomplete="off" TabIndex="1" onkeypress="return isNumber(event)" placeholder="Number" runat="server"></asp:TextBox>
                                           </div>
                                           <div class="col-sm-2">
                                           </div>
                                       </div>
                                   </div>
                                   <div class="form-group row">
                                       <span class="col-sm-1">
                                           <img class="imgsze" src="images/electricity.png" /></span>
                                       <label for="" class="col-sm-4 col-form-label">
                                           Electricity consumption per month (kwh)
                                       </label>
                                       <div class="row col-sm-7">
                                           <div class="col-sm-4">
                                               <asp:TextBox ID="txtElectric_off" class="form-control" MaxLength="3" autocomplete="off" TabIndex="1" onkeypress="return isNumber(event)" placeholder="Number" runat="server"></asp:TextBox>
                                           </div>
                                           <div class="col-sm-2">
                                           </div>
                                       </div>
                                   </div>
                                   <div class="form-group row">
                                       <span class="col-sm-1">
                                           <img class="imgsze" src="images/cylinder.png" /></span>
                                       <label for="" class="col-sm-4 col-form-label">
                                           Number of LPG cylinders used per month
                                       </label>
                                       <div class="row col-sm-7">
                                           <div class="col-sm-4">
                                               <asp:TextBox ID="txtLPG_off" class="form-control" MaxLength="4" AutoPostBack="true" OnTextChanged="txtLPG_TextChanged" autocomplete="off" TabIndex="1" onkeypress="return validCheck(event)" placeholder="Number" runat="server"></asp:TextBox>
                                           </div>
                                           <div class="col-sm-2">
                                           </div>
                                       </div>
                                   </div>
                                   <div class="form-group row">
                                       <span class="col-sm-1">
                                           <img class="imgsze" src="images/petrol.png" /></span>
                                       <label for="" class="col-sm-4 col-form-label">
                                           Petrol consumption per month (Ltr)
                                       </label>
                                       <div class="row col-sm-7 align-items-center">
                                           <div class="col-sm-4">
                                               <asp:TextBox ID="txtPetrol_off" class="form-control" autocomplete="off" AutoPostBack="true" onkeypress="return isNumber(event)" OnTextChanged="txtPetrol_off_TextChanged" placeholder="Number" runat="server"></asp:TextBox>
                                           </div>
                                           <div class="col-sm-5">
                                               <label for="" class="col-form-label">
                                                   No of Persons
                                               </label>
                                           </div>
                                           <div class="col-sm-3" style="margin-left: -10px;">
                                               <asp:DropDownList class="form-control" runat="server" ID="ddlPetFM_off" Style="height: 35px;">
                                                   <asp:ListItem Text="1">1</asp:ListItem>
                                                   <asp:ListItem Text="2">2</asp:ListItem>
                                                   <asp:ListItem Text="3">3</asp:ListItem>
                                                   <asp:ListItem Text="4">4</asp:ListItem>
                                                   <asp:ListItem Text="5">5</asp:ListItem>
                                                   <asp:ListItem Text="6">6</asp:ListItem>
                                                   <asp:ListItem Text="7">7</asp:ListItem>
                                                   <asp:ListItem Text="8">8</asp:ListItem>
                                                   <asp:ListItem Text="9">9</asp:ListItem>
                                                   <asp:ListItem Text="10">10</asp:ListItem>
                                                   <asp:ListItem Text="0">0</asp:ListItem>
                                               </asp:DropDownList>
                                           </div>
                                       </div>
                                   </div>
                                   <div class="form-group row">
                                       <span class="col-sm-1">
                                           <img class="imgsze" src="images/fuel.png" /></span>
                                       <label for="" class="col-sm-4 col-form-label">
                                           Diesel consumption per month (Ltr)
                                       </label>
                                       <div class="row col-sm-7 align-items-center">
                                           <div class="col-sm-4">
                                               <asp:TextBox ID="txtDisel_off" class="form-control" autocomplete="off" AutoPostBack="true" OnTextChanged="txtDisel_off_TextChanged" onkeypress="return isNumber(event)" placeholder="Number" runat="server"></asp:TextBox>
                                           </div>
                                           <div class="col-sm-5">
                                               <label for="" class="col-form-label">
                                                   No of Persons
                                               </label>
                                           </div>
                                           <div class="col-sm-3" style="margin-left: -10px;">
                                               <asp:DropDownList class="form-control" runat="server" ID="ddldisFm_off" Style="height: 35px;">
                                                   <asp:ListItem Text="1" Value="1"></asp:ListItem>
                                                   <asp:ListItem Text="2">2</asp:ListItem>
                                                   <asp:ListItem Text="3">3</asp:ListItem>
                                                   <asp:ListItem Text="4">4</asp:ListItem>
                                                   <asp:ListItem Text="5">5</asp:ListItem>
                                                   <asp:ListItem Text="6">6</asp:ListItem>
                                                   <asp:ListItem Text="7">7</asp:ListItem>
                                                   <asp:ListItem Text="8">8</asp:ListItem>
                                                   <asp:ListItem Text="9">9</asp:ListItem>
                                                   <asp:ListItem Text="10">10</asp:ListItem>
                                                   <asp:ListItem Text="0" Value="0"></asp:ListItem>
                                               </asp:DropDownList>
                                           </div>
                                       </div>
                                   </div>
                                   <div class="form-group row">
                                       <span class="col-sm-1">
                                           <img class="imgsze" src="images/bus.png" /></span>
                                       <label for="" class="col-sm-4 col-form-label">
                                           Average distance travelled by bus per month (Kms)
                                       </label>
                                       <div class="row col-sm-7 align-items-center">
                                           <div class="col-sm-4">
                                               <asp:TextBox ID="txtBus_off" class="form-control" autocomplete="off" TabIndex="1" onkeypress="return isNumber(event)" placeholder="Number" runat="server"></asp:TextBox>
                                           </div>
                                           <div class="col-sm-5">
                                               <label for="" class="col-form-label">
                                                   Number of Persons
                                               </label>
                                           </div>
                                           <div class="col-sm-3">
                                               <asp:DropDownList class="form-control" runat="server" ID="ddlbusFM_off" Style="height: 35px;">
                                                   <asp:ListItem Text="1" Value="1"></asp:ListItem>
                                                   <asp:ListItem Text="2">2</asp:ListItem>
                                                   <asp:ListItem Text="3">3</asp:ListItem>
                                                   <asp:ListItem Text="4">4</asp:ListItem>
                                                   <asp:ListItem Text="5">5</asp:ListItem>
                                                   <asp:ListItem Text="6">6</asp:ListItem>
                                                   <asp:ListItem Text="7">7</asp:ListItem>
                                                   <asp:ListItem Text="8">8</asp:ListItem>
                                                   <asp:ListItem Text="9">9</asp:ListItem>
                                                   <asp:ListItem Text="10">10</asp:ListItem>
                                                   <asp:ListItem Text="0" Value="0"></asp:ListItem>
                                               </asp:DropDownList>
                                           </div>
                                       </div>
                                   </div>
                                   <div class="form-group row">
                                       <span class="col-sm-1">
                                           <img class="imgsze" src="images/train.png" /></span>
                                       <label for="" class="col-sm-4 col-form-label">
                                           Average distance travelled by Train per month (Kms)
                                       </label>
                                       <div class="row col-sm-7 align-items-center">
                                           <div class="col-sm-4">
                                               <asp:TextBox ID="txtMetro_off" class="form-control" autocomplete="off" TabIndex="1" onkeypress="return isNumber(event)" placeholder="Number" runat="server"></asp:TextBox>
                                           </div>
                                           <div class="col-sm-5">
                                               <label for="" class="col-form-label">
                                                   Number of Persons
                                               </label>
                                           </div>
                                           <div class="col-sm-3">
                                               <asp:DropDownList class="form-control" runat="server" ID="ddltrnFM_off" Style="height: 35px;">
                                                   <asp:ListItem Text="1" Value="1"></asp:ListItem>
                                                   <asp:ListItem Text="2">2</asp:ListItem>
                                                   <asp:ListItem Text="3">3</asp:ListItem>
                                                   <asp:ListItem Text="4">4</asp:ListItem>
                                                   <asp:ListItem Text="5">5</asp:ListItem>
                                                   <asp:ListItem Text="6">6</asp:ListItem>
                                                   <asp:ListItem Text="7">7</asp:ListItem>
                                                   <asp:ListItem Text="8">8</asp:ListItem>
                                                   <asp:ListItem Text="9">9</asp:ListItem>
                                                   <asp:ListItem Text="10">10</asp:ListItem>
                                                   <asp:ListItem Text="0" Value="0"></asp:ListItem>
                                               </asp:DropDownList>
                                           </div>
                                       </div>
                                   </div>
                                   <div class="form-group row">
                                       <span class="col-sm-1">
                                           <img class="imgsze" src="images/auto.png" /></span>
                                       <label for="" class="col-sm-4 col-form-label">
                                           Average distance travelled by Auto per month (Kms)
                                       </label>
                                       <div class="row col-sm-7 align-items-center">
                                           <div class="col-sm-4">
                                               <asp:TextBox ID="txtAuto_off" class="form-control" autocomplete="off" TabIndex="1" onkeypress="return isNumber(event)" placeholder="Number" runat="server"></asp:TextBox>
                                           </div>
                                           <div class="col-sm-5">
                                               <label for="" class="col-form-label">
                                                   Number of Persons 
                                               </label>
                                           </div>
                                           <div class="col-sm-3">
                                               <asp:DropDownList class="form-control" runat="server" ID="ddlAutoFM_off" Style="height: 35px;">
                                                   <asp:ListItem Text="1" Value="1"></asp:ListItem>
                                                   <asp:ListItem Text="2">2</asp:ListItem>
                                                   <asp:ListItem Text="3">3</asp:ListItem>
                                                   <asp:ListItem Text="4">4</asp:ListItem>
                                                   <asp:ListItem Text="5">5</asp:ListItem>
                                                   <asp:ListItem Text="6">6</asp:ListItem>
                                                   <asp:ListItem Text="7">7</asp:ListItem>
                                                   <asp:ListItem Text="8">8</asp:ListItem>
                                                   <asp:ListItem Text="9">9</asp:ListItem>
                                                   <asp:ListItem Text="10">10</asp:ListItem>
                                                   <asp:ListItem Text="0" Value="0"></asp:ListItem>
                                               </asp:DropDownList>
                                           </div>
                                       </div>
                                   </div>
                               </fieldset>
                           </div>
                       </div>
                      
                       <div class="row sss mt-2">
                           <div class="col-sm-7" style="text-align: right;" id="divSave" runat="server">
                               <asp:Button ID="btnSave" class="btn btn-success " runat="server" TabIndex="2" Text="Save & Exit" OnClick="btnSave_Click" OnClientClick="return validate();" />
                               <asp:Button ID="btnClear" class="btn btn-success ml-4" runat="server" TabIndex="3" OnClick="btnClear_Click" Text="Cancel" />
                               <asp:Button ID="btnEdit" class="btn btn-success ml-2" Visible="false" runat="server" TabIndex="3" OnClick="btnEdit_Click" Text="Edit" />
                           </div>
                           <div class="col-sm-7" id="divUpdate" visible="false" runat="server" style="text-align: right;">
                               <asp:Button ID="btnUpdate" class="btn btn-success ml-2" runat="server" Text="Update" OnClick="btnUpdate_Click"
                                   OnClientClick="return validate();" />
                               <asp:Button ID="btnCancel" class="btn btn-secondary ml-4" runat="server" Text="Cancel" OnClick="btnCancel_Click" />
                           </div>
                           <div class="col-sm-5">
                               <span class="form-check ml-2">
                                   <asp:CheckBox class="form-check-input" runat="server" ID="chkEdit" OnCheckedChanged="chkEdit_CheckedChanged" AutoPostBack="true" />
                                   <label class="form-check-label ml-3" style="position: relative; top: 4px; font-size: 17px;">Edit Data</label>
                               </span>
                           </div>
                       </div>
                       
                       <div class="row mt-3">
                           <img src="images/carbon-footprint.png" class="p-0" style="width: 100%;">
                       </div>

                   </div>
               </ContentTemplate>
           </asp:UpdatePanel>
       </form>
 </body>
</html>

