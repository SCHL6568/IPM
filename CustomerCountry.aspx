<%@ Page Title="" Language="C#" MasterPageFile="~/Master/WebIPM.Master" AutoEventWireup="true" CodeBehind="CustomerCountry.aspx.cs" Inherits="WebIPM.CFPT.CustomerCountry" %>


<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">

    <meta charset="utf-8">
    <meta name="viewport" content="width=device-width, initial-scale=1">

    <script src="../BootStrap/jquery-1.12.4.js" type="text/javascript"></script>
    <script src="../BootStrap/bootstrap.min.js" type="text/javascript"></script>
    <link href="../BootStrap/jquery-ui-1-12-0.css" rel="Stylesheet" type="text/css" />
    <script src="../BootStrap/jquery-ui-1-12-0.js" type="text/javascript"></script>
    <script type="text/javascript" src="../BootStrap/jquery.dataTables.min.js"></script>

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

    <script>
        $(document).ready(function () {
            $('#<%=gvwData.ClientID%>').dataTable();
        });
    </script>

    <script type="text/javascript">

        function validate() {

            var countrycode = document.getElementById("<%=txtCountryCode.ClientID%>").value;
            var countryname = document.getElementById("<%=txtCountryName.ClientID%>").value;
            var isdcode = document.getElementById("<%=txtISDCode.ClientID%>").value;
            <%--var description = document.getElementById("<%=txtDescription.ClientID%>").value;--%>

            if (countrycode == "") {
                alert("Enter Country Code");
                document.getElementById('<%= txtCountryCode.ClientID%>').focus();
                return false;
            }
            if (countryname == "") {
                alert("Enter Country Name");
                document.getElementById("<%=txtCountryName.ClientID%>").focus();
                return false;
            }
            if (isdcode == "") {
                alert("Enter ISD Code");
                document.getElementById("<%=txtISDCode.ClientID%>").focus();
                return false;
            }
            <%--if (description == "") {
                alert("Enter Description");
                document.getElementById("<%=txtDescription.ClientID%>").focus();
                return false;
            }--%>

            return true;
        }

    </script>

    <script type="text/javascript">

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

    <script type="text/javascript">

        $(document).ready(function () {

            $("#<%=txtCountryCode.ClientID %>").change(function () {

                var countrycode = document.getElementById('<%= txtCountryCode.ClientID %>').value;

                $.ajax({
                    type: "POST",
                    url: 'CustomerCountry.aspx/CustomerCountryCodeUnique',
                    data: '{countrycode: "' + $.trim(countrycode) + '"}',
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: OnSuccess,
                    failure: function (response) {
                        alert(response);
                    },
                    error: function (xhr, status, error) {
                        alert(xhr.responseText);
                    }
                });

                function OnSuccess(test) {

                    if (test.d == "True") {
                        alert("Country Code Already Exists");

                        document.getElementById('<%= txtCountryCode.ClientID %>').value = "";
                        document.getElementById('<%= txtCountryCode.ClientID %>').focus();
                    }
                }
            });
        });

    </script>

</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <div class="container">

        <div>
            <fieldset class="scheduler-border">
                <legend class="scheduler-border">Customer Country</legend>

                <div class="row mt-2">
                    <div class="col-lg-5" style="text-align: left; margin-left: 180px;">
                        <label class="radio-inline">
                            <asp:RadioButton ID="rbtSave" Checked="true" GroupName="process" runat="server" OnCheckedChanged="rbtSave_CheckedChanged" AutoPostBack="true" /><strong> Add Customer Country</strong></label>
                    </div>
                    <div class="col-lg-5" id="divEditRadio" style="text-align: right; margin-left: -180px;" runat="server" >
                        <label class="radio-inline">
                            <asp:RadioButton ID="rbtEdit" GroupName="process" runat="server" OnCheckedChanged="rbtEdit_CheckedChanged" AutoPostBack="true" /><strong> Edit Customer Country</strong></label>
                    </div>
                </div>

                <div class="container">
                    <div class="row mt-3">
                        <div class="col-sm-2"></div>
                        <div class="col-sm-8">

                            <div class="form-group row">
                                <label for="" class="col-sm-5 col-form-label">Country Code* :</label>
                                <div class="col-sm-6">
                                    <asp:TextBox ID="txtCountryCode" runat="server" placeholder="Text" MaxLength="2" autocomplete="off" CssClass="form-control"></asp:TextBox>
                                </div>
                            </div>
                            <div class="form-group row">
                                <label for="" class="col-sm-5 col-form-label">Country Name* :</label>
                                <div class="col-sm-6">
                                    <asp:TextBox ID="txtCountryName" runat="server" placeholder="Text" autocomplete="off" CssClass="form-control"></asp:TextBox>
                                </div>
                            </div>
                            <div class="form-group row">
                                <label for="" class="col-sm-5 col-form-label">ISD Code* :</label>
                                <div class="col-sm-6">
                                    <asp:TextBox ID="txtISDCode" runat="server" placeholder="Text" MaxLength="5" autocomplete="off" CssClass="form-control"></asp:TextBox>
                                </div>
                            </div>
                            <div class="form-group row">
                                <label for="" class="col-sm-5 col-form-label">Description : </label>
                                <div class="col-sm-6">
                                    <asp:TextBox ID="txtDescription" runat="server" TextMode="MultiLine" placeholder="Text" CssClass="form-control">
                                    </asp:TextBox>
                                </div>
                            </div>

                        </div>
                    </div>

                    <div class="card-footer text-center">
                        <div class="col-sm-12 text-center mt-2" style="padding-left: 36px;" id="divSave" runat="server">
                            <asp:Button ID="btnSave" class="btn btn-danger" runat="server" Text="Save" OnClick="btnSave_Click" OnClientClick="return SaveButton();" />
                            <asp:Button ID="btnCancel" class="btn btn-danger" runat="server" Text="Cancel" OnClick="btnCancel_Click" />
                        </div>
                        <div class="col-sm-12 text-center mt-2" style="padding-left: 36px;" id="divEdit" runat="server" visible="false">
                            <asp:Button ID="btnUpdate" class="btn btn-danger" runat="server" OnClick="btnUpdate_Click" Text="Update" OnClientClick="return UpdateButton();" />
                            <asp:Button ID="btnDelete" class="btn btn-danger" runat="server" Text="Delete" OnClick="btnDelete_Click" OnClientClick="return confirm('Are you sure, you want to delete this record..?');" />
                            <asp:Button ID="btnClear" class="btn btn-danger" runat="server" OnClick="btnClear_Click" Text="Cancel" />
                        </div>
                    </div>

                </div>

                <div class="row mt-3">
                    <div class="table-responsive">

                        <asp:GridView ID="gvwData" runat="server" OnPreRender="gvwData_PreRender" OnRowCommand="gvwData_RowCommand" AutoGenerateColumns="False"
                            CssClass="table table-striped table-bordered grid">

                            <Columns>

                                <asp:TemplateField HeaderText="S.No" ControlStyle-CssClass="text-center">
                                    <ItemTemplate>
                                        <asp:Label ID="lblRowNumber" Style="text-align: center;" Text='<%# Container.DataItemIndex + 1 %>'
                                            runat="server" />
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField ControlStyle-CssClass="text-center" HeaderText="Customer Country EDIT" HeaderStyle-ForeColor="White">
                                    <ItemTemplate>
                                        <asp:ImageButton ID="btnEdit" Width="28px" Height="28px" ImageUrl="../Images/user_edit.png" ToolTip="Edit Record"
                                            CommandName="EditButton" CommandArgument='<%#Container.DataItemIndex%>' runat="server" />
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Country Code" ControlStyle-CssClass="text-center">
                                    <ItemTemplate>
                                        <asp:Label ID="gvwCountryCode" runat="server" Text='<%#Eval("code") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Country Name" ControlStyle-CssClass="text-center">
                                    <ItemTemplate>
                                        <asp:Label ID="gvwCountryName" runat="server" Text='<%#Eval("name") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="ISD Code" ControlStyle-CssClass="text-center">
                                    <ItemTemplate>
                                        <asp:Label ID="gvwISDCode" runat="server" Text='<%#Eval("isdcode") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Description" ControlStyle-CssClass="text-center">
                                    <ItemTemplate>
                                        <asp:Label ID="gvwDescription" runat="server" Text='<%#Eval("description") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                            </Columns>
                        </asp:GridView>

                    </div>
                </div>

            </fieldset>
        </div>

    </div>

</asp:Content>