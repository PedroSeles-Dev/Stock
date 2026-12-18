using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data;
using System.Data.SqlClient;

namespace Stock
{
    public partial class ResetPassword : Form
    {
        string username = SendCode.to;
        public ResetPassword()
        {
            InitializeComponent();
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            if (txtResetPassword.Text == txtResetPassVer.Text)
            {
                SqlConnection con = new SqlConnection("Data Source=BAN-B5-WK-26;Initial Catalog=forgetPassword;Integrated Security=True");
                SqlCommand cmd = new SqlCommand("UPDATE [dbo].[forgetPassword] SET [password] = '" + txtResetPassVer.Text + "' WHERE username = '" + username + "' ", con);
                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();
                MessageBox.Show("reset succesfully");
            }
            else
            {
                MessageBox.Show("the new password do not match so enter same password");
            }
        }
    }
}
