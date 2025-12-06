using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Script.Services;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace WebIPM.CFPT
{
    public partial class CustomerCountry : System.Web.UI.Page
    {
        #region Pageload

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (!IsPostBack)
                {
                    LoadInitialControls();
                }
            }
            catch (Exception ex)
            {
            }
        }
        private void LoadInitialControls()
        {
            LoadCustomerCountryViewAllRecords();
           // rbtEdit.Enabled = false;
        }
        #endregion

        #region Webmethods

        public static NPGCore.PGDBClass gobjDBipm = new NPGCore.PGDBClass();

        public static string Insert_CustomerCountry(string code, string name, string isdcode, string description)
        {
            String[,] Param = new String[4, 3];

            Param[0, 0] = gobjDBipm.gstrString;
            Param[0, 1] = code;
            Param[0, 2] = "@code";

            Param[1, 0] = gobjDBipm.gstrString;
            Param[1, 1] = name;
            Param[1, 2] = "@name";

            Param[2, 0] = gobjDBipm.gstrString;
            Param[2, 1] = isdcode;
            Param[2, 2] = "@isdcode";

            Param[3, 0] = gobjDBipm.gstrString;
            Param[3, 1] = description;
            Param[3, 2] = "@description";

            return gobjDBipm.selectScalar("insert_customer_country", CommandType.StoredProcedure, Param);
        }

        public static DataTable Customer_CountryCodeUnique(string code)
        {
            String[,] Param = new String[1, 3];

            Param[0, 0] = gobjDBipm.gstrString;
            Param[0, 1] = code;
            Param[0, 2] = "@code";

            return gobjDBipm.select("customer_country_code_unique", CommandType.StoredProcedure, Param);
        }

        public DataTable GetViewAllCustomerCountryDataDetails()
        {
            return gobjDBipm.select("get_customer_country_viewall_data", CommandType.StoredProcedure);
        }

        public static string Delete_CustomerCountry(string codes)
        {
            String[,] Param = new String[1, 3];

            Param[0, 0] = gobjDBipm.gstrString;
            Param[0, 1] = codes;
            Param[0, 2] = "@codes";

            return gobjDBipm.selectScalar("customer_country_delete_data", CommandType.StoredProcedure, Param);
        }

        public static string Update_CustomerCountry(string code, string name, string isdcode, string description)
        {
            String[,] Param = new String[4, 3];

            Param[0, 0] = gobjDBipm.gstrString;
            Param[0, 1] = code;
            Param[0, 2] = "@codes";

            Param[1, 0] = gobjDBipm.gstrString;
            Param[1, 1] = name;
            Param[1, 2] = "@names";

            Param[2, 0] = gobjDBipm.gstrString;
            Param[2, 1] = isdcode;
            Param[2, 2] = "@isdcodes";

            Param[3, 0] = gobjDBipm.gstrString;
            Param[3, 1] = description;
            Param[3, 2] = "@descriptions";

            return gobjDBipm.selectScalar("update_customer_country", CommandType.StoredProcedure, Param);
        }

        #endregion

        #region  Save Click Event

        protected void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                bool bStatus = Convert.ToBoolean(Insert_CustomerCountry(txtCountryCode.Text, txtCountryName.Text,
                                                                        txtISDCode.Text, txtDescription.Text));

                if (bStatus)
                {
                    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alert", "alert('Customer Country Details Saved Successfully...')", true);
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
            LoadCustomerCountryViewAllRecords();

        }

        #endregion

        #region Update Click Event

        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                bool bStatus = Convert.ToBoolean(Update_CustomerCountry(txtCountryCode.Text, txtCountryName.Text,
                                                                        txtISDCode.Text, txtDescription.Text));

                if (bStatus)
                {
                    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alert", "alert('Customer Country Details Updated Successfully...')", true);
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
            divEdit.Visible = false;rbtEdit.Enabled = false;
            divSave.Visible = true;rbtSave.Checked = true;rbtEdit.Checked = false;
            LoadCustomerCountryViewAllRecords();

        }

        #endregion

        #region ClearAll Click

        public void clearAll()
        {
            txtCountryCode.Text = "";
            txtCountryName.Text = "";
            txtISDCode.Text = "";
            txtDescription.Text = "";                      

            txtCountryCode.Focus();
        }

        #endregion

        #region Cancel and Clear Click

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            clearAll();
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            clearAll();
        }

        #endregion

        #region Webmethod for Unique

        [WebMethod]
        [ScriptMethod(ResponseFormat = ResponseFormat.Json)]
        public static string CustomerCountryCodeUnique(string countrycode)
        {
            string strResulst = "";
            try
            {

                DataTable dtData = Customer_CountryCodeUnique(countrycode.ToLower());

                if (dtData.Rows.Count > 0)
                {
                    strResulst = "True";
                }
                else
                {
                    strResulst = "False";
                }

            }
            catch (Exception ex)
            {
            }
            return strResulst;

        }

        #endregion

        #region View Data

        private void LoadCustomerCountryViewAllRecords()
        {
            try
            {
                DataTable dtData = GetViewAllCustomerCountryDataDetails();

                if (dtData.Rows.Count > 0)
                {
                    gvwData.DataSource = dtData;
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

        #endregion View Data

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
            try
            {
                if (e.CommandName == "EditButton")
                {
                    int ind = Convert.ToInt32(e.CommandArgument);
                    int icnt = gvwData.Rows.Count;

                    GridViewRow grnew = gvwData.Rows[ind];
                    txtCountryCode.Text = (grnew.FindControl("gvwCountryCode") as Label).Text;
                    txtCountryName.Text = (grnew.FindControl("gvwCountryName") as Label).Text;
                    txtISDCode.Text = (grnew.FindControl("gvwISDCode") as Label).Text;
                    txtDescription.Text = (grnew.FindControl("gvwDescription") as Label).Text;

                    divEdit.Visible = true;
                    rbtSave.Checked = false;
                    rbtEdit.Enabled = true;
                    rbtEdit.Checked = true;
                    divSave.Visible = false;
                    divEditRadio.Visible = true;
                }
            }
            catch (Exception ex)
            {
            }

        }

        #endregion Grid View RowCommand

        #region RadioButtons Checked Events

        protected void rbtSave_CheckedChanged(object sender, EventArgs e)
        {
            clearAll();
            divSave.Visible = true;
           divEdit.Visible = false;
           // rbtEdit.Enabled = false;
           // divEditRadio.Visible = false;
        }

        protected void rbtEdit_CheckedChanged(object sender, EventArgs e)
        {
            clearAll();
            divEdit.Visible = true;
            divSave.Visible = false;
        }

        #endregion Checked Events       

        #region Delete Click Event

        protected void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                bool bStatus = Convert.ToBoolean(Delete_CustomerCountry(txtCountryCode.Text));

                if (bStatus)
                {
                    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alert", "alert('Customer Country Details Deleted Successfully...')", true);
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
            divEdit.Visible = false; rbtEdit.Enabled = false;
            divSave.Visible = true; rbtSave.Checked = true; rbtEdit.Checked = false;
            LoadCustomerCountryViewAllRecords();

        }

        #endregion Delete Click Event


    }
}