using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Web.Services;
using System.Web.Script.Services;
using System.Web.Script.Serialization;
using System.Text;

namespace WebIPM.CFPT
{
    public partial class cfpchart : System.Web.UI.Page
    {
        public static NPGCore.PGDBClass gobjDBipm = new NPGCore.PGDBClass();
        public UserSession obj_Session = new UserSession();
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (!WEBIPM_Common.SessionValidate())
                {
                     Response.Redirect("../Login/Login.aspx");
                }
                if (!IsPostBack)
                {
                    hdnbu.Value = obj_Session.gstrBusinessunitName;
                    hdnempid.Value = obj_Session.gstrEmpCode.ToUpper();

                    DataTable dtOt = GetIIC_CarbonFootPrintGraphData(hdnbu.Value, hdnempid.Value);
                    DataTable dtIICAvg = GetIIC_CarbonFootPrintPerYearAvg(DateTime.Now.Year.ToString());



                    lblIIC_avg_CFP.Text = dtIICAvg.Rows[0]["iiccfp"].ToString();
                    lblPerYerOutputVal.Text = dtOt.Rows[0]["avg_co2_peryr_tons"].ToString();
                    Decimal dcotval = Decimal.Round(Convert.ToDecimal(lblPerYerOutputVal.Text), 2);
                    lblPerYerOutputVal.Text = dcotval.ToString();
                    double ival1 = 1.2, ival2 = 1.3;
                    if (dcotval <= Convert.ToDecimal(ival1))
                        pFinalOut.ForeColor = System.Drawing.Color.Green;
                    else if (dcotval > Convert.ToDecimal(ival1) && dcotval <= Convert.ToDecimal(ival2))
                        pFinalOut.ForeColor = System.Drawing.Color.Orange;
                    else if (dcotval > Convert.ToDecimal(ival2))
                        pFinalOut.ForeColor = System.Drawing.Color.Red;

                    DataTable dtOt_offc = GetIIC_CarbonFootPrintGraphData_Offc(hdnbu.Value, hdnempid.Value);
                 
                    lblPerYerOutputVal_ofc.Text = dtOt_offc.Rows[0]["avg_co2_peryr_tons"].ToString();
                    Decimal dcotval_ofc = Decimal.Round(Convert.ToDecimal(lblPerYerOutputVal_ofc.Text), 2);

                    lblPerYerOutputVal_ofc.Text = dcotval_ofc.ToString();
                    double ival1_ofc = 1.2, ival2_ofc = 1.3;
                    if (dcotval_ofc <= Convert.ToDecimal(ival1_ofc))
                        pFinalOut_ofc.ForeColor = System.Drawing.Color.Green;
                    else if (dcotval_ofc > Convert.ToDecimal(ival1_ofc) && dcotval_ofc <= Convert.ToDecimal(ival2_ofc))
                        pFinalOut_ofc.ForeColor = System.Drawing.Color.Orange;
                    else if (dcotval_ofc > Convert.ToDecimal(ival2_ofc))
                        pFinalOut_ofc.ForeColor = System.Drawing.Color.Red;

                }
            }
            catch (Exception ex)
            { }
        }

        [WebMethod]
        [ScriptMethod(ResponseFormat = ResponseFormat.Json)]
        public static string GetBarChartData(string strbu, string stremp)
        {
            try
            {
                string strData = string.Empty;
                DataTable dtNew = new DataTable();
                dtNew.Columns.Add("name", typeof(string));
                dtNew.Columns.Add("y", typeof(decimal));
               // DataTable dtData = FootPrintBarchart.GetIIC_CarbonFootPrintGraphData(strbu, stremp);
                DataTable dtData = GetIIC_CarbonFootPrintGraphData(strbu, stremp);
                string[] stAry = { "Electricity", "LPG", "Petrol", "Diesel", "Bus", "Auto", "Train" };

                int icol = 1;
                foreach (string stritem in stAry)
                {
                    DataRow drnew = dtNew.NewRow();

                    drnew["name"] = stritem.ToString();
                    if (dtData.Rows[0][icol].ToString().Contains("0.000"))
                        drnew["y"] = DBNull.Value;
                    else
                        drnew["y"] = Decimal.Round(Convert.ToDecimal(dtData.Rows[0][icol]), 2);

                    dtNew.Rows.Add(drnew);
                    icol++;
                }
                // dtChangeZeroToNull(dtNew);

                strData = DataTableToJSONWithJavaScriptSerializer(dtNew);
                return strData;
            }
            catch (Exception ex)
            { return "NaN"; }
        }

        [WebMethod]
        [ScriptMethod(ResponseFormat = ResponseFormat.Json)]
        public static string GetBarChartData_offc(string strbu, string stremp)
        {
            try
            {
                string strData = string.Empty;
                DataTable dtNew = new DataTable();
                dtNew.Columns.Add("name", typeof(string));
                dtNew.Columns.Add("y", typeof(decimal));
              //  DataTable dtData = FootPrintBarchart.GetIIC_CarbonFootPrintGraphData_Offc(strbu, stremp);
                DataTable dtData = GetIIC_CarbonFootPrintGraphData_Offc(strbu, stremp);
                string[] stAry = { "Electricity", "LPG", "Petrol", "Diesel", "Bus", "Auto", "Train" };

                int icol = 1;
                foreach (string stritem in stAry)
                {
                    DataRow drnew = dtNew.NewRow();

                    drnew["name"] = stritem.ToString();
                    if (dtData.Rows[0][icol].ToString().Contains("0.000"))
                        drnew["y"] = DBNull.Value;
                    else
                        drnew["y"] = Decimal.Round(Convert.ToDecimal(dtData.Rows[0][icol]), 2);

                    dtNew.Rows.Add(drnew);
                    icol++;
                }
                // dtChangeZeroToNull(dtNew);

                strData = DataTableToJSONWithJavaScriptSerializer(dtNew);
                return strData;
            }
            catch (Exception ex)
            { return "NaN"; }
        }

        public static void dtChangeZeroToNull(DataTable dataTable)
        {
            try
            {
                List<string> dcNames = dataTable.Columns
                                        .Cast<DataColumn>()
                                        .Select(x => x.ColumnName)
                                        .ToList();
                foreach (DataRow row in dataTable.Rows)
                    foreach (string columnName in dcNames)
                        row[columnName] = row[columnName].ToString() == DBNull.Value.ToString() ? "0.000" : row[columnName];
            }
            catch (Exception ex)
            {
            }
        }
        public static string DataTableToJSONWithJavaScriptSerializer(DataTable table)
        {
            JavaScriptSerializer jsSerializer = new JavaScriptSerializer();
            List<Dictionary<string, object>> parentRow = new List<Dictionary<string, object>>();
            Dictionary<string, object> childRow;
            try
            {
                foreach (DataRow row in table.Rows)
                {
                    childRow = new Dictionary<string, object>();
                    foreach (DataColumn col in table.Columns)
                    {
                        childRow.Add(col.ColumnName, row[col]);
                    }
                    parentRow.Add(childRow);
                }
            }
            catch (Exception ex)
            {
            }
            return jsSerializer.Serialize(parentRow);
        }

        #region webmethods      

        public static DataTable GetIIC_CarbonFootPrintGraphData(string strbu, string stremp)
        {
            string[,] Param = new string[2, 3];

            Param[0, 0] = gobjDBipm.gstrString;
            Param[0, 1] = strbu.ToString();
            Param[0, 2] = "@depart";

            Param[1, 0] = gobjDBipm.gstrString;
            Param[1, 1] = stremp.ToString();
            Param[1, 2] = "@userid";

           // return gobjDBipm.select("iic_carbon_footprint_graph_data_byuser", CommandType.StoredProcedure, Param);
            return gobjDBipm.select("iic_carbon_footprint_graph_data_byuser_ofc", CommandType.StoredProcedure, Param);
        }
        public static DataTable GetIIC_CarbonFootPrintPerYearAvg(string stryr)
        {
            string[,] Param = new string[1, 3];

            Param[0, 0] = gobjDBipm.gstrString;
            Param[0, 1] = stryr.ToString();
            Param[0, 2] = "@cbyear";

            //Param[1, 0] = gobjDBipm.gstrString;
            //Param[1, 1] = stremp.ToString();
            //Param[1, 2] = "@userid";

           // return gobjDBipm.select("iic_carbon_footprint_avg_peryear", CommandType.StoredProcedure, Param);
            return gobjDBipm.select("iic_carbon_footprint_avg_peryear_ofc", CommandType.StoredProcedure, Param);
        }
        public static DataTable GetIIC_CarbonFootPrintGraphData_Offc(string strbu, string stremp)
        {
            string[,] Param = new string[2, 3];

            Param[0, 0] = gobjDBipm.gstrString;
            Param[0, 1] = strbu.ToString();
            Param[0, 2] = "@depart";

            Param[1, 0] = gobjDBipm.gstrString;
            Param[1, 1] = stremp.ToString();
            Param[1, 2] = "@userid";

            return gobjDBipm.select("iic_carbon_footprint_graph_data_byuser_offc", CommandType.StoredProcedure, Param);
        }

        #endregion

        #region redirected pages

        protected void btnCal_Click(object sender, EventArgs e)
        {
            this.Page.Response.Redirect("cfp.aspx");
        }
        protected void btnHome_Click(object sender, EventArgs e)
        {
            this.Page.Response.Redirect("../Login/Home.aspx");
        }
        protected void btnViewAll_Click(object sender, EventArgs e)
        {
            this.Page.Response.Redirect("../CFPT/CFPViewData.aspx");
        }

        #endregion
    }
}