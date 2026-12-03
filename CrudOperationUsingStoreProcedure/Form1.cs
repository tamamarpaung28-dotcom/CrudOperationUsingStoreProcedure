using System;
using System.Data;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace CrudOperationUsingStoreProcedure
{
    public partial class Form1 : Form
    {
        MySqlConnection? cn;
        MySqlCommand? cmd;
        MySqlDataAdapter? da;
        MySqlDataReader? dr;

        string connString = "Server=localhost;Port=3306;Database=tutorials;Uid=root;Pwd=;";

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            try
            {
                cn = new MySqlConnection(connString);
                cn.Open();

                GetAllEmployeeRecord();

                btnUpdate.Enabled = false;
                btnDelete.Enabled = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal terhubung ke MySQL:\n" + ex.Message, "Connection Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void GetAllEmployeeRecord()
        {
            cmd = new MySqlCommand("EmployeeCrudOperation", cn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@p_EmployeeId", 0);
            cmd.Parameters.AddWithValue("@p_EmployeeName", "");
            cmd.Parameters.AddWithValue("@p_EmployeeSalary", 0);
            cmd.Parameters.AddWithValue("@p_EmployeeCity", "");
            cmd.Parameters.AddWithValue("@p_OperationType", 5);

            da = new MySqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dataGridView1.DataSource = dt;
        }

        private void ClearFields()
        {
            txtempid.Text = "";
            txtempname.Text = "";
            txtempsalary.Text = "";
            txtempcity.Text = "";
        }

        private void Btnsave_Click(object sender, EventArgs e)
        {
            if (txtempcity.Text != string.Empty &&
                txtempname.Text != string.Empty &&
                txtempsalary.Text != string.Empty)
            {
                cmd = new MySqlCommand("EmployeeCrudOperation", cn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@p_EmployeeId", 0);
                cmd.Parameters.AddWithValue("@p_EmployeeName", txtempname.Text.Trim());
                cmd.Parameters.AddWithValue("@p_EmployeeSalary", Convert.ToDecimal(txtempsalary.Text.Trim()));
                cmd.Parameters.AddWithValue("@p_EmployeeCity", txtempcity.Text.Trim());
                cmd.Parameters.AddWithValue("@p_OperationType", 1);

                cmd.ExecuteNonQuery();

                MessageBox.Show("Record inserted successfully.", "Record Inserted",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                GetAllEmployeeRecord();
                ClearFields();
            }
            else
            {
                MessageBox.Show("Please enter value in all fields", "Invalid Data",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void Btnfind_Click(object sender, EventArgs e)
        {
            if (txtempid.Text != string.Empty)
            {
                cmd = new MySqlCommand("EmployeeCrudOperation", cn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@p_EmployeeId", Convert.ToInt32(txtempid.Text.Trim()));
                cmd.Parameters.AddWithValue("@p_EmployeeName", "");
                cmd.Parameters.AddWithValue("@p_EmployeeSalary", 0);
                cmd.Parameters.AddWithValue("@p_EmployeeCity", "");
                cmd.Parameters.AddWithValue("@p_OperationType", 4);

                dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    txtempname.Text = dr["EmployeeName"].ToString();
                    txtempsalary.Text = dr["EmployeeSalary"].ToString();
                    txtempcity.Text = dr["EmployeeCity"].ToString();

                    btnUpdate.Enabled = true;
                    btnDelete.Enabled = true;
                }
                else
                {
                    MessageBox.Show("No record found with this id", "No Data Found",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    btnUpdate.Enabled = false;
                    btnDelete.Enabled = false;
                }
                dr.Close();
            }
            else
            {
                MessageBox.Show("Please enter employee id", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (txtempcity.Text != string.Empty &&
                txtempid.Text != string.Empty &&
                txtempname.Text != string.Empty &&
                txtempsalary.Text != string.Empty)
            {
                cmd = new MySqlCommand("EmployeeCrudOperation", cn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@p_EmployeeId", Convert.ToInt32(txtempid.Text.Trim()));
                cmd.Parameters.AddWithValue("@p_EmployeeName", txtempname.Text.Trim());
                cmd.Parameters.AddWithValue("@p_EmployeeSalary", Convert.ToDecimal(txtempsalary.Text.Trim()));
                cmd.Parameters.AddWithValue("@p_EmployeeCity", txtempcity.Text.Trim());
                cmd.Parameters.AddWithValue("@p_OperationType", 2);

                cmd.ExecuteNonQuery();

                MessageBox.Show("Record update successfully.", "Record Updated",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                GetAllEmployeeRecord();
                ClearFields();
                btnDelete.Enabled = false;
                btnUpdate.Enabled = false;
            }
            else
            {
                MessageBox.Show("Please enter value in all fields", "Invalid Data",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (txtempid.Text != string.Empty)
            {
                DialogResult dialogResult = MessageBox.Show(
                    "Are you sure you want to delete this employee ?",
                    "Delete Employee",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Asterisk);

                if (dialogResult == DialogResult.Yes)
                {
                    cmd = new MySqlCommand("EmployeeCrudOperation", cn);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@p_EmployeeId", Convert.ToInt32(txtempid.Text.Trim()));
                    cmd.Parameters.AddWithValue("@p_EmployeeName", "");
                    cmd.Parameters.AddWithValue("@p_EmployeeSalary", 0);
                    cmd.Parameters.AddWithValue("@p_EmployeeCity", "");
                    cmd.Parameters.AddWithValue("@p_OperationType", 3);

                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Record deleted successfully.", "Record Deleted",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);

                    GetAllEmployeeRecord();
                    ClearFields();
                    btnDelete.Enabled = false;
                    btnUpdate.Enabled = false;
                }
            }
            else
            {
                MessageBox.Show("Please enter employee id", "Invalid Data",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }
}