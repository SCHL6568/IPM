<%@ Page Title="" Language="C#" MasterPageFile="~/Master/WebIPM.Master" AutoEventWireup="true" CodeBehind="cfpchart.aspx.cs"
    Inherits="WebIPM.CFPT.cfpchart" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">

    <title>carbon footprint</title>
    <meta charset="utf-8">
    <meta name="viewport" content="width=device-width, initial-scale=1">
    <link rel="stylesheet" href="../BootStrap/css/bootstrap.min.css">
    <link rel="stylesheet" href="../BootStrap/css/style.css">
    <script src="../BootStrap/js/jquery.min.js"></script>
    <script src="../BootStrap/js/popper.min.js"></script>
    <script src="../BootStrap/js/bootstrap.min.js"></script>

    <script src="https://code.highcharts.com/highcharts.js"></script>
    <script src="https://code.highcharts.com/highcharts-3d.js"></script>
    <script src="https://code.highcharts.com/modules/cylinder.js"></script>
    <script src="https://code.highcharts.com/modules/funnel3d.js"></script>
    <script src="https://code.highcharts.com/modules/pyramid3d.js"></script>
    <script src="https://code.highcharts.com/modules/exporting.js"></script>
    <script src="https://code.highcharts.com/modules/export-data.js"></script>
    <script src="https://code.highcharts.com/modules/accessibility.js"></script>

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
            background: rgba(255, 255, 255, .75);
        }

        .btn_center {
            margin: 0 auto;
            text-align: center;
            display: block;
        }

        .form-control {
            border: 1px solid #6cbf49;
        }

        .pad {
            padding-left: 40px;
        }

        .highcharts-figure, .highcharts-data-table table {
            min-width: 320px;
        }

        .highcharts-data-table table {
            font-family: Verdana, sans-serif;
            border-collapse: collapse;
            border: 1px solid #EBEBEB;
            margin: 10px auto;
            text-align: center;
            width: 100%;
            max-width: 500px;
        }

        .highcharts-data-table caption {
            padding: 1em 0;
            font-size: 1.2em;
            color: #555;
        }

        .highcharts-data-table th {
            font-weight: 600;
            padding: 0.5em;
        }

        .highcharts-data-table td, .highcharts-data-table th, .highcharts-data-table caption {
            padding: 0.5em;
        }

        .highcharts-data-table thead tr, .highcharts-data-table tr:nth-child(even) {
            background: #f8f8f8;
        }

        .highcharts-data-table tr:hover {
            background: #f1f7ff;
        }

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

        thead {
            background: #cf002a;
            color: #fff;
        }

        .table-bordered td, .table-bordered th {
            border: 1px solid #b5b6b7;
        }

        .card-body {
            padding: 17px 4px;
        }

        /* The Modal (background) */
        .modal {
            display: none; /* Hidden by default */
            position: fixed; /* Stay in place */
            z-index: 1; /* Sit on top */
            padding-top: 100px; /* Location of the box */
            left: 0;
            top: 0;
            width: 100%; /* Full width */
            height: 100%; /* Full height */
            overflow: auto; /* Enable scroll if needed */
            background-color: rgb(0,0,0); /* Fallback color */
            background-color: rgba(0,0,0,0.4); /* Black w/ opacity */
        }

        /* Modal Content */
        .modal-content {
            position: relative;
            background-color: #fefefe;
            margin: auto;
            padding: 0;
            border: 1px solid #888;
            width: 80%;
            box-shadow: 0 4px 8px 0 rgba(0,0,0,0.2),0 6px 20px 0 rgba(0,0,0,0.19);
            -webkit-animation-name: animatetop;
            -webkit-animation-duration: 0.4s;
            animation-name: animatetop;
            animation-duration: 0.4s;
        }

        /* The Close Button */
        .closeB {
            color: green;
            float: right;
            padding-left: 95%;
            font-size: 32px;
            font-weight: bold;
        }

            .closeB:hover,
            .closeB:focus {
                color: #000;
                text-decoration: none;
                cursor: pointer;
            }

        .modal-header {
            padding: 2px 16px;
            background-color: #5cb85c;
            color: white;
        }

        .modal-body {
            padding: 2px 16px;
        }

        .modal-footer {
            padding: 2px 16px;
            background-color: #5cb85c;
            color: white;
        }

        .highcharts-credits {
            display: none;
        }

        .bg1 {
            display: none;
        }

        #mnuNavigationipm {
            display: none;
        }

        .row bg-dark {
            display: none;
        }

        .row.bg-dark.p-2.mt-3 {
            display: none;
        }

        input#ContentPlaceHolder1_btnCal {
            position: relative;
            display: block;
            text-align: center;
            margin: 0 auto !important;
        }
    </style>
    

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <div class="container">
        <asp:HiddenField ID="hdnempid" runat="server" />
        <asp:HiddenField ID="hdnbu" runat="server" />

        <div class="col-sm-12 pad mt-2">
            <div class="clearfix">
                <span class="float-left">
                    <asp:Button ID="btnHome" class="btn btn-danger ml-2" runat="server" Text="Home" OnClick="btnHome_Click" /></span>
                <span class="float-right">
                    <asp:Button ID="btnViewAll" class="btn btn-danger mr-3" runat="server" Text="View All" OnClick="btnViewAll_Click" /></span>
            </div>
        </div>
        <div class="row">
            <div class="col-sm-2"></div>
            <div class="col-sm-8" style="margin-top: 10px;">
                <b>
                    <asp:Label ID="pFinalOut" Style="font-size: 18px; text-align: center;" runat="server">Official Net Carbon Footprint is : 
                            <asp:Label ID="lblPerYerOutputVal" Style="font-size: 18px;" runat="server"></asp:Label>tons</asp:Label></b>
                <br />
                <b>
                    <asp:Label ID="Label1" Style="font-size: 18px;" runat="server">IIC Net Carbon Footprint is : 
                            <asp:Label ID="lblIIC_avg_CFP" Style="font-size: 18px;" runat="server"></asp:Label>tons</asp:Label></b>
                <p style="color: green; font-size: 18px;">The world average is 4 tons and the Indian average is 1.3 tons of CO<sub>2</sub> equivalents </p>
                <figure class="highcharts-figure" style="border: 1px solid #ccc;">
                    <div id="col_container"></div>
                </figure>

                <br />
                <b class="mt-3">
                    <asp:Label ID="pFinalOut_ofc" Style="font-size: 18px; text-align: center;" runat="server">Personal Net Carbon Footprint is : 
                            <asp:Label ID="lblPerYerOutputVal_ofc" Style="font-size: 18px;" runat="server"></asp:Label>tons</asp:Label></b>

                <figure class="highcharts-figure mt-3" style="border: 1px solid #ccc;">
                    <div id="col_container1"></div>
                </figure>
                <asp:Button ID="btnCal" CssClass="m-2 btn btn-success" runat="server" Text="Calculate Again" OnClick="btnCal_Click"></asp:Button>
            </div>
            <div class="col-sm-2"></div>
        </div>
        <div class="row mt-2">
            <img src="images/carbon-footprint.png" class="p-0" style="width: 100%;" />
        </div>
    </div>


       <script>
           $(document).ready(function () {
               // debugger;
               var varBu = $("[id*='_hdnbu']").val();
               var varEmpid = $("[id*='_hdnempid']").val();
               //alert('Hii..');
               $.ajax({
                   type: 'POST',
                   url: 'cfpchart.aspx/GetBarChartData',
                   async: true,
                   data: '{strbu: "' + $.trim(varBu) + '", stremp: "' + $.trim(varEmpid) + '"}',
                   contentType: "application/json; charset=utf-8",
                   dataType: "json",
                   success: OnSuccessCol,
                   failure: function (response) {
                       alert(response);

                   },
                   error: function (xhr, status, error) {
                       alert(xhr.responseText);
                   }
               });

               function OnSuccessCol(distData) {

                   var dds = JSON.parse(distData.d);
                   chartColData(dds);

               }
               function chartColData(dds) {
                   Highcharts.chart('col_container', {
                       chart: {
                           type: 'column'
                       },
                       title: {
                           text: 'Official Carbon FootPrint Chart'
                       },
                       subtitle: {
                           text: ''
                       },
                       accessibility: {
                           announceNewData: {
                               enabled: true
                           }
                       },
                       xAxis: {
                           type: 'category'
                       },
                       yAxis: {
                           title: {
                               text: 'CO2 Per Year'
                           }
                       },
                       legend: {
                           enabled: false
                       },
                       plotOptions: {
                           series: {
                               borderWidth: 0,
                               dataLabels: {
                                   enabled: true,
                                   format: '{point.y:.1f}'
                               }
                           }
                       },

                       tooltip: {
                           headerFormat: '<span style="font-size:11px">{series.name}</span><br>',
                           pointFormat: '<span style="color:{point.color}">{point.name}</span>: <b>{point.y:.2f} </b> <br/>'
                       },

                       series: [
                           {
                               name: "Avg CO2 in Tons/year",
                               colorByPoint: true,
                               data: dds
                           }]
                   });
               }
           });
       </script>

    <script>
        $(document).ready(function () {
            // debugger;
            var varBu = $("[id*='_hdnbu']").val();
            var varEmpid = $("[id*='_hdnempid']").val();
            //alert('Hii..');
            $.ajax({
                type: 'POST',
                url: 'cfpchart.aspx/GetBarChartData_offc',
                async: true,
                data: '{strbu: "' + $.trim(varBu) + '", stremp: "' + $.trim(varEmpid) + '"}',
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: OnSuccessCol,
                failure: function (response) {
                    alert(response);

                },
                error: function (xhr, status, error) {
                    alert(xhr.responseText);
                }
            });

            function OnSuccessCol(distData) {

                var dds = JSON.parse(distData.d);
                chartColData(dds);

            }
            function chartColData(dds) {
                Highcharts.chart('col_container1', {
                    chart: {
                        type: 'column'
                    },
                    title: {
                        text: 'Personal Carbon FootPrint Chart'
                    },
                    subtitle: {
                        text: ''
                    },
                    accessibility: {
                        announceNewData: {
                            enabled: true
                        }
                    },
                    xAxis: {
                        type: 'category'
                    },
                    yAxis: {
                        title: {
                            text: 'CO2 Per Year'
                        }
                    },
                    legend: {
                        enabled: false
                    },
                    plotOptions: {
                        series: {
                            borderWidth: 0,
                            dataLabels: {
                                enabled: true,
                                format: '{point.y:.1f}'
                            }
                        }
                    },

                    tooltip: {
                        headerFormat: '<span style="font-size:11px">{series.name}</span><br>',
                        pointFormat: '<span style="color:{point.color}">{point.name}</span>: <b>{point.y:.2f} </b> <br/>'
                    },

                    series: [
                        {
                            name: "Avg CO2 in Tons/year",
                            colorByPoint: true,
                            data: dds
                        }]
                });
            }
        });
    </script>
</asp:Content>
