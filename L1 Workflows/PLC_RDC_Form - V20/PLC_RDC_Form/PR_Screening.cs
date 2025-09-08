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
using System.Data.OleDb;
using System.Configuration;
using System.Text.RegularExpressions;

namespace PLC_RDC_Form
{
    public partial class PR_Screening : Form
    {
        public string connectionstringtxt = "Data Source=A20-CB-DBSE01P;Initial Catalog=DRD;User ID=DRDUsers;Password=24252425";
        SqlCommand cmd = new SqlCommand();
        SqlConnection conn = new SqlConnection();

        public PR_Screening()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Visible = false;
            Form1 obj_home = new Form1();
            obj_home.Show();
        }

        public void reset_overall()
        {
            id.Text = string.Empty;
            id.Enabled = false;
            type.SelectedIndex = -1;
            screeningdate.CustomFormat = " ";
            namescreened.Text = string.Empty;
            caseid.Text = string.Empty;
            screeningresults.SelectedIndex = -1;
            keywords.SelectedIndex = -1;
            doneby.SelectedIndex = -1;
            volumes.Value = 1;
            insert.Enabled = true;
            update.Enabled = false;
            datagridview_display_overall();
        }

        public void datagridview_display_overall()
        {
            if (conn.State == ConnectionState.Open)
            {
                conn.Close();
            }

            try
            {
                SqlDataAdapter sda = new SqlDataAdapter();
                DataTable dt = new DataTable();
                conn.ConnectionString = connectionstringtxt;
                cmd.Connection = conn;
                conn.Open();
                cmd.Parameters.Clear();

                if (string.IsNullOrEmpty(searchby_namescreened.Text))
                {
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = "select ID,Type,ScreeningDate,NameScreened,CaseID,ScreeningResults,KeyWords,DoneBy,Volumes from dbo.tbl_prospectreview_screening_daily_dotnet with(nolock) where isdeleted = 0 order by id";
                }
                else
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.CommandText = "dbo.usp_prospectreview_screening_datagridview_search_dotnet";

                    if (!string.IsNullOrEmpty(searchby_namescreened.Text))
                    {
                        cmd.Parameters.AddWithValue("@namescreened", DBNull.Value);
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@namescreened", searchby_namescreened.Text);
                    }

                }
                sda.SelectCommand = cmd;
                sda.Fill(dt);
                dataGridView1.DataSource = dt;
                conn.Close();
            }
            catch (Exception ab)
            {
                MessageBox.Show("Error Generated Details : " + ab.ToString());
            }
        }

        private void screeningdate_ValueChanged(object sender, EventArgs e)
        {
            screeningdate.CustomFormat = "dd-MMMM-yyyy";
        }

        private void screeningdate_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape || e.KeyCode == Keys.Delete || e.KeyCode == Keys.Space || e.KeyCode == Keys.Back)
            {
                screeningdate.CustomFormat = " ";
            }
        }

        public void type_list()
        {
            if (conn.State == ConnectionState.Open)
            {
                conn.Close();
            }
            try
            {
                Type obj_type = new Type();
                DataTable dtaa = new DataTable();
                obj_type.type_list(dtaa);
                type.DataSource = dtaa;
                type.DisplayMember = "Type";
                conn.Close();
                type.SelectedIndex = -1;
            }
            catch (Exception ab)
            {
                MessageBox.Show("Error Generated Details : " + ab.ToString());
            }
        }

        public void screeningresults_list()
        {
            if (conn.State == ConnectionState.Open)
            {
                conn.Close();
            }
            try
            {
                ScreeningResults obj_screeningresults = new ScreeningResults();
                DataTable dtaa = new DataTable();
                obj_screeningresults.screeningresults_list(dtaa);
                screeningresults.DataSource = dtaa;
                screeningresults.DisplayMember = "ScreeningResults";
                conn.Close();
                screeningresults.SelectedIndex = -1;
            }
            catch (Exception ab)
            {
                MessageBox.Show("Error Generated Details : " + ab.ToString());
            }
        }

        public void keywords_list()
        {
            if (conn.State == ConnectionState.Open)
            {
                conn.Close();
            }
            try
            {
                KeyWords obj_keywords = new KeyWords();
                DataTable dtaa = new DataTable();
                obj_keywords.keywords_list(dtaa);
                keywords.DataSource = dtaa;
                keywords.DisplayMember = "KeyWords";
                conn.Close();
                keywords.SelectedIndex = -1;
            }
            catch (Exception ab)
            {
                MessageBox.Show("Error Generated Details : " + ab.ToString());
            }
        }

        public void empdetails_list()
        {
            if (conn.State == ConnectionState.Open)
            {
                conn.Close();
            }
            try
            {
                EmpDetails obj_empdetails = new EmpDetails();
                DataTable dtaa = new DataTable();
                obj_empdetails.checkername_list(dtaa);
                doneby.DataSource = dtaa;
                doneby.DisplayMember = "EmpName";
                conn.Close();
                doneby.SelectedIndex = -1;
            }
            catch (Exception ab)
            {
                MessageBox.Show("Error Generated Details : " + ab.ToString());
            }
        }

        private void reset_Click(object sender, EventArgs e)
        {
            reset_overall();
        }

        private void insert_Click(object sender, EventArgs e)
        {
            if (conn.State == ConnectionState.Open)
            {
                conn.Close();
            }
            try
            {
                cmd.Parameters.Clear();
                conn.ConnectionString = connectionstringtxt;
                cmd.Connection = conn;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "dbo.usp_prospectreview_screening_insert_daily_dotnet";
                cmd.Parameters.Add("@Message", SqlDbType.NVarChar, 1000);
                cmd.Parameters["@Message"].Direction = ParameterDirection.Output;
                cmd.Parameters.AddWithValue("@Type", type.Text);
                cmd.Parameters.AddWithValue("@ScreeningDate", screeningdate.Value.Date);
                cmd.Parameters.AddWithValue("@NameScreened", namescreened.Text);
                cmd.Parameters.AddWithValue("@CaseID", caseid.Text);
                cmd.Parameters.AddWithValue("@ScreeningResults", screeningresults.Text);
                cmd.Parameters.AddWithValue("@KeyWords", keywords.Text);
                cmd.Parameters.AddWithValue("@DoneBy", doneby.Text);
                cmd.Parameters.AddWithValue("@Volumes", volumes.Value);
                cmd.Parameters.AddWithValue("@MachineName", Environment.MachineName.ToString());
                cmd.Parameters.AddWithValue("@LastUpdatedDateTime", DateTime.Now.ToLocalTime());
                cmd.Parameters.AddWithValue("@LastUpdatedBy", Environment.UserName.ToString());

                if (string.IsNullOrEmpty(type.Text))
                {
                    MessageBox.Show("Please update Type");
                }
                else if (screeningdate.Text.Trim() == string.Empty)
                {
                    MessageBox.Show("Please update Screening Date");
                }
                else if (string.IsNullOrEmpty(namescreened.Text))
                {
                    MessageBox.Show("Please update Name Screened");
                }
                else if (string.IsNullOrEmpty(caseid.Text))
                {
                    MessageBox.Show("Please update Case ID");
                }
                else if (string.IsNullOrEmpty(screeningresults.Text))
                {
                    MessageBox.Show("Please update Screening Results");
                }
                else if (string.IsNullOrEmpty(keywords.Text))
                {
                    MessageBox.Show("Please update key words");
                }
                else if (string.IsNullOrEmpty(doneby.Text))
                {
                    MessageBox.Show("Please update Done By");
                }
                else if (volumes.Value <= 0)
                {
                    MessageBox.Show("Volumes cannot be less than or equal to 0");
                }
                else
                {
                    conn.Open();
                    cmd.Connection = conn;
                    cmd.ExecuteNonQuery();
                    string uploadmessage = cmd.Parameters["@Message"].Value.ToString();
                    MessageBox.Show("" + uploadmessage.ToString());
                    cmd.Parameters.Clear();
                    reset_overall();
                    conn.Close();
                }
            }
            catch (Exception ab)
            {
                MessageBox.Show("Error Generated Details :" + ab.ToString());
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            string messsage = "Do you want to update the record?";
            string title = "Message Box";
            MessageBoxButtons buttons = MessageBoxButtons.YesNo;
            DialogResult result = MessageBox.Show(messsage, title, buttons);
            if (result == DialogResult.Yes)
            {
                if (e.RowIndex >= 0)
                {
                    DataGridViewRow row = this.dataGridView1.Rows[e.RowIndex];
                    id.Text = row.Cells["txtID"].Value.ToString();
                    type.Text = row.Cells["txtType"].Value.ToString();
                    screeningdate.Text = row.Cells["txtScreeningDate"].Value.ToString();
                    namescreened.Text = row.Cells["txtNameScreened"].Value.ToString();
                    caseid.Text = row.Cells["txtCaseID"].Value.ToString();
                    screeningresults.Text = row.Cells["txtScreeningResults"].Value.ToString();
                    keywords.Text = row.Cells["txtKeyWords"].Value.ToString();
                    doneby.Text = row.Cells["txtDoneBy"].Value.ToString();
                    volumes.Value = Convert.ToInt32(row.Cells["txtVolumes"].Value);
                }
                insert.Enabled = false;
                update.Enabled = true;
            }
            else
            {
                id.Focus();
                update.Enabled = false;
                insert.Enabled = true;
            }
        }

        private void searchby_namescreened_TextChanged(object sender, EventArgs e)
        {
            datagridview_display_overall();
        }

        private void update_Click(object sender, EventArgs e)
        {
            if (conn.State == ConnectionState.Open)
            {
                conn.Close();
            }
            try
            {
                cmd.Parameters.Clear();
                conn.ConnectionString = connectionstringtxt;
                cmd.Connection = conn;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "dbo.usp_prospectreview_screening_update_daily_dotnet";
                cmd.Parameters.AddWithValue("@ID", id.Text);
                cmd.Parameters.Add("@Message", SqlDbType.NVarChar, 1000);
                cmd.Parameters["@Message"].Direction = ParameterDirection.Output;
                cmd.Parameters.AddWithValue("@Type", type.Text);
                cmd.Parameters.AddWithValue("@ScreeningDate", screeningdate.Value.Date);
                cmd.Parameters.AddWithValue("@NameScreened", namescreened.Text);
                cmd.Parameters.AddWithValue("@CaseID", caseid.Text);
                cmd.Parameters.AddWithValue("@ScreeningResults", screeningresults.Text);
                cmd.Parameters.AddWithValue("@KeyWords", keywords.Text);
                cmd.Parameters.AddWithValue("@DoneBy", doneby.Text);
                cmd.Parameters.AddWithValue("@Volumes", volumes.Value);
                cmd.Parameters.AddWithValue("@MachineName", Environment.MachineName.ToString());
                cmd.Parameters.AddWithValue("@LastUpdatedDateTime", DateTime.Now.ToLocalTime());
                cmd.Parameters.AddWithValue("@LastUpdatedBy", Environment.UserName.ToString());

                if (string.IsNullOrEmpty(type.Text))
                {
                    MessageBox.Show("Please update Type");
                }
                else if (screeningdate.Text.Trim() == string.Empty)
                {
                    MessageBox.Show("Please update Screening Date");
                }
                else if (string.IsNullOrEmpty(namescreened.Text))
                {
                    MessageBox.Show("Please update Name Screened");
                }
                else if (string.IsNullOrEmpty(caseid.Text))
                {
                    MessageBox.Show("Please update Case ID");
                }
                else if (string.IsNullOrEmpty(screeningresults.Text))
                {
                    MessageBox.Show("Please update Screening Results");
                }
                else if (string.IsNullOrEmpty(keywords.Text))
                {
                    MessageBox.Show("Please update key words");
                }
                else if (string.IsNullOrEmpty(doneby.Text))
                {
                    MessageBox.Show("Please update Done By");
                }
                else if (volumes.Value <= 0)
                {
                    MessageBox.Show("Volumes cannot be less than or equal to 0");
                }
                else
                {
                    conn.Open();
                    cmd.Connection = conn;
                    cmd.ExecuteNonQuery();
                    string uploadmessage = cmd.Parameters["@Message"].Value.ToString();
                    MessageBox.Show("" + uploadmessage.ToString());
                    cmd.Parameters.Clear();
                    reset_overall();
                    conn.Close();
                }
            }
            catch (Exception ab)
            {
                MessageBox.Show("Error Generated Details :" + ab.ToString());
            }
        }

        private void bulkupload_Click(object sender, EventArgs e)
        {
            this.Visible = false;
            PR_Screening_BulkUpload obj_bulkupload = new PR_Screening_BulkUpload();
            obj_bulkupload.Show();
        }

        private void PR_Screening_Load(object sender, EventArgs e)
        {
            reset_overall();
        }




    }
}
