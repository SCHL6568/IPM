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
    public partial class CFP : System.Web.UI.Page
    {
        #region Pageload methods

        UserSession m_ocSession = new UserSession();

        public static NPGCore.PGDBClass gobjDBipm = new NPGCore.PGDBClass();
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
                    DataTable dtbdepartments = WEBIPM_Common.WEBIPM_loadDepartments();
                    CFP_Common.BindDDLData(ddlDepartment, dtbdepartments, "name", "id");
                    txtfmembers.Text = "1";
                    LoadMonthYear();

                    ddlDepartment.Items.FindByText(obj_Session.gstrBusinessunitName).Selected = true;
                    DataTable dtUsers = WEBIPM_Common.GetEmployeeByBU(obj_Session.gstrBusinessunitID);
                    CFP_Common.BindDDLData(ddlUser, dtUsers, "code", "empid");
                    ddlUser.Items.FindByText(obj_Session.gstrEmpCode.ToUpper()).Selected = true;
                    if (obj_Session.gstrEmpCode.ToUpper() == "SCHL6568" || obj_Session.gstrEmpCode.ToUpper() == "SAN")
                    {                        
                        divofc.Visible = true;
                    }                   
                }
            }
            catch (Exception ex)
            { }
        }

        public void LoadMonthYear()
        {
            try
            {
                DataTable dtuserdata = new DataTable();
                dtuserdata = Edit_Carbon_FootPrint_ByUser(obj_Session.gstrEmpCode.ToUpper());
                ddlMonth.Items.Insert(0, new ListItem("---Select---", "---Select---"));
                ddlMonth1.Items.Insert(0, new ListItem("---Select---", "---Select---"));
                if (dtuserdata.Rows.Count > 0)
                {
                    foreach (DataRow dritem in dtuserdata.Rows)
                    {
                        ddlMonth.Items.Add(dritem["monthyear"].ToString());
                        ddlMonth1.Items.Add(dritem["monthyear"].ToString());
                    }
                    ViewState["data"]= dtuserdata;
                }
            }
            catch(Exception ex)
            { }
        }

        #endregion

        #region Save click        
        public void saveData()
        {
            try
            {
                double ddMon_output = 0, ddyer_output = 0, dd_co2_yer_output=0;

                double ele_emi = 0.82, lpg_emi = 2.98, ele_mot = 0, lpg_mot = 0;
                //Emission declaration
                double ownt_pet_emi = 2.30, pet_mot = 0, ownt_des_emi = 2.68, des_mot = 0, pt_bus_emi = 0.05, bus_mot = 0,
                pt_auto_emi = 0.05, auto_mot = 0, pt_train_emi = 0.1, trn_mot = 0;
                int strpet=0, strdisl=0, strbus=0, strauto=0, strtrn=0;
               
                    //Domestic cal
                if (txtLPG.Text != "")
                { lpg_mot = Math.Round((Convert.ToDouble(txtLPG.Text) * lpg_emi*(14.2)) / Convert.ToInt32(txtfmembers.Text),3); }
                if (txtElectric.Text != "")
                { ele_mot = (Convert.ToInt32(txtElectric.Text) * ele_emi) / Convert.ToInt32(txtfmembers.Text); }

                //Transport emission cal
                if (txtPetrol.Text != "")
                { pet_mot = Math.Round((Convert.ToInt32(txtPetrol.Text) * ownt_pet_emi) / Convert.ToInt32(ddlPetFM.SelectedItem.Text), 2);
                    strpet = Convert.ToInt32(ddlPetFM.SelectedItem.Text);
                }
                if (txtDisel.Text != "")
                { des_mot = Math.Round((Convert.ToInt32(txtDisel.Text) * ownt_des_emi) / Convert.ToInt32(ddldisFm.SelectedItem.Text), 2);
                    strdisl = Convert.ToInt32(ddldisFm.SelectedItem.Text);
                }
                //public trans
                if (txtBus.Text != "")
                { bus_mot = Math.Round((Convert.ToInt32(txtBus.Text) * Convert.ToInt32(ddlbusFM.SelectedItem.Text)) * pt_bus_emi, 2);
                    strbus = Convert.ToInt32(ddlbusFM.SelectedItem.Text);
                }
                if (txtAuto.Text != "")
                { auto_mot = Math.Round((Convert.ToInt32(txtAuto.Text) * Convert.ToInt32(ddlAutoFM.SelectedItem.Text)) * pt_auto_emi, 2);
                    strauto = Convert.ToInt32(ddlAutoFM.SelectedItem.Text);
                }
                if (txtMetro.Text != "")
                { trn_mot = Math.Round((Convert.ToInt32(txtMetro.Text) * Convert.ToInt32(ddltrnFM.SelectedItem.Text)) * pt_train_emi, 2);
                    strtrn = Convert.ToInt32(ddltrnFM.SelectedItem.Text);
                }

                ddMon_output = Math.Round(lpg_mot + ele_mot + auto_mot + bus_mot + des_mot + pet_mot + trn_mot, 3);

                ddyer_output = (ddMon_output * 12);
                dd_co2_yer_output = (ddMon_output * 12) / 1000;

                //Official calculation

                double ddMon_output_off = 0, ddyer_output_off = 0, dd_co2_yer_output_off = 0;

                double ele_emi_off = 0.82, lpg_emi_off = 2.98, ele_mot_off = 0, lpg_mot_off = 0;
                //Emission declaration
                double ownt_pet_emi_off = 2.30, pet_mot_off = 0, ownt_des_emi_off = 2.68, des_mot_off = 0, pt_bus_emi_off = 0.05, bus_mot_off = 0,
                pt_auto_emi_off = 0.05, auto_mot_off = 0, pt_train_emi_off = 0.1, trn_mot_off = 0;
                int strpet_off = 0, strdisl_off = 0, strbus_off = 0, strauto_off = 0, strtrn_off = 0;

                if (txtLPG_off.Text != "")
                { lpg_mot_off = Math.Round((Convert.ToDouble(txtLPG_off.Text) * lpg_emi_off * (14.2)) / Convert.ToInt32(txtfmembers_off.Text), 3); }
                if (txtElectric_off.Text != "")
                { ele_mot_off = (Convert.ToInt32(txtElectric_off.Text) * ele_emi_off) / Convert.ToInt32(txtfmembers_off.Text); }

                //Transport emission cal
                if (txtPetrol_off.Text != "")
                {
                    pet_mot_off = Math.Round((Convert.ToInt32(txtPetrol_off.Text) * ownt_pet_emi_off) / Convert.ToInt32(ddlPetFM_off.SelectedItem.Text), 2);
                    strpet_off = Convert.ToInt32(ddlPetFM_off.SelectedItem.Text);
                }
                if (txtDisel_off.Text != "")
                {
                    des_mot_off = Math.Round((Convert.ToInt32(txtDisel_off.Text) * ownt_des_emi_off) / Convert.ToInt32(ddldisFm_off.SelectedItem.Text), 2);
                    strdisl_off = Convert.ToInt32(ddldisFm_off.SelectedItem.Text);
                }
                //public trans
                if (txtBus_off.Text != "")
                {
                    bus_mot_off = Math.Round((Convert.ToInt32(txtBus_off.Text) * Convert.ToInt32(ddlbusFM_off.SelectedItem.Text)) * pt_bus_emi_off, 2);
                    strbus_off = Convert.ToInt32(ddlbusFM_off.SelectedItem.Text);
                }
                if (txtAuto_off.Text != "")
                {
                    auto_mot_off = Math.Round((Convert.ToInt32(txtAuto_off.Text) * Convert.ToInt32(ddlAutoFM_off.SelectedItem.Text)) * pt_auto_emi_off, 2);
                    strauto_off = Convert.ToInt32(ddlAutoFM_off.SelectedItem.Text);
                }
                if (txtMetro_off.Text != "")
                {
                    trn_mot_off = Math.Round((Convert.ToInt32(txtMetro_off.Text) * Convert.ToInt32(ddltrnFM_off.SelectedItem.Text)) * pt_train_emi_off, 2);
                    strtrn_off = Convert.ToInt32(ddltrnFM_off.SelectedItem.Text);
                }

                ddMon_output_off = Math.Round(lpg_mot_off + ele_mot_off + auto_mot_off + bus_mot_off + des_mot_off + pet_mot_off + trn_mot_off, 3);

                ddyer_output_off = (ddMon_output_off * 12);
                dd_co2_yer_output_off = (ddMon_output_off * 12) / 1000;

                string strofcUser = obj_Session.gstrEmpCode.ToUpper();
                if (chkOfficeCFP.Checked == true)
                    strofcUser = "Office";

                if (obj_Session.gstrEmpCode.ToUpper() != "")
                {
                    DataTable dt = new DataTable();
                    dt = GetIIC_CarbonFootPrintUserhData(obj_Session.gstrBusinessunitName, strofcUser, DateTime.Now.ToString("MMM-yyyy"));
                    if (dt.Rows.Count > 0)
                    {
                        ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alert", "alert('Carbon FootPrint data already existed for current month..!')", true);
                    }
                    else
                    {
                        string strBU = obj_Session.gstrBusinessunitName;

                        bool bol = Convert.ToBoolean(Insert_CorbonFootPrintData(strBU, strofcUser, DateTime.Now.ToString(),
                            txtfmembers.Text, txtElectric.Text, txtLPG.Text, txtPetrol.Text, txtDisel.Text, txtBus.Text, txtAuto.Text, txtMetro.Text,
                            ddMon_output.ToString(), ddyer_output.ToString(), dd_co2_yer_output.ToString(), ele_mot.ToString(), lpg_mot.ToString(), pet_mot.ToString(),
                            des_mot.ToString(), bus_mot.ToString(), auto_mot.ToString(), trn_mot.ToString(), strpet.ToString(), strdisl.ToString(),
                            strbus.ToString(), strauto.ToString(), strtrn.ToString(),
                             txtfmembers_off.Text, txtElectric_off.Text, txtLPG_off.Text, txtPetrol_off.Text, txtDisel_off.Text, txtBus_off.Text, txtAuto_off.Text, txtMetro_off.Text,
                            ddMon_output_off.ToString(), ddyer_output_off.ToString(), dd_co2_yer_output_off.ToString(), ele_mot_off.ToString(), lpg_mot_off.ToString(), pet_mot_off.ToString(),
                            des_mot_off.ToString(), bus_mot_off.ToString(), auto_mot_off.ToString(), trn_mot_off.ToString(), strpet_off.ToString(), strdisl_off.ToString(),
                            strbus_off.ToString(), strauto_off.ToString(), strtrn_off.ToString()));
                        if (bol)
                        {
                            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alert", "alert('Carbon FootPrint data saved Successfully...')", true);
                            this.Page.Response.Redirect("cfpchart.aspx");
                        }
                        else
                        {
                            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alert", "alert('Something went wrong...')", true);
                        }
                    }
                }
            }
            catch (Exception ex)
            {

            }
            chkEdit.Checked = false;
        }
        protected void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                saveData();
            }
            catch (Exception ex) { }
            ClearAll();
            chkOfficeCFP.Checked = false;
        }

        #endregion

        #region Edit Load and Update Click
        public void EditDataLoad(DataTable dtdata,DropDownList ddlid)
        {
            try
            {
                DataRow[] drnew = dtdata.Select("monthyear='" + ddlid.SelectedItem.Text + "'");
                if (drnew.Length > 0)
                {
                    divSave.Visible = false;
                    divUpdate.Visible = true;
                    hdnslno.Value = drnew[0]["sno"].ToString();
                    txtfmembers.Text = drnew[0]["family_members"].ToString();
                    if (drnew[0]["electricity_qty"].ToString() != "")
                    {
                        chkwfhuser.Checked = true;
                        txtElectric.Text = drnew[0]["electricity_qty"].ToString();
                    }
                    else
                    {
                        chkwfhuser.Checked = false;
                        txtElectric.Text = "";
                    }
                    txtLPG.Text = drnew[0]["lpg_qty"].ToString();

                    txtPetrol.Text = drnew[0]["ownt_petrol_lts"].ToString();
                    if (drnew[0]["petrol_fm"].ToString() != "")
                        ddlPetFM.Items.FindByText(drnew[0]["petrol_fm"].ToString()).Selected = true;
                    txtDisel.Text = drnew[0]["ownt_deisel_lts"].ToString();
                    if (drnew[0]["diesel_fm"].ToString() != "")
                        ddldisFm.Items.FindByText(drnew[0]["diesel_fm"].ToString()).Selected = true;
                    txtBus.Text = drnew[0]["pubt_bus_kms"].ToString();
                    //if (drnew[0]["bus_fm"].ToString() != "")
                    //    ddlbusFM.Items.FindByText(drnew[0]["bus_fm"].ToString()).Selected = true;
                    txtAuto.Text = drnew[0]["pubt_auto_kms"].ToString();
                    //if (drnew[0]["auto_fm"].ToString() != "")
                    //    ddlAutoFM.Items.FindByText(drnew[0]["auto_fm"].ToString()).Selected = true;
                    txtMetro.Text = drnew[0]["pubt_metro_kms"].ToString();
                    //if (drnew[0]["train_fm"].ToString() != "")
                    //    ddltrnFM.Items.FindByText(drnew[0]["train_fm"].ToString()).Selected = true;

                    //official CFPT data
                    txtfmembers_off.Text = drnew[0]["off_family_members"].ToString();
                    txtElectric_off.Text = drnew[0]["off_electricity_qty"].ToString();
                    txtLPG_off.Text = drnew[0]["off_lpg_qty"].ToString();

                    txtPetrol_off.Text = drnew[0]["off_ownt_petrol_lts"].ToString();
                    if (drnew[0]["off_pet_fm"].ToString() != "0"&& drnew[0]["off_pet_fm"].ToString() != "")
                    {
                        string str1 = drnew[0]["off_pet_fm"].ToString();
                        ddlPetFM_off.Items.FindByText(str1).Selected = true;
                    }
                    txtDisel_off.Text = drnew[0]["off_ownt_deisel_lts"].ToString();
                    if (drnew[0]["off_disl_fm"].ToString() != "0" && drnew[0]["off_disl_fm"].ToString() != "")
                        ddldisFm_off.Items.FindByText(drnew[0]["off_disl_fm"].ToString()).Selected = true;
                    txtBus_off.Text = drnew[0]["off_pubt_bus_kms"].ToString();
                    if (drnew[0]["off_bus_fm"].ToString() != "" && drnew[0]["off_bus_fm"].ToString() != "")
                        ddlbusFM_off.Items.FindByText(drnew[0]["off_bus_fm"].ToString()).Selected = true;
                    txtAuto_off.Text = drnew[0]["off_pubt_auto_kms"].ToString();
                    if (drnew[0]["off_auto_fm"].ToString() != "" && drnew[0]["off_auto_fm"].ToString() != "")
                        ddlAutoFM_off.Items.FindByText(drnew[0]["off_auto_fm"].ToString()).Selected = true;
                    txtMetro_off.Text = drnew[0]["off_pubt_metro_kms"].ToString();
                    if (drnew[0]["off_trn_fm"].ToString() != "" && drnew[0]["off_trn_fm"].ToString() != "")
                        ddltrnFM_off.Items.FindByText(drnew[0]["off_trn_fm"].ToString()).Selected = true;
                }
                else
                    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alert", "alert('No data found for this month..!')", true);
            }
            catch (Exception ex) { }
        }

        protected void ddlMonth_SelectedIndexChanged(object sender, EventArgs e)
        {
            ClearAll();
            try
            {
                DataTable dtsam = (DataTable)ViewState["data"];
                EditDataLoad(dtsam,ddlMonth);
            }
            catch (Exception ex) { }
        }
        public void UpdateData()
        {
            try
            {
                double ddMon_output = 0, ddyer_output = 0, dd_co2_yer_output=0;

                double ele_emi = 0.82, lpg_emi = 2.98, ele_mot = 0, lpg_mot = 0;
                //Emission declaration
                double ownt_pet_emi = 2.30, pet_mot = 0, ownt_des_emi = 2.68, des_mot = 0, pt_bus_emi = 0.05, bus_mot = 0,
                pt_auto_emi = 0.05, auto_mot = 0, pt_train_emi = 0.1, trn_mot = 0;
                int strpet = 0, strdisl = 0, strbus = 0, strauto = 0, strtrn = 0;

                //Domestic cal
                if (txtLPG.Text != "")
                { lpg_mot = Math.Round((Convert.ToDouble(txtLPG.Text) * lpg_emi * (14.2)) / Convert.ToInt32(txtfmembers.Text), 3); }
                if (txtElectric.Text != "")
                { ele_mot = (Convert.ToInt32(txtElectric.Text) * ele_emi) / Convert.ToInt32(txtfmembers.Text); }

                //Transport emission cal
                if (txtPetrol.Text != "")
                {
                    pet_mot = Math.Round((Convert.ToInt32(txtPetrol.Text) * ownt_pet_emi) / Convert.ToInt32(ddlPetFM.SelectedItem.Text), 2);
                    strpet = Convert.ToInt32(ddlPetFM.SelectedItem.Text);
                }
                if (txtDisel.Text != "")
                {
                    des_mot = Math.Round((Convert.ToInt32(txtDisel.Text) * ownt_des_emi) / Convert.ToInt32(ddldisFm.SelectedItem.Text), 2);
                    strdisl = Convert.ToInt32(ddldisFm.SelectedItem.Text);
                }
                //public trans
                if (txtBus.Text != "")
                {
                    bus_mot = Math.Round((Convert.ToInt32(txtBus.Text) * Convert.ToInt32(ddlbusFM.SelectedItem.Text)) * pt_bus_emi, 2);
                    strbus = Convert.ToInt32(ddlbusFM.SelectedItem.Text);
                }
                if (txtAuto.Text != "")
                {
                    auto_mot = Math.Round((Convert.ToInt32(txtAuto.Text) * Convert.ToInt32(ddlAutoFM.SelectedItem.Text)) * pt_auto_emi, 2);
                    strauto = Convert.ToInt32(ddlAutoFM.SelectedItem.Text);
                }
                if (txtMetro.Text != "")
                {
                    trn_mot = Math.Round((Convert.ToInt32(txtMetro.Text) * Convert.ToInt32(ddltrnFM.SelectedItem.Text)) * pt_train_emi, 2);
                    strtrn = Convert.ToInt32(ddltrnFM.SelectedItem.Text);
                }

                ddMon_output = Math.Round(lpg_mot + ele_mot + auto_mot + bus_mot + des_mot + pet_mot + trn_mot, 3);

                ddyer_output = (ddMon_output * 12);
                dd_co2_yer_output = (ddMon_output * 12) / 1000;

                //Official CFP Calculation
                double ddMon_output_off = 0, ddyer_output_off = 0, dd_co2_yer_output_off = 0;

                double ele_emi_off = 0.82, lpg_emi_off = 2.98, ele_mot_off = 0, lpg_mot_off = 0;
                //Emission declaration
                double ownt_pet_emi_off = 2.30, pet_mot_off = 0, ownt_des_emi_off = 2.68, des_mot_off = 0, pt_bus_emi_off = 0.05, bus_mot_off = 0,
                pt_auto_emi_off = 0.05, auto_mot_off = 0, pt_train_emi_off = 0.1, trn_mot_off = 0;
                int strpet_off = 0, strdisl_off = 0, strbus_off = 0, strauto_off = 0, strtrn_off = 0;

                if (txtLPG_off.Text != "")
                { lpg_mot_off = Math.Round((Convert.ToDouble(txtLPG_off.Text) * lpg_emi_off * (14.2)) / Convert.ToInt32(txtfmembers_off.Text), 3); }
                if (txtElectric_off.Text != "")
                { ele_mot_off = (Convert.ToInt32(txtElectric_off.Text) * ele_emi_off) / Convert.ToInt32(txtfmembers_off.Text); }

                //Transport emission cal
                if (txtPetrol_off.Text != "")
                {
                    pet_mot_off = Math.Round((Convert.ToInt32(txtPetrol_off.Text) * ownt_pet_emi_off) / Convert.ToInt32(ddlPetFM_off.SelectedItem.Text), 2);
                    strpet_off = Convert.ToInt32(ddlPetFM_off.SelectedItem.Text);
                }
                if (txtDisel_off.Text != "")
                {
                    des_mot_off = Math.Round((Convert.ToInt32(txtDisel_off.Text) * ownt_des_emi_off) / Convert.ToInt32(ddldisFm_off.SelectedItem.Text), 2);
                    strdisl_off = Convert.ToInt32(ddldisFm_off.SelectedItem.Text);
                }
                //public trans
                if (txtBus_off.Text != "")
                {
                    bus_mot_off = Math.Round((Convert.ToInt32(txtBus_off.Text) * Convert.ToInt32(ddlbusFM_off.SelectedItem.Text)) * pt_bus_emi_off, 2);
                    strbus_off = Convert.ToInt32(ddlbusFM_off.SelectedItem.Text);
                }
                if (txtAuto_off.Text != "")
                {
                    auto_mot_off = Math.Round((Convert.ToInt32(txtAuto_off.Text) * Convert.ToInt32(ddlAutoFM_off.SelectedItem.Text)) * pt_auto_emi_off, 2);
                    strauto_off = Convert.ToInt32(ddlAutoFM_off.SelectedItem.Text);
                }
                if (txtMetro_off.Text != "")
                {
                    trn_mot_off = Math.Round((Convert.ToInt32(txtMetro_off.Text) * Convert.ToInt32(ddltrnFM_off.SelectedItem.Text)) * pt_train_emi_off, 2);
                    strtrn_off = Convert.ToInt32(ddltrnFM_off.SelectedItem.Text);
                }

                ddMon_output_off = Math.Round(lpg_mot_off + ele_mot_off + auto_mot_off + bus_mot_off + des_mot_off + pet_mot_off + trn_mot_off, 3);

                ddyer_output_off = (ddMon_output_off * 12);
                dd_co2_yer_output_off = (ddMon_output_off * 12) / 1000;

                if (obj_Session.gstrEmpCode.ToUpper() != "")
                {
                    bool bol = Convert.ToBoolean(Update_CorbonFootPrintData(hdnslno.Value, ddlUser.SelectedItem.Text, DateTime.Now.ToString(),
                        txtfmembers.Text, txtElectric.Text, txtLPG.Text, txtPetrol.Text, txtDisel.Text, txtBus.Text, txtAuto.Text, txtMetro.Text,
                        ddMon_output.ToString(), ddyer_output.ToString(), dd_co2_yer_output.ToString(), ele_mot.ToString(), lpg_mot.ToString(), pet_mot.ToString(),
                        des_mot.ToString(), bus_mot.ToString(), auto_mot.ToString(), trn_mot.ToString(), strpet.ToString(), strdisl.ToString(),
                        strbus.ToString(), strauto.ToString(), strtrn.ToString(),
                        txtfmembers_off.Text, txtElectric_off.Text, txtLPG_off.Text, txtPetrol_off.Text, txtDisel_off.Text, txtBus_off.Text, txtAuto_off.Text, txtMetro_off.Text,
                            ddMon_output_off.ToString(), ddyer_output_off.ToString(), dd_co2_yer_output_off.ToString(), ele_mot_off.ToString(), lpg_mot_off.ToString(), pet_mot_off.ToString(),
                            des_mot_off.ToString(), bus_mot_off.ToString(), auto_mot_off.ToString(), trn_mot_off.ToString(), strpet_off.ToString(), strdisl_off.ToString(),
                            strbus_off.ToString(), strauto_off.ToString(), strtrn_off.ToString()));
                    if (bol)
                    {
                        ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alert", "alert('Carbon FootPrint data updated Successfully...')", true);
                        this.Page.Response.Redirect("cfpchart.aspx");
                    }
                    else
                    {
                        ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alert", "alert('Something went wrong...')", true);
                    }
                }
            }
            catch (Exception ex)
            {

            }
            chkEdit.Checked = false;
        }
        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            UpdateData();
            ClearAll();
            ddlMonth.ClearSelection();
            chkOfficeCFP.Checked = false;
        }

        #endregion

        #region Home and Edit

        protected void btnHome_Click(object sender, EventArgs e)
        {
            this.Page.Response.Redirect("../Login/Home.aspx?id=123");
        }
        protected void btnEdit_Click(object sender, EventArgs e)
        {
            try
            {
                ClearAll();
                DataTable dtEdit = Edit_Carbon_FootPrint_ByMonthUser(DateTime.Now.ToString("MMM-yyyy"),obj_Session.gstrEmpCode.ToUpper());
                if (dtEdit.Rows.Count > 0)
                {
                    hdnslno.Value = dtEdit.Rows[0]["sno"].ToString();
                    txtfmembers.Text = dtEdit.Rows[0]["family_members"].ToString();
                    txtElectric.Text = dtEdit.Rows[0]["electricity_qty"].ToString();
                    txtLPG.Text = dtEdit.Rows[0]["lpg_qty"].ToString();

                    txtPetrol.Text = dtEdit.Rows[0]["ownt_petrol_lts"].ToString();
                    if (dtEdit.Rows[0]["ownt_petrol_lts"].ToString() != "")
                        ddlPetFM.Items.FindByText(dtEdit.Rows[0]["petrol_fm"].ToString()).Selected = true;
                    txtDisel.Text = dtEdit.Rows[0]["ownt_deisel_lts"].ToString();
                    if (dtEdit.Rows[0]["ownt_deisel_lts"].ToString() != "")
                        ddldisFm.Items.FindByText(dtEdit.Rows[0]["diesel_fm"].ToString()).Selected = true;
                    txtBus.Text = dtEdit.Rows[0]["pubt_bus_kms"].ToString();
                    if (dtEdit.Rows[0]["pubt_bus_kms"].ToString() != "")
                        ddlbusFM.Items.FindByText(dtEdit.Rows[0]["bus_fm"].ToString()).Selected = true;
                    txtAuto.Text = dtEdit.Rows[0]["pubt_auto_kms"].ToString();
                    if (dtEdit.Rows[0]["pubt_auto_kms"].ToString() != "")
                        ddlAutoFM.Items.FindByText(dtEdit.Rows[0]["auto_fm"].ToString()).Selected = true;
                    txtMetro.Text = dtEdit.Rows[0]["pubt_metro_kms"].ToString();
                    if (dtEdit.Rows[0]["pubt_metro_kms"].ToString() != "")
                        ddltrnFM.Items.FindByText(dtEdit.Rows[0]["train_fm"].ToString()).Selected = true;
                }
                else
                    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alert", "alert('No data found for this month..!')", true);
            }
            catch (Exception ex)
            { }
        }

        #endregion

        #region webmethods
        public static DataTable GetIIC_CarbonFootPrintUserhData(string strbu, string stremp, string mnth)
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
            string co2_tons_peryear, string elec_co2_kgs_month, string lpg_co2_kgs_month, string pet_co2_kgs_month, string diesl_co2_kgs_month,
            string bus_co2_kgs_month, string auto_co2_kgs_month, string tarin_co2_kgs_month, string pet_fm, string disl_fm, string bus_fm, string auto_fm, string trn_fm,

            string family_members_off, string electricity_qty_off, string lpg_qty_off, string ownt_petrol_lts_off, string ownt_deisel_lts_off, string pubt_bus_kms_off, 
            string pubt_auto_kms_off, string pubt_metro_kms_off, string op_kg_co2_permonth_off, string per_year_off,string co2_tons_peryear_off, string elec_co2_kgs_month_off,
            string lpg_co2_kgs_month_off, string pet_co2_kgs_month_off, string diesl_co2_kgs_month_off,string bus_co2_kgs_month_off, string auto_co2_kgs_month_off,
            string tarin_co2_kgs_month_off, string pet_fm_off, string disl_fm_off, string bus_fm_off, string auto_fm_off, string trn_fm_off)
        {          
            String[,] Param = new String[49, 3];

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

            Param[5, 0] = gobjDBipm.gstrDecimal;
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

            Param[21, 0] = gobjDBipm.gstrInteger;
            Param[21, 1] = pet_fm;
            Param[21, 2] = "@pet_fm";

            Param[22, 0] = gobjDBipm.gstrInteger;
            Param[22, 1] = disl_fm;
            Param[22, 2] = "@disl_fm";

            Param[23, 0] = gobjDBipm.gstrInteger;
            Param[23, 1] = bus_fm;
            Param[23, 2] = "@bus_fm";

            Param[24, 0] = gobjDBipm.gstrInteger;
            Param[24, 1] = auto_fm;
            Param[24, 2] = "@auto_fm";

            Param[25, 0] = gobjDBipm.gstrInteger;
            Param[25, 1] = trn_fm;
            Param[25, 2] = "@trn_fm";

            //Official data
            Param[26, 0] = gobjDBipm.gstrInteger;
            if (family_members_off == "" || family_members_off == null)
            {
                Param[26, 1] = null;
            }
            else
            {
                Param[26, 1] = family_members_off;
            }
            // Param[3, 1] = family_members;
            Param[26, 2] = "@off_family_members";

            Param[27, 0] = gobjDBipm.gstrInteger;
            if (electricity_qty_off == "" || electricity_qty_off == null)
            {
                Param[27, 1] = null;
            }
            else
            {
                Param[27, 1] = electricity_qty_off;
            }
            Param[27, 2] = "@off_electricity_qty";

            Param[28, 0] = gobjDBipm.gstrDecimal;
            if (lpg_qty_off == "" || lpg_qty_off == null)
            {
                Param[28, 1] = null;
            }
            else
            {
                Param[28, 1] = lpg_qty_off;
            }
            Param[28, 2] = "@off_lpg_qty";

            Param[29, 0] = gobjDBipm.gstrInteger;
            if (ownt_petrol_lts_off == "" || ownt_petrol_lts_off == null)
            {
                Param[29, 1] = null;
            }
            else
            {
                Param[29, 1] = ownt_petrol_lts_off;
            }
            Param[29, 2] = "@off_ownt_petrol_lts";

            Param[30, 0] = gobjDBipm.gstrInteger;
            if (ownt_deisel_lts_off == "" || ownt_deisel_lts_off == null)
            {
                Param[30, 1] = null;
            }
            else
            {
                Param[30, 1] = ownt_deisel_lts_off;
            }
            Param[30, 2] = "@off_ownt_deisel_lts";

            Param[31, 0] = gobjDBipm.gstrInteger;
            if (pubt_bus_kms_off == "" || pubt_bus_kms_off == null)
            {
                Param[31, 1] = null;
            }
            else
            {
                Param[31, 1] = pubt_bus_kms_off;
            }
            Param[31, 2] = "@off_pubt_bus_kms";

            Param[32, 0] = gobjDBipm.gstrInteger;
            if (pubt_auto_kms_off == "" || pubt_auto_kms_off == null)
            {
                Param[32, 1] = null;
            }
            else
            {
                Param[32, 1] = pubt_auto_kms_off;
            }
            Param[32, 2] = "@off_pubt_auto_kms";

            Param[33, 0] = gobjDBipm.gstrInteger;
            if (pubt_metro_kms_off == "" || pubt_metro_kms_off == null)
            {
                Param[33, 1] = null;
            }
            else
            {
                Param[33, 1] = pubt_metro_kms_off;
            }
            Param[33, 2] = "@off_pubt_metro_kms";

            Param[34, 0] = gobjDBipm.gstrDecimal;
            Param[34, 1] = op_kg_co2_permonth_off;
            Param[34, 2] = "@off_op_kg_co2_permonth";

            Param[35, 0] = gobjDBipm.gstrDecimal;
            Param[35, 1] = per_year_off;
            Param[35, 2] = "@off_per_year";

            Param[36, 0] = gobjDBipm.gstrDecimal;
            Param[36, 1] = co2_tons_peryear_off;
            Param[36, 2] = "@off_co2_tons_peryear";

            //,,,,,,
            Param[37, 0] = gobjDBipm.gstrDecimal;
            Param[37, 1] = elec_co2_kgs_month_off;
            Param[37, 2] = "@off_elec_co2_kgs_month";

            Param[38, 0] = gobjDBipm.gstrDecimal;
            Param[38, 1] = lpg_co2_kgs_month_off;
            Param[38, 2] = "@off_lpg_co2_kgs_month";

            Param[39, 0] = gobjDBipm.gstrDecimal;
            Param[39, 1] = pet_co2_kgs_month_off;
            Param[39, 2] = "@off_pet_co2_kgs_month";

            Param[40, 0] = gobjDBipm.gstrDecimal;
            Param[40, 1] = diesl_co2_kgs_month_off;
            Param[40, 2] = "@off_diesl_co2_kgs_month";

            Param[41, 0] = gobjDBipm.gstrDecimal;
            Param[41, 1] = bus_co2_kgs_month_off;
            Param[41, 2] = "@off_bus_co2_kgs_month";

            Param[42, 0] = gobjDBipm.gstrDecimal;
            Param[42, 1] = auto_co2_kgs_month_off;
            Param[42, 2] = "@off_auto_co2_kgs_month";

            Param[43, 0] = gobjDBipm.gstrDecimal;
            Param[43, 1] = tarin_co2_kgs_month_off;
            Param[43, 2] = "@off_tarin_co2_kgs_month";

            Param[44, 0] = gobjDBipm.gstrInteger;
            Param[44, 1] = pet_fm_off;
            Param[44, 2] = "@off_pet_fm";

            Param[45, 0] = gobjDBipm.gstrInteger;
            Param[45, 1] = disl_fm_off;
            Param[45, 2] = "@off_disl_fm";

            Param[46, 0] = gobjDBipm.gstrInteger;
            Param[46, 1] = bus_fm_off;
            Param[46, 2] = "@off_bus_fm";

            Param[47, 0] = gobjDBipm.gstrInteger;
            Param[47, 1] = auto_fm_off;
            Param[47, 2] = "@off_auto_fm";

            Param[48, 0] = gobjDBipm.gstrInteger;
            Param[48, 1] = trn_fm_off;
            Param[48, 2] = "@off_trn_fm";

            //  return gobjDBipm.selectScalar("insert_iic_carbon_footprint_data", CommandType.StoredProcedure, Param);
            return gobjDBipm.selectScalar("insert_iic_carbon_footprint_data_ofc", CommandType.StoredProcedure, Param);
        }

        public string Update_CorbonFootPrintData(string sno, string empid, string report_date, string family_members, string electricity_qty, string lpg_qty, string
          ownt_petrol_lts, string ownt_deisel_lts, string pubt_bus_kms, string pubt_auto_kms, string pubt_metro_kms, string op_kg_co2_permonth, string per_year,
          string co2_tons_peryear, string elec_co2_kgs_month, string lpg_co2_kgs_month, string pet_co2_kgs_month, string diesl_co2_kgs_month,
          string bus_co2_kgs_month, string auto_co2_kgs_month, string tarin_co2_kgs_month, string pet_fm, string disl_fm, string bus_fm, string auto_fm, string trn_fm,
            string family_members_off, string electricity_qty_off, string lpg_qty_off, string ownt_petrol_lts_off, string ownt_deisel_lts_off, string pubt_bus_kms_off,
            string pubt_auto_kms_off, string pubt_metro_kms_off, string op_kg_co2_permonth_off, string per_year_off, string co2_tons_peryear_off, string elec_co2_kgs_month_off,
            string lpg_co2_kgs_month_off, string pet_co2_kgs_month_off, string diesl_co2_kgs_month_off, string bus_co2_kgs_month_off, string auto_co2_kgs_month_off,
            string tarin_co2_kgs_month_off, string pet_fm_off, string disl_fm_off, string bus_fm_off, string auto_fm_off, string trn_fm_off)
        {
            //,string pet_fm, string disl_fm, string bus_fm, string auto_fm, string trn_fm
            String[,] Param = new String[49, 3];

            Param[0, 0] = gobjDBipm.gstrInteger;
            Param[0, 1] = sno;
            Param[0, 2] = "@sno";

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

            Param[5, 0] = gobjDBipm.gstrDecimal;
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

            Param[21, 0] = gobjDBipm.gstrInteger;
            Param[21, 1] = pet_fm;
            Param[21, 2] = "@pet_fm";

            Param[22, 0] = gobjDBipm.gstrInteger;
            Param[22, 1] = disl_fm;
            Param[22, 2] = "@disl_fm";

            Param[23, 0] = gobjDBipm.gstrInteger;
            Param[23, 1] = bus_fm;
            Param[23, 2] = "@bus_fm";

            Param[24, 0] = gobjDBipm.gstrInteger;
            Param[24, 1] = auto_fm;
            Param[24, 2] = "@auto_fm";

            Param[25, 0] = gobjDBipm.gstrInteger;
            Param[25, 1] = trn_fm;
            Param[25, 2] = "@trn_fm";

            Param[26, 0] = gobjDBipm.gstrInteger;
            if (family_members_off == "" || family_members_off == null)
            {
                Param[26, 1] = null;
            }
            else
            {
                Param[26, 1] = family_members_off;
            }
            // Param[3, 1] = family_members;
            Param[26, 2] = "@off_family_members";

            Param[27, 0] = gobjDBipm.gstrInteger;
            if (electricity_qty_off == "" || electricity_qty_off == null)
            {
                Param[27, 1] = null;
            }
            else
            {
                Param[27, 1] = electricity_qty_off;
            }
            Param[27, 2] = "@off_electricity_qty";

            Param[28, 0] = gobjDBipm.gstrDecimal;
            if (lpg_qty_off == "" || lpg_qty_off == null)
            {
                Param[28, 1] = null;
            }
            else
            {
                Param[28, 1] = lpg_qty_off;
            }
            Param[28, 2] = "@off_lpg_qty";

            Param[29, 0] = gobjDBipm.gstrInteger;
            if (ownt_petrol_lts_off == "" || ownt_petrol_lts_off == null)
            {
                Param[29, 1] = null;
            }
            else
            {
                Param[29, 1] = ownt_petrol_lts_off;
            }
            Param[29, 2] = "@off_ownt_petrol_lts";

            Param[30, 0] = gobjDBipm.gstrInteger;
            if (ownt_deisel_lts_off == "" || ownt_deisel_lts_off == null)
            {
                Param[30, 1] = null;
            }
            else
            {
                Param[30, 1] = ownt_deisel_lts_off;
            }
            Param[30, 2] = "@off_ownt_deisel_lts";

            Param[31, 0] = gobjDBipm.gstrInteger;
            if (pubt_bus_kms_off == "" || pubt_bus_kms_off == null)
            {
                Param[31, 1] = null;
            }
            else
            {
                Param[31, 1] = pubt_bus_kms_off;
            }
            Param[31, 2] = "@off_pubt_bus_kms";

            Param[32, 0] = gobjDBipm.gstrInteger;
            if (pubt_auto_kms_off == "" || pubt_auto_kms_off == null)
            {
                Param[32, 1] = null;
            }
            else
            {
                Param[32, 1] = pubt_auto_kms_off;
            }
            Param[32, 2] = "@off_pubt_auto_kms";

            Param[33, 0] = gobjDBipm.gstrInteger;
            if (pubt_metro_kms_off == "" || pubt_metro_kms_off == null)
            {
                Param[33, 1] = null;
            }
            else
            {
                Param[33, 1] = pubt_metro_kms_off;
            }
            Param[33, 2] = "@off_pubt_metro_kms";

            Param[34, 0] = gobjDBipm.gstrDecimal;
            Param[34, 1] = op_kg_co2_permonth_off;
            Param[34, 2] = "@off_op_kg_co2_permonth";

            Param[35, 0] = gobjDBipm.gstrDecimal;
            Param[35, 1] = per_year_off;
            Param[35, 2] = "@off_per_year";

            Param[36, 0] = gobjDBipm.gstrDecimal;
            Param[36, 1] = co2_tons_peryear_off;
            Param[36, 2] = "@off_co2_tons_peryear";

            //,,,,,,
            Param[37, 0] = gobjDBipm.gstrDecimal;
            Param[37, 1] = elec_co2_kgs_month_off;
            Param[37, 2] = "@off_elec_co2_kgs_month";

            Param[38, 0] = gobjDBipm.gstrDecimal;
            Param[38, 1] = lpg_co2_kgs_month_off;
            Param[38, 2] = "@off_lpg_co2_kgs_month";

            Param[39, 0] = gobjDBipm.gstrDecimal;
            Param[39, 1] = pet_co2_kgs_month_off;
            Param[39, 2] = "@off_pet_co2_kgs_month";

            Param[40, 0] = gobjDBipm.gstrDecimal;
            Param[40, 1] = diesl_co2_kgs_month_off;
            Param[40, 2] = "@off_diesl_co2_kgs_month";

            Param[41, 0] = gobjDBipm.gstrDecimal;
            Param[41, 1] = bus_co2_kgs_month_off;
            Param[41, 2] = "@off_bus_co2_kgs_month";

            Param[42, 0] = gobjDBipm.gstrDecimal;
            Param[42, 1] = auto_co2_kgs_month_off;
            Param[42, 2] = "@off_auto_co2_kgs_month";

            Param[43, 0] = gobjDBipm.gstrDecimal;
            Param[43, 1] = tarin_co2_kgs_month_off;
            Param[43, 2] = "@off_tarin_co2_kgs_month";

            Param[44, 0] = gobjDBipm.gstrInteger;
            Param[44, 1] = pet_fm_off;
            Param[44, 2] = "@off_pet_fm";

            Param[45, 0] = gobjDBipm.gstrInteger;
            Param[45, 1] = disl_fm_off;
            Param[45, 2] = "@off_disl_fm";

            Param[46, 0] = gobjDBipm.gstrInteger;
            Param[46, 1] = bus_fm_off;
            Param[46, 2] = "@off_bus_fm";

            Param[47, 0] = gobjDBipm.gstrInteger;
            Param[47, 1] = auto_fm_off;
            Param[47, 2] = "@off_auto_fm";

            Param[48, 0] = gobjDBipm.gstrInteger;
            Param[48, 1] = trn_fm_off;
            Param[48, 2] = "@off_trn_fm";

            //return gobjDBipm.selectScalar("update_iic_carbon_footprint_data", CommandType.StoredProcedure, Param);
            return gobjDBipm.selectScalar("update_iic_carbon_footprint_data_ofc", CommandType.StoredProcedure, Param);
        }
        public DataTable Edit_Carbon_FootPrint_ByMonthUser(string monthyr, string user1)
        {
            String[,] Param = new String[2, 3];

            Param[0, 0] = gobjDBipm.gstrString;
            Param[0, 1] = monthyr;
            Param[0, 2] = "@monthyr";

            Param[1, 0] = gobjDBipm.gstrString;
            Param[1, 1] = user1;
            Param[1, 2] = "@userid";

            //return gobjDBipm.select("get_carbon_footprint_by_usermonth", CommandType.StoredProcedure, Param);
            return gobjDBipm.select("get_carbon_footprint_by_usermonth_ofc", CommandType.StoredProcedure, Param);
        }
        public DataTable Edit_Carbon_FootPrint_ByUser(string user1)
        {
            String[,] Param = new String[1, 3];

            Param[0, 0] = gobjDBipm.gstrString;
            Param[0, 1] = user1;
            Param[0, 2] = "@emp";          

          //  return gobjDBipm.select("get_ic_cfpt_data_userid", CommandType.StoredProcedure, Param);
            return gobjDBipm.select("get_ic_cfpt_data_userid_ofc", CommandType.StoredProcedure, Param);
        }
        public string Delete_Carbon_FootprintData_byid(string srid)
        {
            String[,] Param = new String[1, 3];

            Param[0, 0] = gobjDBipm.gstrInteger;
            Param[0, 1] = srid;
            Param[0, 2] = "@srid";
            return gobjDBipm.selectScalar("delete_carbon_footprint_byid", CommandType.StoredProcedure, Param);
        }

        #endregion

        #region Cancel and Clear and Skip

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

            txtAuto_off.Text = "";
            txtBus_off.Text = "";
            txtDisel_off.Text = "";
            txtMetro_off.Text = "";
            txtPetrol_off.Text = "";

            ddlAutoFM.ClearSelection();
            ddlbusFM.ClearSelection();
            ddldisFm.ClearSelection();
            ddlPetFM.ClearSelection();
            ddltrnFM.ClearSelection();

            ddlAutoFM_off.ClearSelection();
            ddlbusFM_off.ClearSelection();
            ddldisFm_off.ClearSelection();
            ddlPetFM_off.ClearSelection();
            ddltrnFM_off.ClearSelection();
           
            hdnslno.Value = "";
            divUpdate.Visible = false;
            divSave.Visible = true;
            //chkOfficeCFP.Checked = false;
            txtfmembers.Focus();
        }
        protected void btnClear_Click(object sender, EventArgs e)
        {
            ClearAll();
            divedit.Visible = false;
            diveditUser.Visible = false;
            divofc.Visible = true;
            chkEdit.Checked = false;
            ddlMonth.ClearSelection();
            ddlMonth1.ClearSelection();
        }
        protected void btnCancel_Click(object sender, EventArgs e)
        {
            ClearAll(); divedit.Visible = false;
            diveditUser.Visible = false;
            divofc.Visible = true;
            chkEdit.Checked = false;
            ddlMonth.ClearSelection();
            ddlMonth1.ClearSelection();
        }
        protected void btnSkip_Click(object sender, EventArgs e)
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alert", "alert('Skip for today...')", true);
            this.Page.Response.Redirect("../Login/Home.aspx");
        }

        #endregion
        
        #region Change events

        protected void txtPetrol_TextChanged(object sender, EventArgs e)
        {
            try
            {
                if (chkOfficeCFP.Checked != true)
                {
                    if (Convert.ToInt32(txtPetrol.Text) > 500)
                    {
                        ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alert", "alert('Please enter correct value...')", true);
                        txtPetrol.Text = "";
                        txtPetrol.Focus();
                        return;
                    }
                }
            }
            catch (Exception ex) { }
        }
        protected void txtElectric_TextChanged(object sender, EventArgs e)
        {
            try
            {
                if (chkOfficeCFP.Checked != true)
                {
                    if (Convert.ToInt32(txtElectric.Text) > 400)
                    {
                        ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alert", "alert('Please enter correct value...')", true);
                        txtElectric.Text = "";
                        txtElectric.Focus();
                        return;
                    }
                }
            }
            catch(Exception ex)
            { }
        }

        protected void txtLPG_TextChanged(object sender, EventArgs e)
        {
            try
            {
                if (chkOfficeCFP.Checked != true)
                {
                    if (Convert.ToInt32(txtLPG.Text) > 5)
                    {
                        ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alert", "alert('Please enter correct value...')", true);
                        txtLPG.Text = "";
                        txtLPG.Focus();
                        return;
                    }
                }
            }
            catch (Exception ex)
            { }
        }

       
        protected void btnViewAll_Click(object sender, EventArgs e)
        {
            this.Page.Response.Redirect("../CFPT/CFPViewData.aspx");
        }

        protected void txtDisel_TextChanged(object sender, EventArgs e)
        {
            try
            {
                if (chkOfficeCFP.Checked != true)
                {
                    if (Convert.ToInt32(txtDisel.Text) > 600)
                    {
                        ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alert", "alert('Please enter correct value...')", true);
                        txtDisel.Text = "";
                        txtDisel.Focus();
                        return;
                    }
                }
            }
            catch (Exception ex)
            { }
        }
        protected void txtPetrol_off_TextChanged(object sender, EventArgs e)
        {
            try
            {
                if (Convert.ToInt32(txtPetrol_off.Text) > 600)
                {
                    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alert", "alert('Please enter correct value...')", true);
                    txtPetrol_off.Text = "";
                    txtPetrol_off.Focus();
                    return;
                }
            }
            catch(Exception ex)
            { }
        }

        protected void txtDisel_off_TextChanged(object sender, EventArgs e)
        {
            try
            {
                if (Convert.ToInt32(txtDisel_off.Text) > 600)
                {
                    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alert", "alert('Please enter correct value...')", true);
                    txtDisel_off.Text = "";
                    txtDisel_off.Focus();
                    return;
                }
            }
            catch (Exception ex)
            { }
        }
        #endregion

        #region Selected change events

        protected void chkEdit_CheckedChanged(object sender, EventArgs e)
        {            
            ClearAll();
            if (chkEdit.Checked == true)
            {
                chkOfficeCFP.Checked = false;
                if (obj_Session.gstrEmpCode.ToUpper() == "SCHL6568" || obj_Session.gstrEmpCode.ToUpper() == "SAN")
                {
                    divSave.Visible = false;
                    divedit.Visible = true;
                    divUpdate.Visible = true;
                    divofc.Visible = false;
                    diveditUser.Visible = false;                  
                }
                else
                {
                    divedit.Visible = false;
                    diveditUser.Visible = true;
                }                
            }
            else
            {
                divSave.Visible = true;
                divedit.Visible = false;
                divUpdate.Visible = false;
                divofc.Visible = true;
                diveditUser.Visible = false;
            }
        }

        protected void chkOfficeCFP_CheckedChanged(object sender, EventArgs e)
        {
            ClearAll();
        }

        protected void chkwfhuser_CheckedChanged(object sender, EventArgs e)
        {
            if(chkwfhuser.Checked==true)
            {
                txtElectric.ReadOnly = false;
            }
            else if (chkwfhuser.Checked == false)
            {
                txtElectric.ReadOnly = true;
            }
        }

        protected void ddlDepartment_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                DataTable dtUsers = WEBIPM_Common.GetEmployeeByBU(ddlDepartment.SelectedItem.Value);
                CFP_Common.BindDDLData(ddlUser, dtUsers, "code", "empid");
            }
            catch(Exception ex)
            { }
        }

        #endregion

        protected void btnLoadData_Click(object sender, EventArgs e)
        {
            try
            {
                ClearAll();
                DataTable dtuserdata = new DataTable();
                dtuserdata = Edit_Carbon_FootPrint_ByUser(ddlUser.SelectedItem.Text);
                EditDataLoad(dtuserdata,ddlMonth);
            }
            catch(Exception ex)
            {

            }
        }

        protected void ddlMonth1_SelectedIndexChanged(object sender, EventArgs e)
        {
            ClearAll();
            try
            {
                DataTable dtsam = (DataTable)ViewState["data"];
                EditDataLoad(dtsam,ddlMonth1);
            }
            catch (Exception ex) { }
        }
    }
}