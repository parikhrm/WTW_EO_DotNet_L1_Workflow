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
using System.Configuration;
using System.IO;

namespace PLC_RDC_Form
{
    public partial class Synthetic_Tracker : Form
    {
        public string connectionstringtxt = "Data Source=A20-CB-DBSE01P;Initial Catalog=DRD;User ID=DRDUsers;Password=24252425";
        SqlConnection conn = new SqlConnection();
        SqlCommand cmd = new SqlCommand();
        
        public Synthetic_Tracker()
        {
            InitializeComponent();
        }

        private void Synthetic_Tracker_Load(object sender, EventArgs e)
        {
            associate_name_list();
            sme_name_list();
            check_accesslevel_list();
            check_accesslevel.Visible = false;
            reset_overall();
            id_from.Visible = false;
            id_to.Visible = false;
            data_sent_to_management.Visible = false;
            label12.Visible = false;
            label15.Visible = false;
        }

        public void reset_overall()
        {
            id.Enabled = false;
            id.Text = string.Empty;
            date.CustomFormat = " ";
            entity_name.Text = string.Empty;
            requestid.Text = string.Empty;
            gcid.Text = string.Empty;
            dunsnumber.Text = string.Empty;
            investigation_number.Text = string.Empty;
            sme_name.SelectedIndex = -1;
            associate_name.SelectedIndex = -1;
            synthetic_org.SelectedIndex = -1;
            investigation_placed.SelectedIndex = -1;
            insert.Enabled = true;
            update.Enabled = false;
            id_from.Text = string.Empty;
            id_to.Text = string.Empty;
            datagridview_display_overall();
            duns_updated_date.CustomFormat = " ";
        }

        private void date_ValueChanged(object sender, EventArgs e)
        {
            date.CustomFormat = "dd-MMMM-yyyy";
        }

        public void check_accesslevel_list()
        {
            if (conn.State == ConnectionState.Open)
            {
                conn.Close();
            }
            try
            {
                EmpDetails obj_empdetails = new EmpDetails();
                DataTable dtaa = new DataTable();
                obj_empdetails.empdetails_list(dtaa);
                check_accesslevel.DataSource = dtaa;
                check_accesslevel.DisplayMember = "SyntheticTracker_Access";
                conn.Close();
                if (check_accesslevel.Text == "Admin")
                {
                    data_sent_to_management.Enabled = true;
                }
                else
                {
                    data_sent_to_management.Enabled = false;
                }

            }
            catch (Exception ab)
            {
                MessageBox.Show("Error Generated Details : " + ab.ToString());
            }
        }

        private void date_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape || e.KeyCode == Keys.Delete || e.KeyCode == Keys.Space || e.KeyCode == Keys.Back)
            {
                date.CustomFormat = " ";
            }
        }

        public void associate_name_list()
        {
            if (conn.State == ConnectionState.Open)
            {
                conn.Close();
            }

            try
            {
                EmpDetails obj_associatename = new EmpDetails();
                DataTable dtaa = new DataTable();

                obj_associatename.synthetic_tracker_associate_list(dtaa);

                associate_name.DataSource = dtaa;
                associate_name.DisplayMember = "EmpName";
                conn.Close();
                associate_name.SelectedIndex = -1;

            }
            catch (Exception ab)
            {
                MessageBox.Show("Error Generated Details: " + ab.ToString());
            }
        }

        public void sme_name_list()
        {
            if (conn.State == ConnectionState.Open)
            {
                conn.Close();
            }

            try
            {
                EmpDetails obj_associatename = new EmpDetails();
                DataTable dtaa = new DataTable();

                obj_associatename.synthetic_tracker_sme_list(dtaa);

                sme_name.DataSource = dtaa;
                sme_name.DisplayMember = "EmpName";
                conn.Close();
                sme_name.SelectedIndex = -1;

            }
            catch (Exception ab)
            {
                MessageBox.Show("Error Generated Details: " + ab.ToString());
            }
        }

        private void insert_Click(object sender, EventArgs e)
        {
            string messsage = "Do you want to insert this record?";
            string title = "Message Box";
            MessageBoxButtons buttons = MessageBoxButtons.YesNo;
            DialogResult result = MessageBox.Show(messsage, title, buttons);
            if (result == DialogResult.Yes)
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
                    cmd.CommandText = "dbo.usp_synthetic_tracker_insert_daily_dotnet";
                    cmd.Parameters.Add("@Message", SqlDbType.NVarChar, 1000);
                    cmd.Parameters["@Message"].Direction = ParameterDirection.Output;
                    cmd.Parameters.AddWithValue("@RequestID",requestid.Text);
                    cmd.Parameters.AddWithValue("@Date", date.Value.Date);
                    if(duns_updated_date.Text.Trim() == string.Empty)
                    {
                        cmd.Parameters.AddWithValue("@Duns_Updated_Date", DBNull.Value);
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@Duns_Updated_Date", duns_updated_date.Value.Date);
                    }
                    if (string.IsNullOrEmpty(entity_name.Text))
                    {
                        cmd.Parameters.AddWithValue("@EntityName", DBNull.Value);
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@EntityName", entity_name.Text);
                    }
                    if (string.IsNullOrEmpty(gcid.Text))
                    {
                        cmd.Parameters.AddWithValue("@GCID", DBNull.Value);
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@GCID", gcid.Text);
                    }
                    if (string.IsNullOrEmpty(dunsnumber.Text))
                    {
                        cmd.Parameters.AddWithValue("@DunsNumber", DBNull.Value);
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@DunsNumber", dunsnumber.Text);
                    }
                    if (string.IsNullOrEmpty(sme_name.Text))
                    {
                        cmd.Parameters.AddWithValue("@SME_Name", DBNull.Value);
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@SME_Name", sme_name.Text);
                    }
                    if (string.IsNullOrEmpty(associate_name.Text))
                    {
                        cmd.Parameters.AddWithValue("@AssociateName", DBNull.Value);
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@AssociateName", associate_name.Text);
                    }
                    if (string.IsNullOrEmpty(synthetic_org.Text))
                    {
                        cmd.Parameters.AddWithValue("@Synthetic_Org", DBNull.Value);
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@Synthetic_Org", synthetic_org.Text);
                    }
                    if (string.IsNullOrEmpty(investigation_placed.Text))
                    {
                        cmd.Parameters.AddWithValue("@Investigation_Placed", DBNull.Value);
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@Investigation_Placed", investigation_placed.Text);
                    }
                    if (string.IsNullOrEmpty(investigation_number.Text))
                    {
                        cmd.Parameters.AddWithValue("@Investigation_Number", investigation_number.Text);
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@Investigation_Number", investigation_number.Text);
                    }
                    
                    cmd.Parameters.AddWithValue("@LastUpdatedBy",Environment.UserName.ToString());


                    ///if conditions
                    if (date.Text.Trim() == string.Empty)
                    {
                        MessageBox.Show("Please update Date");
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
                    MessageBox.Show("Error Generated Details: " + ab.ToString());
                }
            }
            else
            {
                id.Focus();
            }
        }

        private void update_Click(object sender, EventArgs e)
        {
            string messsage = "Do you want to insert this record?";
            string title = "Message Box";
            MessageBoxButtons buttons = MessageBoxButtons.YesNo;
            DialogResult result = MessageBox.Show(messsage, title, buttons);
            if (result == DialogResult.Yes)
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
                    cmd.CommandText = "dbo.usp_synthetic_tracker_update_daily_dotnet";
                    cmd.Parameters.Add("@Message", SqlDbType.NVarChar, 1000);
                    cmd.Parameters["@Message"].Direction = ParameterDirection.Output;
                    cmd.Parameters.AddWithValue("@RequestID",requestid.Text);
                    cmd.Parameters.AddWithValue("@Date", date.Value.Date);
                    if (duns_updated_date.Text.Trim() == string.Empty)
                    {
                        cmd.Parameters.AddWithValue("@Duns_Updated_Date", DBNull.Value);
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@Duns_Updated_Date", duns_updated_date.Value.Date);
                    }
                    cmd.Parameters.AddWithValue("@ID",id.Text);
                    if (string.IsNullOrEmpty(entity_name.Text))
                    {
                        cmd.Parameters.AddWithValue("@EntityName", DBNull.Value);
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@EntityName", entity_name.Text);
                    }
                    if (string.IsNullOrEmpty(gcid.Text))
                    {
                        cmd.Parameters.AddWithValue("@GCID", DBNull.Value);
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@GCID", gcid.Text);
                    }
                    if (string.IsNullOrEmpty(dunsnumber.Text))
                    {
                        cmd.Parameters.AddWithValue("@DunsNumber", DBNull.Value);
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@DunsNumber", dunsnumber.Text);
                    }
                    if (string.IsNullOrEmpty(sme_name.Text))
                    {
                        cmd.Parameters.AddWithValue("@SME_Name", DBNull.Value);
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@SME_Name", sme_name.Text);
                    }
                    if (string.IsNullOrEmpty(associate_name.Text))
                    {
                        cmd.Parameters.AddWithValue("@AssociateName", DBNull.Value);
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@AssociateName", associate_name.Text);
                    }
                    if (string.IsNullOrEmpty(synthetic_org.Text))
                    {
                        cmd.Parameters.AddWithValue("@Synthetic_Org", DBNull.Value);
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@Synthetic_Org", synthetic_org.Text);
                    }
                    if (string.IsNullOrEmpty(investigation_placed.Text))
                    {
                        cmd.Parameters.AddWithValue("@Investigation_Placed", DBNull.Value);
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@Investigation_Placed", investigation_placed.Text);
                    }
                    if (string.IsNullOrEmpty(investigation_number.Text))
                    {
                        cmd.Parameters.AddWithValue("@Investigation_Number", investigation_number.Text);
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@Investigation_Number", investigation_number.Text);
                    }
                    cmd.Parameters.AddWithValue("@LastUpdatedBy", Environment.UserName.ToString());


                    ///if conditions
                    if (date.Text.Trim() == string.Empty)
                    {
                        MessageBox.Show("Please update Date");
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
                    MessageBox.Show("Error Generated Details: " + ab.ToString());
                }
            }
            else
            {
                id.Focus();
            }
        }

        private void reset_Click(object sender, EventArgs e)
        {
            reset_overall();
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

                if (string.IsNullOrEmpty(searchby_requestid.Text) && string.IsNullOrEmpty(searchby_entityname.Text))
                {
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = "select top 100 ID,Date,EntityName,RequestID,GCID,DunsNumber,SME_Name,AssociateName,Synthetic_Org,Investigation_Placed,Investigation_Number,Data_SentTo_DataManagement_Team,Duns_Updated_Date from dbo.tbl_synthetic_tracker_daily_dotnet with(nolock) where IsDeleted = 0 order by ID desc";
                    cmd.Parameters.AddWithValue("@loginidparam", Environment.UserName.ToString());
                }
                else
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.CommandText = "dbo.usp_synthetic_tracker_datagridview_search_dotnet";
                    if (string.IsNullOrEmpty(searchby_requestid.Text))
                    {
                        cmd.Parameters.AddWithValue("@requestid", DBNull.Value);
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@requestid", searchby_requestid.Text);
                    }
                    if (string.IsNullOrEmpty(searchby_entityname.Text))
                    {
                        cmd.Parameters.AddWithValue("@entityname", DBNull.Value);
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@entityname", searchby_entityname.Text);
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

        private void button1_Click(object sender, EventArgs e)
        {
            this.Visible = false;
            Form1 obj_home = new Form1();
            obj_home.Show();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                System.Diagnostics.Process.Start("https://app.powerbi.com/groups/81c3ab7d-0a2a-46f2-b54f-38eb239011a1/reports/2ebb36fc-4053-492c-a537-50d170e80d82/d9e522f19305b8d3be51?experience=power-bi");
            }
            catch (Exception ab)
            {
                MessageBox.Show("Unable to open link that was clicked. Following are the error generated details" + ab.ToString());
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
                    date.Text = row.Cells["txtDate"].Value.ToString();
                    date.CustomFormat = "dd-MMMM-yyyy";
                    if (string.IsNullOrEmpty(row.Cells["txtEntityName"].Value.ToString()))
                    {
                        entity_name.Text = string.Empty;
                    }
                    else
                    {
                        entity_name.Text = row.Cells["txtEntityName"].Value.ToString();
                    }
                    if (string.IsNullOrEmpty(row.Cells["txtRequestID"].Value.ToString()))
                    {
                        requestid.Text = string.Empty;
                    }
                    else
                    {
                        requestid.Text = row.Cells["txtRequestID"].Value.ToString();
                    }
                    if (string.IsNullOrEmpty(row.Cells["txtGCID"].Value.ToString()))
                    {
                        gcid.Text = string.Empty;
                    }
                    else
                    {
                        gcid.Text = row.Cells["txtGCID"].Value.ToString();
                    }
                    if (string.IsNullOrEmpty(row.Cells["txtDunsNumber"].Value.ToString()))
                    {
                        dunsnumber.Text = string.Empty;
                    }
                    else
                    {
                        dunsnumber.Text = row.Cells["txtDunsNumber"].Value.ToString();
                    }
                    if (string.IsNullOrEmpty(row.Cells["txtSME_Name"].Value.ToString()))
                    {
                        sme_name.SelectedIndex = -1;
                    }
                    else
                    {
                        sme_name.Text = row.Cells["txtSME_Name"].Value.ToString();
                    }
                    if (string.IsNullOrEmpty(row.Cells["txtAssociateName"].Value.ToString()))
                    {
                        associate_name.SelectedIndex = -1;
                    }
                    else
                    {
                        associate_name.Text = row.Cells["txtAssociateName"].Value.ToString();
                    }
                    if (string.IsNullOrEmpty(row.Cells["txtSynthetic_Org"].Value.ToString()))
                    {
                        synthetic_org.SelectedIndex = -1;
                    }
                    else
                    {
                        synthetic_org.Text = row.Cells["txtSynthetic_Org"].Value.ToString();
                    }
                    if (string.IsNullOrEmpty(row.Cells["txtInvestigation_Placed"].Value.ToString()))
                    {
                        investigation_placed.SelectedIndex = -1;
                    }
                    else
                    {
                        investigation_placed.Text = row.Cells["txtInvestigation_Placed"].Value.ToString();
                    }
                    if (string.IsNullOrEmpty(row.Cells["txtInvestigation_Number"].Value.ToString()))
                    {
                        investigation_number.Text = string.Empty;
                    }
                    else
                    {
                        investigation_number.Text = row.Cells["txtInvestigation_Number"].Value.ToString();
                    }
                    if (string.IsNullOrEmpty(row.Cells["txtDuns_Updated_Date"].Value.ToString()))
                    {
                        duns_updated_date.CustomFormat = " ";
                    }
                    else
                    {
                        duns_updated_date.Text = row.Cells["txtDuns_Updated_Date"].Value.ToString();
                        duns_updated_date.CustomFormat = "dd-MMMM-yyyy";
                    }
                    
                }
                update.Enabled = true;
                insert.Enabled = false;
            }
            else
            {
                update.Enabled = false;
                insert.Enabled = true;
            }
        }

        private void data_sent_to_management_Click(object sender, EventArgs e)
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
                cmd.CommandType = CommandType.Text;
                cmd.CommandText = "update dbo.tbl_synthetic_tracker_daily_dotnet set Data_SentTo_DataManagement_Team = 1 where ID between @start_id and @end_id";
                cmd.Parameters.AddWithValue("@start_id", id_from.Text);
                cmd.Parameters.AddWithValue("@end_id", id_to.Text);

                conn.Open();
                cmd.Connection = conn;
                cmd.ExecuteNonQuery();
                MessageBox.Show("Records Updated Successfully");
                cmd.Parameters.Clear();
                reset_overall();
                conn.Close();
            }
            catch (Exception ab)
            {
                MessageBox.Show("Error Generated Details :" + ab.ToString());
            }
        }

        private void searchby_requestid_TextChanged(object sender, EventArgs e)
        {
            datagridview_display_overall();
        }

        private void searchby_entityname_TextChanged(object sender, EventArgs e)
        {
            datagridview_display_overall();
        }

        private void duns_updated_date_ValueChanged(object sender, EventArgs e)
        {
            duns_updated_date.CustomFormat = "dd-MMMM-yyyy";
        }

        private void investigation_placed_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void duns_updated_date_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape || e.KeyCode == Keys.Delete || e.KeyCode == Keys.Space || e.KeyCode == Keys.Back)
            {
                duns_updated_date.CustomFormat = " ";
            }
        }
    }
}
