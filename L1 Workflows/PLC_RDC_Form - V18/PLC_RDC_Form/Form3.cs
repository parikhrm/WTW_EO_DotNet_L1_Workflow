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
    public partial class Form3 : Form
    {
        public string connectionstringtxt = "Data Source=A20-CB-DBSE01P;Initial Catalog=DRD;User ID=DRDUsers;Password=24252425";
        SqlConnection conn = new SqlConnection();
        SqlCommand cmd = new SqlCommand();

        public Form3()
        {
            InitializeComponent();
        }

        private void Form3_Load(object sender, EventArgs e)
        {
            workflowtype_list();
            matchcriteria_list();
            riskcategory_list();
            evencodes_list();
            requestorbusinessunit_list_principle();
            
            reset_overall();
        }

        public void datagridview_principle_overall()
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
                cmd.CommandText = "select ID,WorkflowType,RequestID,PrincipleName,MatchCriteria,RiskCategory,EventCodes,PreviousApprovalDate,ForceClosureDate,Chaser1,Chaser2,Chaser3,Comments,RiskID,PreviousRequestID,CurrentRequestorBusinessUnit,QuerySentDate from dbo.tbl_plc_v2_bu_principle_dotnet with(nolock) where 1=1 and IsDeleted = 0 and lastupdatedby = @lastupdatedbyparam order by requestid asc";
                cmd.Parameters.AddWithValue("@lastupdatedbyparam", Environment.UserName.ToString());
                cmd.ExecuteNonQuery();
                sda.SelectCommand = cmd;
                sda.Fill(dt);
                datagridview_principle.DataSource = dt;
                conn.Close();

            }
            catch (Exception ab)
            {
                MessageBox.Show("Error Generated Details: " + ab.ToString());
            }
        }

        public void datagridview_principle_filter()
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
                cmd.CommandText = "select ID,WorkflowType,RequestID,PrincipleName,MatchCriteria,RiskCategory,EventCodes,PreviousApprovalDate,ForceClosureDate,Chaser1,Chaser2,Chaser3,Comments,RiskID,PreviousRequestID,CurrentRequestorBusinessUnit,QuerySentDate from dbo.tbl_plc_v2_bu_principle_dotnet with(nolock) where 1=1 and IsDeleted = 0 and convert(bigint,requestid) like @requestid order by requestid asc";
                cmd.Parameters.AddWithValue("@requestid", "%" + searchby_requestid_principle.Text + "%");
                cmd.ExecuteNonQuery();
                sda.SelectCommand = cmd;
                sda.Fill(dt);
                datagridview_principle.DataSource = dt;
                conn.Close();

            }
            catch (Exception ab)
            {
                MessageBox.Show("Error Generated Details: " + ab.ToString());
            }
        }

        public void requestorbusinessunit_list_principle()
        {
            if (conn.State == ConnectionState.Open)
            {
                conn.Close();
            }

            try
            {
                RequestorBusinessUnit obj_bu = new RequestorBusinessUnit();
                DataTable dtaa = new DataTable();
                obj_bu.requestorbusinessunit_list_principle(dtaa);
                currentrequestorbusinessunit.DataSource = dtaa;
                currentrequestorbusinessunit.DisplayMember = "Business_Unit";
                conn.Close();
                currentrequestorbusinessunit.SelectedIndex = -1;
            }
            catch (Exception ab)
            {
                MessageBox.Show("Error Generated Details: " + ab.ToString());
            }
        }

        public void evencodes_list()
        {
            if (conn.State == ConnectionState.Open)
            {
                conn.Close();
            }

            try
            {
                EventCodes obj_evencode = new EventCodes();
                DataTable dtaa = new DataTable();
                obj_evencode.evencodes_list(dtaa);
                eventcodes.DataSource = dtaa;
                eventcodes.DisplayMember = "EventCodeDescription";
                conn.Close();
                eventcodes.SelectedIndex = -1;
            }
            catch (Exception ab)
            {
                MessageBox.Show("Error Generated Details: " + ab.ToString());
            }
        }

        public void riskcategory_list()
        {
            if (conn.State == ConnectionState.Open)
            {
                conn.Close();
            }

            try
            {
                RiskCategory obj_riskcategory = new RiskCategory();
                DataTable dtaa = new DataTable();
                obj_riskcategory.riskcategory_list(dtaa);
                riskcategory.DataSource = dtaa;
                riskcategory.DisplayMember = "RiskCategory";
                conn.Close();
                riskcategory.SelectedIndex = -1;
            }
            catch (Exception ab)
            {
                MessageBox.Show("Error Generated Details: " + ab.ToString());
            }
        }

        public void workflowtype_list()
        {
            if (conn.State == ConnectionState.Open)
            {
                conn.Close();
            }

            try
            {
                WorkflowType obj_workflowtype = new WorkflowType();
                DataTable dtaa1 = new DataTable();
                obj_workflowtype.workflowtype_list_principle(dtaa1);
                workflowtype_principle.DataSource = dtaa1;
                workflowtype_principle.DisplayMember = "Source";
                conn.Close();
                workflowtype_principle.SelectedIndex = -1;
            }
            catch (Exception ab)
            {
                MessageBox.Show("Error Generated Details: " + ab.ToString());
            }
        }

        public void matchcriteria_list()
        {
            if (conn.State == ConnectionState.Open)
            {
                conn.Close();
            }

            try
            {
                MatchCriteria obj_matchcriteria = new MatchCriteria();
                DataTable dtaa = new DataTable();
                obj_matchcriteria.matchcriteria_list(dtaa);
                matchcriteria.DataSource = dtaa;
                matchcriteria.DisplayMember = "MatchCriteria";
                conn.Close();
                matchcriteria.SelectedIndex = -1;
            }
            catch (Exception ab)
            {
                MessageBox.Show("Error Generated Details: " + ab.ToString());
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
                obj_empdetails.empdetails_list(dtaa);
                adminlevel.DataSource = dtaa;
                adminlevel.DisplayMember = "Admin Level";
                conn.Close();
                //eventcodes.SelectedIndex = -1;
            }
            catch (Exception ab)
            {
                MessageBox.Show("Error Generated Details: " + ab.ToString());
            }
        }

        public void reset_overall()
        {
            
            //requestorbusinessunit.Enabled = false;
            requestid_principle.Text = string.Empty;
            update_principle.Enabled = false;
            datagridview_currentrequestorbusinessunit.Visible = false;
            workflowtype_principle.SelectedIndex = -1;
            currentrequestorbusinessunit.SelectedIndex = -1;
            matchcriteria.SelectedIndex = -1;
            riskcategory.SelectedIndex = -1;
            eventcodes.SelectedIndex = -1;
            previousapprovaldate.CustomFormat = " ";
            forceclosuredate.CustomFormat = " ";
            chaser1_date.CustomFormat = " ";
            chaser2_date.CustomFormat = " ";
            chaser3_date.CustomFormat = " ";
            empdetails_list();
            if (adminlevel.Text == "Admin")
            {
                forceclosuredate.Enabled = true;
            }
            else
            {
                forceclosuredate.Enabled = false;
            }
            checkbox_chasers.Checked = false;
            checkbox_previousapprovalsvalid.Checked = false;
            principlename.Visible = false;
            principlename.Text = string.Empty;
            riskcategory.Visible = false;
            matchcriteria.Visible = false;
            eventcodes.Visible = false;
            previousapprovaldate.Visible = false;
            label8.Visible = false;
            label9.Visible = false;
            label10.Visible = false;
            label11.Visible = false;
            label12.Visible = false;
            label19.Visible = false;
            label20.Visible = false;
            riskid.Visible = false;
            riskid.Text = string.Empty;
            previousrequestid.Visible = false;
            previousrequestid.Text = string.Empty;
            checkbox_chaser1.Visible = false;
            chaser1_date.Visible = false;
            checkbox_chaser2.Visible = false;
            chaser2_date.Visible = false;
            checkbox_chaser3.Visible = false;
            chaser3_date.Visible = false;
            //workflowtype_principle.Enabled = false;
            //requestid_principle.Enabled = false;
            
            if (string.IsNullOrEmpty(searchby_requestid_principle.Text))
            {
                datagridview_principle_overall();
            }
            else
            {
                datagridview_principle_filter();
            }
            insert_principle.Enabled = true;
            update_principle.Enabled = false;
            adminlevel.Visible = false;
            id_principle.Enabled = false;
            id_principle.Visible = false;
            label21.Visible = false;
            currentrequestorbusinessunit.Visible = false;
            querysentdate.CustomFormat = " ";
            todaysdate.Visible = false;
            todaysdate.Text = DateTime.Now.ToLongDateString();
            
        }

        private void insert_principle_Click(object sender, EventArgs e)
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
                    cmd.CommandText = "insert into dbo.tbl_plc_v2_bu_principle_dotnet(WorkflowType,RequestID,PrincipleName,MatchCriteria,RiskCategory,EventCodes,PreviousApprovalDate,ForceClosureDate,Chaser1,Chaser2,Chaser3,LastUpdatedby,LastUpdatedDateTime,MachineName,IsDeleted,Comments,RiskID,PreviousRequestID,CurrentRequestorBusinessUnit,QuerySentDate) values (@WorkflowType,@RequestID,@PrincipleName,@MatchCriteria,@RiskCategory,@EventCodes,@PreviousApprovalDate,@ForceClosureDate,@Chaser1,@Chaser2,@Chaser3,@LastUpdatedby,@LastUpdatedDateTime,@MachineName,@IsDeleted,@Commentsparam,@RiskIDparam,@PreviousRequestIDparam,@CurrentRequestorBusinessUnitparam,@QuerySentDate)";
                    cmd.Parameters.AddWithValue("@WorkflowType", workflowtype_principle.Text);
                    cmd.Parameters.AddWithValue("@RequestID", requestid_principle.Text);

                    if (checkbox_previousapprovalsvalid.Checked)
                    {
                        cmd.Parameters.AddWithValue("@PrincipleName", principlename.Text);
                        cmd.Parameters.AddWithValue("@MatchCriteria", matchcriteria.Text);
                        cmd.Parameters.AddWithValue("@RiskCategory", riskcategory.Text);
                        cmd.Parameters.AddWithValue("@EventCodes", eventcodes.Text);
                        cmd.Parameters.AddWithValue("@PreviousApprovalDate", previousapprovaldate.Value.Date);
                        cmd.Parameters.AddWithValue("@RiskIDparam", riskid.Text);
                        cmd.Parameters.AddWithValue("@PreviousRequestIDparam", previousrequestid.Text);
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@PrincipleName", DBNull.Value);
                        cmd.Parameters.AddWithValue("@MatchCriteria", DBNull.Value);
                        cmd.Parameters.AddWithValue("@RiskCategory", DBNull.Value);
                        cmd.Parameters.AddWithValue("@EventCodes", DBNull.Value);
                        cmd.Parameters.AddWithValue("@PreviousApprovalDate", DBNull.Value);
                        cmd.Parameters.AddWithValue("@RiskIDparam", DBNull.Value);
                        cmd.Parameters.AddWithValue("@PreviousRequestIDparam", DBNull.Value);
                    }
                    if (forceclosuredate.Text.Trim() == string.Empty)
                    {
                        cmd.Parameters.AddWithValue("@ForceClosureDate", DBNull.Value);
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@ForceClosureDate", forceclosuredate.Value.Date);
                    }
                    if (chaser1_date.Text.Trim() != string.Empty)
                    {
                        cmd.Parameters.AddWithValue("@Chaser1", chaser1_date.Value.Date);
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@Chaser1", DBNull.Value);
                    }
                    if (chaser2_date.Text.Trim() != string.Empty)
                    {
                        cmd.Parameters.AddWithValue("@Chaser2", chaser2_date.Value.Date);
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@Chaser2", DBNull.Value);
                    }
                    if (chaser3_date.Text.Trim() != string.Empty)
                    {
                        cmd.Parameters.AddWithValue("@Chaser3", chaser3_date.Value.Date);
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@Chaser3", DBNull.Value);
                    }

                    cmd.Parameters.AddWithValue("@LastUpdatedby", Environment.UserName.ToString());
                    cmd.Parameters.AddWithValue("@LastUpdatedDateTime", DateTime.Now.ToLocalTime());
                    cmd.Parameters.AddWithValue("@MachineName", Environment.MachineName.ToString());
                    cmd.Parameters.AddWithValue("@IsDeleted", 0);
                    if (string.IsNullOrEmpty(comments_principle.Text))
                    {
                        cmd.Parameters.AddWithValue("@Commentsparam", DBNull.Value);
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@Commentsparam", comments_principle.Text);
                    }
                    if (workflowtype_principle.Text == "OMS Active")
                    {
                        cmd.Parameters.AddWithValue("@CurrentRequestorBusinessUnitparam", currentrequestorbusinessunit.Text);
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@CurrentRequestorBusinessUnitparam", DBNull.Value);
                    }
                    if (querysentdate.Text.Trim() == string.Empty)
                    {
                        cmd.Parameters.AddWithValue("@QuerySentDate", DBNull.Value);
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@QuerySentDate", querysentdate.Value.Date);
                    }

                    //IF conditions
                    if (checkbox_previousapprovalsvalid.Checked && string.IsNullOrEmpty(principlename.Text))
                    {
                        MessageBox.Show("Please update Principle Name");
                    }
                    else if (checkbox_previousapprovalsvalid.Checked && string.IsNullOrEmpty(matchcriteria.Text))
                    {
                        MessageBox.Show("Please update Match Criteria");
                    }
                    else if (checkbox_previousapprovalsvalid.Checked && string.IsNullOrEmpty(riskcategory.Text))
                    {
                        MessageBox.Show("Please update Risk Category");
                    }
                    else if (checkbox_previousapprovalsvalid.Checked && string.IsNullOrEmpty(eventcodes.Text))
                    {
                        MessageBox.Show("Please update Event Codes");
                    }
                    else if (checkbox_previousapprovalsvalid.Checked && previousapprovaldate.Text.Trim() == string.Empty)
                    {
                        MessageBox.Show("Please update Previous Approval Date");
                    }
                    else if (checkbox_previousapprovalsvalid.Checked && string.IsNullOrEmpty(riskid.Text))
                    {
                        MessageBox.Show("Please update RiskID");
                    }
                    else if (checkbox_previousapprovalsvalid.Checked && string.IsNullOrEmpty(previousrequestid.Text))
                    {
                        MessageBox.Show("Please update Previous Request ID");
                    }
                    else if (string.IsNullOrEmpty(workflowtype_principle.Text))
                    {
                        MessageBox.Show("Please update Workflow type");
                    }
                    else if (string.IsNullOrEmpty(requestid_principle.Text))
                    {
                        MessageBox.Show("Please update Request ID");
                    }
                    else if (checkbox_chaser2.Checked == true && checkbox_chaser1.Checked == false)
                    {
                        MessageBox.Show("Please select Chaser 1");
                    }
                    else if (checkbox_chaser3.Checked == true && checkbox_chaser2.Checked == false)
                    {
                        MessageBox.Show("Please select Chaser 2");
                    }
                    else if (checkbox_chaser3.Checked == true && checkbox_chaser1.Checked == false)
                    {
                        MessageBox.Show("Please select Chaser 1");
                    }
                    //else if (checkbox_chaser1.Checked == true && chaser1_date.Text.Trim() == string.Empty)
                    //{
                    //    MessageBox.Show("Please select Chaser1 date");
                    //}
                    //else if (checkbox_chaser2.Checked == true && chaser2_date.Text.Trim() == string.Empty)
                    //{
                    //    MessageBox.Show("Please select Chaser2 date");
                    //}
                    //else if (checkbox_chaser3.Checked == true && chaser3_date.Text.Trim() == string.Empty)
                    //{
                    //    MessageBox.Show("Please select Chaser3 date");
                    //}
                    else if (chaser1_date.Text.Trim() != string.Empty && chaser2_date.Text.Trim() != string.Empty && chaser1_date.Value.Date > chaser2_date.Value.Date)
                    {
                        MessageBox.Show("Chaser1 date cannot be more than Chaser 2 date");
                    }
                    else if (chaser1_date.Text.Trim() != string.Empty && chaser3_date.Text.Trim() != string.Empty && chaser1_date.Value.Date > chaser3_date.Value.Date)
                    {
                        MessageBox.Show("Chaser1 date cannot be more than Chaser3 date");
                    }
                    else if (chaser2_date.Text.Trim() != string.Empty && chaser3_date.Text.Trim() != string.Empty && chaser2_date.Value.Date > chaser3_date.Value.Date)
                    {
                        MessageBox.Show("Chaser2 date cannot be more than Chaser3 date");
                    }
                    else if (workflowtype_principle.Text == "OMS Active" && string.IsNullOrEmpty(currentrequestorbusinessunit.Text))
                    {
                        MessageBox.Show("Please update Current BU Name");
                    }
                    else if (querysentdate.Text.Trim() != string.Empty && querysentdate.Value.Date > todaysdate.Value.Date)
                    {
                        MessageBox.Show("Query Sent Date cannot be more than Todays date");
                    }
                    else
                    {

                        conn.Open();
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Record Inserted Successfully");
                        cmd.Parameters.Clear();
                        reset_overall();
                        conn.Close();
                    }
                }
                catch (Exception ab)
                {
                    MessageBox.Show("Error Details Generated:" + ab.ToString());
                }
            }
            else
            {
                requestid_principle.Focus();
            }
        }

        private void update_principle_Click(object sender, EventArgs e)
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
                    cmd.CommandText = "update dbo.tbl_plc_v2_bu_principle_dotnet set WorkflowType=@WorkflowType,PrincipleName=@PrincipleName,MatchCriteria=@MatchCriteria,RiskCategory=@RiskCategory,EventCodes=@EventCodes,PreviousApprovalDate=@PreviousApprovalDate,ForceClosureDate=@ForceClosureDate,Chaser1=@Chaser1,Chaser2=@Chaser2,Chaser3=@Chaser3,LastUpdatedby=@LastUpdatedby,LastUpdatedDateTime=@LastUpdatedDateTime,MachineName=@MachineName,Comments=@Commentsparam,RiskID=@RiskIDparam,PreviousRequestID=@PreviousRequestIDparam,CurrentRequestorBusinessUnit=@CurrentRequestorBusinessUnitparam,QuerySentDate=@QuerySentDate  where ID=@IDparam";
                    cmd.Parameters.AddWithValue("@WorkflowType", workflowtype_principle.Text);
                    cmd.Parameters.AddWithValue("@RequestID", requestid_principle.Text);
                    cmd.Parameters.AddWithValue("@IDparam", id_principle.Text);
                    if (checkbox_previousapprovalsvalid.Checked)
                    {
                        cmd.Parameters.AddWithValue("@PrincipleName", principlename.Text);
                        cmd.Parameters.AddWithValue("@MatchCriteria", matchcriteria.Text);
                        cmd.Parameters.AddWithValue("@RiskCategory", riskcategory.Text);
                        cmd.Parameters.AddWithValue("@EventCodes", eventcodes.Text);
                        cmd.Parameters.AddWithValue("@PreviousApprovalDate", previousapprovaldate.Value.Date);
                        cmd.Parameters.AddWithValue("@RiskIDparam", riskid.Text);
                        cmd.Parameters.AddWithValue("@PreviousRequestIDparam", previousrequestid.Text);
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@PrincipleName", DBNull.Value);
                        cmd.Parameters.AddWithValue("@MatchCriteria", DBNull.Value);
                        cmd.Parameters.AddWithValue("@RiskCategory", DBNull.Value);
                        cmd.Parameters.AddWithValue("@EventCodes", DBNull.Value);
                        cmd.Parameters.AddWithValue("@PreviousApprovalDate", DBNull.Value);
                        cmd.Parameters.AddWithValue("@RiskIDparam", DBNull.Value);
                        cmd.Parameters.AddWithValue("@PreviousRequestIDparam", DBNull.Value);
                    }
                    if (forceclosuredate.Text.Trim() == string.Empty)
                    {
                        cmd.Parameters.AddWithValue("@ForceClosureDate", DBNull.Value);
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@ForceClosureDate", forceclosuredate.Value.Date);
                    }
                    if (chaser1_date.Text.Trim() != string.Empty)
                    {
                        cmd.Parameters.AddWithValue("@Chaser1", chaser1_date.Value.Date);
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@Chaser1", DBNull.Value);
                    }
                    if (chaser2_date.Text.Trim() != string.Empty)
                    {
                        cmd.Parameters.AddWithValue("@Chaser2", chaser2_date.Value.Date);
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@Chaser2", DBNull.Value);
                    }
                    if (chaser3_date.Text.Trim() != string.Empty)
                    {
                        cmd.Parameters.AddWithValue("@Chaser3", chaser3_date.Value.Date);
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@Chaser3", DBNull.Value);
                    }

                    cmd.Parameters.AddWithValue("@LastUpdatedby", Environment.UserName.ToString());
                    cmd.Parameters.AddWithValue("@LastUpdatedDateTime", DateTime.Now.ToLocalTime());
                    cmd.Parameters.AddWithValue("@MachineName", Environment.MachineName.ToString());
                    if (string.IsNullOrEmpty(comments_principle.Text))
                    {
                        cmd.Parameters.AddWithValue("@Commentsparam", DBNull.Value);
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@Commentsparam", comments_principle.Text);
                    }
                    if (workflowtype_principle.Text == "OMS Active")
                    {
                        cmd.Parameters.AddWithValue("@CurrentRequestorBusinessUnitparam", currentrequestorbusinessunit.Text);
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@CurrentRequestorBusinessUnitparam", DBNull.Value);
                    }
                    if (querysentdate.Text.Trim() == string.Empty)
                    {
                        cmd.Parameters.AddWithValue("@QuerySentDate", DBNull.Value);
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@QuerySentDate", querysentdate.Value.Date);
                    }

                    //IF conditions
                    if (checkbox_previousapprovalsvalid.Checked && string.IsNullOrEmpty(principlename.Text))
                    {
                        MessageBox.Show("Please update Principle Name");
                    }
                    else if (checkbox_previousapprovalsvalid.Checked && string.IsNullOrEmpty(matchcriteria.Text))
                    {
                        MessageBox.Show("Please update Match Criteria");
                    }
                    else if (checkbox_previousapprovalsvalid.Checked && string.IsNullOrEmpty(riskcategory.Text))
                    {
                        MessageBox.Show("Please update Risk Category");
                    }
                    else if (checkbox_previousapprovalsvalid.Checked && string.IsNullOrEmpty(eventcodes.Text))
                    {
                        MessageBox.Show("Please update Event Codes");
                    }
                    else if (checkbox_previousapprovalsvalid.Checked && previousapprovaldate.Text.Trim() == string.Empty)
                    {
                        MessageBox.Show("Please update Previous Approval Date");
                    }
                    else if (checkbox_previousapprovalsvalid.Checked && string.IsNullOrEmpty(riskid.Text))
                    {
                        MessageBox.Show("Please update RiskID");
                    }
                    else if (checkbox_previousapprovalsvalid.Checked && string.IsNullOrEmpty(previousrequestid.Text))
                    {
                        MessageBox.Show("Please update Previous Request ID");
                    }
                    else if (string.IsNullOrEmpty(workflowtype_principle.Text))
                    {
                        MessageBox.Show("Please update Workflow type");
                    }
                    else if (string.IsNullOrEmpty(requestid_principle.Text))
                    {
                        MessageBox.Show("Please update Request ID");
                    }
                    else if (checkbox_chaser2.Checked == true && checkbox_chaser1.Checked == false)
                    {
                        MessageBox.Show("Please select Chaser 1");
                    }
                    else if (checkbox_chaser3.Checked == true && checkbox_chaser2.Checked == false)
                    {
                        MessageBox.Show("Please select Chaser 2");
                    }
                    else if (checkbox_chaser3.Checked == true && checkbox_chaser1.Checked == false)
                    {
                        MessageBox.Show("Please select Chaser 1");
                    }
                    //else if (checkbox_chaser1.Checked == true && chaser1_date.Text.Trim() == string.Empty)
                    //{
                    //    MessageBox.Show("Please select Chaser1 date");
                    //}
                    //else if (checkbox_chaser2.Checked == true && chaser2_date.Text.Trim() == string.Empty)
                    //{
                    //    MessageBox.Show("Please select Chaser2 date");
                    //}
                    //else if (checkbox_chaser3.Checked == true && chaser3_date.Text.Trim() == string.Empty)
                    //{
                    //    MessageBox.Show("Please select Chaser3 date");
                    //}
                    else if (chaser1_date.Text.Trim() != string.Empty && chaser2_date.Text.Trim() != string.Empty && chaser1_date.Value.Date > chaser2_date.Value.Date)
                    {
                        MessageBox.Show("Chaser1 date cannot be more than Chaser 2 date");
                    }
                    else if (chaser1_date.Text.Trim() != string.Empty && chaser3_date.Text.Trim() != string.Empty && chaser1_date.Value.Date > chaser3_date.Value.Date)
                    {
                        MessageBox.Show("Chaser1 date cannot be more than Chaser3 date");
                    }
                    else if (chaser2_date.Text.Trim() != string.Empty && chaser3_date.Text.Trim() != string.Empty && chaser2_date.Value.Date > chaser3_date.Value.Date)
                    {
                        MessageBox.Show("Chaser2 date cannot be more than Chaser3 date");
                    }
                    else if (workflowtype_principle.Text == "OMS Active" && string.IsNullOrEmpty(currentrequestorbusinessunit.Text))
                    {
                        MessageBox.Show("Please update Current BU Name");
                    }
                    else if (querysentdate.Text.Trim() != string.Empty && querysentdate.Value.Date > todaysdate.Value.Date)
                    {
                        MessageBox.Show("Query Sent Date cannot be more than Todays date");
                    }
                    else
                    {

                        conn.Open();
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Record Updated Successfully");
                        cmd.Parameters.Clear();
                        reset_overall();
                        conn.Close();
                    }
                }
                catch (Exception ab)
                {
                    MessageBox.Show("Error Details Generated:" + ab.ToString());
                }
            }
            else
            {
                requestid_principle.Focus();
            }
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {
           
        }

        private void reset_principle_Click(object sender, EventArgs e)
        {
            reset_overall();
        }

        private void checkbox_chasers_CheckedChanged(object sender, EventArgs e)
        {
            if (checkbox_chasers.Checked)
            {
                checkbox_chaser1.Visible = true;
                checkbox_chaser1.Checked = false;
                chaser1_date.Visible = true;
                //chaser1_date.CustomFormat = " ";
                //chaser2.Visible = true;
                //chaser3.Visible = true;
            }
            else
            {
                checkbox_chaser1.Visible = false;
                chaser1_date.Visible = false;
                chaser1_date.Checked = false;
                checkbox_chaser1.Checked = false;
                checkbox_chaser2.Visible = false;
                chaser2_date.Visible = false;
                checkbox_chaser3.Visible = false;
                chaser3_date.Visible = false;
                chaser3_date.Checked = false;
            }
        }

        private void checkbox_previousapprovalsvalid_CheckedChanged(object sender, EventArgs e)
        {
            if (checkbox_previousapprovalsvalid.Checked)
            {
                principlename.Visible = true;
                riskcategory.Visible = true;
                matchcriteria.Visible = true;
                eventcodes.Visible = true;
                previousapprovaldate.Visible = true;
                riskid.Visible = true;
                previousrequestid.Visible = true;
                label8.Visible = true;
                label9.Visible = true;
                label10.Visible = true;
                label11.Visible = true;
                label12.Visible = true;
                label19.Visible = true;
                label20.Visible = true;
            }
            else
            {

                principlename.Visible = false;
                riskcategory.Visible = false;
                matchcriteria.Visible = false;
                eventcodes.Visible = false;
                previousapprovaldate.Visible = false;
                riskid.Visible = false;
                previousrequestid.Visible = false;
                label8.Visible = false;
                label9.Visible = false;
                label10.Visible = false;
                label11.Visible = false;
                label12.Visible = false;
                label19.Visible = false;
                label20.Visible = false;
            }
        }

        private void checkbox_chaser1_CheckedChanged(object sender, EventArgs e)
        {
            if (checkbox_chaser1.Checked)
            {
                checkbox_chaser2.Visible = true;
                chaser2_date.Visible = true;
                checkbox_chaser2.Checked = false;
            }
            else
            {
                checkbox_chaser2.Visible = false;
                chaser2_date.Visible = false;
                chaser2_date.CustomFormat = " ";
                checkbox_chaser2.Checked = false;
                chaser3_date.Visible = false;
                chaser3_date.CustomFormat = " ";
                checkbox_chaser3.Checked = false;

            }
        }

        private void checkbox_chaser2_CheckedChanged(object sender, EventArgs e)
        {
            if (checkbox_chaser2.Checked)
            {
                checkbox_chaser3.Visible = true;
                chaser3_date.Visible = true;
                chaser3_date.CustomFormat = " ";
                checkbox_chaser3.Checked = false;
            }
            else
            {
                checkbox_chaser3.Visible = false;
                chaser3_date.Visible = false;
                chaser3_date.CustomFormat = " ";
                checkbox_chaser3.Checked = false;
            }
        }

        private void chaser1_date_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape || e.KeyCode == Keys.Delete || e.KeyCode == Keys.Space || e.KeyCode == Keys.Back)
            {
                chaser1_date.CustomFormat = " ";
            }
        }

        private void chaser1_date_MouseHover(object sender, EventArgs e)
        {
            chaser1_date.CustomFormat = "dd-MMMM-yyyy";
        }

        private void chaser1_date_ValueChanged(object sender, EventArgs e)
        {
            chaser1_date.CustomFormat = "dd-MMMM-yyyy";
        }

        private void chaser2_date_ValueChanged(object sender, EventArgs e)
        {
            chaser2_date.CustomFormat = "dd-MMMM-yyyy";
        }

        private void chaser2_date_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape || e.KeyCode == Keys.Delete || e.KeyCode == Keys.Space || e.KeyCode == Keys.Back)
            {
                chaser2_date.CustomFormat = " ";
            }
        }

        private void chaser2_date_MouseHover(object sender, EventArgs e)
        {
            chaser2_date.CustomFormat = "dd-MMMM-yyyy";
        }

        private void chaser3_date_ValueChanged(object sender, EventArgs e)
        {
            chaser3_date.CustomFormat = "dd-MMMM-yyyy";
        }

        private void chaser3_date_MouseHover(object sender, EventArgs e)
        {
            chaser3_date.CustomFormat = "dd-MMMM-yyyy";
        }

        private void chaser3_date_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape || e.KeyCode == Keys.Delete || e.KeyCode == Keys.Space || e.KeyCode == Keys.Back)
            {
                chaser3_date.CustomFormat = " ";
            }
        }

        private void forceclosuredate_ValueChanged(object sender, EventArgs e)
        {
            forceclosuredate.CustomFormat = "dd-MMMM-yyyy";
        }

        private void forceclosuredate_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape || e.KeyCode == Keys.Delete || e.KeyCode == Keys.Space || e.KeyCode == Keys.Back)
            {
                forceclosuredate.CustomFormat = " ";
            }
        }

        private void querysentdate_ValueChanged(object sender, EventArgs e)
        {
            querysentdate.CustomFormat = "dd-MMMM-yyyy";
        }

        private void querysentdate_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape || e.KeyCode == Keys.Delete || e.KeyCode == Keys.Space || e.KeyCode == Keys.Back)
            {
                querysentdate.CustomFormat = " ";
            }
        }

        private void searchby_requestid_principle_TextChanged(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(searchby_requestid_principle.Text))
            {
                datagridview_principle_overall();
            }
            else
            {
                datagridview_principle_filter();
            }
        }

        private void label16_Click(object sender, EventArgs e)
        {

        }

        private void datagridview_principle_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            string messsage = "Do you want to update the record?";
            string title = "Message Box";
            MessageBoxButtons buttons = MessageBoxButtons.YesNo;
            DialogResult result = MessageBox.Show(messsage, title, buttons);
            if (result == DialogResult.Yes)
            {
                if (e.RowIndex >= 0)
                {
                    DataGridViewRow row = this.datagridview_principle.Rows[e.RowIndex];
                    workflowtype_principle.Text = row.Cells["txtWorkflowTypeprinciple"].Value.ToString();
                    requestid_principle.Text = row.Cells["txtRequestIDprinciple"].Value.ToString();
                    id_principle.Text = row.Cells["txtIDprinciple"].Value.ToString();
                    if (!string.IsNullOrEmpty(row.Cells["txtPrincipleNameprinciple"].Value.ToString()))
                    {
                        checkbox_previousapprovalsvalid.Checked = true;
                        principlename.Text = row.Cells["txtPrincipleNameprinciple"].Value.ToString();
                        matchcriteria.Text = row.Cells["txtMatchCriteriaprinciple"].Value.ToString();
                        riskcategory.Text = row.Cells["txtRiskCategoryprinciple"].Value.ToString();
                        eventcodes.Text = row.Cells["txtEventCodesprinciple"].Value.ToString();
                        previousapprovaldate.CustomFormat = "dd-MMMM-yyyy";
                        previousapprovaldate.Text = row.Cells["txtPreviousApprovalDateprinciple"].Value.ToString();
                        riskid.Text = row.Cells["txtRiskID"].Value.ToString();
                        previousrequestid.Text = row.Cells["txtPreviousRequestID"].Value.ToString();
                    }
                    else
                    {
                        checkbox_previousapprovalsvalid.Checked = false;
                        principlename.Text = string.Empty;
                        matchcriteria.SelectedIndex = -1;
                        riskcategory.SelectedIndex = -1;
                        eventcodes.SelectedIndex = -1;
                        previousapprovaldate.CustomFormat = " ";
                        riskid.Text = string.Empty;
                        previousrequestid.Text = string.Empty;
                    }
                    if (!string.IsNullOrEmpty(row.Cells["txtForceClosureDateprinciple"].Value.ToString()))
                    {
                        forceclosuredate.CustomFormat = "dd-MMMM-yyyy";
                        forceclosuredate.Text = row.Cells["txtForceClosureDateprinciple"].Value.ToString();
                    }
                    else
                    {
                        forceclosuredate.CustomFormat = " ";
                    }
                    if (!string.IsNullOrEmpty(row.Cells["txtQuerySentDate"].Value.ToString()))
                    {
                        querysentdate.CustomFormat = "dd-MMMM-yyyy";
                        querysentdate.Text = row.Cells["txtQuerySentDate"].Value.ToString();
                    }
                    else
                    {
                        querysentdate.CustomFormat = " ";
                    }
                    if (!string.IsNullOrEmpty(row.Cells["txtChaser1principle"].Value.ToString()))
                    {
                        checkbox_chasers.Checked = true;
                        checkbox_chaser1.Checked = true;
                        chaser1_date.Text = row.Cells["txtChaser1principle"].Value.ToString();
                    }
                    else
                    {
                        checkbox_chasers.Checked = false;
                    }
                    if (!string.IsNullOrEmpty(row.Cells["txtChaser2principle"].Value.ToString()))
                    {
                        checkbox_chaser2.Checked = true;
                        chaser2_date.Text = row.Cells["txtChaser2principle"].Value.ToString();
                    }
                    else
                    {
                        checkbox_chaser2.Checked = false;
                    }
                    if (!string.IsNullOrEmpty(row.Cells["txtChaser3principle"].Value.ToString()))
                    {
                        checkbox_chaser3.Checked = true;
                        chaser3_date.Text = row.Cells["txtChaser3principle"].Value.ToString();
                    }
                    else
                    {
                        checkbox_chaser3.Checked = false;
                    }
                    if (!string.IsNullOrEmpty(row.Cells["txtChaser3principle"].Value.ToString()))
                    {
                        comments_principle.Text = row.Cells["txtComments"].Value.ToString();
                    }
                    else
                    {
                        comments_principle.Text = string.Empty;
                    }
                    if (row.Cells["txtWorkflowTypeprinciple"].Value.ToString() == "OMS Active" || workflowtype_principle.Text == "OMS Active")
                    {
                        currentrequestorbusinessunit.Text = row.Cells["txtCurrentRequestorBusinessUnit"].Value.ToString();
                    }
                }
                update_principle.Enabled = true;
                //insert_principle.Enabled = false;
            }
            else
            {
                requestid_principle.Focus();
                update_principle.Enabled = false;
                insert_principle.Enabled = true;
            }
        }

        private void back_Click(object sender, EventArgs e)
        {
            this.Visible = false;
            Form1 obj_form1 = new Form1();
            obj_form1.Show();
        }

        private void workflowtype_principle_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (workflowtype_principle.Text == "OMS Active")
            {
                label21.Visible = true;
                currentrequestorbusinessunit.Visible = true;
                currentrequestorbusinessunit.SelectedIndex = -1;
                //datagridview_currentrequestorbusinessunit.Visible = true;
            }
            else
            {
                label21.Visible = false;
                currentrequestorbusinessunit.Visible = false;
                //datagridview_currentrequestorbusinessunit.Visible = false;
            }
        }

        public void validate_currentrequestorbusinessunit()
        {
            if (conn.State == ConnectionState.Open)
            {
                conn.Close();
            }


            SqlDataAdapter sda = new SqlDataAdapter();
            DataTable dt = new DataTable();
            conn.ConnectionString = connectionstringtxt;
            cmd.Connection = conn;
            conn.Open();
            cmd.Parameters.Clear();
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = "select RequestorBusinessunit from dbo.vw_kycrdcworkflow_requestorbusinessunit_dotnet where RequestorBusinessunit = @requestorbusinessunitparam order by RequestorBusinessunit asc";
            cmd.Parameters.AddWithValue("@requestorbusinessunitparam", currentrequestorbusinessunit.Text);
            sda.SelectCommand = cmd;
            sda.Fill(dt);
            if (dt.Rows.Count == 0)
            {
                MessageBox.Show("Please enter a valid RequestorBusinessUnit/SourceCode from the selection");
                conn.Close();
                insert_principle.Enabled = false;
            }
            else
            {
                insert_principle.Enabled = true;
            }
        }

        private void currentrequestorbusinessunit_MouseLeave(object sender, EventArgs e)
        {
            datagridview_currentrequestorbusinessunit.Visible = false;
            //workflowtype_party.Visible = true;
            //inboxtype.Visible = true;
            //if (!string.IsNullOrEmpty(currentrequestorbusinessunit.Text))
            //{
            //    validate_currentrequestorbusinessunit();
            //}
        }

        private void currentrequestorbusinessunit_Leave(object sender, EventArgs e)
        {
            datagridview_currentrequestorbusinessunit.Visible = false;
            //workflowtype_party.Visible = true;
            //inboxtype.Visible = true;
            //if (!string.IsNullOrEmpty(currentrequestorbusinessunit.Text))
            //{
            //    validate_currentrequestorbusinessunit();
            //}
        }

        public void datagridview_currentrequestorbusinessunit_list()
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
                cmd.CommandText = "select RequestorBusinessUnit from dbo.vw_kycrdcworkflow_requestorbusinessunit_dotnet where requestorbusinessunit like @requestorbusinessunitparam order by RequestorBusinessUnit asc";
                cmd.Parameters.AddWithValue("@requestorbusinessunitparam", "%" + currentrequestorbusinessunit.Text + "%");
                cmd.ExecuteNonQuery();
                sda.SelectCommand = cmd;
                sda.Fill(dt);
                datagridview_currentrequestorbusinessunit.DataSource = dt;
                conn.Close();

            }
            catch (Exception ab)
            {
                MessageBox.Show("Error Generated Details: " + ab.ToString());

            }
        }

        private void currentrequestorbusinessunit_TextUpdate(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(currentrequestorbusinessunit.Text))
            {
                datagridview_currentrequestorbusinessunit.Visible = false;
                //workflowtype_party.Visible = true;
                //inboxtype.Visible = true;
            }
            else
            {
                //datagridview_currentrequestorbusinessunit.Visible = true;
                //workflowtype_party.Visible = false;
                //inboxtype.Visible = false;
                datagridview_currentrequestorbusinessunit_list();
            }
        }

        private void currentrequestorbusinessunit_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        
    }
}
