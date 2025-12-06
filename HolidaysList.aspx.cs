using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Web;
using System.Web.Script.Services;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace WebIPM.CFPT
{
    public partial class HolidaysList : System.Web.UI.Page
    {
        #region pageload

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (!WEBIPM_Common.SessionValidate())
                {
                }
                if (!IsPostBack)
                {
                    LoadInitialControls();
                    rbtEdit.Enabled = false;
                }
            }
            catch (Exception ex)
            {
            }
        }
        private void LoadInitialControls()
        {
            ddlFinancialYear.ClearSelection();
            string strYear = DateTime.Now.Year.ToString();
            ddlFinancialYear.Items.FindByText(strYear).Selected = true;

            DataLoad(strYear);
        }
        #endregion

        #region Load View Data

        public void DataLoad(string strYear)
        {
            try
            {
              
                DataTable dtData2 = GetViewAllHolidayListDataDetails(strYear, "get_holidays_list_data");
             
                if (dtData2.Rows.Count > 0)
                {
                    gvwData.DataSource = dtData2;
                    gvwData.DataBind();
                }
                else
                {
                    DataTable dtNew = new DataTable();
                    gvwData.DataSource = dtNew;
                    gvwData.DataBind();
                }
            }
            catch (Exception Ex)
            {
            }
        }

        #endregion Load View Data

        #region SelectedIndexChanged Event

        protected void ddlFinancialYear_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                string strYear = ddlFinancialYear.SelectedItem.Text;
                DataLoad(strYear);
            }
            catch (Exception ex)
            { }
        }

        #endregion SelectedIndexChanged Event       

        #region Webmethods

        public static NPGCore.PGDBClass gobjDBipm = new NPGCore.PGDBClass();

        public static string IC_Insert_Holidays_List(string holidayname, string holidaydate)
        {
            String[,] Param = new String[2, 3];

            Param[0, 0] = gobjDBipm.gstrString;
            Param[0, 1] = holidayname;
            Param[0, 2] = "@holidayname";

            Param[1, 0] = gobjDBipm.gstrDate;
            Param[1, 1] = holidaydate;
            Param[1, 2] = "@holidaydate";

            return gobjDBipm.selectScalar("insert_ic_holidays_list", CommandType.StoredProcedure, Param);
        }

        public static string IC_Update_Holidays_List(int ich_ids, string holidaynames, string holidaydates, int ids)
        {
            String[,] Param = new String[4, 3];

            Param[0, 0] = gobjDBipm.gstrInteger;
            Param[0, 1] = ich_ids.ToString();
            Param[0, 2] = "@ich_ids";

            Param[1, 0] = gobjDBipm.gstrString;
            Param[1, 1] = holidaynames;
            Param[1, 2] = "@holidaynames";

            Param[2, 0] = gobjDBipm.gstrDate;
            Param[2, 1] = holidaydates;
            Param[2, 2] = "@holidaydates";

            Param[3, 0] = gobjDBipm.gstrInteger;
            Param[3, 1] = ids.ToString();
            Param[3, 2] = "@ids";

            return gobjDBipm.selectScalar("update_ic_holidays_list", CommandType.StoredProcedure, Param);
        }

        public DataTable GetViewAllHolidayListDataDetails(string holidaydate, string fun)
        {
            String[,] Param = new String[1, 3];

            Param[0, 0] = gobjDBipm.gstrString;
            Param[0, 1] = holidaydate;
            Param[0, 2] = "@holidaydate";

            return gobjDBipm.select(fun, CommandType.StoredProcedure, Param);
        }

        public static string IC_Delete_Holidays_List(int ich_ids, int ids)
        {
            String[,] Param = new String[2, 3];

            Param[0, 0] = gobjDBipm.gstrInteger;
            Param[0, 1] = ich_ids.ToString();
            Param[0, 2] = "@ich_ids";

            Param[1, 0] = gobjDBipm.gstrInteger;
            Param[1, 1] = ids.ToString();
            Param[1, 2] = "@ids";

            return gobjDBipm.selectScalar("holidays_list_delete_data", CommandType.StoredProcedure, Param);
        }

        public DataTable IC_HolidaysListUnique(string holidayname, string year_holiday)
        {
            String[,] Param = new String[2, 3];

            Param[0, 0] = gobjDBipm.gstrString;
            Param[0, 1] = holidayname;
            Param[0, 2] = "@hname";

            Param[1, 0] = gobjDBipm.gstrString;
            Param[1, 1] = year_holiday;
            Param[1, 2] = "@year_holiday";

            return gobjDBipm.select("holidays_list_unique", CommandType.StoredProcedure, Param);
        }

        #endregion   

        #region Save , update and delete Click Event

        protected void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                bool bStatus = Convert.ToBoolean(IC_Insert_Holidays_List(txtHolidayName.Text, txtHolidayDate.Text));

                if (bStatus)
                {
                    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alert", "alert('Holiday List Data Saved Successfully...')", true);
                }
                else
                {
                    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alert", "alert('Something went wrong...')", true);
                }
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alert", "alert('Something went wrong...')", true);
            }
            clearAll();
            LoadInitialControls();
        }

        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                int hlID = Convert.ToInt16(hdnID.Value);
                int hlhkID = Convert.ToInt16(hdnhlid.Value);

                bool bStatus = Convert.ToBoolean(IC_Update_Holidays_List(hlID, txtHolidayName.Text, txtHolidayDate.Text, hlhkID));

                if (bStatus)
                {
                    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alert", "alert('Holiday List Data Updated Successfully...')", true);
                }
                else
                {
                    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alert", "alert('Something went wrong...')", true);
                }

            }
            catch (Exception ex)
            {
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alert", "alert('Something went wrong...')", true);
            }
            clearEditAll();
            LoadInitialControls();

        }
        protected void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                int hlID = Convert.ToInt16(hdnID.Value);
                int hlhkID = Convert.ToInt16(hdnhlid.Value);

                bool bStatus = Convert.ToBoolean(IC_Delete_Holidays_List(hlID, hlhkID));

                if (bStatus)
                {
                    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alert", "alert('Holiday List Data Deleted Successfully...')", true);
                }
                else
                {
                    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alert", "alert('You can't delete this record,ILR Circle created to the selected Tehsil')", true);
                }
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alert", "alert('Something went wrong...')", true);
            }
            clearEditAll();
            LoadInitialControls();
        }
        #endregion Update Click Event              

        #region Clear All
        public void clearAll()
        {
            ddlFinancialYear.ClearSelection();
            txtHolidayName.Text = "";
            txtHolidayDate.Text = "";

            ddlFinancialYear.Focus();
        }

        public void clearEditAll()
        {
            txtHolidayName.Text = "";
            txtHolidayDate.Text = "";

            txtHolidayName.Focus();
        }

        #endregion Clear All

        #region Cancel and Clear Click

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            clearAll();
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            clearEditAll();
        }

        #endregion

        #region Grid View PreRender

        protected void gvwData_PreRender(object sender, EventArgs e)
        {
            try
            {
                gvwData.UseAccessibleHeader = false;
                gvwData.HeaderRow.TableSection = TableRowSection.TableHeader;
            }
            catch (Exception ex)
            {
            }
        }

        #endregion Grid View PreRender

        #region Grid View RowCommand

        protected void gvwData_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "EditButton")
            {
                int ind = Convert.ToInt32(e.CommandArgument);
                int icnt = gvwData.Rows.Count;
                hdnID.Value = "";
                hdnhlid.Value = "";
                GridViewRow grnew = gvwData.Rows[ind];
                txtHolidayName.Text = (grnew.FindControl("gvwHolidayName") as Label).Text;
                string str = (grnew.FindControl("gvwHolidayDate") as Label).Text;
                string dd2 = DateTime.ParseExact(str.Trim(), "dd-MM-yyyy", null).ToString("MMM-dd-yyyy");
                txtHolidayDate.Text= Convert.ToDateTime(dd2).ToString("MMM-dd-yyyy");

                hdnID.Value = (grnew.FindControl("lblID") as Label).Text;
                hdnhlid.Value = (grnew.FindControl("lblhlid") as Label).Text;

                divEdit.Visible = true;
                rbtSave.Checked = false;
                rbtEdit.Enabled = true;
                rbtEdit.Checked = true;
                divSave.Visible = false;
                divEditRadio.Visible = true;
            }

        }

        #endregion Grid View RowCommand

        #region RadioButtons Checked Change Events

        protected void rbtSave_CheckedChanged(object sender, EventArgs e)
        {
            clearAll();
            divSave.Visible = true;
            divEdit.Visible = false;
            rbtEdit.Enabled = false;
            divEditRadio.Visible = false;
            LoadInitialControls();
        }

        protected void rbtEdit_CheckedChanged(object sender, EventArgs e)
        {
            clearAll();
            divEdit.Visible = true;
            divSave.Visible = false;
        }

        #endregion RadioButtons Checked Change Events

        #region Unique

        protected void txtHolidayName_TextChanged(object sender, EventArgs e)
        {
            try
            {
                string strYear = ddlFinancialYear.SelectedItem.Text;

                DataTable dtData = IC_HolidaysListUnique("%"+txtHolidayName.Text.ToLower()+"%", strYear);
                if (dtData.Rows.Count > 0)
                {
                    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alert", "alert('Holiday Name Already Exists...')", true);
                    txtHolidayName.Text = "";
                    txtHolidayName.Focus();
                    return;
                }
            }
            catch (Exception ex)
            {
            }
        }

        #endregion Unique

    }
}