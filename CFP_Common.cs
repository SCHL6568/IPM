using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI.WebControls;

namespace WebIPM.CFPT
{
    public class CFP_Common
    {
        public static void BindDDLData(DropDownList ddlData, DataTable dtData, string strText, string strValue)
        {
            try
            {
                ddlData.DataSource = dtData;
                ddlData.DataTextField = strText;
                ddlData.DataValueField = strValue;
                ddlData.DataBind();
                ddlData.Items.Insert(0, new ListItem("---Select---", "---Select---"));
            }
            catch (Exception ex)
            {
            }
        }
    }
}