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
    public partial class PassFort_KYC : Form
    {
        public string connectionstringtxt = "Data Source=A20-CB-DBSE01P;Initial Catalog=DRD;User ID=DRDUsers;Password=24252425";
        //public string connectionstringtxt = ConfigurationManager.ConnectionStrings["KYC_RDC_Workflow.Properties.Settings.DRDConnectionString"].ConnectionString;
        //string connectionstringtxt = System.Configuration.ConfigurationManager.ConnectionStrings["connection_string"].ConnectionString;
        SqlCommand cmd = new SqlCommand();
        SqlConnection conn = new SqlConnection();

        public PassFort_KYC()
        {
            InitializeComponent();
        }

        private void PassFort_KYC_Load(object sender, EventArgs e)
        {
            searchby_associatename_list();
            ubo_validated_by_list();
            processname_list();
            reset_overall();
            
        }

        public void reset_overall()
        {
            requestid.Enabled = false;
            requestid.Text = string.Empty;
            partyname.Text = string.Empty;
            total_volumes.Text = string.Empty;
            total_volumes.Text = "1";
            receiveddate.CustomFormat = " ";
            receivedtime.CustomFormat = " ";
            requestor_email_address.Text = string.Empty;
            status.SelectedIndex = -1;
            ubo_validated_by.SelectedIndex = -1;
            ubo_validated_date.CustomFormat = " ";
            ubo_validated_time.CustomFormat = " ";
            pf_risk_category.SelectedIndex = -1;
            public_private.SelectedIndex = -1;
            pf_provided_director.SelectedIndex = -1;
            pf_provided_ubo.SelectedIndex = -1;
            pf_provided_shareholders.SelectedIndex = -1;
            no_of_dno_ubo_sh_added.Text = string.Empty;
            ubo_identified.SelectedIndex = -1;
            ubo_search_results.SelectedIndex = -1;
            dnb_report_used.SelectedIndex = -1;
            duplicate_request_crb_gb.SelectedIndex = -1;
            smso_raised_date.CustomFormat = " ";
            smso_raised_time.CustomFormat = " ";
            smso_received_date.CustomFormat = " ";
            smso_received_time.CustomFormat = " ";
            query_raised_date.CustomFormat = " ";
            query_raised_time.CustomFormat = " ";
            query_received_date.CustomFormat = " ";
            query_received_time.CustomFormat = " ";
            comments.Text = string.Empty;
            insert.Enabled = true;
            update.Enabled = false;
            processname.SelectedIndex = -1;
            current_datetime.Text = DateTime.Now.ToLongDateString();
            current_datetime.Visible = false;
            completion_date.CustomFormat = " ";
            completion_time.CustomFormat = " ";
            datagridview_display_overall();
        }

        public void searchby_associatename_list()
        {
            if (conn.State == ConnectionState.Open)
            {
                conn.Close();
            }
            try
            {
                EmpDetails obj_empdetails = new EmpDetails();
                DataTable dtaa = new DataTable();
                obj_empdetails.empdetails_list_overall(dtaa);
                searchby_associatename.DataSource = dtaa;
                searchby_associatename.DisplayMember = "EmpName";
                conn.Close();
                searchby_associatename.SelectedIndex = -1;

            }
            catch (Exception ab)
            {
                MessageBox.Show("Error Generated Details : " + ab.ToString());
            }
        }

        public void processname_list()
        {
            if (conn.State == ConnectionState.Open)
            {
                conn.Close();
            }
            try
            {
                PassFort_ProcessName obj_processname = new PassFort_ProcessName();
                DataTable dtaa = new DataTable();
                obj_processname.processname_list(dtaa);
                processname.DataSource = dtaa;
                processname.DisplayMember = "ProcessName";
                conn.Close();
                processname.SelectedIndex = -1;

            }
            catch (Exception ab)
            {
                MessageBox.Show("Error Generated Details : " + ab.ToString());
            }
        }

        public void ubo_validated_by_list()
        {
            if (conn.State == ConnectionState.Open)
            {
                conn.Close();
            }
            try
            {
                EmpDetails obj_empdetails = new EmpDetails();
                DataTable dtaa = new DataTable();
                obj_empdetails.empdetails_list_overall_ubo(dtaa);
                ubo_validated_by.DataSource = dtaa;
                ubo_validated_by.DisplayMember = "EmpName";
                conn.Close();
                ubo_validated_by.SelectedIndex = -1;

            }
            catch (Exception ab)
            {
                MessageBox.Show("Error Generated Details : " + ab.ToString());
            }
        }

        private void receiveddate_ValueChanged(object sender, EventArgs e)
        {
            receiveddate.CustomFormat = "dd-MMMM-yyyy";
        }

        private void receiveddate_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape || e.KeyCode == Keys.Delete || e.KeyCode == Keys.Space || e.KeyCode == Keys.Back)
            {
                receiveddate.CustomFormat = " ";
            }
        }

        private void receivedtime_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape || e.KeyCode == Keys.Delete || e.KeyCode == Keys.Space || e.KeyCode == Keys.Back)
            {
                receivedtime.CustomFormat = " ";
            }
        }

        private void receivedtime_MouseDown(object sender, MouseEventArgs e)
        {
            receivedtime.CustomFormat = "HH:mm:ss";
            receivedtime.Text = DateTime.Now.ToLongTimeString();
        }

        private void ubo_validated_date_ValueChanged(object sender, EventArgs e)
        {
            ubo_validated_date.CustomFormat = "dd-MMMM-yyyy";
        }

        private void ubo_validated_date_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape || e.KeyCode == Keys.Delete || e.KeyCode == Keys.Space || e.KeyCode == Keys.Back)
            {
                ubo_validated_date.CustomFormat = " ";
            }
        }

        private void ubo_validated_time_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape || e.KeyCode == Keys.Delete || e.KeyCode == Keys.Space || e.KeyCode == Keys.Back)
            {
                ubo_validated_time.CustomFormat = " ";
            }
        }

        private void ubo_validated_time_MouseDown(object sender, MouseEventArgs e)
        {
            ubo_validated_time.CustomFormat = "HH:mm:ss";
            ubo_validated_time.Text = DateTime.Now.ToLongTimeString();
        }

        private void smso_raised_date_ValueChanged(object sender, EventArgs e)
        {
            smso_raised_date.CustomFormat = "dd-MMMM-yyyy";
        }

        private void smso_raised_date_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape || e.KeyCode == Keys.Delete || e.KeyCode == Keys.Space || e.KeyCode == Keys.Back)
            {
                smso_raised_date.CustomFormat = " ";
            }
        }

        private void smso_raised_time_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape || e.KeyCode == Keys.Delete || e.KeyCode == Keys.Space || e.KeyCode == Keys.Back)
            {
                smso_raised_time.CustomFormat = " ";
            }
        }

        private void smso_raised_time_MouseDown(object sender, MouseEventArgs e)
        {
            smso_raised_time.CustomFormat = "HH:mm:ss";
            smso_raised_time.Text = DateTime.Now.ToLongTimeString();
        }

        private void smso_received_date_ValueChanged(object sender, EventArgs e)
        {
            smso_received_date.CustomFormat = "dd-MMMM-yyyy";
        }

        private void smso_received_date_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape || e.KeyCode == Keys.Delete || e.KeyCode == Keys.Space || e.KeyCode == Keys.Back)
            {
                smso_received_date.CustomFormat = " ";
            }
        }

        private void smso_received_time_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape || e.KeyCode == Keys.Delete || e.KeyCode == Keys.Space || e.KeyCode == Keys.Back)
            {
                smso_received_time.CustomFormat = " ";
            }
        }

        private void smso_received_time_MouseDown(object sender, MouseEventArgs e)
        {
            smso_received_time.CustomFormat = "HH:mm:ss";
            smso_received_time.Text = DateTime.Now.ToLongTimeString();
        }

        private void query_raised_date_ValueChanged(object sender, EventArgs e)
        {
            query_raised_date.CustomFormat = "dd-MMMM-yyyy";
        }

        private void query_raised_date_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape || e.KeyCode == Keys.Delete || e.KeyCode == Keys.Space || e.KeyCode == Keys.Back)
            {
                query_raised_date.CustomFormat = " ";
            }
        }

        private void query_raised_time_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape || e.KeyCode == Keys.Delete || e.KeyCode == Keys.Space || e.KeyCode == Keys.Back)
            {
                query_raised_time.CustomFormat = " ";
            }
        }

        private void query_raised_time_MouseDown(object sender, MouseEventArgs e)
        {
            query_raised_time.CustomFormat = "HH:mm:ss";
            query_raised_time.Text = DateTime.Now.ToLongTimeString();
        }

        private void query_received_date_ValueChanged(object sender, EventArgs e)
        {
            query_received_date.CustomFormat = "dd-MMMM-yyyy";
        }

        private void query_received_date_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape || e.KeyCode == Keys.Delete || e.KeyCode == Keys.Space || e.KeyCode == Keys.Back)
            {
                query_received_date.CustomFormat = " ";
            }
        }

        private void query_received_time_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape || e.KeyCode == Keys.Delete || e.KeyCode == Keys.Space || e.KeyCode == Keys.Back)
            {
                query_received_time.CustomFormat = " ";
            }
        }

        private void query_received_time_MouseDown(object sender, MouseEventArgs e)
        {
            query_received_time.CustomFormat = "HH:mm:ss";
            query_received_time.Text = DateTime.Now.ToLongTimeString();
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
                cmd.CommandText = "dbo.usp_passfort_kyc_insert_daily_dotnet";
                cmd.Parameters.Add("@Message", SqlDbType.NVarChar, 1000);
                cmd.Parameters["@Message"].Direction = ParameterDirection.Output;
                cmd.Parameters.AddWithValue("@PartyName", partyname.Text);
                if (string.IsNullOrEmpty(total_volumes.Text))
                {
                    cmd.Parameters.AddWithValue("@Total_Volumes", 0);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@Total_Volumes", total_volumes.Text);
                }
                cmd.Parameters.AddWithValue("@Received_Date",receiveddate.Value.Date);
                cmd.Parameters.AddWithValue("@Received_Time",receivedtime.Value.ToLongTimeString());
                cmd.Parameters.AddWithValue("@Requestor_Email_Address",txt_Requestor_Email_Address.HeaderText);
                cmd.Parameters.AddWithValue("@Status",status.Text);
                cmd.Parameters.AddWithValue("@ProcessName",processname.Text);
                if (string.IsNullOrEmpty(ubo_validated_by.Text))
                {
                    cmd.Parameters.AddWithValue("@UBO_ValidatedBy", DBNull.Value);
                    cmd.Parameters.AddWithValue("@UBO_Validated_Date", DBNull.Value);
                    cmd.Parameters.AddWithValue("@UBO_Validated_Time", DBNull.Value);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@UBO_ValidatedBy", ubo_validated_by.Text);
                    cmd.Parameters.AddWithValue("@UBO_Validated_Date", ubo_validated_date.Value.Date);
                    cmd.Parameters.AddWithValue("@UBO_Validated_Time", ubo_validated_time.Value.ToLongTimeString());
                }
                cmd.Parameters.AddWithValue("@PF_Risk_Category",pf_risk_category.Text);
                cmd.Parameters.AddWithValue("@Public_Private",public_private.Text);
                if (string.IsNullOrEmpty(pf_provided_director.Text))
                {
                    cmd.Parameters.AddWithValue("@PF_Provided_Directors", DBNull.Value);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@PF_Provided_Directors", pf_provided_director.Text);
                }
                if (string.IsNullOrEmpty(pf_provided_ubo.Text))
                {
                    cmd.Parameters.AddWithValue("@PF_Provided_UBO", DBNull.Value);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@PF_Provided_UBO", pf_provided_ubo.Text);
                }
                if (string.IsNullOrEmpty(pf_provided_shareholders.Text))
                {
                    cmd.Parameters.AddWithValue("@PF_Provided_Shareholders", DBNull.Value);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@PF_Provided_Shareholders", pf_provided_shareholders.Text);
                }
                if (string.IsNullOrEmpty(no_of_dno_ubo_sh_added.Text))
                {
                    cmd.Parameters.AddWithValue("@No_Of_DNO_UBO_SH_Added", 0);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@No_Of_DNO_UBO_SH_Added", no_of_dno_ubo_sh_added.Text);
                }
                if (string.IsNullOrEmpty(ubo_identified.Text))
                {
                    cmd.Parameters.AddWithValue("@UBO_Identified", DBNull.Value);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@UBO_Identified", ubo_identified.Text);
                }
                if (string.IsNullOrEmpty(ubo_search_results.Text))
                {
                    cmd.Parameters.AddWithValue("@UBO_Search_Results", DBNull.Value);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@UBO_Search_Results", ubo_search_results.Text);
                }
                if (string.IsNullOrEmpty(dnb_report_used.Text))
                {
                    cmd.Parameters.AddWithValue("@DNB_Report_Used", DBNull.Value);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@DNB_Report_Used", dnb_report_used.Text);
                }
                if (string.IsNullOrEmpty(duplicate_request_crb_gb.Text))
                {
                    cmd.Parameters.AddWithValue("@Duplicate_Request_CRB_GB", DBNull.Value);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@Duplicate_Request_CRB_GB", duplicate_request_crb_gb.Text);
                }
                if (smso_raised_date.Text.Trim() == string.Empty)
                {
                    cmd.Parameters.AddWithValue("@SMSO_Raised_Date", DBNull.Value);
                    cmd.Parameters.AddWithValue("@SMSO_Raised_Time", DBNull.Value);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@SMSO_Raised_Date", smso_raised_date.Value.Date);
                    cmd.Parameters.AddWithValue("@SMSO_Raised_Time", smso_raised_time.Value.ToLongTimeString());
                }
                if (smso_received_date.Text.Trim() == string.Empty)
                {
                    cmd.Parameters.AddWithValue("@SMSO_Received_Date", DBNull.Value);
                    cmd.Parameters.AddWithValue("@SMSO_Received_Time", DBNull.Value);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@SMSO_Received_Date", smso_received_date.Value.Date);
                    cmd.Parameters.AddWithValue("@SMSO_Received_Time", smso_received_time.Value.ToLongTimeString());
                }
                if (query_raised_date.Text.Trim() == string.Empty)
                {
                    cmd.Parameters.AddWithValue("@Query_Raised_Date", DBNull.Value);
                    cmd.Parameters.AddWithValue("@Query_Raised_Time", DBNull.Value);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@Query_Raised_Date", query_raised_date.Value.Date);
                    cmd.Parameters.AddWithValue("@Query_Raised_Time", query_raised_time.Value.ToLongTimeString());
                }
                if (query_received_date.Text.Trim() == string.Empty)
                {
                    cmd.Parameters.AddWithValue("@Query_Received_Date", DBNull.Value);
                    cmd.Parameters.AddWithValue("@Query_Received_Time", DBNull.Value);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@Query_Received_Date", query_received_date.Value.Date);
                    cmd.Parameters.AddWithValue("@Query_Received_Time", query_received_time.Value.ToLongTimeString());
                }
                if (string.IsNullOrEmpty(comments.Text))
                {
                    cmd.Parameters.AddWithValue("@Comments", DBNull.Value);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@Comments", comments.Text);
                }
                cmd.Parameters.AddWithValue("@LastUpdatedBy",Environment.UserName.ToString());
                cmd.Parameters.AddWithValue("@MachineName",Environment.MachineName.ToString());
                if (completion_date.Text.Trim() == string.Empty)
                {
                    cmd.Parameters.AddWithValue("@Completion_Date", DBNull.Value);
                    cmd.Parameters.AddWithValue("@Completion_Time", DBNull.Value);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@Completion_Date", completion_date.Value.Date);
                    cmd.Parameters.AddWithValue("@Completion_Time", completion_time.Value.ToLongTimeString());
                }

                //if conditions
                if(receiveddate.Text.Trim() == string.Empty)
                {
                    MessageBox.Show("Please update Received Date");
                }
                else if (string.IsNullOrEmpty(processname.Text))
                {
                    MessageBox.Show("Please update Process Name");
                }
                else if (receivedtime.Text.Trim() == string.Empty)
                {
                    MessageBox.Show("Please update Received Time");
                }
                else if (string.IsNullOrEmpty(partyname.Text))
                {
                    MessageBox.Show("Please update Party Name");
                }
                else if (string.IsNullOrEmpty(requestor_email_address.Text))
                {
                    MessageBox.Show("Please update Requestor Email Address");
                }
                else if (string.IsNullOrEmpty(status.Text))
                {
                    MessageBox.Show("Please update Status");
                }
                else if (string.IsNullOrEmpty(pf_risk_category.Text))
                {
                    MessageBox.Show("Please update PF Risk Category");
                }
                else if (string.IsNullOrEmpty(public_private.Text))
                {
                    MessageBox.Show("Please update Public Private");
                }
                else if (receiveddate.Value.Date > current_datetime.Value.Date)
                {
                    MessageBox.Show("Received Date cannot be more than today's date");
                }
                else if (ubo_validated_date.Value.Date > current_datetime.Value.Date)
                {
                    MessageBox.Show("UBO Validated Date cannot be more than today's date");
                }
                else if (smso_raised_date.Value.Date > current_datetime.Value.Date)
                {
                    MessageBox.Show("SMSO Raised Date cannot be more than today's date");
                }
                else if (smso_received_date.Value.Date > current_datetime.Value.Date)
                {
                    MessageBox.Show("SMSO Received date cannot be more than today's date");
                }
                else if (query_raised_date.Value.Date > current_datetime.Value.Date)
                {
                    MessageBox.Show("Query Raised Date cannot be more than today's date");
                }
                else if (query_received_date.Value.Date > current_datetime.Value.Date)
                {
                    MessageBox.Show("Query Received Date cannot be more than today's date");
                }
                else if (receiveddate.Value.Date > ubo_validated_date.Value.Date)
                {
                    MessageBox.Show("Received Date cannot be more than UBO Validated date");
                }
                else if (receiveddate.Value.Date > smso_raised_date.Value.Date)
                {
                    MessageBox.Show("Received date cannot be more than SMSO Raised date");
                }
                else if (receiveddate.Value.Date > smso_received_date.Value.Date)
                {
                    MessageBox.Show("Received Date cannot be more than SMSO Received Date");
                }
                else if (receiveddate.Value.Date > query_raised_date.Value.Date)
                {
                    MessageBox.Show("Received Date cannot be more than Query Raised Date");
                }
                else if (receiveddate.Value.Date > query_received_date.Value.Date)
                {
                    MessageBox.Show("Received Date cannot be more than Query Received Date");
                }
                else if (receiveddate.Value.Date > completion_date.Value.Date)
                {
                    MessageBox.Show("Received date cannot be more then completion date");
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
                cmd.CommandText = "dbo.usp_passfort_kyc_update_daily_dotnet";
                cmd.Parameters.Add("@Message", SqlDbType.NVarChar, 1000);
                cmd.Parameters["@Message"].Direction = ParameterDirection.Output;
                cmd.Parameters.AddWithValue("@RequestID",requestid.Text);
                cmd.Parameters.AddWithValue("@PartyName", partyname.Text);
                cmd.Parameters.AddWithValue("@ProcessName", processname.Text);
                if (string.IsNullOrEmpty(total_volumes.Text))
                {
                    cmd.Parameters.AddWithValue("@Total_Volumes", 0);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@Total_Volumes", total_volumes.Text);
                }
                cmd.Parameters.AddWithValue("@Received_Date", receiveddate.Value.Date);
                cmd.Parameters.AddWithValue("@Received_Time", receivedtime.Value.ToLongTimeString());
                cmd.Parameters.AddWithValue("@Requestor_Email_Address", txt_Requestor_Email_Address.HeaderText);
                cmd.Parameters.AddWithValue("@Status", status.Text);
                if (string.IsNullOrEmpty(ubo_validated_by.Text))
                {
                    cmd.Parameters.AddWithValue("@UBO_ValidatedBy", DBNull.Value);
                    cmd.Parameters.AddWithValue("@UBO_Validated_Date", DBNull.Value);
                    cmd.Parameters.AddWithValue("@UBO_Validated_Time", DBNull.Value);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@UBO_ValidatedBy", ubo_validated_by.Text);
                    cmd.Parameters.AddWithValue("@UBO_Validated_Date", ubo_validated_date.Value.Date);
                    cmd.Parameters.AddWithValue("@UBO_Validated_Time", ubo_validated_time.Value.ToLongTimeString());
                }
                cmd.Parameters.AddWithValue("@PF_Risk_Category", pf_risk_category.Text);
                cmd.Parameters.AddWithValue("@Public_Private", public_private.Text);
                if (string.IsNullOrEmpty(pf_provided_director.Text))
                {
                    cmd.Parameters.AddWithValue("@PF_Provided_Directors", DBNull.Value);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@PF_Provided_Directors", pf_provided_director.Text);
                }
                if (string.IsNullOrEmpty(pf_provided_ubo.Text))
                {
                    cmd.Parameters.AddWithValue("@PF_Provided_UBO", DBNull.Value);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@PF_Provided_UBO", pf_provided_ubo.Text);
                }
                if (string.IsNullOrEmpty(pf_provided_shareholders.Text))
                {
                    cmd.Parameters.AddWithValue("@PF_Provided_Shareholders", DBNull.Value);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@PF_Provided_Shareholders", pf_provided_shareholders.Text);
                }
                if (string.IsNullOrEmpty(no_of_dno_ubo_sh_added.Text))
                {
                    cmd.Parameters.AddWithValue("@No_Of_DNO_UBO_SH_Added", 0);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@No_Of_DNO_UBO_SH_Added", no_of_dno_ubo_sh_added.Text);
                }
                if (string.IsNullOrEmpty(ubo_identified.Text))
                {
                    cmd.Parameters.AddWithValue("@UBO_Identified", DBNull.Value);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@UBO_Identified", ubo_identified.Text);
                }
                if (string.IsNullOrEmpty(ubo_search_results.Text))
                {
                    cmd.Parameters.AddWithValue("@UBO_Search_Results", DBNull.Value);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@UBO_Search_Results", ubo_search_results.Text);
                }
                if (string.IsNullOrEmpty(dnb_report_used.Text))
                {
                    cmd.Parameters.AddWithValue("@DNB_Report_Used", DBNull.Value);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@DNB_Report_Used", dnb_report_used.Text);
                }
                if (string.IsNullOrEmpty(duplicate_request_crb_gb.Text))
                {
                    cmd.Parameters.AddWithValue("@Duplicate_Request_CRB_GB", DBNull.Value);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@Duplicate_Request_CRB_GB", duplicate_request_crb_gb.Text);
                }
                if (smso_raised_date.Text.Trim() == string.Empty)
                {
                    cmd.Parameters.AddWithValue("@SMSO_Raised_Date", DBNull.Value);
                    cmd.Parameters.AddWithValue("@SMSO_Raised_Time", DBNull.Value);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@SMSO_Raised_Date", smso_raised_date.Value.Date);
                    cmd.Parameters.AddWithValue("@SMSO_Raised_Time", smso_raised_time.Value.ToLongTimeString());
                }
                if (smso_received_date.Text.Trim() == string.Empty)
                {
                    cmd.Parameters.AddWithValue("@SMSO_Received_Date", DBNull.Value);
                    cmd.Parameters.AddWithValue("@SMSO_Received_Time", DBNull.Value);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@SMSO_Received_Date", smso_received_date.Value.Date);
                    cmd.Parameters.AddWithValue("@SMSO_Received_Time", smso_received_time.Value.ToLongTimeString());
                }
                if (query_raised_date.Text.Trim() == string.Empty)
                {
                    cmd.Parameters.AddWithValue("@Query_Raised_Date", DBNull.Value);
                    cmd.Parameters.AddWithValue("@Query_Raised_Time", DBNull.Value);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@Query_Raised_Date", query_raised_date.Value.Date);
                    cmd.Parameters.AddWithValue("@Query_Raised_Time", query_raised_time.Value.ToLongTimeString());
                }
                if (query_received_date.Text.Trim() == string.Empty)
                {
                    cmd.Parameters.AddWithValue("@Query_Received_Date", DBNull.Value);
                    cmd.Parameters.AddWithValue("@Query_Received_Time", DBNull.Value);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@Query_Received_Date", query_received_date.Value.Date);
                    cmd.Parameters.AddWithValue("@Query_Received_Time", query_received_time.Value.ToLongTimeString());
                }
                if (string.IsNullOrEmpty(comments.Text))
                {
                    cmd.Parameters.AddWithValue("@Comments", DBNull.Value);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@Comments", comments.Text);
                }
                cmd.Parameters.AddWithValue("@LastUpdatedBy", Environment.UserName.ToString());
                cmd.Parameters.AddWithValue("@MachineName", Environment.MachineName.ToString());
                if (completion_date.Text.Trim() == string.Empty)
                {
                    cmd.Parameters.AddWithValue("@Completion_Date", DBNull.Value);
                    cmd.Parameters.AddWithValue("@Completion_Time", DBNull.Value);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@Completion_Date", completion_date.Value.Date);
                    cmd.Parameters.AddWithValue("@Completion_Time", completion_time.Value.ToLongTimeString());
                }


                //if conditions
                if (receiveddate.Text.Trim() == string.Empty)
                {
                    MessageBox.Show("Please update Received Date");
                }
                else if (string.IsNullOrEmpty(processname.Text))
                {
                    MessageBox.Show("Please update Process Name");
                }
                else if (receivedtime.Text.Trim() == string.Empty)
                {
                    MessageBox.Show("Please update Received Time");
                }
                else if (string.IsNullOrEmpty(partyname.Text))
                {
                    MessageBox.Show("Please update Party Name");
                }
                else if (string.IsNullOrEmpty(requestor_email_address.Text))
                {
                    MessageBox.Show("Please update Requestor Email Address");
                }
                else if (string.IsNullOrEmpty(status.Text))
                {
                    MessageBox.Show("Please update Status");
                }
                else if (string.IsNullOrEmpty(pf_risk_category.Text))
                {
                    MessageBox.Show("Please update PF Risk Category");
                }
                else if (string.IsNullOrEmpty(public_private.Text))
                {
                    MessageBox.Show("Please update Public Private");
                }
                else if (receiveddate.Value.Date > current_datetime.Value.Date)
                {
                    MessageBox.Show("Received Date cannot be more than today's date");
                }
                else if (ubo_validated_date.Value.Date > current_datetime.Value.Date)
                {
                    MessageBox.Show("UBO Validated Date cannot be more than today's date");
                }
                else if (smso_raised_date.Value.Date > current_datetime.Value.Date)
                {
                    MessageBox.Show("SMSO Raised Date cannot be more than today's date");
                }
                else if (smso_received_date.Value.Date > current_datetime.Value.Date)
                {
                    MessageBox.Show("SMSO Received date cannot be more than today's date");
                }
                else if (query_raised_date.Value.Date > current_datetime.Value.Date)
                {
                    MessageBox.Show("Query Raised Date cannot be more than today's date");
                }
                else if (query_received_date.Value.Date > current_datetime.Value.Date)
                {
                    MessageBox.Show("Query Received Date cannot be more than today's date");
                }
                else if (receiveddate.Value.Date > ubo_validated_date.Value.Date)
                {
                    MessageBox.Show("Received Date cannot be more than UBO Validated date");
                }
                else if (receiveddate.Value.Date > smso_raised_date.Value.Date)
                {
                    MessageBox.Show("Received date cannot be more than SMSO Raised date");
                }
                else if (receiveddate.Value.Date > smso_received_date.Value.Date)
                {
                    MessageBox.Show("Received Date cannot be more than SMSO Received Date");
                }
                else if (receiveddate.Value.Date > query_raised_date.Value.Date)
                {
                    MessageBox.Show("Received Date cannot be more than Query Raised Date");
                }
                else if (receiveddate.Value.Date > query_received_date.Value.Date)
                {
                    MessageBox.Show("Received Date cannot be more than Query Received Date");
                }
                else if (receiveddate.Value.Date > completion_date.Value.Date)
                {
                    MessageBox.Show("Received date cannot be more then completion date");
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

                if (string.IsNullOrEmpty(searchby_partyname.Text) && string.IsNullOrEmpty(searchby_associatename.Text) )
                {
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = "select top 100 RequestID,PartyName,Total_Volumes,Received_Date,Received_Time,Requestor_Email_Address,Status,UBO_ValidatedBy,UBO_Validated_Date,UBO_Validated_Time,PF_Risk_Category,Public_Private,PF_Provided_Directors,PF_Provided_UBO,PF_Provided_Shareholders,No_Of_DNO_UBO_SH_Added,UBO_Identified,UBO_Search_Results,DNB_Report_Used,Duplicate_Request_CRB_GB,SMSO_Raised_Date,SMSO_Raised_Time,SMSO_Received_Date,SMSO_Received_Time,Query_Raised_Date,Query_Raised_Time,Query_Received_Date,Query_Received_Time,Comments,b.EmpName,a.LastUpdatedDateTime,Completion_Date,Completion_Time,ProcessName from dbo.tbl_passfort_kyc_daily_dotnet a with(nolock)  inner join dbo.tbl_emp_details b with(nolock) on a.lastupdatedby = substring(b.intid,5,len(b.intid)) where a.IsDeleted = 0 and a.lastupdatedby = @lastupdatedby";
                    cmd.Parameters.AddWithValue("@lastupdatedby", Environment.UserName.ToString());
                }
                else
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.CommandText = "dbo.usp_passfort_kyc_datagridview_search_dotnet";
                    if (string.IsNullOrEmpty(searchby_partyname.Text))
                    {
                        cmd.Parameters.AddWithValue("@partyname", DBNull.Value);
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@partyname", searchby_partyname.Text);
                    }
                    if (string.IsNullOrEmpty(searchby_associatename.Text))
                    {
                        cmd.Parameters.AddWithValue("@associatename", DBNull.Value);
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@associatename", searchby_associatename.Text);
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

        private void searchby_partyname_TextChanged(object sender, EventArgs e)
        {
            datagridview_display_overall();
        }

        private void searchby_associatename_SelectedIndexChanged(object sender, EventArgs e)
        {
            datagridview_display_overall();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Visible = false;
            Form1 obj_home = new Form1();
            obj_home.Show();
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
                    requestid.Text = row.Cells["txt_RequestID"].Value.ToString();
                    partyname.Text = row.Cells["txt_PartyName"].Value.ToString();
                    if (string.IsNullOrEmpty(row.Cells["txt_Total_Volumes"].Value.ToString()))
                    {
                        total_volumes.Text = string.Empty;
                    }
                    else
                    {
                        total_volumes.Text = row.Cells["txt_Total_Volumes"].Value.ToString();
                    }
                    if (string.IsNullOrEmpty(row.Cells["txt_ProcessName"].Value.ToString()))
                    {
                        processname.SelectedIndex = -1;
                    }
                    else
                    {
                        processname.Text = row.Cells["txt_ProcessName"].Value.ToString();
                    }
                    receiveddate.Text = row.Cells["txt_Received_Date"].Value.ToString();
                    receiveddate.CustomFormat = "dd-MMMM-yyyy";
                    receivedtime.Text = row.Cells["txt_Received_Time"].Value.ToString();
                    receivedtime.CustomFormat = "HH:mm:ss";
                    requestor_email_address.Text = row.Cells["txt_Requestor_Email_Address"].Value.ToString();
                    status.Text = row.Cells["txt_Status"].Value.ToString();
                    if (string.IsNullOrEmpty(row.Cells["txt_UBO_ValidatedBy"].Value.ToString()))
                    {
                        ubo_validated_by.SelectedIndex = -1;
                        ubo_validated_date.CustomFormat = " ";
                        ubo_validated_time.CustomFormat = " ";
                    }
                    else
                    {
                        ubo_validated_by.Text = row.Cells["txt_UBO_ValidatedBy"].Value.ToString();
                        ubo_validated_date.Text = row.Cells["txt_UBO_Validated_Date"].Value.ToString();
                        ubo_validated_date.CustomFormat = "dd-MMMM-yyyy";
                        ubo_validated_time.Text = row.Cells["txt_UBO_Validated_Time"].Value.ToString();
                        ubo_validated_time.CustomFormat = "HH:mm:ss";
                    }
                    if (string.IsNullOrEmpty(row.Cells["txt_PF_Risk_Category"].Value.ToString()))
                    {
                        pf_risk_category.SelectedIndex = -1;
                    }
                    else
                    {
                        pf_risk_category.Text = row.Cells["txt_PF_Risk_Category"].Value.ToString();
                    }
                    if (string.IsNullOrEmpty(row.Cells["txt_Public_Private"].Value.ToString()))
                    {
                        public_private.SelectedIndex = -1;
                    }
                    else
                    {
                        public_private.Text = row.Cells["txt_Public_Private"].Value.ToString();
                    }
                    if (string.IsNullOrEmpty(row.Cells["txt_PF_Provided_Directors"].Value.ToString()))
                    {
                        pf_provided_director.SelectedIndex = -1;
                    }
                    else
                    {
                        pf_provided_director.Text = row.Cells["txt_PF_Provided_Directors"].Value.ToString();
                    }
                    if (string.IsNullOrEmpty(row.Cells["txt_PF_Provided_UBO"].Value.ToString()))
                    {
                        pf_provided_ubo.SelectedIndex = -1;
                    }
                    else
                    {
                        pf_provided_ubo.Text = row.Cells["txt_PF_Provided_UBO"].Value.ToString();
                    }
                    if (string.IsNullOrEmpty(row.Cells["txt_PF_Provided_Shareholders"].Value.ToString()))
                    {
                        pf_provided_shareholders.SelectedIndex = -1;
                    }
                    else
                    {
                        pf_provided_shareholders.Text = row.Cells["txt_PF_Provided_Shareholders"].Value.ToString();
                    }
                    if (string.IsNullOrEmpty(row.Cells["txt_No_Of_DNO_UBO_SH_Added"].Value.ToString()))
                    {
                        no_of_dno_ubo_sh_added.Text = string.Empty;
                    }
                    else
                    {
                        no_of_dno_ubo_sh_added.Text = row.Cells["txt_No_Of_DNO_UBO_SH_Added"].Value.ToString();
                    }
                    if (string.IsNullOrEmpty(row.Cells["txt_UBO_Identified"].Value.ToString()))
                    {
                        ubo_identified.SelectedIndex = -1;
                    }
                    else
                    {
                        ubo_identified.Text = row.Cells["txt_UBO_Identified"].Value.ToString();
                    }
                    if (string.IsNullOrEmpty(row.Cells["txt_UBO_Search_Results"].Value.ToString()))
                    {
                        ubo_search_results.SelectedIndex = -1;
                    }
                    else
                    {
                        ubo_search_results.Text = row.Cells["txt_UBO_Search_Results"].Value.ToString();
                    }
                    if (string.IsNullOrEmpty(row.Cells["txt_DNB_Report_Used"].Value.ToString()))
                    {
                        dnb_report_used.SelectedIndex = -1;
                    }
                    else
                    {
                        dnb_report_used.Text = row.Cells["txt_DNB_Report_Used"].Value.ToString();
                    }
                    if (string.IsNullOrEmpty(row.Cells["txt_Duplicate_Request_CRB_GB"].Value.ToString()))
                    {
                        duplicate_request_crb_gb.SelectedIndex = -1;
                    }
                    else
                    {
                        duplicate_request_crb_gb.Text = row.Cells["txt_Duplicate_Request_CRB_GB"].Value.ToString();
                    }
                    if (string.IsNullOrEmpty(row.Cells["txt_SMSO_Raised_Date"].Value.ToString()))
                    {
                        smso_raised_date.CustomFormat = " ";
                        smso_raised_time.CustomFormat = " ";
                    }
                    else
                    {
                        smso_raised_date.Text = row.Cells["txt_SMSO_Raised_Date"].Value.ToString();
                        smso_raised_date.CustomFormat = "dd-MMMM-yyyy";
                        smso_raised_time.Text = row.Cells["txt_SMSO_Raised_Time"].Value.ToString();
                        smso_raised_time.CustomFormat = "HH:mm:ss";
                    }
                    if (string.IsNullOrEmpty(row.Cells["txt_SMSO_Received_Date"].Value.ToString()))
                    {
                        smso_received_date.CustomFormat = " ";
                        smso_received_time.CustomFormat = " ";
                    }
                    else
                    {
                        smso_received_date.Text = row.Cells["txt_SMSO_Received_Date"].Value.ToString();
                        smso_received_date.CustomFormat = "dd-MMMM-yyyy";
                        smso_received_time.Text = row.Cells["txt_SMSO_Received_Time"].Value.ToString();
                        smso_received_time.CustomFormat = "HH:mm:ss";
                    }
                    if (string.IsNullOrEmpty(row.Cells["txt_Query_Raised_Date"].Value.ToString()))
                    {
                        query_raised_date.CustomFormat = " ";
                        query_raised_time.CustomFormat = " ";
                    }
                    else
                    {
                        query_raised_date.Text = row.Cells["txt_Query_Raised_Date"].Value.ToString();
                        query_raised_date.CustomFormat = "dd-MMMM-yyyy";
                        query_raised_time.Text = row.Cells["txt_Query_Raised_Time"].Value.ToString();
                        query_raised_time.CustomFormat = "HH:mm:ss";
                    }
                    if (string.IsNullOrEmpty(row.Cells["txt_Query_Received_Date"].Value.ToString()))
                    {
                        query_received_date.CustomFormat = " ";
                        query_received_time.CustomFormat = " ";
                    }
                    else
                    {
                        query_received_date.Text = row.Cells["txt_Query_Received_Date"].Value.ToString();
                        query_received_date.CustomFormat = "dd-MMMM-yyyy";
                        query_received_time.Text = row.Cells["txt_Query_Received_Time"].Value.ToString();
                        query_received_time.CustomFormat = "HH:mm:ss";
                    }
                    if (string.IsNullOrEmpty(row.Cells["txt_Completion_Date"].Value.ToString()))
                    {
                        completion_date.CustomFormat = " ";
                        completion_time.CustomFormat = " ";
                    }
                    else
                    {
                        completion_date.Text = row.Cells["txt_Completion_Date"].Value.ToString();
                        completion_date.CustomFormat = "dd-MMMM-yyyy";
                        completion_time.Text = row.Cells["txt_Completion_Time"].Value.ToString();
                        completion_time.CustomFormat = "HH:mm:ss";
                    }
                    if (string.IsNullOrEmpty(row.Cells["txt_Comments"].Value.ToString()))
                    {
                        comments.Text = string.Empty;
                    }
                    else
                    {
                        comments.Text = row.Cells["txt_Comments"].Value.ToString();
                    }
                }
              insert.Enabled = false;
              update.Enabled = true;
            }
            
            else
            {
                requestid.Focus();
                insert.Enabled = true;
                update.Enabled = false;
            }
        }

        private void completion_date_ValueChanged(object sender, EventArgs e)
        {
            completion_date.CustomFormat = "dd-MMMM-yyyy";
        }

        private void completion_date_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape || e.KeyCode == Keys.Delete || e.KeyCode == Keys.Space || e.KeyCode == Keys.Back)
            {
                completion_date.CustomFormat = " ";
            }
        }

        private void completion_time_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape || e.KeyCode == Keys.Delete || e.KeyCode == Keys.Space || e.KeyCode == Keys.Back)
            {
                completion_time.CustomFormat = " ";
            }
        }

        private void completion_time_MouseDown(object sender, MouseEventArgs e)
        {
            completion_time.CustomFormat = "HH:mm:ss";
            completion_time.Text = DateTime.Now.ToLongTimeString();
        }

        private void ubo_validated_by_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape || e.KeyCode == Keys.Delete || e.KeyCode == Keys.Space || e.KeyCode == Keys.Back)
            {
                ubo_validated_by.SelectedIndex = -1;
            }
        }

        private void pf_risk_category_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape || e.KeyCode == Keys.Delete || e.KeyCode == Keys.Space || e.KeyCode == Keys.Back)
            {
                pf_risk_category.SelectedIndex = -1;
            }
        }

        private void public_private_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape || e.KeyCode == Keys.Delete || e.KeyCode == Keys.Space || e.KeyCode == Keys.Back)
            {
                public_private.SelectedIndex = -1;
            }
        }

        private void pf_provided_director_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape || e.KeyCode == Keys.Delete || e.KeyCode == Keys.Space || e.KeyCode == Keys.Back)
            {
                pf_provided_director.SelectedIndex = -1;
            }
        }

        private void pf_provided_ubo_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape || e.KeyCode == Keys.Delete || e.KeyCode == Keys.Space || e.KeyCode == Keys.Back)
            {
                pf_provided_ubo.SelectedIndex = -1;
            }
        }

        private void pf_provided_shareholders_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape || e.KeyCode == Keys.Delete || e.KeyCode == Keys.Space || e.KeyCode == Keys.Back)
            {
                pf_provided_shareholders.SelectedIndex = -1;
            }
        }

        private void ubo_identified_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape || e.KeyCode == Keys.Delete || e.KeyCode == Keys.Space || e.KeyCode == Keys.Back)
            {
                ubo_identified.SelectedIndex = -1;
            }
        }

        private void ubo_search_results_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape || e.KeyCode == Keys.Delete || e.KeyCode == Keys.Space || e.KeyCode == Keys.Back)
            {
                ubo_search_results.SelectedIndex = -1;
            }
        }

        private void dnb_report_used_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape || e.KeyCode == Keys.Delete || e.KeyCode == Keys.Space || e.KeyCode == Keys.Back)
            {
                dnb_report_used.SelectedIndex = -1;
            }
        }

        private void duplicate_request_crb_gb_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape || e.KeyCode == Keys.Delete || e.KeyCode == Keys.Space || e.KeyCode == Keys.Back)
            {
                duplicate_request_crb_gb.SelectedIndex = -1;
            }
        }

        private void status_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape || e.KeyCode == Keys.Delete || e.KeyCode == Keys.Space || e.KeyCode == Keys.Back)
            {
                status.SelectedIndex = -1;
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                System.Diagnostics.Process.Start("https://app.powerbi.com/groups/81c3ab7d-0a2a-46f2-b54f-38eb239011a1/reports/930a495d-9c0b-4039-a7b8-b0a12fe94dc8/ReportSection31a41de679b2bcefa277?experience=power-bi");
            }
            catch (Exception ab)
            {
                MessageBox.Show("Unable to open link that was clicked. Following are the error generated details" + ab.ToString());
            }
        }

        private void dataGridView1_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            foreach (DataGridViewRow myrow in dataGridView1.Rows)
            {
                if (myrow.Cells["txt_Status"].Value.ToString() == "Completed")
                {
                    myrow.DefaultCellStyle.BackColor = Color.Green;
                    myrow.DefaultCellStyle.ForeColor = Color.Black;
                }
                else if (myrow.Cells["txt_Status"].Value.ToString() != "Completed")
                {
                    myrow.DefaultCellStyle.BackColor = Color.Orange;
                    myrow.DefaultCellStyle.ForeColor = Color.Black;
                }
            }
        }
        
        
    }
}
