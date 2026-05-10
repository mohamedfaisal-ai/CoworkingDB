using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace Coworking
{
    public partial class Form1 : Form
    {
        string connectionString = "Data Source=.;Initial Catalog=CoworkingDB;Integrated Security=True;TrustServerCertificate=True";

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
        }

        private void Form1_Load_1(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'coworkingDBDataSet.MEMBERS' table. You can move, or remove it, as needed.
            

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            SqlConnection sqlConnection = new SqlConnection(connectionString);
            SqlCommand sqlCommand = new SqlCommand();
            sqlCommand.Connection = sqlConnection;
            sqlConnection.Open();
            sqlCommand.CommandText = "INSERT INTO MEMBERS VALUES ('" + txtMemberID.Text + "','" +
                txtFullName.Text + "','" + txtCorporate.Text + "','" + txtDigitalID.Text + "')";
            sqlCommand.ExecuteNonQuery();
            sqlConnection.Close();
            MessageBox.Show("Insertion has been successful");
        }

        private void tabPage1_Click(object sender, EventArgs e)
        {

        }

        private void btnShowMember_Click(object sender, EventArgs e)
        {
            this.mEMBERSTableAdapter.Fill(this.coworkingDBDataSet.MEMBERS);
        }

        private void btnUpdateMember_Click(object sender, EventArgs e)
        {
            SqlConnection sqlConnection = new SqlConnection(connectionString);
            SqlCommand sqlCommand = new SqlCommand();
            sqlCommand.Connection = sqlConnection;
            sqlConnection.Open();
            sqlCommand.CommandText = "UPDATE MEMBERS SET FULLNAME='" + txtFullName.Text +
                                     "', CORPORATEAFFILIATION='" + txtCorporate.Text +
                                     "', DIGITALID='" + txtDigitalID.Text +
                                     "' WHERE MEMBERID_='" + txtMemberID.Text + "'";
            sqlCommand.ExecuteNonQuery();
            sqlConnection.Close();
            MessageBox.Show("Update has been successful");
        }

        private void btnDeleteMember_Click(object sender, EventArgs e)
        {
            SqlConnection sqlConnection = new SqlConnection(connectionString);
            SqlCommand sqlCommand = new SqlCommand();
            sqlCommand.Connection = sqlConnection;
            sqlConnection.Open();
            sqlCommand.CommandText = "DELETE FROM MEMBERS WHERE MEMBERID_='" + txtMemberID.Text + "'";
            sqlCommand.ExecuteNonQuery();
            sqlConnection.Close();
            MessageBox.Show("Deletion has been successful");
        }
    }
}