<%@ Page Title="" Language="C#" MasterPageFile="~/Master/WebIPM.Master" AutoEventWireup="true" CodeBehind="BloodDonationReport.aspx.cs" Inherits="WebIPM.CFPT.BloodDonationReport" %>

<%@ MasterType VirtualPath="~/Master/WebIPM.Master" %>


<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">

      <meta charset="utf-8">
    <meta name="viewport" content="width=device-width, initial-scale=1">
    <script src="../BootStrap/jquery-1.12.4.js" type="text/javascript"></script>
    <script src="../BootStrap/bootstrap.min.js" type="text/javascript"></script>
    <link href="../BootStrap/jquery-ui-1-12-0.css" rel="Stylesheet" />
    <%--  <script src="../BootStrap/jquery-ui-1-12-0.js" type="text/javascript"></script>--%>

    <%--<link rel="stylesheet" href="../BootStrap/jquery.dataTables.min.css" />--%>
    <script type="text/javascript" src="../BootStrap/jquery.dataTables.min.js"></script>
    <%--<link rel="stylesheet" href="../BootStrap/amdsWithoutTH.css" />--%>

    <style>
        thead {
            color: #fff;
            background-color: #dd3343;
            border-color: #dd3343;
            font-weight: 500;
        }

        table.dataTable tbody th, table.dataTable tbody td {
            padding: 12px;
        }

        .table-sm td, .table-sm th {
            padding: 12px;
        }

        fieldset.scheduler-border {
            border: 1px groove #dd3343 !important;
            padding: 0 1.4em 1.4em 1.4em !important;
            margin: 0 0 1.5em 0 !important;
            -webkit-box-shadow: 0px 0px 0px 0px #000;
            box-shadow: 0px 0px 0px 0px #000;
        }

        legend.scheduler-border {
            font-size: 1.2em !important;
            font-weight: bold !important;
            text-align: center !important;
            width: auto;
            padding: 0 10px;
            border-bottom: none;
            color: #123a4e;
        }

        .btn-danger {
            color: #fff;
            background-color: #386b85 !important;
            border-color: #386b85 !important;
        }

        tr.odd:hover {
            background: #8ec3de !important;
            cursor: pointer;
        }

        tr.even:hover {
            background: #8ec3de !important;
            cursor: pointer;
        }

        .table-striped tbody tr:nth-of-type(odd):hover {
            background: #8ec3de !important;
            cursor: pointer;
        }

        .table-striped tbody tr:nth-of-type(even):hover {
            background: #8ec3de !important;
            cursor: pointer;
        }

        .table-bordered {
            border: 1px solid #386b85;
        }

        .table {
            border: 1px solid #386b85 !important;
        }
    </style>

    <script>
        $(document).ready(function () {
            $('#<%=gvwProjData.ClientID%>').dataTable();
        });

    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <div class="container shadow_web con_top">
        <div class="row mt-3">
            <div class="col-sm-12">                 

                    <%--Project list />--%>
                     <fieldset class="scheduler-border">
                          <legend class="scheduler-border">Blood Donation List</legend>
                    <div class="form-inline justify-content-center" style="margin-top:15px; margin-bottom:15px; ">                             
                               
                                  <label for="" class="" style="padding-left:50px;">Location :</label>
                                <div class="col-sm-2" style="padding-left: 5px;">
                                    <asp:DropDownList ID="ddlLoca" runat="server" CssClass="form-control" placeholder="Status">
                                                                              
                                    </asp:DropDownList>
                                </div>
                                 <div class="" style="padding-left: 10px;">
                                <asp:Button ID="btnGetData" runat="server" OnClick="btnGetData_Click" CssClass="btn btn-danger" Text="Load Data" 
                                    Style="font-weight: bold; " />
                            </div>                    
                                </div>
                    </fieldset>
                <fieldset class="scheduler-border">
                    <div class="row">
                        <div class="col-sm-12">
                            <div class="clearfix">
                                <%--<span class="float-left" style="font-weight: bold; color: #386b85;">Project Summary :</span>--%>
                                <span class="float-right" style="font-weight: bold; color: #386b85;"> <span>
                                    <asp:Label runat="server" ID="lblPrCount"></asp:Label></span></span>
                            </div>
                            <div class="table-responsive mt-2" style="border-bottom: 1px solid #ddd;">
                                <asp:GridView ID="gvwProjData" runat="server" OnPreRender="gvwProjData_PreRender" AutoGenerateColumns="False"
                                    Class="table table-striped table-bordered table-sm" EmptyDataText="No Data Found">
                                    <%--<HeaderStyle ForeColor="Black" />--%>
                                    <Columns>
                                        <asp:TemplateField HeaderText="S.No">
                                            <ItemTemplate>
                                                <asp:Label ID="lblRowNumber" Style="text-align: center;" Text='<%# Container.DataItemIndex + 1 %>'
                                                    runat="server" />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="EMPID" SortExpression="position">
                                            <ItemTemplate>
                                                <asp:Label ID="gvposition" runat="server" Text='<%#Eval("ecno") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                       
                                        <asp:TemplateField HeaderText="Name" SortExpression="man">
                                            <ItemTemplate>
                                                <asp:Label ID="gvManager" runat="server" Text='<%#Eval("ename") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>                                      
                                        <asp:TemplateField HeaderText="BU" SortExpression="prev">
                                            <ItemTemplate>
                                                <asp:Label ID="gvPreviousexp" runat="server" Text='<%#Eval("BU") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>   
                                          <asp:TemplateField HeaderText="Location" SortExpression="prev">
                                            <ItemTemplate>
                                                <asp:Label ID="gvPreviousexp" runat="server" Text='<%#Eval("Location") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField> 
                                        <asp:TemplateField HeaderText="Gender" SortExpression="Total">
                                            <ItemTemplate>
                                                <asp:Label ID="gvTotalexp" runat="server" Text='<%#Eval("gendr") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                          <asp:TemplateField HeaderText="DOB" SortExpression="Total" Visible="false">
                                            <ItemTemplate>
                                                <asp:Label ID="gvTotalexp" runat="server" Text='<%#Eval("dob","{0:dd/MM/yyyy}") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                </asp:GridView>
                            </div>
                            <div class="clearfix">
                                <span class="float-right mt-2">
                                    <asp:Button ID="btnProjExp" CssClass="btn btn-success btn-sm" runat="server" 
                                      OnClick="btnProjExp_Click"  Text="Export to Excel" Style="float: right;" /></span>
                            </div>

                        </div>
                    </div>

                </fieldset>
            </div>
        </div>
    </div>
</asp:Content>
