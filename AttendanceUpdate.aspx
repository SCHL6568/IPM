<%@ Page Title="" Language="C#" MasterPageFile="~/Master/WebIPM.Master" AutoEventWireup="true" CodeBehind="AttendanceUpdate.aspx.cs" 
    Inherits="WebIPM.CFPT.AttendanceUpdate" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">

    <meta charset="utf-8">
    <meta name="viewport" content="width=device-width, initial-scale=1">

    <script src="https://code.jquery.com/jquery-2.2.4.js"
        integrity="sha256-iT6Q9iMJYuQiMWNd9lDyBUStIq/8PuOW33aOqmvFpqI=" crossorigin="anonymous"></script>
    <script src="https://cdnjs.cloudflare.com/ajax/libs/jquery-datetimepicker/2.5.20/jquery.datetimepicker.full.min.js"
        integrity="sha512-AIOTidJAcHBH2G/oZv9viEGXRqDNmfdPVPYOYKGy3fti0xIplnlgMHUGfuNRzC6FkzIo0iIxgFnr9RikFxK+sw==" crossorigin="anonymous" referrerpolicy="no-referrer"></script>
    <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/jquery-datetimepicker/2.5.20/jquery.datetimepicker.min.css"
        integrity="sha512-f0tzWhCwVFS3WeYaofoLWkTP62ObhewQ1EZn65oSYDZUg1+CyywGKkWzm8BxaJj5HGKI72PnMH9jYyIFz+GH7g==" crossorigin="anonymous" referrerpolicy="no-referrer" />

    <style>
        thead {
            color: #fff;
            background-color: #386b85;
            border-color: #9bafb9;
            font-weight: 500;
        }

        table.dataTable tbody th, table.dataTable tbody td {
            padding: 12px;
        }

        .table-sm td, .table-sm th {
            padding: 12px;
        }

        fieldset.scheduler-border {
            border: 1px groove #1896d6 !important;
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

        .tbl_cls {
            background: #156289;
            color: #fff;
        }
    </style>

    <style>
        .datetimepkrn {
            display: block;
            margin-bottom: 20px;
            padding: 10px;
            border: 1px solid #ccc;
            border-radius: 5px;
            font-size: 16px;
            color: #444;
        }
    </style>

    <script>
        $(document).ready(function () {
            $('.datetimepkrn').datetimepicker({
                format: 'd/m/Y H:i:s A',
                timepicker: true,
                datepicker: true
                
            });
        });

        function pkrDateTime() {
            $('.datetimepkrn').datetimepicker({
                format: 'd/m/Y H:i:s A',
                timepicker: true,
                datepicker: true
                
            });      
        }
        $(document).ready(pkrDateTime);       

    </script>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <div class="container">
        <script type="text/javascript">
            Sys.WebForms.PageRequestManager.getInstance().add_endRequest(pkrDateTime);
        </script>
        <asp:UpdatePanel ID="pnlMaster" runat="server">
            <ContentTemplate>
                <div>
                    <fieldset class="scheduler-border">
                      <legend class="scheduler-border">Attendance Update</legend>

                        <div class="container">
                            <div class="row mt-3">
                                <div class="col-sm-1"></div>
                                <div class="col-sm-8">
                                    <div class="form-group row">
                                        <label for="" class="col-sm-5 col-form-label">Business Unit :</label>
                                        <div class="col-sm-6">
                                            <asp:DropDownList ID="ddlBusinessUnit" runat="server" CssClass="form-control"
                                                OnSelectedIndexChanged="ddlBusinessUnit_SelectedIndexChanged" AutoPostBack="true">
                                            </asp:DropDownList>
                                        </div>
                                    </div>
                                    <div class="form-group row">
                                        <label for="" class="col-sm-5 col-form-label">Emp ID :</label>
                                        <div class="col-sm-6">
                                            <asp:DropDownList ID="ddlEmpID" runat="server" CssClass="form-control"
                                                AutoPostBack="true" OnSelectedIndexChanged="ddlEmpID_SelectedIndexChanged">
                                            </asp:DropDownList>
                                        </div>
                                    </div>
                                    <div class="form-group row">
                                        <label for="" class="col-sm-5 col-form-label">Emp Name :</label>
                                        <div class="col-sm-6">
                                            <asp:TextBox ID="txtEmpName" runat="server" CssClass="form-control" Enabled="false"></asp:TextBox>
                                        </div>
                                    </div>
                                    <div class="form-group row">
                                        <label for="" class="col-sm-5 col-form-label">In Time :</label>
                                        <div class="col-sm-6">
                                            <asp:TextBox ID="txtInTime" runat="server" placeholder="In Time" autocomplete="off" CssClass="form-control datetimepkrn"></asp:TextBox>                                       
                                        </div>
                                    </div>
                                    <div class="form-group row">
                                        <label for="" class="col-sm-5 col-form-label">Out Time :</label>
                                        <div class="col-sm-6">
                                            <asp:TextBox ID="txtOutTime" runat="server" placeholder="Out Time" autocomplete="off" CssClass="form-control datetimepkrn" ></asp:TextBox>
                                        </div>
                                    </div>
                                    <div class="form-group row">
                                        <label for="" class="col-sm-5 col-form-label">Reason : </label>
                                        <div class="col-sm-6">
                                            <asp:TextBox ID="txtReason" runat="server" TextMode="MultiLine" placeholder="Text" CssClass="form-control">
                                            </asp:TextBox>
                                        </div>
                                    </div>
                                </div>
                            </div>
                            <div class="col-sm-12 text-center mt-2">
                                <asp:Button ID="btnUpdate" class="btn btn-danger" runat="server" Text="Update" OnClick="btnUpdate_Click" />
                                <asp:Button ID="btnCancel" class="btn btn-danger" runat="server" Text="Cancel" OnClick="btnCancel_Click" />                              
                            </div>
                        </div>
                    </fieldset>
                </div>
            </ContentTemplate>
            <Triggers>
                <asp:PostBackTrigger ControlID="btnUpdate" />
                <asp:PostBackTrigger ControlID="btnCancel" />
            </Triggers>
        </asp:UpdatePanel>
    </div>
</asp:Content>
