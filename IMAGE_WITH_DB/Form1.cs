using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Configuration;
using System.Data.SqlClient;
using System.IO;
using IMAGE_WITH_DB.Properties;


namespace IMAGE_WITH_DB
{
    public partial class Form1 : Form
    {
        string cs = ConfigurationManager.ConnectionStrings["dbcs"].ConnectionString;

        public Form1()
        {
            InitializeComponent();
            BindGridView();
            BindComboBox();
        }

        private void btnBrowse_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd=new OpenFileDialog();
            ofd.Title = "select Image";
            ofd.Filter = "openFileDialog.Filter = \"Image files (*.png;*.jpg;*.jpeg;*.bmp;*.gif)|*.png;*.jpg;*.jpeg;*.bmp;*.gif|All files (*.*)|*.*";
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                pictureBox1.Image= new Bitmap(ofd.FileName);
            }
        }

        private void btnInsert_Click(object sender, EventArgs e)
        {
            SqlConnection con=new SqlConnection(cs);
            string query = "INSERT INTO STUDENT_DETAILS VALUES(@id,@name,@age,@img)";
            SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@id",textBox1.Text);
            cmd.Parameters.AddWithValue("@name", textBox2.Text);
            cmd.Parameters.AddWithValue("@age", numericUpDown1.Value);
            cmd.Parameters.AddWithValue("@img",SavePhoto());
            con.Open();
            int count=cmd.ExecuteNonQuery();
            if (count > 0)
            {
                MessageBox.Show("Inserted Successfully !!");
                BindGridView();
                 ResetControls();
                BindComboBox();
            }
            else
            {
                MessageBox.Show("Data Not Inserted");
            }
            con.Close();    
        }

        private byte[] SavePhoto()
        {
            using (MemoryStream ms = new MemoryStream())
            {
                pictureBox1.Image.Save(ms, pictureBox1.Image.RawFormat);
                return ms.ToArray();   
            }
        }

        void BindGridView()
        {
            SqlConnection con = new SqlConnection(cs);
            string query = "select * from student_details";
            SqlDataAdapter sda = new SqlDataAdapter(query, con);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            dataGridView1.DataSource = dt;
            DataGridViewImageColumn dgvm = new DataGridViewImageColumn();
            dgvm = (DataGridViewImageColumn)dataGridView1.Columns[3];
            dgvm.ImageLayout = DataGridViewImageCellLayout.Stretch;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.RowTemplate.Height = 50;
            
           
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            ResetControls();
        }
        void ResetControls()
        {
            textBox1.Clear();
            textBox2.Clear();
            numericUpDown1.Value = 0;
            pictureBox1.Image = Resources.question_4889542;
        }

        private void dataGridView1_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            textBox1.Text = dataGridView1.SelectedRows[0].Cells[0].Value.ToString();
            textBox2.Text = dataGridView1.SelectedRows[0].Cells[1].Value.ToString();
            numericUpDown1.Value = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells[2].Value);
          pictureBox1.Image = GetPhoto((byte[])dataGridView1.SelectedRows[0].Cells[3].Value);
        }

        private Image GetPhoto(byte[] photo)
        {
            MemoryStream memoryStream = new MemoryStream(photo);
            return Image.FromStream(memoryStream);
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(cs);
            string query = "UPDATE  STUDENT_DETAILS SET ID=@id,NAME=@name,AGE=@age,PICTURE=@img WHERE ID=@id";
            SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@id", textBox1.Text);
            cmd.Parameters.AddWithValue("@name", textBox2.Text);
            cmd.Parameters.AddWithValue("@age", numericUpDown1.Value);
            cmd.Parameters.AddWithValue("@img", SavePhoto());
            con.Open();
            int count = cmd.ExecuteNonQuery();
            if (count > 0)
            {
                MessageBox.Show("Updated Successfully !!");
                BindGridView();
                ResetControls();
                BindComboBox();
            }
            else
            {
                MessageBox.Show("Data Not Updated");
            }
            con.Close();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(cs);
            string query = "DELETE FROM  STUDENT_DETAILS  WHERE ID=@id";
            SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@id", textBox1.Text);
           
            con.Open();
            int count = cmd.ExecuteNonQuery();
            if (count > 0)
            {
                MessageBox.Show("Deleted Successfully !!");
                BindGridView();
                ResetControls();
                BindComboBox();
            }
            else
            {
                MessageBox.Show("Data Not Deleted");
            }
            con.Close();
        }
        void BindComboBox()
        {
            comboBox1.Items.Clear(); 
            SqlConnection con = new SqlConnection(cs);
            string query = "SELECT * FROM  STUDENT_DETAILS  ";
            SqlCommand cmd = new SqlCommand(query, con);
            con.Open();
            SqlDataReader dr =cmd.ExecuteReader();
            while (dr.Read())
            {
                int id = dr.GetInt32(0);
                comboBox1.Items.Add(id);
            }
            con.Close() ;
        }
        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if(comboBox1.SelectedItem.ToString()!=null)
            {
                int id=Convert.ToInt32(comboBox1.SelectedItem.ToString());
                SqlConnection con = new SqlConnection(cs);
                string query = "select * from student_details where id=@id";
                //SqlCommand cmd= new SqlCommand(query, con);
                SqlDataAdapter sda=new SqlDataAdapter(query, con);
                sda.SelectCommand.Parameters.AddWithValue("id", id);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                if (dt.Rows.Count > 0)
                {
                    textBox3.Text = dt.Rows[0]["name"].ToString();
                    textBox4.Text = dt.Rows[0]["Age"].ToString();
                    MemoryStream ba = new MemoryStream((byte[])dt.Rows[0]["picture"]);
                    pictureBox2.Image = new Bitmap(ba);
                }

            }
        }
    }
}
