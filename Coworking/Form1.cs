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
            // TODO: This line of code loads data into the 'coworkingDBDataSet.RESERVED_EQUIPMENT' table. You can move, or remove it, as needed.
            
            // TODO: This line of code loads data into the 'coworkingDBDataSet.URBAN_HUB' table. You can move, or remove it, as needed.
            this.uRBAN_HUBTableAdapter.Fill(this.coworkingDBDataSet.URBAN_HUB);
            // TODO: This line of code loads data into the 'coworkingDBDataSet.WORKSPACE' table. You can move, or remove it, as needed.


        }

        private void label1_Click(object sender, EventArgs e)
        {

        }



        //--------MEMBERS---------
        private void btnInsertMember_Click(object sender, EventArgs e)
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





        //--------Reservation---------
        private void btnRESERVATIONInsert_Click(object sender, EventArgs e)
        {
            DateTime start = DateTime.Parse(txtSTARTTIME.Text);
            DateTime end = DateTime.Parse(txtENDTIME.Text);
            int totalHours = (int)(end - start).TotalHours;
            SqlConnection sqlConnection = new SqlConnection(connectionString);
            SqlCommand sqlCommand = new SqlCommand();
            sqlCommand.Connection = sqlConnection;
            sqlConnection.Open();
            sqlCommand.CommandText = "INSERT INTO RESERVATION (WORKSPACEID_, MEMBERID_, RESERVATIONID, RESERVATIONDATE, STARTTIME, ENDTIME, TOTALHOURS, STATUS)" +
                "VALUES('" + txtWORKSPACEID.Text + "', '" +
                tetMEMBERIDFK.Text + "','" +
                txtRESERVATIONID.Text + "','" +
                txtRESERVATIONDATE.Text + "','" + 
                txtSTARTTIME.Text + "','" +
                txtENDTIME.Text + "','" +
                totalHours +
                "','" + txtSTATUS.Text +
                "')";
            sqlCommand.ExecuteNonQuery();
            sqlConnection.Close();
            MessageBox.Show("Insertion has been successful");
        }
        private void btnRESERVATIONDelete_Click(object sender, EventArgs e)
        {
            SqlConnection sqlConnection = new SqlConnection(connectionString);
            SqlCommand sqlCommand = new SqlCommand();
            sqlCommand.Connection = sqlConnection;
            sqlConnection.Open();
            sqlCommand.CommandText = "DELETE FROM RESERVATION WHERE RESERVATIONID='" + txtRESERVATIONID.Text + "'";
            sqlCommand.ExecuteNonQuery();
            sqlConnection.Close();
            MessageBox.Show("Deletion has been successful");
        }

        private void btnRESERVATIONUpdate_Click(object sender, EventArgs e)
        {
            DateTime start = DateTime.Parse(txtSTARTTIME.Text);
            DateTime end = DateTime.Parse(txtENDTIME.Text);
            int totalHours = (int)(end - start).TotalHours;
            SqlConnection sqlConnection = new SqlConnection(connectionString);
            SqlCommand sqlCommand = new SqlCommand();
            sqlCommand.Connection = sqlConnection;
            sqlConnection.Open();
            sqlCommand.CommandText = "UPDATE RESERVATION SET WORKSPACEID_='" + txtWORKSPACEID.Text +
                                     "', MEMBERID_='" + tetMEMBERIDFK.Text +
                                     "', RESERVATIONDATE='" + txtRESERVATIONDATE.Text +
                                     "', STARTTIME='" + txtSTARTTIME.Text +
                                     "', ENDTIME='" + txtENDTIME.Text +
                                     "', TOTALHOURS='" + totalHours +
                                     "', STATUS='" + txtSTATUS.Text +
                                     "' WHERE RESERVATIONID=" + txtRESERVATIONID.Text;
            sqlCommand.ExecuteNonQuery();
            sqlConnection.Close();
            MessageBox.Show("Update has been successful");
        }

        private void btnRESERVATIONShow_Click(object sender, EventArgs e)
        {
            this.rESERVATIONTableAdapter.Fill(this.coworkingDBDataSet.RESERVATION);
        }

        private void Show_Click(object sender, EventArgs e)
        {
            this.rEPORTTableAdapter.Fill(this.coworkingDBDataSet2.REPORT);
            //this.rEPORTTableAdapter.Fill(this.coworkingDBDataSet1.REPORT);
        }

        private void dataGridView2_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
        }

        private void showWorkspace_Click(object sender, EventArgs e)
        {
            this.wORKSPACETableAdapter.Fill(this.coworkingDBDataSet.WORKSPACE);
        }

        private void label16_Click(object sender, EventArgs e)
        {

        }

        private void addWorkspace_Click(object sender, EventArgs e)
        {
            SqlConnection sqlConnection = new SqlConnection(connectionString);
            SqlCommand sqlCommand = new SqlCommand();
            sqlCommand.Connection = sqlConnection;
            sqlConnection.Open();
            sqlCommand.CommandText = "INSERT INTO WORKSPACE VALUES ('" + hubId_input.Text + "','" +
                                        workspaceId_input.Text + "','" + workspaceType_input.Text + "','" + hourlyInput.Text +
                                         "','" + dailyInput.Text + "','" + availability_input.Checked + "')";
            sqlCommand.ExecuteNonQuery();
            sqlConnection.Close();
            MessageBox.Show("Added has been successful");
        }

        private void updateWorkspace_Click(object sender, EventArgs e)
        {
            SqlConnection sqlConnection = new SqlConnection(connectionString);
            SqlCommand sqlCommand = new SqlCommand();
            sqlCommand.Connection = sqlConnection;
            sqlConnection.Open();
            sqlCommand.CommandText = "UPDATE WORKSPACE SET " +
                                     "HUBID = '" + hubId_input.Text + "', " +
                                     "WORKSPACETYPE = '" + workspaceType_input.Text + "', " +
                                     "HOURLYRATE = '" + hourlyInput.Text + "', " +
                                     "DAILYRATE = '" + dailyInput.Text + "', " +
                                     "AVAILABILITYSTATUS = '" + availability_input.Checked + "' " +
                                     "WHERE WORKSPACEID_= '" + workspaceId_input.Text + "'";
            sqlCommand.ExecuteNonQuery();
            sqlConnection.Close();
            MessageBox.Show("Updated has been successful");
        }

        private void deleteWorkspace_Click(object sender, EventArgs e)
        {
            SqlConnection sqlConnection = new SqlConnection(connectionString);
            SqlCommand sqlCommand = new SqlCommand();
            sqlCommand.Connection = sqlConnection;
            sqlConnection.Open();
            // DELETE ALL RESERVED EQUIPMENET TO DELETE THE RESERVEATIONS TO BE ABLE TO DELETE A WORKSPACE BECAUSE FORGEIN KEY
            sqlCommand.CommandText = "DELETE FROM RESERVED_EQUIPMENT WHERE RESERVATIONID IN (SELECT RESERVATIONID FROM RESERVATION WHERE WORKSPACEID_ = '" + workspaceId_input.Text + "')";
            sqlCommand.ExecuteNonQuery();

            // DELETE ALL RESERVATIONS OF THAT WORKSPACE BEC OF FORGEIN KEYy
            sqlCommand.CommandText = "DELETE FROM RESERVATION WHERE WORKSPACEID_ = '" + workspaceId_input.Text + "'";
            sqlCommand.ExecuteNonQuery();

            // FAINLLYYY!!!!! DELETE THE WORKSPACE
            sqlCommand.CommandText = "DELETE FROM WORKSPACE WHERE WORKSPACEID_= '" + workspaceId_input.Text + "'";
            sqlCommand.ExecuteNonQuery();
            sqlConnection.Close();
            MessageBox.Show("Deleted has been successful");
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Available_Workspaces form2 = new Available_Workspaces();
            form2.Show();
        }

        private void label17_Click(object sender, EventArgs e)
        {

        }

        private void label18_Click(object sender, EventArgs e)
        {

        }

        private void addReservedEquipment_Click(object sender, EventArgs e)
        {
            SqlConnection sqlConnection = new SqlConnection(connectionString);
            SqlCommand sqlCommand = new SqlCommand();
            sqlCommand.Connection = sqlConnection;
            sqlConnection.Open();
            sqlCommand.CommandText = "INSERT INTO RESERVED_EQUIPMENT (RESERVATIONID, EQUIPMENTID, DURATIONOFUSER) VALUES ('" +
                         reservationID_input.Text + "','" +
                         equipmentID_input.Text + "','" +
                         duration_input.Text + "')";
            sqlCommand.ExecuteNonQuery();
            sqlConnection.Close();
            MessageBox.Show("Add has been successful");
        }

        private void show_reserved_equipment_btn_Click(object sender, EventArgs e)
        {
            this.rESERVED_EQUIPMENTTableAdapter.Fill(this.coworkingDBDataSet.RESERVED_EQUIPMENT);
        }

        private void deleteReservedEquipment_Click(object sender, EventArgs e)
        {
            SqlConnection sqlConnection = new SqlConnection(connectionString);
            SqlCommand sqlCommand = new SqlCommand();
            sqlCommand.Connection = sqlConnection;
            sqlConnection.Open();
            sqlCommand.CommandText = "DELETE FROM RESERVED_EQUIPMENT " +
                                     "WHERE RESERVATIONID = '" + reservationID_input.Text + "' AND EQUIPMENTID = '" + equipmentID_input.Text + "'";
            sqlCommand.ExecuteNonQuery();
            sqlConnection.Close();
            MessageBox.Show("Delete has been successful");
        }

        private void updateReservedEquipment_Click(object sender, EventArgs e)
        {
            SqlConnection sqlConnection = new SqlConnection(connectionString);
            SqlCommand sqlCommand = new SqlCommand();
            sqlCommand.Connection = sqlConnection;
            sqlConnection.Open();
            sqlCommand.CommandText = "UPDATE RESERVED_EQUIPMENT SET " +
                          "DURATIONOFUSER = '" + duration_input.Text + "' " +
                          "WHERE RESERVATIONID = '" + reservationID_input.Text + "' AND EQUIPMENTID = '" + equipmentID_input.Text + "'";
            sqlCommand.ExecuteNonQuery();
            sqlConnection.Close();
            MessageBox.Show("Updated has been successful");
        }
    }
}