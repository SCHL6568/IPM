using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Drawing;
using WebIPM.ETTool;

namespace WebIPM.CFPT
{
    public partial class CarbonFootPrintReport : System.Web.UI.Page
    {
        public UserSession obj_Session = new UserSession();
        ET.ET_Common m_ocETCommon = new ET.ET_Common();

        #region Page Load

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
                    DataTable dtBU = WEBIPM_Common.WEBIPM_loadDepartments();
                    WEBIPM_Common.BindDDLData(ddldep, dtBU, "name", "id");
                    ddldep.Items.Add("All");
                    ddldep.Items.FindByText("All").Selected = true;
                    ddldep.Items.Remove("---Please Specify---");

                    DataTable dtOfficialData = new DataTable();
                    DataTable dtPersonalData = new DataTable();
                    dtPersonalData = get_IC_CFPOfficialData();
                    dtOfficialData = get_IC_CFPData();

                    if (dtOfficialData.Rows.Count > 0 && dtPersonalData.Rows.Count > 0)
                    {
                        gvCarbonReportOfficial.DataSource = dtOfficialData;
                        gvCarbonReportOfficial.DataBind();
                        ViewState["officialdata"] = dtOfficialData;

                        gvCarbonReportPersonal.DataSource = dtPersonalData;
                        gvCarbonReportPersonal.DataBind();
                        ViewState["personaldata"] = dtPersonalData;
                    }
                    else
                    {
                        gvCarbonReportOfficial.DataSource = null;
                        gvCarbonReportOfficial.DataBind();

                        gvCarbonReportPersonal.DataSource = null;
                        gvCarbonReportPersonal.DataBind();
                    }                    
                }
            }
            catch (Exception ex)
            { 
            }

        }

        #endregion Page Load

        #region Load Data Button Click

        protected void btnLoadData_Click(object sender, EventArgs e)
        {
            try
            {
                DataTable dtOfficialData = new DataTable();
                DataTable dtPersonalData = new DataTable();

                if (ddldep.SelectedItem.Text == "All" && txtFromdt.Text == "")
                {
                    dtPersonalData = get_IC_CFPOfficialData(); 
                    dtOfficialData = get_IC_CFPData();  
                }
                else if (ddldep.SelectedItem.Text == "All" && txtFromdt.Text != "")
                {
                    dtPersonalData = IIC_Carbon_FootPrint_Report_ByDeptMonth_Official(ddldep.SelectedItem.Text, dateConv(txtFromdt.Text), dateConv(txtTodt.Text));
                    dtOfficialData = IIC_Carbon_FootPrint_Report_ByDeptMonth(ddldep.SelectedItem.Text, dateConv(txtFromdt.Text), dateConv(txtTodt.Text));
                }
                else if (ddldep.SelectedItem.Text != "All" && txtFromdt.Text == "")
                {
                    dtPersonalData = IIC_Carbon_FootPrint_Report_ByDept_Official(ddldep.SelectedItem.Text);
                    dtOfficialData = IIC_Carbon_FootPrint_Report_ByDept(ddldep.SelectedItem.Text);
                }  
                else if (ddldep.SelectedItem.Text != "All" && txtFromdt.Text != "")
                {
                    dtPersonalData = IIC_Carbon_FootPrint_Report_ByALLDeptMonth_Official(ddldep.SelectedItem.Text, dateConv(txtFromdt.Text), dateConv(txtTodt.Text));
                    dtOfficialData = IIC_Carbon_FootPrint_Report_ByALLDeptMonth(ddldep.SelectedItem.Text, dateConv(txtFromdt.Text), dateConv(txtTodt.Text));
                }
                if (dtOfficialData.Rows.Count > 0 && dtPersonalData.Rows.Count > 0)  
                {
                    gvCarbonReportOfficial.DataSource = dtOfficialData;
                    gvCarbonReportOfficial.DataBind();
                    ViewState["officialdata"] = dtOfficialData;

                    gvCarbonReportPersonal.DataSource = dtPersonalData;
                    gvCarbonReportPersonal.DataBind();
                    ViewState["personaldata"] = dtPersonalData;
                }
                else
                {
                    gvCarbonReportOfficial.DataSource = null;
                    gvCarbonReportOfficial.DataBind();

                    gvCarbonReportPersonal.DataSource = null;
                    gvCarbonReportPersonal.DataBind();
                }              
            }
            catch (Exception ex)
            { 
            }
        }

        public string dateConv(string strdt)
        {
            string dtdate = "";
            try
            {
                string dd1 = "", dd2 = "";
                if (strdt != "")
                {
                    string[] str1 = strdt.Split('/', '-');
                    if (str1[0].Length < 2)
                        dd1 = "0" + str1[0];
                    else
                        dd1 = str1[0];
                    if (str1[1].Length < 2)
                        dd2 = "0" + str1[1];
                    else
                        dd2 = str1[1];

                    if (!HttpContext.Current.Request.Url.ToString().Contains("9999"))
                        dtdate = dd2 + "/" + dd1 + "/" + str1[2];
                    else
                        dtdate = dd1 + "/" + dd2 + "/" + str1[2];
                    // dtdate = dd2 + "/" + dd1 + "/" + str1[2];
                }
            }
            catch (Exception ex) { }
            return dtdate;
        }

        #endregion

        #region Webmethods

        public NPGCore.PGDBClass gobjDBipm = new NPGCore.PGDBClass();

        public DataTable IIC_Carbon_FootPrint_Report_ByALLDeptMonth_Official(string dep, string fromdate, string todate)
        {
            string[,] Param = new string[3, 3];

            Param[0, 0] = gobjDBipm.gstrString;
            Param[0, 1] = dep;
            Param[0, 2] = "@depart";

            Param[1, 0] = gobjDBipm.gstrDate;
            Param[1, 1] = fromdate;
            Param[1, 2] = "@fromdate";

            Param[2, 0] = gobjDBipm.gstrDate;
            Param[2, 1] = todate;
            Param[2, 2] = "@todate";

            return gobjDBipm.select("iic_carbon_footprint_report_bydeptmonth_official", CommandType.StoredProcedure, Param);
        }
        public DataTable IIC_Carbon_FootPrint_Report_ByDept(string dep)
        {
            String[,] Param = new String[1, 3];

            Param[0, 0] = gobjDBipm.gstrString;
            Param[0, 1] = dep;
            Param[0, 2] = "@depart";

            return gobjDBipm.select("iic_carbon_footprint_report_bybu", CommandType.StoredProcedure, Param);
        }

        public DataTable IIC_Carbon_FootPrint_Report_ByDept_Official(string dep)
        {
            String[,] Param = new String[1, 3];

            Param[0, 0] = gobjDBipm.gstrString;
            Param[0, 1] = dep;
            Param[0, 2] = "@depart";

            return gobjDBipm.select("iic_carbon_footprint_report_bybu_official", CommandType.StoredProcedure, Param);
        }
        
        public DataTable get_IC_CFPData()
        {
            return gobjDBipm.select("get_ic_cfpt_data", CommandType.StoredProcedure);
        }

        public DataTable get_IC_CFPOfficialData()
        {
            return gobjDBipm.select("get_ic_cfpt_official_data", CommandType.StoredProcedure);
        }  

        public DataTable IIC_Carbon_FootPrint_Report_ByDeptMonth(string dep, string fromdate, string todate)
        {
            string[,] Param = new string[3, 3];

            Param[0, 0] = gobjDBipm.gstrString;
            Param[0, 1] = dep;
            Param[0, 2] = "@depart";

            Param[1, 0] = gobjDBipm.gstrDate;
            Param[1, 1] = fromdate;
            Param[1, 2] = "@fromdate";

            Param[2, 0] = gobjDBipm.gstrDate;
            Param[2, 1] = todate;
            Param[2, 2] = "@todate";

            return gobjDBipm.select("iic_carbon_footprint_report_bymonth", CommandType.StoredProcedure, Param);
        }

        public DataTable IIC_Carbon_FootPrint_Report_ByDeptMonth_Official(string dep, string fromdate, string todate)
        {
            string[,] Param = new string[3, 3];

            Param[0, 0] = gobjDBipm.gstrString;
            Param[0, 1] = dep;
            Param[0, 2] = "@depart";

            Param[1, 0] = gobjDBipm.gstrDate;
            Param[1, 1] = fromdate;
            Param[1, 2] = "@fromdate";

            Param[2, 0] = gobjDBipm.gstrDate;
            Param[2, 1] = todate;
            Param[2, 2] = "@todate";

            return gobjDBipm.select("iic_carbon_footprint_report_bymonth_official", CommandType.StoredProcedure, Param);
        }

        public DataTable IIC_Carbon_FootPrint_Report_ByALLDeptMonth(string dep, string fromdate, string todate)
        {
            string[,] Param = new string[3, 3];

            Param[0, 0] = gobjDBipm.gstrString;
            Param[0, 1] = dep;
            Param[0, 2] = "@depart";

            Param[1, 0] = gobjDBipm.gstrDate;
            Param[1, 1] = fromdate;
            Param[1, 2] = "@fromdate";

            Param[2, 0] = gobjDBipm.gstrDate;
            Param[2, 1] = todate;
            Param[2, 2] = "@todate";

            return gobjDBipm.select("iic_carbon_footprint_report_bydeptmonth", CommandType.StoredProcedure, Param);
        }

       

        #endregion

        #region Export Click

        protected void gvCarbonReportOfficial_PreRender(object sender, EventArgs e)
        {
            try
            {
                gvCarbonReportOfficial.UseAccessibleHeader = false;
                gvCarbonReportOfficial.HeaderRow.TableSection = TableRowSection.TableHeader;
            }
            catch
            { }
        }

        protected void gvCarbonReportPersonal_PreRender(object sender, EventArgs e)
        {
            try
            {
                gvCarbonReportPersonal.UseAccessibleHeader = false;
                gvCarbonReportPersonal.HeaderRow.TableSection = TableRowSection.TableHeader;
            }
            catch
            { }
        }

        protected void gvCarbonReportOfficial_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            try
            {
                Label lblpetVal = (e.Row.FindControl("lblpet") as Label);
                Label lbldesval = (e.Row.FindControl("lbldes") as Label);
                Label lblbusval = (e.Row.FindControl("lblbus") as Label);
                Label lblautval = (e.Row.FindControl("lblauto") as Label);
                Label lbltrnval = (e.Row.FindControl("lbltrn") as Label);
                if (lblpetVal.Text == "0")
                    lblpetVal.Text = "";
                if (lbldesval.Text == "0")
                    lbldesval.Text = "";
                if (lblbusval.Text == "0")
                    lblbusval.Text = "";
                if (lblautval.Text == "0")
                    lblautval.Text = "";
                if (lbltrnval.Text == "0")
                    lbltrnval.Text = "";

                Label lblAnlout = (e.Row.FindControl("lblout") as Label);

                    double ival1 = 1.2, ival2 = 1.3;
                    if (Convert.ToDecimal(lblAnlout.Text) <= Convert.ToDecimal(ival1))
                        lblAnlout.ForeColor = Color.Green;
                    else if (Convert.ToDecimal(lblAnlout.Text) > Convert.ToDecimal(ival1) && Convert.ToDecimal(lblAnlout.Text) <= Convert.ToDecimal(ival2))
                        lblAnlout.ForeColor = Color.Yellow;
                    else if (Convert.ToDecimal(lblAnlout.Text) > Convert.ToDecimal(ival2))
                        lblAnlout.ForeColor =Color.Red;
                
            }
            catch (Exception ex)
            { 
            }

        }

        protected void gvCarbonReportPersonal_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            try
            {
                Label lblpetVal = (e.Row.FindControl("lblpet") as Label);
                Label lbldesval = (e.Row.FindControl("lbldes") as Label);
                Label lblbusval = (e.Row.FindControl("lblbus") as Label);
                Label lblautval = (e.Row.FindControl("lblauto") as Label);
                Label lbltrnval = (e.Row.FindControl("lbltrn") as Label);
                if (lblpetVal.Text == "0")
                    lblpetVal.Text = "";
                if (lbldesval.Text == "0")
                    lbldesval.Text = "";
                if (lblbusval.Text == "0")
                    lblbusval.Text = "";
                if (lblautval.Text == "0")
                    lblautval.Text = "";
                if (lbltrnval.Text == "0")
                    lbltrnval.Text = "";

                Label lblAnlout = (e.Row.FindControl("lblout") as Label);

                double ival1 = 1.2, ival2 = 1.3;
                if (Convert.ToDecimal(lblAnlout.Text) <= Convert.ToDecimal(ival1))
                    lblAnlout.ForeColor = Color.Green;
                else if (Convert.ToDecimal(lblAnlout.Text) > Convert.ToDecimal(ival1) && Convert.ToDecimal(lblAnlout.Text) <= Convert.ToDecimal(ival2))
                    lblAnlout.ForeColor = Color.Yellow;
                else if (Convert.ToDecimal(lblAnlout.Text) > Convert.ToDecimal(ival2))
                    lblAnlout.ForeColor = Color.Red;

            }
            catch (Exception ex)
            { 
            }

        }

        protected void btnExportOfficial_Click(object sender, EventArgs e)
        {
            try
            {
                ET_Class obj_cls = new ET_Class();
                if (ViewState["officialdata"] != null)
                {
                    ExportBindOfficial((DataTable)ViewState["officialdata"]);
                    string strFileName = "CarbonFootPrint_Official_data_";
                    obj_cls.ExporttoExcel((DataTable)ViewState["officialexport"], strFileName);
                }
            }
            catch (Exception ex)
            {
            }

        }

        protected void btnExport_Click(object sender, EventArgs e)
        {
            try
            {
                ET_Class obj_cls = new ET_Class();
                if (ViewState["personaldata"] != null)
                {
                    ExportBind((DataTable)ViewState["personaldata"]);
                    string strFileName = "CarbonFootPrint_Personal_data_";
                    obj_cls.ExporttoExcel((DataTable)ViewState["personalexport"], strFileName);
                }
            }
            catch (Exception ex)
            {
            }

        }

        public void ExportBindOfficial(DataTable dt)
        {
            try
            {
                DataTable dtNew = new DataTable();

                dtNew.Columns.Add("S.No");
                dtNew.Columns.Add("Department");
                dtNew.Columns.Add("Employee ID");
                dtNew.Columns.Add("Employee Name");
                dtNew.Columns.Add("Month-Year");
                dtNew.Columns.Add("Number of family members");
                dtNew.Columns.Add("Electricity consumption per month (kwh)");
                dtNew.Columns.Add("Number of LPG cylinders used per month (unit)");
                dtNew.Columns.Add("Petrol consumption per month (Ltr)");

                dtNew.Columns.Add("Diesel consumption per month (Ltr)");
                dtNew.Columns.Add("Average distance travelled by bus per month (Kms)");
                dtNew.Columns.Add("Average distance travelled by Train per month (Kms)");
                dtNew.Columns.Add("Average distance travelled by Auto per month (Kms)");

                dtNew.Columns.Add("Carbon Footprint monthly(Kg of Co2)");
                dtNew.Columns.Add("Per year(Kg of Co2)");
                dtNew.Columns.Add("Annual carbon footprint (Tons of Co2)");
                int i = 0;
                foreach (DataRow drone in dt.Rows)
                {
                    DataRow drnew = dtNew.NewRow();

                    drnew["S.No"] = i + 1;

                    drnew["Department"] = drone["bu"].ToString();
                    drnew["Employee ID"] = drone["empid"].ToString();
                    drnew["Employee Name"] = drone["empid"].ToString();
                    drnew["Month-Year"] = drone["month_year"].ToString();
                    drnew["Number of family members"] = drone["family_members"].ToString();

                    drnew["Electricity consumption per month (kwh)"] = drone["electricity_qty"].ToString();
                    drnew["Number of LPG cylinders used per month (unit)"] = drone["lpg_qty"].ToString();
                    drnew["Petrol consumption per month (Ltr)"] = drone["ownt_petrol_lts"].ToString();

                    drnew["Diesel consumption per month (Ltr)"] = drone["ownt_deisel_lts"].ToString();
                    drnew["Average distance travelled by bus per month (Kms)"] = drone["pubt_bus_kms"].ToString();
                    drnew["Average distance travelled by Train per month (Kms)"] = drone["pubt_metro_kms"].ToString();
                    drnew["Average distance travelled by Auto per month (Kms)"] = drone["pubt_auto_kms"].ToString();

                    drnew["Carbon Footprint monthly(Kg of Co2)"] = drone["op_kg_co2_permonth"].ToString();
                    drnew["Per year(Kg of Co2)"] = drone["per_year"].ToString();
                    drnew["Annual carbon footprint (Tons of Co2)"] = drone["co2_tons_peryear"].ToString();

                    dtNew.Rows.Add(drnew);
                    i++;
                }
                ViewState["officialexport"] = dtNew;
            }
            catch (Exception ex) 
            { 
            }

        }

        public void ExportBind(DataTable dt)
        {
            try
            {
                DataTable dtNew = new DataTable();

                dtNew.Columns.Add("S.No");
                dtNew.Columns.Add("Department");
                dtNew.Columns.Add("Employee ID");
                dtNew.Columns.Add("Employee Name");
                dtNew.Columns.Add("Month-Year");
                dtNew.Columns.Add("Number of family members");
                dtNew.Columns.Add("Electricity consumption per month (kwh)");
                dtNew.Columns.Add("Number of LPG cylinders used per month (unit)");
                dtNew.Columns.Add("Petrol consumption per month (Ltr)");

                dtNew.Columns.Add("Diesel consumption per month (Ltr)");
                dtNew.Columns.Add("Average distance travelled by bus per month (Kms)");
                dtNew.Columns.Add("Average distance travelled by Train per month (Kms)");
                dtNew.Columns.Add("Average distance travelled by Auto per month (Kms)");

                dtNew.Columns.Add("Carbon Footprint monthly(Kg of Co2)");
                dtNew.Columns.Add("Per year(Kg of Co2)");
                dtNew.Columns.Add("Annual carbon footprint (Tons of Co2)");
                int i = 0;
                foreach (DataRow drone in dt.Rows)
                {
                    DataRow drnew = dtNew.NewRow();

                    drnew["S.No"] =i+1;

                    drnew["Department"] = drone["bu"].ToString();
                    drnew["Employee ID"] = drone["empid"].ToString();
                    drnew["Employee Name"] = drone["empid"].ToString();
                    drnew["Month-Year"] = drone["month_year"].ToString();
                    drnew["Number of family members"] = drone["official_family_members"].ToString();

                    drnew["Electricity consumption per month (kwh)"] = drone["official_electricity_qty"].ToString();
                    drnew["Number of LPG cylinders used per month (unit)"] = drone["official_lpg_qty"].ToString();
                    drnew["Petrol consumption per month (Ltr)"] = drone["official_ownt_petrol_lts"].ToString();

                    drnew["Diesel consumption per month (Ltr)"] = drone["official_ownt_deisel_lts"].ToString();
                    drnew["Average distance travelled by bus per month (Kms)"] = drone["official_pubt_bus_kms"].ToString();
                    drnew["Average distance travelled by Train per month (Kms)"] = drone["official_pubt_metro_kms"].ToString();
                    drnew["Average distance travelled by Auto per month (Kms)"] = drone["official_pubt_auto_kms"].ToString();

                    drnew["Carbon Footprint monthly(Kg of Co2)"] = drone["official_op_kg_co2_permonth"].ToString();
                    drnew["Per year(Kg of Co2)"] = drone["official_per_year"].ToString();
                    drnew["Annual carbon footprint (Tons of Co2)"] = drone["official_co2_tons_peryear"].ToString();
                    
                    dtNew.Rows.Add(drnew);
                    i++;
                }
                ViewState["personalexport"] = dtNew;
            }
            catch (Exception ex) 
            {
            }

        }

        #endregion Export Click

    }
}