using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data;
using System.Data.SqlClient;
namespace Stock
{
    public partial class Login : Form
    {
        public Login()
        {
           
            InitializeComponent();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtName.Text = "";
            txtPassword.Clear();
            txtName.Focus();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            
            SqlConnection con = Connection.GetConnection();
            SqlDataAdapter sda = new SqlDataAdapter(@"SELECT *
                FROM[Stock3].[dbo].[Login] Where UserName='"+ txtName.Text +"' and Password = '"+ txtPassword.Text +"' ", con);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            if (dt.Rows.Count == 1)
            {
                this.Hide();
                StockMain main = new StockMain();
                main.Show();
            }
            else 
            {
                MessageBox.Show("Invalid Username or Password..!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                btnClear_Click(sender, e);
            }
            SqlConnection con1 = new SqlConnection("Data Source=BAN-B5-WK-26;Initial Catalog=forgetPassword;Integrated Security=True");
            SqlDataAdapter sda1 = new SqlDataAdapter("SELECT * from forgetPassword where username='" + txtName.Text + "' and password= '" + txtPassword.Text + "'", con1);
            DataTable dt1 = new DataTable();
            sda1.Fill(dt1);
            if (dt.Rows.Count > 0)
            {
                MessageBox.Show("login successfully");
            }
            else
            {
                MessageBox.Show("Error");
            }
        }

        private void Login_Load(object sender, EventArgs e)
        {

        }

        private void lilPassword_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            SendCode sc = new SendCode();
            this.Hide();
            sc.Show();
        }
    }
}