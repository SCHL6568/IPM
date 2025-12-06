<%@ Page Title="" Language="C#" MasterPageFile="~/Master/WebIPM.Master" AutoEventWireup="true" CodeBehind="CarbonFootPrintReport.aspx.cs"
    Inherits="WebIPM.CFPT.CarbonFootPrintReport" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">

    <meta charset="utf-8">
    <meta name="viewport" content="width=device-width, initial-scale=1">

    <script src="../BootStrap/jquery-1.12.4.js" type="text/javascript"></script>
    <script src="../BootStrap/bootstrap.min.js" type="text/javascript"></script>
    <link href="../BootStrap/jquery-ui-1-12-0.css" rel="Stylesheet" type="text/css" />
    <script src="../BootStrap/jquery-ui-1-12-0.js" type="text/javascript"></script>

    <link rel="stylesheet" href="../BootStrap/jquery.dataTables.min.css">
    <script type="text/javascript" src="../BootStrap/jquery.dataTables.min.js"></script>
    <link href="../BootStrap/amdsWithoutTH.css" rel="stylesheet">

    <style>
        .m-b-md {
            margin-bottom: 20px;
        }

        .Font18 {
            font-size: 18px;
            font-weight: 400;
        }

        .border-right {
            border-left: none;
            border-right: 1px solid #e7eaec;
            border-top: none;
            border-bottom: none;
        }

        .table-bordered td, .table-bordered th {
            border: 1px solid #b5b6b7;
        }

        .pad {
            padding-left: 0px;
            padding-right: 0px;
        }

        .lbl_font {
            font-size: 15px;
        }

        .form-check {
            margin-top: 4px;
        }

        thead {
            background: #5c5858;
            color: #5c5858;
        }

        .table-bordered td, .table-bordered th {
            border: 1px solid #b5b6b7;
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
    <style>
        thead {
            /*color: #fff;
            background-color: rgb(191, 50, 43);
            border-color: #fff;
            font-weight: normal;*/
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

            $('#<%=gvCarbonReportOfficial.ClientID%>').DataTable(
                              {
                                  "scrollX": true,
                                  "scrollY": "400px",
                                  "scrollCollapse": true,
                                  "lengthMenu": [[10, 25, 50, 100, -1], [10, 25, 50, 100, "All"]],
                                  "pageLength": 10
                              }
             );
        });
    </script>
    <script>
        $(document).ready(function () {

            $('#<%=gvCarbonReportPersonal.ClientID%>').DataTable(
                              {
                                  "scrollX": true,
                                  "scrollY": "400px",
                                  "scrollCollapse": true,
                                  "lengthMenu": [[10, 25, 50, 100, -1], [10, 25, 50, 100, "All"]],
                                  "pageLength": 10
                              }
             );
        });
    </script>

    <script type="text/javascript">
        $(function () {
            $('.textdate').datepicker({
                dateFormat: 'dd/mm/yy',
                changeMonth: true,
                changeYear: true
            });
        });

        $(document).ready(function () {
            Sys.WebForms.PageRequestManager.getInstance().add_endRequest(EndRequestHandler);

            function EndRequestHandler(sender, args) {
                $('.textdate').datepicker({
                    dateFormat: 'dd/mm/yy',
                    changeMonth: true,
                    changeYear: true
                });
            }

        });
    </script>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <div class="row mt-3">
        <div class="col-sm-12">
            <fieldset class="scheduler-border">
                <legend class="scheduler-border">Carbon FootPrint Report</legend>
                <div class="row mt-2 mb-3 justify-content-center align-items-center">
                    <div class="form-inline">
                        <label for="year" class="ml-4">Business Unit :</label>
                        <asp:DropDownList class="form-control ml-2" runat="server" ID="ddldep">
                        </asp:DropDownList>
                        <label for="district" class="ml-3">
                            FromDate:</label>
                        <asp:TextBox ID="txtFromdt" runat="server" Style="width: 170px;" autocomplete="off" MaxLength="10" placeholder="dd/mm/yyyy" class="form-control textdate ml-1">
                        </asp:TextBox>
                        <label for="district" class="ml-3">
                            ToDate:</label>
                        <asp:TextBox ID="txtTodt" runat="server" Style="width: 170px;" autocomplete="off" MaxLength="10" placeholder="dd/mm/yyyy" class="form-control textdate ml-1">
                        </asp:TextBox>
                        <asp:Button ID="btnLoadData" runat="server" CssClass="btn btn-secondary ml-4" Text="Get Data" OnClick="btnLoadData_Click" />
                    </div>
                </div>
            </fieldset>
       <%--     <hr style="border-top: 1px solid #bb6762;" />--%>

            <div id="divAllData" runat="server">

                <%--Official Carbon FootPrint Details Grid--%>
                <div>
                    <label>Official Carbon FootPrint Details</label><br />
                </div>
                <fieldset class="scheduler-border">
                    <div class="table-responsive mt-3">
                        <asp:GridView ID="gvCarbonReportOfficial" runat="server" OnPreRender="gvCarbonReportOfficial_PreRender" OnRowDataBound="gvCarbonReportOfficial_RowDataBound"
                            CssClass="table table-striped table-bordered grid" AutoGenerateColumns="False" EmptyDataText="No Data found">
                            <HeaderStyle ForeColor="Black" />
                            <Columns>
                                <asp:TemplateField HeaderText="S.No" HeaderStyle-ForeColor="White">
                                    <ItemTemplate>
                                        <asp:Label ID="lblRowNumber" Style="text-align: center;" Text='<%# Container.DataItemIndex + 1 %>' runat="server" />
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Department" SortExpression="Department" HeaderStyle-ForeColor="White">
                                    <ItemTemplate>
                                        <asp:Label ID="gvlblDepartment" runat="server" Text='<%#Eval("bu") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Emp Id" SortExpression="Division" HeaderStyle-ForeColor="White">
                                    <ItemTemplate>
                                        <asp:Label ID="lblecno" runat="server" Text='<%#Eval("empid") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="MonthYear" SortExpression="priority" HeaderStyle-ForeColor="White">
                                    <ItemTemplate>
                                        <asp:Label ID="lblmnth" runat="server" Text='<%#Eval("month_year") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Family Members" SortExpression="type" HeaderStyle-ForeColor="White">
                                    <ItemTemplate>
                                        <asp:Label ID="gvlbltype" runat="server" Text='<%#Eval("family_members") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Electricity(Qty)" SortExpression="Description" HeaderStyle-ForeColor="White">
                                    <ItemTemplate>
                                        <asp:Label ID="lblElectricity" wrap="true" CssClass="more" runat="server" Text='<%# Eval("electricity_qty") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Number of <br>LPG Cylinders(Qty)" SortExpression="reported_by" HeaderStyle-ForeColor="White">
                                    <ItemTemplate>
                                        <asp:Label ID="lbllpg" runat="server" Text='<%# Eval("lpg_qty") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Own Transport Petrol(Lts)" SortExpression="Reported" HeaderStyle-ForeColor="White">
                                    <ItemTemplate>
                                        <asp:Label ID="lblpet" runat="server" Text='<%#Eval("ownt_petrol_lts") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Own Transport Diesel(Lts)" SortExpression="Status" HeaderStyle-ForeColor="White">
                                    <ItemTemplate>
                                        <asp:Label ID="lbldes" runat="server" Text='<%#Eval("ownt_deisel_lts") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="PublicTransport Bus(Km)" SortExpression="devComment" HeaderStyle-ForeColor="White">
                                    <ItemTemplate>
                                        <asp:Label ID="lblbus" runat="server" CssClass="more" Text='<%#Eval("pubt_bus_kms") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="PublicTransport Auto(Km)" SortExpression="Sevierity" HeaderStyle-ForeColor="White">
                                    <ItemTemplate>
                                        <asp:Label ID="lblauto" runat="server" Text='<%#Eval("pubt_auto_kms") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="PublicTransport Train(Km)" SortExpression="DevStatus" HeaderStyle-ForeColor="White">
                                    <ItemTemplate>
                                        <asp:Label ID="lbltrn" runat="server" Text='<%#Eval("pubt_metro_kms") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Carbon Footprint <br>monthly(Kg of Co2)" SortExpression="Fixedby" HeaderStyle-ForeColor="White">
                                    <ItemTemplate>
                                        <asp:Label ID="lblmnthly" runat="server" Text='<%#Eval("op_kg_co2_permonth") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Per year(Kg of Co2)" SortExpression="Fixeddate" HeaderStyle-ForeColor="White">
                                    <ItemTemplate>
                                        <asp:Label ID="lblperyer" runat="server" Text='<%#Eval("per_year") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Annual carbon footprint<br> (Tons of Co2)" SortExpression="Fixeddate" HeaderStyle-ForeColor="White">
                                    <ItemTemplate>
                                        <asp:Label ID="lblout" runat="server" Text='<%#Eval("co2_tons_peryear") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                        </asp:GridView>
                    </div>

                    <div class="col-sm-4 mt-3" style="float: right; padding-left: 150px;" id="div1" runat="server">
                        <asp:Button ID="btnExportOfficial" OnClick="btnExportOfficial_Click" class="btn btn-secondary ml-3" Text="Official Data Export" runat="server" />
                    </div>

                </fieldset>

                <%--Personal Carbon FootPrint Details Grid--%>
                <div>
                    <label>Personal Carbon FootPrint Details</label><br />
                </div>
                <fieldset class="scheduler-border">
                    <div class="table-responsive mt-3">
                        <asp:GridView ID="gvCarbonReportPersonal" runat="server" OnPreRender="gvCarbonReportPersonal_PreRender" OnRowDataBound="gvCarbonReportPersonal_RowDataBound"
                            CssClass="table table-striped table-bordered grid" AutoGenerateColumns="False" EmptyDataText="No Data found">
                            <HeaderStyle ForeColor="Black" />
                            <Columns>
                                <asp:TemplateField HeaderText="S.No" HeaderStyle-ForeColor="White">
                                    <ItemTemplate>
                                        <asp:Label ID="lblRowNumber" Style="text-align: center;" Text='<%# Container.DataItemIndex + 1 %>' runat="server" />
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Department" SortExpression="Department" HeaderStyle-ForeColor="White">
                                    <ItemTemplate>
                                        <asp:Label ID="gvlblDepartment" runat="server" Text='<%#Eval("bu") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Emp Id" SortExpression="Division" HeaderStyle-ForeColor="White">
                                    <ItemTemplate>
                                        <asp:Label ID="lblecno" runat="server" Text='<%#Eval("empid") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="MonthYear" SortExpression="priority" HeaderStyle-ForeColor="White">
                                    <ItemTemplate>
                                        <asp:Label ID="lblmnth" runat="server" Text='<%#Eval("month_year") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Family Members" SortExpression="type" HeaderStyle-ForeColor="White">
                                    <ItemTemplate>
                                        <asp:Label ID="gvlbltype" runat="server" Text='<%#Eval("official_family_members") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Electricity(Qty)" SortExpression="Description" HeaderStyle-ForeColor="White">
                                    <ItemTemplate>
                                        <asp:Label ID="lblElectricity" wrap="true" CssClass="more" runat="server" Text='<%# Eval("official_electricity_qty") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Number of <br>LPG Cylinders(Qty)" SortExpression="reported_by" HeaderStyle-ForeColor="White">
                                    <ItemTemplate>
                                        <asp:Label ID="lbllpg" runat="server" Text='<%# Eval("official_lpg_qty") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Own Transport Petrol(Lts)" SortExpression="Reported" HeaderStyle-ForeColor="White">
                                    <ItemTemplate>
                                        <asp:Label ID="lblpet" runat="server" Text='<%#Eval("official_ownt_petrol_lts") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Own Transport Diesel(Lts)" SortExpression="Status" HeaderStyle-ForeColor="White">
                                    <ItemTemplate>
                                        <asp:Label ID="lbldes" runat="server" Text='<%#Eval("official_ownt_deisel_lts") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="PublicTransport Bus(Km)" SortExpression="devComment" HeaderStyle-ForeColor="White">
                                    <ItemTemplate>
                                        <asp:Label ID="lblbus" runat="server" CssClass="more" Text='<%#Eval("official_pubt_bus_kms") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="PublicTransport Auto(Km)" SortExpression="Sevierity" HeaderStyle-ForeColor="White">
                                    <ItemTemplate>
                                        <asp:Label ID="lblauto" runat="server" Text='<%#Eval("official_pubt_auto_kms") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="PublicTransport Train(Km)" SortExpression="DevStatus" HeaderStyle-ForeColor="White">
                                    <ItemTemplate>
                                        <asp:Label ID="lbltrn" runat="server" Text='<%#Eval("official_pubt_metro_kms") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Carbon Footprint <br>monthly(Kg of Co2)" SortExpression="Fixedby" HeaderStyle-ForeColor="White">
                                    <ItemTemplate>
                                        <asp:Label ID="lblmnthly" runat="server" Text='<%#Eval("official_op_kg_co2_permonth") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Per year(Kg of Co2)" SortExpression="Fixeddate" HeaderStyle-ForeColor="White">
                                    <ItemTemplate>
                                        <asp:Label ID="lblperyer" runat="server" Text='<%#Eval("official_per_year") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Annual carbon footprint<br> (Tons of Co2)" SortExpression="Fixeddate" HeaderStyle-ForeColor="White">
                                    <ItemTemplate>
                                        <asp:Label ID="lblout" runat="server" Text='<%#Eval("official_co2_tons_peryear") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                        </asp:GridView>
                    </div>

                    <div class="col-sm-4 mt-3" style="float: right; padding-left: 150px;" id="divExp" runat="server">
                        <asp:Button ID="btnExport" OnClick="btnExport_Click" class="btn btn-secondary ml-3" Text="Personal Data Export" runat="server" />
                    </div>

                </fieldset>

            </div>
        </div>
    </div>
</asp:Content>
