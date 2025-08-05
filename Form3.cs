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
    public partial class Form3 : Form
    {
        SqlConnection con = new SqlConnection(@"Data Source=KAVI\SQLEXPRESS;Initial Catalog=E_space_solution1;Integrated Security=True");
        public Form3()
        {
            InitializeComponent();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            SqlCommand cmd = new SqlCommand("select * from house1 where Colony_lot_No LIKE '" + textBox1.Text + "'", con);
            con.Open();
            SqlDataReader sdr = cmd.ExecuteReader();
            if (sdr.Read())
            {
                textBox2.Text = sdr["Square_feet"].ToString();
                textBox3.Text = sdr["No_of_rooms"].ToString();
                textBox4.Text = sdr["other_relevent_records"].ToString();
                MessageBox.Show("EXisting house details search sucessfull");
            }
            else
            {
                MessageBox.Show("data not found");
            }
            con.Close();
        }
        public void gridviewUpdate()
        {
            string select = "SELECT * from house1";
            SqlDataAdapter di = new SqlDataAdapter(select, con);
            DataSet ds = new DataSet();
            di.Fill(ds, "house1");
            dataGridView1.DataSource = ds;
            dataGridView1.DataMember = "house1";
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == "" || textBox2.Text == "" || textBox3.Text == "" || textBox4.Text == "")
            {
                MessageBox.Show("fill out empty fileds");
            }
            else
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("insert into house1( Colony_lot_No,Square_feet,No_of_rooms,other_relevent_records) values('" + textBox1.Text + "','" + textBox2.Text + "','"
                    + textBox3.Text + "','" + textBox4.Text + "')", con);
                cmd.ExecuteNonQuery();
                MessageBox.Show("insert success");
                clearMethod();
                gridviewUpdate();
                con.Close();
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (DialogResult.Yes == MessageBox.Show("Do you want delete?", "confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Warning))
            {
                SqlCommand cmd = new SqlCommand("DELETE from house1 where Colony_lot_No='" + textBox1.Text + "'", con);
                con.Open();
                cmd.ExecuteNonQuery();
                MessageBox.Show("Existing house details deleted successfull", "house details deleted", MessageBoxButtons.OKCancel, MessageBoxIcon.Information);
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
                SqlCommand cmd = new SqlCommand("update house1 set No_of_rooms='" + textBox3.Text + "', Square_feet= '" + textBox2.Text + "', other_relevent_records= '" + textBox4.Text
                    + "' where Colony_lot_No='" + textBox1.Text + "'", con);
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
            textBox3.Clear();
            textBox4.Clear();
        }
        private void button6_Click(object sender, EventArgs e)
        {
            if (DialogResult.Yes == MessageBox.Show("Do you want clear?", "confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Warning))
            clearMethod();
            MessageBox.Show("Data also clear");
        }

        private void button5_Click(object sender, EventArgs e)
        {
            Form2 x = new Form2();
            x.Show();
            this.Hide();
        }

        private void Form3_Load(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {
            string input = textBox3.Text;
            if (IsValidInteger(input))
            {
                MessageBox.Show("Valid integer");
            }
            else
            {
               // MessageBox.Show("invalid");
                textBox3.Clear();
            }
        }
        private bool IsValidInteger(string input)
        {
            try
            {
                int.Parse(input);
                return true;
            }
            catch (FormatException)
            {
                return false;
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}