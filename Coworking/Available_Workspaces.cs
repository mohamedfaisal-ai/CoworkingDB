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

namespace Coworking
{
    public partial class Available_Workspaces : Form
    {
        string connectionString = "Data Source=.;Initial Catalog=CoworkingDB;Integrated Security=True;TrustServerCertificate=True";

        public Available_Workspaces()
        {
            InitializeComponent();
        }

        private void uRBAN_HUBBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            this.Validate();
            this.uRBAN_HUBBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this.coworkingDBDataSet);

        }

        private void Available_Workspaces_Load(object sender, EventArgs e)
        {
            

            // TODO: This line of code loads data into the 'coworkingDBDataSet.WORKSPACE' table. You can move, or remove it, as needed.
            this.wORKSPACETableAdapter.Fill(this.coworkingDBDataSet.WORKSPACE);
            // TODO: This line of code loads data into the 'coworkingDBDataSet.URBAN_HUB' table. You can move, or remove it, as needed.
            this.uRBAN_HUBTableAdapter.Fill(this.coworkingDBDataSet.URBAN_HUB);

        }

        private void wORKSPACEDataGridView_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void filter_Click(object sender, EventArgs e)
        {
            string query = "SELECT * FROM WORKSPACE WHERE AVAILABILITYSTATUS = 1 AND HUBID IN (SELECT HUBID FROM URBAN_HUB WHERE DISTRICT = '" + dISTRICTTextBox.Text + "')";

            SqlDataAdapter adapter = new SqlDataAdapter(query, connectionString);
            DataTable dt = new DataTable();
            adapter.Fill(dt);
            wORKSPACEDataGridView.DataSource = dt;
        }
    }
}
