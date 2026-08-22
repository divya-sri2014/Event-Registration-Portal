using System;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Event_Registration_Form
{
    public partial class EventRegistrationForm : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            ValidationSettings.UnobtrusiveValidationMode =
                UnobtrusiveValidationMode.None;
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
        }
    }
}