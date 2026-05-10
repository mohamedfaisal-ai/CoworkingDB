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
        string connectionString = "Data Source=.;Initial Catalog=CoworkingDB;Integrated Security=True;Encrypt=True";

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            SqlConnection sqlConnection = new SqlConnection(connectionString);
        }
    }
}