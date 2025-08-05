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

namespace WindowsFormsApplication8
{
    public partial class Form14 : Form
    {
        SqlConnection con = new SqlConnection(@"Data Source=KAVI\SQLEXPRESS;Initial Catalog=E_space_solution1;Integrated Security=True");
        public Form14()
        {
            InitializeComponent();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
      
        private void Form14_Load(object sender, EventArgs e)
        {

        }
        public void gridviewUpdate()
        {
            string select = "SELECT * from colonist";
            SqlDataAdapter di = new SqlDataAdapter(select, con);
            DataSet ds = new DataSet();
            di.Fill(ds, "colonist");
            dataGridView1.DataSource = ds;
            dataGridView1.DataMember = "colonist";
        }
        private void dataGridView1_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            gridviewUpdate();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form10 x = new Form10();
            x.Show();
            this.Hide();
        }
    }
}
