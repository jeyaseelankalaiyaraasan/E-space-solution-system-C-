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
    public partial class Form4 : Form
    {
        SqlConnection con = new SqlConnection(@"Data Source=KAVI\SQLEXPRESS;Initial Catalog=E_space_solution1;Integrated Security=True");
        public Form4()
        {
            InitializeComponent();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            Form2 x = new Form2();
            x.Show();
            this.Hide();
        }
        public void gridviewUpdate()
        {
            string select = "SELECT * from job1";
            SqlDataAdapter di = new SqlDataAdapter(select, con);
            DataSet ds = new DataSet();
            di.Fill(ds, "job1");
            dataGridView1.DataSource = ds;
            dataGridView1.DataMember = "job1";
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == "" || textBox2.Text == "" )
            {
                MessageBox.Show("fill out empty fileds");
            }
            else
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("insert into job1( job_id,job_type) values('" + textBox1.Text + "','" + textBox2.Text + "')", con);
                cmd.ExecuteNonQuery();
                MessageBox.Show("insert success");
                clearMethod();
                gridviewUpdate();
                con.Close();
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            SqlCommand cmd = new SqlCommand("select * from job1 where job_id LIKE '" + textBox1.Text + "'", con);
            con.Open();
            SqlDataReader sdr = cmd.ExecuteReader();
            if (sdr.Read())
            {
                textBox2.Text = sdr["job_type"].ToString();
                MessageBox.Show("EXisting job details search sucessfull");
            }
            else
            {
                MessageBox.Show("data not found");
            }
            con.Close();
        }

        private void button3_Click(object sender, EventArgs e)
        {

            if (DialogResult.Yes == MessageBox.Show("Do you want delete?", "confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Warning))
            {
                SqlCommand cmd = new SqlCommand("DELETE from job1 where job_id ='" + textBox1.Text + "'", con);
                con.Open();
                cmd.ExecuteNonQuery();
                MessageBox.Show("Existing job details deleted successfull", "job details deleted", MessageBoxButtons.OKCancel, MessageBoxIcon.Information);
                clearMethod();
                gridviewUpdate();
                con.Close();
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (DialogResult.Yes == MessageBox.Show("do you want to update the data?", "confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Warning))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("update job1 set job_type='" + textBox2.Text +  "' where job_id='" + textBox1.Text + "'", con);
                cmd.ExecuteNonQuery();
                MessageBox.Show("update sucess");
                gridviewUpdate();
                clearMethod();
                con.Close();

            }
        }
        public void clearMethod()
        {
            textBox1.Clear();
            textBox2.Clear();
           
        }
        private void button6_Click(object sender, EventArgs e)
        {
            clearMethod();
            MessageBox.Show("Data also clear");
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
