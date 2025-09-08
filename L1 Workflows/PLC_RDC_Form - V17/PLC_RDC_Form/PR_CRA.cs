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

namespace PLC_RDC_Form
{
    public partial class PR_CRA : Form
    {
        public string connectionstringtxt = "Data Source=A20-CB-DBSE01P;Initial Catalog=DRD;User ID=DRDUsers;Password=24252425";
        //public string connectionstringtxt = "Data Source=10.137.16.47;Initial Catalog=DRD;User ID=DRDUsers;Password=24252425";
        //public string connectionstringtxt = "Data Source=10.137.16.47;Initial Catalog=DRD;User ID=DRDUsers;Password=24252425";
        //public string connectionstringtxt = ConfigurationManager.ConnectionStrings["KYC_RDC_Workflow.Properties.Settings.DRDConnectionString"].ConnectionString;
        //public string connectionstringtxt = System.Configuration.ConfigurationManager.ConnectionStrings["connection_string"].ConnectionString;
        SqlCommand cmd = new SqlCommand();
        SqlConnection conn = new SqlConnection();

        public PR_CRA()
        {
            InitializeComponent();
        }

        private void PR_CRA_Load(object sender, EventArgs e)
        {
            pr_cra_comments_list();
            reset_overall();
        }

        public void reset_overall()
        {
            requestid.Text = string.Empty;
            cra_required.SelectedIndex = -1;
            comments.SelectedIndex = -1;
            requestoremailaddress.Text = string.Empty;
            comments.Enabled = false;
            //requestoremailaddress.Enabled = false;
            cra_initiated_date.CustomFormat = " ";
            initial_cra_rating.Text = string.Empty;
            initial_cra_risk_category.SelectedIndex = -1;
            cra_chaser_send_date.CustomFormat = " ";
            final_cra_received_date.CustomFormat = " ";
            final_cra_rating.Text = string.Empty;
            final_cra_risk_category.SelectedIndex = -1;
            comments_final.Text = string.Empty;
            insert.Enabled = true;
            update.Enabled = false;
            id.Text = string.Empty;
            id.Visible = false;
            label14.Visible = false;
            investigationnumber.Text = string.Empty;
            investigationplaceddate.CustomFormat = " ";
            investigationreceiveddate.CustomFormat = " ";
            datagridview_display_overall();
        }

        public void pr_cra_comments_list()
        {
            if (conn.State == ConnectionState.Open)
            {
                conn.Close();
            }

            try
            {
                PR_CRA_Comments obj_comments = new PR_CRA_Comments();
                DataTable dtaa = new DataTable();
                obj_comments.pr_cra_comments_list(dtaa);
                comments.DataSource = dtaa;
                comments.DisplayMember = "Comments";
                conn.Close();
                //eventcodes.SelectedIndex = -1;
            }
            catch (Exception ab)
            {
                MessageBox.Show("Error Generated Details: " + ab.ToString());
            }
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

                cmd.CommandType = CommandType.Text;
                if (string.IsNullOrEmpty(searchby_requestid.Text))
                {
                    cmd.CommandText = "select top 10 ID,RequestID,CRA_Required,Comments,RequestorEmailAddress,EntityName,SegmentName,LOB,CRA_Initiated_Date,Initial_CRA_Rating,Initial_CRA_Risk_Category,CRA_Chaser_Due_Date,CRA_Chaser_Send_Date,Final_CRA_Received_Date,Final_CRA_Rating,Final_CRA_Risk_Category,Comments_2,LastUpdatedBy,InvestigationNumber,InvestigationPlacedDate,InvestigationReceivedDate from dbo.tbl_prospectreview_cra_template_dotnet with(nolock) where IsDeleted = 0";
                }
                else
                {
                    cmd.CommandText = "select ID,RequestID,CRA_Required,Comments,RequestorEmailAddress,EntityName,SegmentName,LOB,CRA_Initiated_Date,Initial_CRA_Rating,Initial_CRA_Risk_Category,CRA_Chaser_Due_Date,CRA_Chaser_Send_Date,Final_CRA_Received_Date,Final_CRA_Rating,Final_CRA_Risk_Category,Comments_2,LastUpdatedBy,InvestigationNumber,InvestigationPlacedDate,InvestigationReceivedDate from dbo.tbl_prospectreview_cra_template_dotnet with(nolock) where IsDeleted = 0 and requestid = @requestid";
                    cmd.Parameters.AddWithValue("@requestid", searchby_requestid.Text);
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

        private void cra_initiated_date_ValueChanged(object sender, EventArgs e)
        {
            cra_initiated_date.CustomFormat = "dd-MMMM-yyyy";
        }

        private void cra_initiated_date_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape || e.KeyCode == Keys.Delete || e.KeyCode == Keys.Space || e.KeyCode == Keys.Back)
            {
                cra_initiated_date.CustomFormat = " ";
            }
        }

        private void cra_chaser_send_date_ValueChanged(object sender, EventArgs e)
        {
            cra_chaser_send_date.CustomFormat = "dd-MMMM-yyyy";
        }

        private void cra_chaser_send_date_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape || e.KeyCode == Keys.Delete || e.KeyCode == Keys.Space || e.KeyCode == Keys.Back)
            {
                cra_chaser_send_date.CustomFormat = " ";
            }
        }

        private void final_cra_received_date_ValueChanged(object sender, EventArgs e)
        {
            final_cra_received_date.CustomFormat = "dd-MMMM-yyyy";
        }

        private void final_cra_received_date_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape || e.KeyCode == Keys.Delete || e.KeyCode == Keys.Space || e.KeyCode == Keys.Back)
            {
                final_cra_received_date.CustomFormat = " ";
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
                    cmd.CommandText = "dbo.usp_prospectreview_cra_template_insert_dotnet";
                    cmd.Parameters.Add("@Message", SqlDbType.NVarChar, 1000);
                    cmd.Parameters["@Message"].Direction = ParameterDirection.Output;
                    cmd.Parameters.AddWithValue("@RequestID", requestid.Text);
                    cmd.Parameters.AddWithValue("@CRA_Required", cra_required.Text);
                    if (string.IsNullOrEmpty(comments.Text))
                    {
                        cmd.Parameters.AddWithValue("@Comments", DBNull.Value);
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@Comments", comments.Text);
                    }
                    cmd.Parameters.AddWithValue("@RequestorEmailAddress", requestoremailaddress.Text);
                    if (cra_initiated_date.Text.Trim() == string.Empty)
                    {
                        cmd.Parameters.AddWithValue("@CRA_Initiated_Date", DBNull.Value);
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@CRA_Initiated_Date", cra_initiated_date.Value.Date);
                    }
                    if (string.IsNullOrEmpty(initial_cra_rating.Text))
                    {
                        cmd.Parameters.AddWithValue("@Initial_CRA_Rating", DBNull.Value);
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@Initial_CRA_Rating", initial_cra_rating.Text);
                    }
                    if (string.IsNullOrEmpty(initial_cra_risk_category.Text))
                    {
                        cmd.Parameters.AddWithValue("@Initial_CRA_Risk_Category", DBNull.Value);
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@Initial_CRA_Risk_Category", initial_cra_risk_category.Text);
                    }

                    if (cra_chaser_send_date.Text.Trim() == string.Empty)
                    {
                        cmd.Parameters.AddWithValue("@CRA_Chaser_Send_Date", DBNull.Value);
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@CRA_Chaser_Send_Date", cra_chaser_send_date.Value.Date);
                    }
                    if (final_cra_received_date.Text.Trim() == string.Empty)
                    {
                        cmd.Parameters.AddWithValue("@Final_CRA_Received_Date", DBNull.Value);
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@Final_CRA_Received_Date", final_cra_received_date.Value.Date);
                    }
                    if (string.IsNullOrEmpty(final_cra_rating.Text))
                    {
                        cmd.Parameters.AddWithValue("@Final_CRA_Rating", DBNull.Value);
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@Final_CRA_Rating", final_cra_rating.Text);
                    }
                    if (string.IsNullOrEmpty(final_cra_risk_category.Text))
                    {
                        cmd.Parameters.AddWithValue("@Final_CRA_Risk_Category", DBNull.Value);
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@Final_CRA_Risk_Category", final_cra_risk_category.Text);
                    }
                    if (string.IsNullOrEmpty(comments_final.Text))
                    {
                        cmd.Parameters.AddWithValue("@Comments_Final", DBNull.Value);
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@Comments_Final", comments_final.Text);
                    }
                    if (string.IsNullOrEmpty(investigationnumber.Text))
                    {
                        cmd.Parameters.AddWithValue("@InvestigationNumber", DBNull.Value);
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@InvestigationNumber", investigationnumber.Text);
                    }
                    if (investigationplaceddate.Text.Trim() == string.Empty)
                    {
                        cmd.Parameters.AddWithValue("@InvestigationPlacedDate", DBNull.Value);
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@InvestigationPlacedDate", investigationplaceddate.Value.Date);
                    }
                    if (investigationreceiveddate.Text.Trim() == string.Empty)
                    {
                        cmd.Parameters.AddWithValue("@InvestigationReceivedDate", DBNull.Value);
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@InvestigationReceivedDate", investigationreceiveddate.Value.Date);
                    }
                    cmd.Parameters.AddWithValue("@LastUpdatedDateTime", DateTime.Now.ToLocalTime());
                    cmd.Parameters.AddWithValue("@LastUpdatedBy", Environment.UserName.ToString());
                    cmd.Parameters.AddWithValue("@MachineName", Environment.MachineName.ToString());



                    //if conditions
                    if (string.IsNullOrEmpty(requestoremailaddress.Text))
                    {
                        MessageBox.Show("Please update Requestor Email Address");
                    }
                    else if (string.IsNullOrEmpty(requestid.Text))
                    {
                        MessageBox.Show("Please update Request ID");
                    }
                    else if (string.IsNullOrEmpty(cra_required.Text))
                    {
                        MessageBox.Show("Please update CRA Required");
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
            else
            {
                requestid.Focus();
            }
        }

        private void reset_Click(object sender, EventArgs e)
        {
            reset_overall();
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
                    insert.Enabled = false;
                    update.Enabled = true;
                    DataGridViewRow row = this.dataGridView1.Rows[e.RowIndex];
                    id.Text = row.Cells["txtID"].Value.ToString();
                    requestid.Text = row.Cells["txtRequestID"].Value.ToString();
                    cra_required.Text = row.Cells["txtCRA_Required"].Value.ToString();
                    if (string.IsNullOrEmpty(row.Cells["txtComments"].Value.ToString()))
                    {
                        comments.Text = string.Empty;
                    }
                    else
                    {
                        comments.Text = row.Cells["txtComments"].Value.ToString();
                    }
                    if (string.IsNullOrEmpty(row.Cells["txtRequestorEmailAddress"].Value.ToString()))
                    {
                        requestoremailaddress.Text = string.Empty;
                    }
                    else
                    {
                        requestoremailaddress.Text = row.Cells["txtRequestorEmailAddress"].Value.ToString();
                    }
                    if (string.IsNullOrEmpty(row.Cells["txtCRA_Initiated_Date"].Value.ToString()))
                    {
                        cra_initiated_date.CustomFormat = " ";
                    }
                    else
                    {
                        cra_initiated_date.Text = row.Cells["txtCRA_Initiated_Date"].Value.ToString();
                        cra_initiated_date.CustomFormat = "dd-MMMM-yyyy";
                    }
                    //starttime.Text = row.Cells["txtStartTime"].Value.ToString();
                    //starttime.CustomFormat = "HH:mm:ss";
                    if (string.IsNullOrEmpty(row.Cells["txtInitial_CRA_Rating"].Value.ToString()))
                    {
                        initial_cra_rating.Text = string.Empty;
                    }
                    else
                    {
                        initial_cra_rating.Text = row.Cells["txtInitial_CRA_Rating"].Value.ToString();
                    }
                    if (string.IsNullOrEmpty(row.Cells["txtInitial_CRA_Risk_Category"].Value.ToString()))
                    {
                        initial_cra_risk_category.SelectedIndex = -1;
                    }
                    else
                    {
                        initial_cra_risk_category.Text = row.Cells["txtInitial_CRA_Risk_Category"].Value.ToString();
                    }
                    if (string.IsNullOrEmpty(row.Cells["txtCRA_Chaser_Send_Date"].Value.ToString()))
                    {
                        cra_chaser_send_date.CustomFormat = " ";
                    }
                    else
                    {
                        cra_chaser_send_date.Text = row.Cells["txtCRA_Chaser_Send_Date"].Value.ToString();
                        cra_chaser_send_date.CustomFormat = "dd-MMMM-yyyy";
                    }
                    if (string.IsNullOrEmpty(row.Cells["txtFinal_CRA_Received_Date"].Value.ToString()))
                    {
                        final_cra_received_date.CustomFormat = " ";
                    }
                    else
                    {
                        final_cra_received_date.Text = row.Cells["txtFinal_CRA_Received_Date"].Value.ToString();
                        final_cra_received_date.CustomFormat = "dd-MMMM-yyyy";
                    }
                    if (string.IsNullOrEmpty(row.Cells["txtFinal_CRA_Rating"].Value.ToString()))
                    {
                        final_cra_rating.Text = string.Empty;
                    }
                    else
                    {
                        final_cra_rating.Text = row.Cells["txtFinal_CRA_Rating"].Value.ToString();
                    }
                    if (string.IsNullOrEmpty(row.Cells["txtFinal_CRA_Rating"].Value.ToString()))
                    {
                        final_cra_risk_category.SelectedIndex = -1;
                    }
                    else
                    {
                        final_cra_risk_category.Text = row.Cells["txtFinal_CRA_Rating"].Value.ToString();
                    }
                    if (string.IsNullOrEmpty(row.Cells["txtComments_Final"].Value.ToString()))
                    {
                        comments_final.Text = string.Empty;
                    }
                    else
                    {
                        comments_final.Text = row.Cells["txtComments_Final"].Value.ToString();
                    }
                    if (string.IsNullOrEmpty(row.Cells["txtInvestigationNumber"].Value.ToString()))
                    {
                        investigationnumber.Text = string.Empty;
                    }
                    else
                    {
                        investigationnumber.Text = row.Cells["txtInvestigationNumber"].Value.ToString();
                    }
                    if (string.IsNullOrEmpty(row.Cells["txtInvestigationPlacedDate"].Value.ToString()))
                    {
                        investigationplaceddate.CustomFormat = " ";
                    }
                    else
                    {
                        investigationplaceddate.Text = row.Cells["txtInvestigationPlacedDate"].Value.ToString();
                        investigationplaceddate.CustomFormat = "dd-MMMM-yyyy";
                    }
                    if (string.IsNullOrEmpty(row.Cells["txtInvestigationReceivedDate"].Value.ToString()))
                    {
                        investigationreceiveddate.CustomFormat = " ";
                    }
                    else
                    {
                        investigationreceiveddate.Text = row.Cells["txtInvestigationReceivedDate"].Value.ToString();
                        investigationreceiveddate.CustomFormat = "dd-MMMM-yyyy";
                    }
                }
            }
            else
            {
                id.Focus();
            }
        }

        private void searchby_requestid_TextChanged(object sender, EventArgs e)
        {
            datagridview_display_overall();
        }

        private void update_Click(object sender, EventArgs e)
        {
            string messsage = "Do you want to update this record?";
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
                    cmd.CommandText = "dbo.usp_prospectreview_cra_template_update_dotnet";
                    cmd.Parameters.Add("@Message", SqlDbType.NVarChar, 1000);
                    cmd.Parameters["@Message"].Direction = ParameterDirection.Output;
                    cmd.Parameters.AddWithValue("@ID", id.Text);
                    cmd.Parameters.AddWithValue("@RequestID", requestid.Text);
                    cmd.Parameters.AddWithValue("@CRA_Required", cra_required.Text);
                    if (string.IsNullOrEmpty(comments.Text))
                    {
                        cmd.Parameters.AddWithValue("@Comments", DBNull.Value);
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@Comments", comments.Text);
                    }
                    cmd.Parameters.AddWithValue("@RequestorEmailAddress", requestoremailaddress.Text);
                    if (cra_initiated_date.Text.Trim() == string.Empty)
                    {
                        cmd.Parameters.AddWithValue("@CRA_Initiated_Date", DBNull.Value);
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@CRA_Initiated_Date", cra_initiated_date.Value.Date);
                    }
                    if (string.IsNullOrEmpty(initial_cra_rating.Text))
                    {
                        cmd.Parameters.AddWithValue("@Initial_CRA_Rating", DBNull.Value);
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@Initial_CRA_Rating", initial_cra_rating.Text);
                    }
                    if (string.IsNullOrEmpty(initial_cra_risk_category.Text))
                    {
                        cmd.Parameters.AddWithValue("@Initial_CRA_Risk_Category", DBNull.Value);
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@Initial_CRA_Risk_Category", initial_cra_risk_category.Text);
                    }

                    if (cra_chaser_send_date.Text.Trim() == string.Empty)
                    {
                        cmd.Parameters.AddWithValue("@CRA_Chaser_Send_Date", DBNull.Value);
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@CRA_Chaser_Send_Date", cra_chaser_send_date.Value.Date);
                    }
                    if (final_cra_received_date.Text.Trim() == string.Empty)
                    {
                        cmd.Parameters.AddWithValue("@Final_CRA_Received_Date", DBNull.Value);
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@Final_CRA_Received_Date", final_cra_received_date.Value.Date);
                    }
                    if (string.IsNullOrEmpty(final_cra_rating.Text))
                    {
                        cmd.Parameters.AddWithValue("@Final_CRA_Rating", DBNull.Value);
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@Final_CRA_Rating", final_cra_rating.Text);
                    }
                    if (string.IsNullOrEmpty(final_cra_risk_category.Text))
                    {
                        cmd.Parameters.AddWithValue("@Final_CRA_Risk_Category", DBNull.Value);
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@Final_CRA_Risk_Category", final_cra_risk_category.Text);
                    }
                    if (string.IsNullOrEmpty(comments_final.Text))
                    {
                        cmd.Parameters.AddWithValue("@Comments_Final", DBNull.Value);
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@Comments_Final", comments_final.Text);
                    }
                    if (string.IsNullOrEmpty(investigationnumber.Text))
                    {
                        cmd.Parameters.AddWithValue("@InvestigationNumber", DBNull.Value);
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@InvestigationNumber", investigationnumber.Text);
                    }
                    if (investigationplaceddate.Text.Trim() == string.Empty)
                    {
                        cmd.Parameters.AddWithValue("@InvestigationPlacedDate", DBNull.Value);
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@InvestigationPlacedDate", investigationplaceddate.Value.Date);
                    }
                    if (investigationreceiveddate.Text.Trim() == string.Empty)
                    {
                        cmd.Parameters.AddWithValue("@InvestigationReceivedDate", DBNull.Value);
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@InvestigationReceivedDate", investigationreceiveddate.Value.Date);
                    }
                    cmd.Parameters.AddWithValue("@LastUpdatedDateTime", DateTime.Now.ToLocalTime());
                    cmd.Parameters.AddWithValue("@LastUpdatedBy", Environment.UserName.ToString());
                    cmd.Parameters.AddWithValue("@MachineName", Environment.MachineName.ToString());



                    //if conditions
                    if (string.IsNullOrEmpty(requestoremailaddress.Text))
                    {
                        MessageBox.Show("Please update Requestor Email Address");
                    }
                    else if (string.IsNullOrEmpty(requestid.Text))
                    {
                        MessageBox.Show("Please update Request ID");
                    }
                    else if (string.IsNullOrEmpty(cra_required.Text))
                    {
                        MessageBox.Show("Please update CRA Required");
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
            else
            {
                requestid.Focus();
            }
        }

        private void rawdata_Click(object sender, EventArgs e)
        {
            try
            {
                System.Diagnostics.Process.Start("http://A20-CB-DBSE01P/Reports/report/DRD%20MI%20Mumbai/DRD%20Reports/rpt_ProspectReview_CRATemplate_RawData_DotNet");
            }
            catch (Exception ab)
            {
                MessageBox.Show("Unable to open link that was clicked. Following are the error generated details" + ab.ToString());
            }
        }

        private void cra_required_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cra_required.Text == "Yes")
            {
                //requestoremailaddress.Enabled = true;
                comments.Enabled = false;
            }
            else
            {
                //requestoremailaddress.Enabled = false;
                comments.Enabled = true;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Visible = false;
            Form1 obj_home = new Form1();
            obj_home.Show();
        }

        private void investigationplaceddate_ValueChanged(object sender, EventArgs e)
        {
            investigationplaceddate.CustomFormat = "dd-MMMM-yyyy";
        }

        private void investigationplaceddate_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape || e.KeyCode == Keys.Delete || e.KeyCode == Keys.Space || e.KeyCode == Keys.Back)
            {
                investigationplaceddate.CustomFormat = " ";
            }
        }

        private void investigationreceiveddate_ValueChanged(object sender, EventArgs e)
        {
            investigationreceiveddate.CustomFormat = "dd-MMMM-yyyy";
        }

        private void investigationreceiveddate_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape || e.KeyCode == Keys.Delete || e.KeyCode == Keys.Space || e.KeyCode == Keys.Back)
            {
                investigationreceiveddate.CustomFormat = " ";
            }
        }
    }
}
