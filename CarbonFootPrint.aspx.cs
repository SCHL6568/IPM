using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Script.Services;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.Script.Serialization;
using System.IO;
using System.Text.RegularExpressions;

namespace WebIPM.CFPT
{
    public partial class CarbonFootPrint : System.Web.UI.Page
    {
        UserSession m_ocSession = new UserSession();

        public NPGCore.PGDBClass gobjDBipm = new NPGCore.PGDBClass();
        public UserSession obj_Session = new UserSession();
        OS.OSOperations m_ocOpera = new OS.OSOperations();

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
                    DataTable dt = new DataTable();
                    dt = GetIIC_CarbonFootPrintUserhData(obj_Session.gstrBusinessunitName, obj_Session.gstrEmpCode.ToUpper(), DateTime.Now.ToString("MMM-yyyy"));
                    if(dt.Rows.Count>0)
                    {
                        ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alert", "alert('Carbon FootPrint data already existed for this month..!')", true);
                    }
                }
            }
            catch (Exception ex)
            { }
        }

        public void saveData()
        {
            try
            {
                double ddMon_output = 0, ddyer_output = 0, dd_co2_yer_output;

                double ele_emi = 0.82, lpg_emi = 2.98, ele_mot = 0, lpg_mot = 0;
                //Emission declaration
                double ownt_pet_emi = 2.30, pet_mot = 0, ownt_des_emi = 2.68, des_mot = 0, pt_bus_emi = 0.05, bus_mot = 0,
                pt_auto_emi = 0.05, auto_mot = 0, pt_train_emi = 0.1, trn_mot = 0;

                //Domestic cal
                if (txtLPG.Text != "")
                { lpg_mot = (Convert.ToInt32(txtLPG.Text) * lpg_emi) / Convert.ToInt32(txtfmembers.Text); }
                if (txtElectric.Text != "")
                { ele_mot = (Convert.ToInt32(txtElectric.Text) * ele_emi) / Convert.ToInt32(txtfmembers.Text); }

                //Transport emission cal
                if (txtPetrol.Text != "")
                { pet_mot = Math.Round((Convert.ToInt32(txtPetrol.Text) * ownt_pet_emi) / Convert.ToInt32(ddlPetFM.SelectedItem.Text), 2); }
                if (txtDisel.Text != "")
                { des_mot = Math.Round((Convert.ToInt32(txtDisel.Text) * ownt_des_emi) / Convert.ToInt32(ddldisFm.SelectedItem.Text), 2); }
                //public trans
                if (txtBus.Text != "")
                { bus_mot = Math.Round((Convert.ToInt32(txtBus.Text) * Convert.ToInt32(ddlbusFM.SelectedItem.Text)) * pt_bus_emi, 2); }
                if (txtAuto.Text != "")
                { auto_mot = Math.Round((Convert.ToInt32(txtAuto.Text)* Convert.ToInt32(ddlAutoFM.SelectedItem.Text)) * pt_auto_emi, 2); }
                if (txtMetro.Text != "")
                { trn_mot = Math.Round((Convert.ToInt32(txtMetro.Text) * Convert.ToInt32(ddltrnFM.SelectedItem.Text))* pt_train_emi,2); }

                ddMon_output = Math.Round(lpg_mot + ele_mot + auto_mot + bus_mot + des_mot + pet_mot + trn_mot, 3);

                ddyer_output = (ddMon_output * 12);
                dd_co2_yer_output = (ddMon_output * 12) / 1000;
               //ddMon_output = ddMon_output / 1000;

                string strBU = obj_Session.gstrBusinessunitName;
                bool bol = Convert.ToBoolean(Insert_CorbonFootPrintData(strBU, obj_Session.gstrEmpCode.ToUpper(), DateTime.Now.ToString(),
                    txtfmembers.Text, txtElectric.Text, txtLPG.Text, txtPetrol.Text, txtDisel.Text, txtBus.Text, txtAuto.Text, txtMetro.Text,
                    ddMon_output.ToString(), ddyer_output.ToString(),dd_co2_yer_output.ToString(),ele_mot.ToString(),lpg_mot.ToString(),pet_mot.ToString(),
                    des_mot.ToString(),bus_mot.ToString(),auto_mot.ToString(),trn_mot.ToString()));
                if (bol)
                {
                    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alert", "alert('Carbon FootPrint data saved Successfully...')", true);
                }
                else
                {
                    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alert", "alert('Something went wrong...')", true);
                }
            }
            catch (Exception ex)
            {

            }
        }
        protected void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                DataTable dt = new DataTable();
                dt = GetIIC_CarbonFootPrintUserhData(obj_Session.gstrBusinessunitName, obj_Session.gstrEmpCode.ToUpper(), DateTime.Now.ToString("MMM-yyyy"));
                if (dt.Rows.Count > 0)
                {
                    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alert", "alert('Carbon FootPrint data already existed for this month..!')", true);
                }
                else
                    saveData();
            }
            catch (Exception ex) { }
            ClearAll();
        }
        protected void btnUpdate_Click(object sender, EventArgs e)
        {

        }

        #region webmethods
        public DataTable GetIIC_CarbonFootPrintUserhData(string strbu, string stremp,string mnth)
        {
            string[,] Param = new string[3, 3];

            Param[0, 0] = gobjDBipm.gstrString;
            Param[0, 1] = strbu.ToString();
            Param[0, 2] = "@depart";

            Param[1, 0] = gobjDBipm.gstrString;
            Param[1, 1] = stremp.ToString();
            Param[1, 2] = "@userid";

            Param[2, 0] = gobjDBipm.gstrString;
            Param[2, 1] = mnth.ToString();
            Param[2, 2] = "@mnth";

            return gobjDBipm.select("iic_carbon_footprint_userdataunique", CommandType.StoredProcedure, Param);

        }
        public string Insert_CorbonFootPrintData(string bu, string empid, string report_date, string family_members, string electricity_qty, string lpg_qty, string
            ownt_petrol_lts, string ownt_deisel_lts, string pubt_bus_kms, string pubt_auto_kms, string pubt_metro_kms, string op_kg_co2_permonth, string per_year, 
            string co2_tons_peryear, string elec_co2_kgs_month, string lpg_co2_kgs_month, string pet_co2_kgs_month,string diesl_co2_kgs_month,
            string bus_co2_kgs_month, string auto_co2_kgs_month, string tarin_co2_kgs_month)
        {
            String[,] Param = new String[21, 3];

            Param[0, 0] = gobjDBipm.gstrString;
            Param[0, 1] = bu;
            Param[0, 2] = "@bu";

            Param[1, 0] = gobjDBipm.gstrString;
            Param[1, 1] = empid;
            Param[1, 2] = "@empid";

            Param[2, 0] = gobjDBipm.gstrDate;
            Param[2, 1] = report_date;
            Param[2, 2] = "@report_date";

            Param[3, 0] = gobjDBipm.gstrInteger;
            if (family_members == "" || family_members == null)
            {
                Param[3, 1] = null;
            }
            else
            {
                Param[3, 1] = family_members;
            }
           // Param[3, 1] = family_members;
            Param[3, 2] = "@family_members";

            Param[4, 0] = gobjDBipm.gstrInteger;
            if (electricity_qty == "" || electricity_qty == null)
            {
                Param[4, 1] = null;
            }
            else
            {
                Param[4, 1] = electricity_qty;
            }
            Param[4, 2] = "@electricity_qty";

            Param[5, 0] = gobjDBipm.gstrInteger;
            if (lpg_qty == "" || lpg_qty == null)
            {
                Param[5, 1] = null;
            }
            else
            {
                Param[5, 1] = lpg_qty;
            }
            Param[5, 2] = "@lpg_qty";

            Param[6, 0] = gobjDBipm.gstrInteger;
            if (ownt_petrol_lts == "" || ownt_petrol_lts == null)
            {
                Param[6, 1] = null;
            }
            else
            {
                Param[6, 1] = ownt_petrol_lts;
            }
            Param[6, 2] = "@ownt_petrol_lts";

            Param[7, 0] = gobjDBipm.gstrInteger;
            if (ownt_deisel_lts == "" || ownt_deisel_lts == null)
            {
                Param[7, 1] = null;
            }
            else
            {
                Param[7, 1] = ownt_deisel_lts;
            }
            Param[7, 2] = "@ownt_deisel_lts";

            Param[8, 0] = gobjDBipm.gstrInteger;
            if (pubt_bus_kms == "" || pubt_bus_kms == null)
            {
                Param[8, 1] = null;
            }
            else
            {
                Param[8, 1] = pubt_bus_kms;
            }
            Param[8, 2] = "@pubt_bus_kms";

            Param[9, 0] = gobjDBipm.gstrInteger;
            if (pubt_auto_kms == "" || pubt_auto_kms == null)
            {
                Param[9, 1] = null;
            }
            else
            {
                Param[9, 1] = pubt_auto_kms;
            }
            Param[9, 2] = "@pubt_auto_kms";

            Param[10, 0] = gobjDBipm.gstrInteger;
            if (pubt_metro_kms == "" || pubt_metro_kms == null)
            {
                Param[10, 1] = null;
            }
            else
            {
                Param[10, 1] = pubt_metro_kms;
            }
            Param[10, 2] = "@pubt_metro_kms";

            Param[11, 0] = gobjDBipm.gstrDecimal;
            Param[11, 1] = op_kg_co2_permonth;
            Param[11, 2] = "@op_kg_co2_permonth";

            Param[12, 0] = gobjDBipm.gstrDecimal;
            Param[12, 1] = per_year;
            Param[12, 2] = "@per_year";

            Param[13, 0] = gobjDBipm.gstrDecimal;
            Param[13, 1] = co2_tons_peryear;
            Param[13, 2] = "@co2_tons_peryear";

            //,,,,,,
            Param[14, 0] = gobjDBipm.gstrDecimal;
            Param[14, 1] = elec_co2_kgs_month;
            Param[14, 2] = "@elec_co2_kgs_month";

            Param[15, 0] = gobjDBipm.gstrDecimal;
            Param[15, 1] = lpg_co2_kgs_month;
            Param[15, 2] = "@lpg_co2_kgs_month";

            Param[16, 0] = gobjDBipm.gstrDecimal;
            Param[16, 1] = pet_co2_kgs_month;
            Param[16, 2] = "@pet_co2_kgs_month";

            Param[17, 0] = gobjDBipm.gstrDecimal;
            Param[17, 1] = diesl_co2_kgs_month;
            Param[17, 2] = "@diesl_co2_kgs_month";

            Param[18, 0] = gobjDBipm.gstrDecimal;
            Param[18, 1] = bus_co2_kgs_month;
            Param[18, 2] = "@bus_co2_kgs_month";

            Param[19, 0] = gobjDBipm.gstrDecimal;
            Param[19, 1] = auto_co2_kgs_month;
            Param[19, 2] = "@auto_co2_kgs_month";

            Param[20, 0] = gobjDBipm.gstrDecimal;
            Param[20, 1] = tarin_co2_kgs_month;
            Param[20, 2] = "@tarin_co2_kgs_month";

            return gobjDBipm.selectScalar("insert_iic_carbon_footprint_data", CommandType.StoredProcedure, Param);
        }

        #endregion
      
        #region Cancel and Clear

        public void ClearAll()
        {
            txtAuto.Text = "";
            txtBus.Text = "";
            txtDisel.Text = "";
            txtElectric.Text = "";
            txtfmembers.Text = "";
            txtLPG.Text = "";
            txtMetro.Text = "";
            txtPetrol.Text = "";
            ddlAutoFM.ClearSelection();
            ddlbusFM.ClearSelection();
            ddldisFm.ClearSelection();
            ddlPetFM.ClearSelection();
            ddltrnFM.ClearSelection();
            txtfmembers.Focus();
        }
        protected void btnClear_Click(object sender, EventArgs e)
        {
            ClearAll();
        }
        protected void btnCancel_Click(object sender, EventArgs e)
        {
            ClearAll();
        }



        #endregion

        protected void btnViewChart_Click(object sender, EventArgs e)
        {
            this.Page.Response.Redirect("FootPrintBarchart.aspx");
        }
    }
}