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
using WebIPM.Master;
using System.Collections;
using log4net;
using log4net.Config;

namespace WebIPM.CFPT
{
    public partial class BloodDonation : System.Web.UI.Page
    {
        private CommonRequisites mobjCommon = new CommonRequisites();
        private readonly log4net.ILog mobjLogger = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
        UserSession m_ocSession = new UserSession();
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (!IsPostBack)
                {
                    lblalert.Text = "";
                    DataTable dt = LoadingStatusData(m_ocSession.gstrEmpCode.ToUpper());
                    if (dt.Rows.Count > 0)
                    {
                        lblalert.Text = "You are already registered! Thank you for your participation.";
                        divChkHide.Visible = false;
                        divchk.Visible = false;
                    }
                }
            }
            catch (Exception ex)
            {
                mobjLogger.Error("AddNotificationsDetails:Exception when loading page" + ex.Message);
            }
        }

        protected void chkconfirm_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                if (chkconfirm.Checked)
                    divsub.Visible = true;
                else
                    divsub.Visible = false;
            }
            catch(Exception ex)
            { }
        }
        protected void chkconfirm1_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                if (chkconfirm1.Checked)
                    spanbtn.Visible = true;
                else
                    spanbtn.Visible = false;
            }
            catch (Exception ex)
            { }
        }
        protected void btnsubmit_Click(object sender, EventArgs e)
        {
            try
            {
                if (lblalert.Text=="")
                {
                    bool bstatus = false;
                    bstatus = Convert.ToBoolean(addbdDonation_Request(m_ocSession.gstrUserID.ToString(), m_ocSession.gstrEmpCode.ToUpper().ToString()));
                    if (bstatus)
                    {
                        ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alert",
                            "alert('You are Registered successfully...')", true);

                        Response.Redirect("../Login/Home.aspx");
                    }
                    else
                        ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alert",
                            "alert('Something went wrong...')", true);

                }
            }
            catch (Exception ex) { ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alert", 
                "alert('Something went wrong...')", true); }
        }
        public NPGCore.PGDBClass gobjDB = new NPGCore.PGDBClass();
        public string addbdDonation_Request(string empid, string empcode)
        {
            String[,] Param = new String[2, 3];

            Param[0, 0] = gobjDB.gstrInteger;
            Param[0, 1] = empid;
            Param[0, 2] = "@empid";

            Param[1, 0] = gobjDB.gstrString;
            Param[1, 1] = empcode;
            Param[1, 2] = "@empcode"; 

           return gobjDB.selectScalar("ic_insert_bdrequest_status", CommandType.StoredProcedure, Param);            
        }

        public DataTable LoadingStatusData(string ecno)
        {
            String[,] Param = new String[1, 3];

            Param[0, 0] = gobjDB.gstrString;
            Param[0, 1] = ecno;
            Param[0, 2] = "@ecno";

            return gobjDB.select("ic_get_bdstatusbyecno", CommandType.StoredProcedure, Param);
        }
    }
}