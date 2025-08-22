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


namespace CRUD_Operation
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        SqlConnection con = new SqlConnection("Data Source=Marz-Workplace;Initial Catalog=CRUD;Integrated Security=True;");

        private void btnInsert_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection("Data Source=Marz-Workplace;Initial Catalog=CRUD;Integrated Security=True;");
            con.Open();
            SqlCommand command = new SqlCommand(
                "INSERT INTO ProductInfo_Tab (ProductID, ItemName, Design, Color, InsertDate) " +
                "VALUES (" + int.Parse(txtProduct.Text) + ", '" + txtItem.Text + "', '" + txtDesign.Text + "', '" + cboColor.Text + "', GETDATE())",
                con
            );
            command.ExecuteNonQuery();
            MessageBox.Show("Successfully Inserted!");
            con.Close();
            BindData();
        }

        void BindData()
        {
            SqlCommand command = new SqlCommand("Select * from ProductInfo_Tab", con);
            SqlDataAdapter sb = new SqlDataAdapter(command);
            DataTable dt = new DataTable();
            sb.Fill(dt);
            dataGridView1.DataSource = dt;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            BindData();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            con.Open();
            SqlCommand command = new SqlCommand(
                "UPDATE ProductInfo_Tab SET ItemName='" + txtItem.Text +
                "', Design='" + txtDesign.Text +
                "', Color='" + cboColor.Text +
                "', UpdateDate='" + DateTime.Parse(dateTimePicker1.Text) +
                "' WHERE ProductID=" + int.Parse(txtProduct.Text),
                con);
            command.ExecuteNonQuery();
            MessageBox.Show("Successfully Updated!");
            con.Close();
            BindData();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (txtProduct.Text != "")
            {
                if (MessageBox.Show("Are you sure you want to delete this record?", "Delete Confirmation", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    con.Open();
                    SqlCommand command = new SqlCommand(
                        "DELETE FROM ProductInfo_Tab WHERE ProductID=" + int.Parse(txtProduct.Text),
                        con);
                    command.ExecuteNonQuery();
                    MessageBox.Show("Successfully Deleted!");
                    con.Close();
                    BindData();
                }
                
            }

            else
            {
                MessageBox.Show("Enter Product ID");
            }


        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            SqlCommand command = new SqlCommand("Select * from ProductInfo_Tab where ProductID = '"+int.Parse(txtProduct.Text)+"'", con);
            SqlDataAdapter sb = new SqlDataAdapter(command);
            DataTable dt = new DataTable();
            sb.Fill(dt);
            dataGridView1.DataSource = dt;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
    }

