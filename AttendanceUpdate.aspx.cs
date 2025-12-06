using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.Services;
using System.Data;
using System.Drawing;
using System.Security.Cryptography;
using System.IO;
using System.Text;
using System.Data.SqlClient;

namespace WebIPM.CFPT
{
    public partial class AttendanceUpdate : System.Web.UI.Page
    {
        public UserSession gobjSession = new UserSession();

        #region Page Load

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                DataTable dtBUUnits = getBusinessUnits();
                bindDropDownList(ddlBusinessUnit, dtBUUnits, "name", "id");
            }
        }

        // function to bind data to dropdown list

        public bool bindDropDownList(DropDownList ddl, DataTable dtb, string strDataTextField, string strDataValueField)
        {
            if (bindListControl(ddl, dtb, strDataTextField, strDataValueField))
            {
                setFirstListItem(ddl);
                return true;
            }
            else
            {
                return false;
            }
        }

        // function to bind data to generic list control

        private bool bindListControl(ListControl lc, DataTable dtb, string strDataTextField, string strDataValueField)
        {
            try
            {
                lc.Items.Clear();
                if (dtb.Rows.Count > 0)
                {
                    lc.DataSource = dtb;
                    lc.DataTextField = strDataTextField;
                    lc.DataValueField = strDataValueField;
                    lc.DataBind();
                }
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        // Function to set first item of a drop down to ---Select---
        // use this function instead of setting hard codes select every where

        public void setFirstListItem(DropDownList ddl)
        {
            ddl.Items.Insert(0, new ListItem("(Select)", string.Empty));
        }

        #endregion Page Load

        #region Webmethods

        public static NPGCore.PGDBClass gobjDBipm = new NPGCore.PGDBClass();

        public DataTable getBusinessUnits()
        {
            return gobjDBipm.select("get_businessunits", CommandType.StoredProcedure);
        }

        public DataTable GetEmployee(string strBusinessUnit)
        {
            string[,] Param = new string[1, 3];

            Param[0, 0] = gobjDBipm.gstrInteger;
            Param[0, 1] = strBusinessUnit;
            Param[0, 2] = "@businessunitid";

            return gobjDBipm.select("get_employees", CommandType.StoredProcedure, Param);
        }

        public DataTable GetEmployeeName(string strBusinessUnit)
        {           
            return gobjDBipm.select("get_employees_name_byid", CommandType.StoredProcedure);
        }

        public DataTable GetOutTimeDetails(string strBuid, string strEmpId)
        {
            string[,] Param = new string[2, 3];

            Param[0, 0] = gobjDBipm.gstrInteger;
            Param[0, 1] = strBuid;
            Param[0, 2] = "@buid";

            Param[1, 0] = gobjDBipm.gstrInteger;
            Param[1, 1] = strEmpId;
            Param[1, 2] = "@empids";

            return gobjDBipm.select("get_in_outtime_data_details", CommandType.StoredProcedure, Param);
        }

        public string Attendance_Update(string strBuid, string strEmpId, string strIntime, string strOutTime, string strReason)
        {
            string[,] Param = new string[5, 3];

            Param[0, 0] = gobjDBipm.gstrInteger;
            Param[0, 1] = strBuid;
            Param[0, 2] = "@buid";

            Param[1, 0] = gobjDBipm.gstrInteger;
            Param[1, 1] = strEmpId;
            Param[1, 2] = "@empids";

            Param[2, 0] = gobjDBipm.gstrDateTime;
            Param[2, 1] = strIntime;
            Param[2, 2] = "@itime";

            Param[3, 0] = gobjDBipm.gstrDateTime;
            Param[3, 1] = strOutTime;
            Param[3, 2] = "@otime";

            Param[4, 0] = gobjDBipm.gstrString;
            Param[4, 1] = strReason;
            Param[4, 2] = "@reason";

            return gobjDBipm.selectScalar("attendanceupdate_in_outtime", CommandType.StoredProcedure, Param);
        }       

        #endregion Webmethods

        #region SelectIndexChanged Events

        protected void ddlBusinessUnit_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                ddlEmpID.ClearSelection();
                txtEmpName.Text = "";
                txtInTime.Text = "";
                txtOutTime.Text = "";
                txtReason.Text = "";
                DataTable dtBUEmployee = GetEmployee(ddlBusinessUnit.SelectedItem.Value);
                bindDropDownList(ddlEmpID, dtBUEmployee, "empcode", "empid");
            }
            catch (Exception ex)
            {
            }
        }

        protected void ddlEmpID_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                txtInTime.Text = "";               
                DataTable dtEmpName = GetEmployeeName(gobjSession.gstrBusinessunitID);

                if (dtEmpName.Rows.Count > 0)
                {
                    for (int i = 0; i < dtEmpName.Rows.Count; i++)
                    {
                        if (dtEmpName.Rows[i]["empid"].ToString() == ddlEmpID.SelectedValue.ToString())
                        {
                            txtEmpName.Text = dtEmpName.Rows[i]["empname"].ToString();
                            txtEmpName.Enabled = false;
                        }
                        if (ddlEmpID.Text == "ALL" || ddlEmpID.Text == "")
                        {
                            txtEmpName.Text = "";
                            txtEmpName.Enabled = false;
                        }
                    }
                }

                DataTable dtInOutTime = GetOutTimeDetails(gobjSession.gstrBusinessunitID, ddlEmpID.SelectedItem.Value);

                if (dtInOutTime.Rows.Count > 0)
                {
                    for (int j = 0; j < dtInOutTime.Rows.Count; j++)
                    {
                        if (dtInOutTime.Rows[j]["outtime"].ToString() == "")
                        {
                            txtInTime.Text = dtInOutTime.Rows[j]["intime"].ToString();
                            txtInTime.Enabled = false;
                            txtOutTime.Text = dtInOutTime.Rows[j]["outtime"].ToString();
                        }                       
                    }
                }
                else
                {
                    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alert", "alert('No record's to update')", true);                  
                }               
            }
            catch (Exception ex)
            {
            }
        }        

        #endregion SelectIndexChanged Events   
     
        #region ClearAll and Cancel Click

        public void clearAll()
        {
            ddlBusinessUnit.ClearSelection();
            ddlEmpID.ClearSelection();           
            txtEmpName.Text = "";
            txtInTime.Text = "";
            txtOutTime.Text = "";
            txtReason.Text = "";           

            ddlBusinessUnit.Focus();
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            clearAll();
        }

        #endregion ClearAll and Cancel Click

        #region Update Click

        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                DateTime dtIntime, dtOuttime;
                if (DateTime.TryParse(txtInTime.Text, out dtIntime) && DateTime.TryParse(txtOutTime.Text, out dtOuttime))
                {
                    TimeSpan timediff = dtOuttime - dtIntime;
                    double hrsdiff = Math.Abs(timediff.TotalHours);
                    if (hrsdiff >= 4 && hrsdiff <= 10)
                    {
                        bool bStatus = Convert.ToBoolean(Attendance_Update(ddlBusinessUnit.SelectedItem.Value, ddlEmpID.SelectedItem.Value, txtInTime.Text, txtOutTime.Text, txtReason.Text));

                        if (bStatus)
                        {
                            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alert", "alert('Attendance Out Time Record Updated Successfully...')", true);
                            clearAll();
                        }
                        else
                        {
                            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alert", "alert('Something went wrong...')", true);
                        }                        
                    }
                    else
                    {
                        ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alert", "alert('OutTime should be minimum 7 and maximum 10 hrs')", true);
                        txtOutTime.Text = "";
                        txtOutTime.Focus();
                    }
                }
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alert", "alert('Something went wrong...')", true);
            }  
        }

        #endregion Update Click

    }
}