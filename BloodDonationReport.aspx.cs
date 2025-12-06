using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Globalization;
using System.Web.Script.Serialization;
using System.Web.Services;
using System.Web.Script.Services;
using System.Web.UI.DataVisualization.Charting;
using System.Drawing;
using System.Text;

namespace WebIPM.CFPT
{
    public partial class BloodDonationReport : System.Web.UI.Page
    {
        ETTool.ET_Class obj_cls = new ETTool.ET_Class();
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (!WEBIPM_Common.SessionValidate())
                {
                    // Response.Redirect("../Login/Login.aspx");
                }
                if (!IsPostBack)
                {
                    GetLocation();
                    RemoveDuplicateItems(ddlLoca);
                    LoadBDList();
                }
            }
            catch (Exception ex) { }
        }
        public void GetLocation()
        {
            DataTable dtbLocation = GetTrainingLocation();
            Master.bindDropDownList(ddlLoca, dtbLocation, "tlocation", "tlocation");
            ddlLoca.Items.Add("ALL");
        }
        public static void RemoveDuplicateItems(DropDownList ddl)
        {
            for (int i = 0; i < ddl.Items.Count; i++)
            {
                ddl.SelectedIndex = i;
                string str = ddl.SelectedItem.ToString();
                for (int counter = i + 1; counter < ddl.Items.Count; counter++)
                {
                    ddl.SelectedIndex = counter;
                    string compareStr = ddl.SelectedItem.ToString();
                    if (str == compareStr)
                    {
                        ddl.Items.RemoveAt(counter);
                        counter = counter - 1;
                    }
                }
            }
        }
        public void LoadBDList()
        {
            try
            {
                DataTable dtData = ICPM_statusdata();

                if (dtData.Rows.Count > 0)
                {
                    gvwProjData.DataSource = dtData;
                    gvwProjData.DataBind();
                    ViewState["exp1"] = dtData;
                }
                else
                {
                    // lblPrCount.Text = "";// dtData.Rows.Count.ToString();
                    gvwProjData.DataSource = null;
                    gvwProjData.DataBind();
                }
            }
            catch (Exception ex)
            { }
        }
        protected void gvwProjData_PreRender(object sender, EventArgs e)
        {
            try
            {
                gvwProjData.UseAccessibleHeader = false;
                gvwProjData.HeaderRow.TableSection = TableRowSection.TableHeader;
            }
            catch (Exception ex)
            { }
        }
        public static NPGCore.PGDBClass gobjDBipm = new NPGCore.PGDBClass();
        public DataTable GetTrainingLocation()
        {
            return gobjDBipm.select("get_traininglocation", CommandType.StoredProcedure);
        }
        public static DataTable ICPM_statusdata()
        {
            return gobjDBipm.select("ic_get_bdrequestdata", CommandType.StoredProcedure);
        }
      
        public DataTable ICPM_statusdata_ByLoca(String strloc)
        {
            String[,] Param = new String[1, 3];

            Param[0, 0] = Master.gobjDB.gstrString;
            Param[0, 1] = strloc;
            Param[0, 2] = "@loca";

            return Master.gobjDB.select("ic_get_bdrequestdata_byLoc", CommandType.StoredProcedure, Param);
        }
        protected void btnProjExp_Click(object sender, EventArgs e)
        {
            try
            {
                ExcelBind();
                string strFileName = "BloodDonationList_";
                obj_cls.ExporttoExcel((DataTable)ViewState["exp1"], strFileName);
            }
            catch (Exception ex) { }
        }
        protected void ExcelBind()
        {
            try
            {
                DataTable dtNew = (DataTable)ViewState["exp1"];
                if (dtNew.Rows.Count > 0)
                {
                    DataTable dtdata = new DataTable();

                    dtdata.Columns.Add("S.No");
                    dtdata.Columns.Add("EMPID");
                    dtdata.Columns.Add("EMP Name");
                    dtdata.Columns.Add("BU");
                    dtdata.Columns.Add("Location");
                    dtdata.Columns.Add("Gender");
                   
                  //  dtdata.Columns.Add("Remarks");
                   // dtdata.Columns.Add("Summary");
                    int i = 0;
                    foreach (DataRow drs in dtNew.Rows)
                    {

                        DataRow drnew = dtdata.NewRow();
                        drnew["S.No"] = i + 1;
                        drnew["EMPID"] = drs["ecno"].ToString();
                        drnew["EMP Name"] = drs["ename"].ToString();
                        drnew["BU"] = drs["bu"].ToString();


                        drnew["Gender"] = drs["gendr"].ToString();
                        drnew["Location"] = drs["location"].ToString();

                        dtdata.Rows.Add(drnew);
                        i++;
                    }
                    ViewState["exp1"] = dtdata;
                }
            }
            catch (Exception ex) { }
        }
        protected void btnGetData_Click(object sender, EventArgs e)
        {
            try
            {
                DataTable dtData = new DataTable();
                string strloc = ddlLoca.SelectedItem.Text;
                if (strloc != "(Select)")
                {
                    if (strloc == "ALL")
                    {
                        dtData = ICPM_statusdata();
                    }
                    else
                        dtData = ICPM_statusdata_ByLoca(strloc);
                }
                else
                    dtData = ICPM_statusdata();
                if (dtData.Rows.Count > 0)
                {
                    gvwProjData.DataSource = dtData;
                    gvwProjData.DataBind();
                    ViewState["exp1"] = dtData;
                }
                else
                {
                    gvwProjData.DataSource = null;
                    gvwProjData.DataBind();
                }
            }
            catch (Exception ex) { }
        }

    }
}