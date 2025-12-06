<%@ Page Title="" Language="C#" MasterPageFile="~/Master/WebIPM.Master" AutoEventWireup="true" CodeBehind="FootPrintBarchart.aspx.cs" 
Inherits="WebIPM.CFPT.FootPrintBarchart" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <meta charset="utf-8">
        <meta name="viewport" content="width=device-width, initial-scale=1">
        <script src="../BootStrap/jquery-1.12.4.js" type="text/javascript"></script>
        <link href="../BootStrap/bootstrap.min.css" rel="stylesheet">
        <script src="../BootStrap/bootstrap.min.js"></script>
        <link href="../BootStrap/jquery-ui-1-12-0.css" rel="Stylesheet" type="text/css" />
        <script src="../BootStrap/jquery-ui-1-12-0.js" type="text/javascript"></script>
        <link rel="stylesheet" href="../BootStrap/jquery.dataTables.min.css">
        <script type="text/javascript" src="../BootStrap/jquery.dataTables.min.js"></script>
        <script src="https://code.highcharts.com/highcharts.js"></script>
        <script src="https://code.highcharts.com/highcharts-3d.js"></script>
        <script src="https://code.highcharts.com/modules/cylinder.js"></script>
        <script src="https://code.highcharts.com/modules/funnel3d.js"></script>
        <script src="https://code.highcharts.com/modules/pyramid3d.js"></script>
        <script src="https://code.highcharts.com/modules/exporting.js"></script>
        <script src="https://code.highcharts.com/modules/export-data.js"></script>
        <script src="https://code.highcharts.com/modules/accessibility.js"></script>





        <style>
            .highcharts-figure, .highcharts-data-table table
            {
                min-width: 320px;
            }
            .highcharts-data-table table
            {
                font-family: Verdana, sans-serif;
                border-collapse: collapse;
                border: 1px solid #EBEBEB;
                margin: 10px auto;
                text-align: center;
                width: 100%;
                max-width: 500px;
            }
            .highcharts-data-table caption
            {
                padding: 1em 0;
                font-size: 1.2em;
                color: #555;
            }
            .highcharts-data-table th
            {
                font-weight: 600;
                padding: 0.5em;
            }
            .highcharts-data-table td, .highcharts-data-table th, .highcharts-data-table caption
            {
                padding: 0.5em;
            }
            .highcharts-data-table thead tr, .highcharts-data-table tr:nth-child(even)
            {
                background: #f8f8f8;
            }
            .highcharts-data-table tr:hover
            {
                background: #f1f7ff;
            }
            
            .m-b-md
            {
                margin-bottom: 20px;
            }
            .Font18
            {
                font-size: 18px;
                font-weight: 400;
            }
            .border-right
            {
                border-left: none;
                border-right: 1px solid #e7eaec;
                border-top: none;
                border-bottom: none;
            }
            thead
            {
                background: #cf002a;
                color: #fff;
            }
            .table-bordered td, .table-bordered th
            {
                border: 1px solid #b5b6b7;
            }
            .card-body
            {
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
              animation-duration: 0.4s
            }         

            /* The Close Button */
            .closeB {
              color: green;
              float: right;
              padding-left:95%;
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

            .modal-body {padding: 2px 16px;}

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
            </style>
 
    <script>
        $(document).ready(function () {
            // debugger;
            var varBu = $("[id*='_hdnbu']").val();
            var varEmpid = $("[id*='_hdnempid']").val();
            //alert('Hii..');
            $.ajax({
                type: 'POST',
                url: 'FootPrintBarchart.aspx/GetBarChartData',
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
                        text: 'Carbon FootPrint Chart'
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
                                //enabled: true,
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
                url: 'FootPrintBarchart.aspx/GetBarChartData_offc',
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
                Highcharts.chart('col_container_offc', {
                    chart: {
                        type: 'column'
                    },
                    title: {
                        text: 'Carbon FootPrint Chart'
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
                                //enabled: true,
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
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="container" style="background-color: #9cce17">     

        <asp:HiddenField ID="hdnempid" runat="server" />
        <asp:HiddenField ID="hdnbu" runat="server" />

        <div class="row">
            <div class="col-sm-3"></div>
            <div class="col-sm-6 mt-2">
                <b>
                    <asp:Label ID="pFinalOut" Style="font-size: 18px;" runat="server">Your Net Carbon Footprint is : 
                            <asp:Label ID="lblPerYerOutputVal" Style="font-size: 18px;" runat="server"></asp:Label>
                        tons</asp:Label></b>
                <p style="color: white; font-size: 18px;">The world average is 4 tons and the Indian average is 1.3 tons of CO2 equivalents </p>
                <figure class="highcharts-figure" style="border: 1px solid #ccc; ">
                    <div id="col_container"></div>
                </figure>
                <p style="color: white; font-size: 18px;">Official Net Carbon Footprint</p>
                  <figure class="highcharts-figure" style="border: 1px solid #ccc; ">
                    <div id="col_container_offc"></div>
                </figure>

                <asp:Button ID="btnCal" CssClass="m-2" runat="server" Text="Calculate Again" OnClick="btnCal_Click"></asp:Button>
            </div>
            <div class="col-sm-3"></div>
        </div>
    </div>
</asp:Content>
