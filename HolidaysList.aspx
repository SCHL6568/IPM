<%@ Page Title="" Language="C#" MasterPageFile="~/Master/WebIPM.Master" AutoEventWireup="true" CodeBehind="HolidaysList.aspx.cs" Inherits="WebIPM.CFPT.HolidaysList" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">

     <script src="../BootStrap/jquery-1.12.4.js" type="text/javascript"></script>
    <script src="../BootStrap/bootstrap.min.js" type="text/javascript"></script>
    <link href="../BootStrap/jquery-ui-1-12-0.css" rel="Stylesheet" type="text/css" />
    <script src="../BootStrap/jquery-ui-1-12-0.js" type="text/javascript"></script>

    <link rel="stylesheet" href="../BootStrap/jquery.dataTables.min.css">
    <script type="text/javascript" src="../BootStrap/jquery.dataTables.min.js"></script>
    <link href="../BootStrap/amdsWithoutTH.css" rel="stylesheet">

    <style>
        thead {
            color: #fff;
            background-color: rgb(191, 50, 43);
            border-color: #fff;
            font-weight: normal;
        }

        .table-striped tbody tr:nth-of-type(odd) {
            background-color: rgba(0,0,0,.05);
        }

        .table-bordered thead td, .table-bordered thead th {
            border-bottom-width: 1px;
        }

        table.dataTable thead th, table.dataTable thead td {
            border-bottom: 1px solid #111;
            padding: 6px;
        }

        table.dataTable tbody th, table.dataTable tbody td {
            padding: 5px;
        }

        .dataTables_wrapper .dataTables_paginate .paginate_button {
            padding: 1px;
        }

        table.dataTable.table-sm > thead > tr > th {
            padding-right: 25px;
            font-size: 15px;
        }

        .table-bordered {
            border: 1px solid #cbc5c5 !important;
        }
    </style>

    <script type="text/javascript">
        function bindFunc() {
            $(function () {
                $('.textdate').datepicker({
                    dateFormat: 'M-dd-yy',
                    changeMonth: true,
                    changeYear: true
                });
            });
        }
        $(function () {
            $('.textdate').datepicker({
                dateFormat: 'M-dd-yy',
                changeMonth: true,
                changeYear: true
            });
        });

    </script>

     <script type="text/javascript">

       function validate() {

       var holidayname = document.getElementById("<%=txtHolidayName.ClientID%>").value;
       var holidaydate = document.getElementById("<%=txtHolidayDate.ClientID%>").value;

           if (holidayname == "") {

           alert("Enter Holiday Name");
           document.getElementById('<%= txtHolidayName.ClientID%>').focus();
                return false;
            }
           if (holidaydate == "") {

                alert("Select Holiday Date");
                document.getElementById("<%=txtHolidayDate.ClientID%>").focus();
                return false;
            }

            return true;
        }

        function SaveButton() {
            if (validate()) {
                if (confirm('Do you want to Save this record?') == true)
                { }
                else {
                    return false;
                }
            }
            else {
                return false;
            }
        }

        function UpdateButton() {
            if (validate()) {
                if (confirm('Do you want to Update this record?') == true)
                { }
                else {
                    return false;
                }
            }
            else {
                return false;
            }
        }

        function DeleteButton() {
            if (validate()) {
                if (confirm('Are you sure, you want to delete this record..?') == true)
                { }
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
      <asp:UpdatePanel ID="pnlMaster" runat="server">
        <ContentTemplate>
             <script type="text/javascript">
                 Sys.Application.add_load(bindFunc);
             </script>

     <div class="container">
        <fieldset class="scheduler-border">
            <legend class="scheduler-border">Holidays List</legend>
            <div class="row mt-2">
                        <div class="col-lg-5 " style="text-align: right; margin-left: 80px;">
                            <asp:RadioButton ID="rbtSave" Checked="true" GroupName="process" runat="server" OnCheckedChanged="rbtSave_CheckedChanged" AutoPostBack="true" /><strong> Add Holiday List</strong>
                        </div>
                        <div class="col-lg-3 " style="text-align: right; margin-left: -13px;" id="divEditRadio" runat="server" visible="false" >
                            <asp:RadioButton ID="rbtEdit" GroupName="process" runat="server" OnCheckedChanged="rbtEdit_CheckedChanged" AutoPostBack="true" /><strong> Edit Holiday List</strong>
                        </div>
                    </div>

            <div class="row">
                <div class="col-sm-2"></div>
                <div class="col-sm-8">

                    <div class="card-body">
                        <asp:HiddenField ID="hdnID" runat="server" />
                         <asp:HiddenField ID="hdnhlid" runat="server" />
                        <div class="form-group row">
                            <label for="inputPassword" class="col-sm-4 col-form-label col-form-label-sm">
                                Financial Year : <span style="color: red">*</span>
                            </label>
                            <div class="col-sm-7">
                                <asp:DropDownList ID="ddlFinancialYear" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="ddlFinancialYear_SelectedIndexChanged">
                                    <asp:ListItem Value="---Please Select---">---Please Select---</asp:ListItem>
                                    <asp:ListItem Value="2022">2022</asp:ListItem>
                                    <asp:ListItem Value="2023">2023</asp:ListItem>
                                    <asp:ListItem Value="2024">2024</asp:ListItem>
                                    <asp:ListItem Value="2025">2025</asp:ListItem>
                                    <asp:ListItem Value="2026">2026</asp:ListItem>
                                </asp:DropDownList>
                            </div>
                        </div>
                        <div class="form-group row">
                            <label for="inputPassword" class="col-sm-4 col-form-label col-form-label-sm">
                                Holiday Name : <span style="color: red">*</span>
                            </label>
                            <div class="col-sm-7">
                                <asp:TextBox ID="txtHolidayName" runat="server" autocomplete="off" placeholder="Text" CssClass="form-control" AutoPostBack="true" OnTextChanged="txtHolidayName_TextChanged"></asp:TextBox>
                            </div>
                        </div>
                        <div class="form-group row">
                            <label for="inputPassword" class="col-sm-4 col-form-label col-form-label-sm">
                                Holiday Date : <span style="color: red">*</span>
                            </label>
                            <div class="col-sm-7">
                                <asp:TextBox ID="txtHolidayDate" runat="server" placeholder="Date" autocomplete="off" CssClass="form-control textdate"></asp:TextBox>
                            </div>
                        </div>
                    </div>

                    <div class="text-center">
                        <div class="col-sm-12 text-center mt-2" style="padding-left: 36px;" id="divSave" runat="server">
                            <asp:Button ID="btnSave" class="btn btn-primary" runat="server" Text="Save" OnClick="btnSave_Click" OnClientClick="return SaveButton();" />
                            <asp:Button ID="btnCancel" class="btn btn-primary" runat="server" Text="Cancel" OnClick="btnCancel_Click" />
                        </div>
                        <div class="col-sm-12 text-center mt-2" style="padding-left: 36px;" id="divEdit" runat="server" visible="false">
                            <asp:Button ID="btnUpdate" class="btn btn-primary" runat="server" OnClick="btnUpdate_Click" Text="Update" OnClientClick="return UpdateButton();" />
                            <asp:Button ID="btnDelete" class="btn btn-primary" runat="server" Text="Delete" OnClick="btnDelete_Click" OnClientClick="return DeleteButton();" />
                            <asp:Button ID="btnClear" class="btn btn-primary" runat="server" OnClick="btnClear_Click" Text="Cancel" />
                        </div>
                    </div>

                </div>
            </div>

            <%--Holidays List Details Grid--%>
            <div class="row mt-3">
                <div class="table-responsive">

                    <asp:GridView ID="gvwData" runat="server" OnPreRender="gvwData_PreRender" OnRowCommand="gvwData_RowCommand" AutoGenerateColumns="False"
                        CssClass="table table-striped table-bordered grid">
                        <HeaderStyle ForeColor="Black" />
                        <Columns>

                            <asp:TemplateField HeaderText="S.No." ControlStyle-CssClass="text-center" HeaderStyle-ForeColor="White">
                                <ItemTemplate>
                                    <asp:Label ID="lblRowNumber" Style="text-align: center;" Text='<%# Container.DataItemIndex + 1 %>'
                                        runat="server" />
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="ID" HeaderStyle-ForeColor="White" Visible="false">
                                <ItemTemplate>
                                    <asp:Label ID="lblID" Style="text-align: center;" Text='<%#Eval("ich_id") %>' runat="server" />
                                     <asp:Label ID="lblhlid" Style="text-align: center;" Text='<%#Eval("hlid") %>' runat="server" />
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Holiday Name" ControlStyle-CssClass="text-center" HeaderStyle-ForeColor="White">
                                <ItemTemplate>
                                    <asp:Label ID="gvwHolidayName" runat="server" Text='<%#Eval("holidayname") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Holiday Date" ControlStyle-CssClass="text-center" HeaderStyle-ForeColor="White">
                                <ItemTemplate>
                                    <asp:Label ID="gvwHolidayDate" runat="server" Text='<%#Eval("holidaydate", "{0:dd-MM-yyyy}") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Month_Year" ControlStyle-CssClass="text-center" HeaderStyle-ForeColor="White">
                                <ItemTemplate>
                                    <asp:Label ID="gvwMonthYear" runat="server" Text='<%#Eval("month_year") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Day Name" ControlStyle-CssClass="text-center" HeaderStyle-ForeColor="White">
                                <ItemTemplate>
                                    <asp:Label ID="gvwDayName" runat="server" Text='<%#Eval("dayname") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField ControlStyle-CssClass="text-center" HeaderText="Holiday List Edit" HeaderStyle-ForeColor="White">
                                <ItemTemplate>
                                    <asp:ImageButton ID="btnEdit" Width="28px" Height="28px" ImageUrl="../Images/user_edit.png" ToolTip="Edit Record"
                                        CommandName="EditButton" CommandArgument='<%#Container.DataItemIndex%>' runat="server" />
                                </ItemTemplate>
                            </asp:TemplateField>

                        </Columns>
                    </asp:GridView>
                </div>
            </div>
        </fieldset>
    </div>

 </ContentTemplate>

  <Triggers>
        <asp:AsyncPostBackTrigger ControlID="ddlFinancialYear" />
        <asp:AsyncPostBackTrigger ControlID="rbtSave" />
        <asp:AsyncPostBackTrigger ControlID="rbtEdit" />
     
         <asp:PostBackTrigger ControlID="btnSave" />
         <asp:PostBackTrigger ControlID="btnUpdate" />        
  </Triggers>
      </asp:UpdatePanel>

</asp:Content>
