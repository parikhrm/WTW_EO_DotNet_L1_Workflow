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
    public partial class Form1 : Form
    {
        public string connectionstringtxt = "Data Source=A20-CB-DBSE01P;Initial Catalog=DRD;User ID=DRDUsers;Password=24252425";
        SqlConnection conn = new SqlConnection();
        SqlCommand cmd = new SqlCommand();
        

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

            compliance_approver_list_combobox.Visible = false;
            inboxtype_list();
            workflowtype_list();
            segment_list();
            region_list();
            //lob_list();
            reset_overall();
            
        }

        public void reset_overall()
        {
            requestid_party.Text = string.Empty;
            //requestorbusinessunit.Enabled = false;
            
            rdcrequests();
            workflowtype_party.SelectedIndex = -1;
            inboxtype.SelectedIndex = -1;
            empdetails_list();
            if(string.IsNullOrEmpty(searchby_requestid_party.Text))
            {
                datagridview_party_overall();
            }
            else
            {
                datagridview_party_filter();
            }
            update_party.Enabled = false;
            insert_party.Enabled = true;
            adminlevel.Visible = false;
            id_party.Enabled = false;
            id_party.Visible = false;
            todaysdate.Visible = false;
            todaysdate.Text = DateTime.Now.ToLongDateString();
            segmentname.SelectedIndex = -1;
            region.SelectedIndex = -1;
            subregion.SelectedIndex = -1;
            lob.SelectedIndex = -1;
            requestorbusinessunit.SelectedIndex = -1;
            country.SelectedIndex = -1;
            bulkupload.Visible = false;
            button5.Visible = false;
            queryraiseddate.CustomFormat = " ";
            queryraisedtime.CustomFormat = " ";
            queryreceiveddate.CustomFormat = " ";
            queryreceivedtime.CustomFormat = " ";
            smso_required.SelectedIndex = -1;
            compliance_approver_list.Text = string.Empty;
            compliance_approver_list_combobox.SelectedIndex = -1;
        }


        public void compliance_list()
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
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "dbo.usp_compliance_list_dotnet";
                cmd.Parameters.AddWithValue("@emailaddress", searchby_requestoremailaddress.Text);
                sda.SelectCommand = cmd;
                sda.Fill(dt);
                compliance_approver_list_combobox.DataSource = dt;
                compliance_approver_list_combobox.DataSource = dt;
                compliance_approver_list_combobox.DisplayMember = "EmailAddress";
                compliance_approver_list_combobox.DisplayMember = "EmailAddress";
                compliance_approver_list.Text = compliance_approver_list_combobox.Text;
                conn.Close();
            }
            catch (Exception ab)
            {
                MessageBox.Show("Error Generated Details : " + ab.ToString());
            }
        }

        public void rdcrequests()
        {
            if (workflowtype_party.Text == "RDC Online")
            {
                inboxtype.Visible = false;
                requestorbusinessunit.Visible = false;
            }
            else
            {
                inboxtype.Visible = true;
                requestorbusinessunit.Visible = true;
            }
        }

        
        public void datagridview_party_overall()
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
                cmd.CommandText = "select top 100 ID,RequestID,BUName,InboxType,WorkflowType,SegmentName,Region,SubRegion,LOB,Country,QueryRaisedDate,QueryRaisedTime,QueryReceivedDate,QueryReceivedTime from dbo.tbl_plc_v2_bu_dotnet with(nolock) where 1=1 and isdeleted = 0 and lastupdatedby = @lastupdatedbyparam order by RequestID asc";
                cmd.Parameters.AddWithValue("@lastupdatedbyparam", Environment.UserName.ToString());
                cmd.ExecuteNonQuery();
                sda.SelectCommand = cmd;
                sda.Fill(dt);
                datagridview_party.DataSource = dt;
                conn.Close();

            }
            catch (Exception ab)
            {
                MessageBox.Show("Error Generated Details: " + ab.ToString());
            }
        }

        public void datagridview_party_filter()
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
                cmd.CommandText = "select ID,RequestID,BUName,InboxType,WorkflowType,SegmentName,Region,SubRegion,LOB,Country,QueryRaisedDate,QueryRaisedTime,QueryReceivedDate,QueryReceivedTime from dbo.tbl_plc_v2_bu_dotnet with(nolock) where 1=1 and isdeleted = 0 and convert(bigint,RequestID) like @RequestID order by RequestID asc";
                cmd.Parameters.AddWithValue("@RequestID", "%" + searchby_requestid_party.Text + "%");
                cmd.ExecuteNonQuery();
                sda.SelectCommand = cmd;
                sda.Fill(dt);
                datagridview_party.DataSource = dt;
                conn.Close();

            }
            catch (Exception ab)
            {
                MessageBox.Show("Error Generated Details: " + ab.ToString());
            }
        }


        public void datagridview_globaldirectory_search()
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
                if (!string.IsNullOrEmpty(searchby_requestoremailaddress.Text))
                {
                    cmd.CommandText = "select Requestor_Email_address,SegmentName,Region,Sub_Region_New,LOB,Business_Unit,Country from dbo.vw_Globaldirectory_Upload_New  where Requestor_Email_address like @requestoremailaddress";
                    cmd.Parameters.AddWithValue("@requestoremailaddress", "%" + searchby_requestoremailaddress.Text + "%");
                }
                else
                {
                    cmd.CommandText = "select top 0 Requestor_Email_address,SegmentName,Region,Sub_Region_New,LOB,Business_Unit,Country from dbo.vw_Globaldirectory_Upload_New  ";
                }
                cmd.ExecuteNonQuery();
                sda.SelectCommand = cmd;
                sda.Fill(dt);
                datagridview_globaldirectory.DataSource = dt;
                conn.Close();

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

        public void segment_list()
        {
            if (conn.State == ConnectionState.Open)
            {
                conn.Close();
            }

            try
            {
                GlobalDirectory obj_globaldirectory = new GlobalDirectory();
                DataTable dtaa1 = new DataTable();
                obj_globaldirectory.segmentname_list(dtaa1);
                
                segmentname.DataSource = dtaa1;
                segmentname.DisplayMember = "SegmentName";
                conn.Close();
                
            }
            catch (Exception ab)
            {
                MessageBox.Show("Error Generated Details: " + ab.ToString());
            }
        }

        public void region_list()
        {
            if (conn.State == ConnectionState.Open)
            {
                conn.Close();
            }

            try
            {
                GlobalDirectory obj_globaldirectory = new GlobalDirectory();
                DataTable dtaa1 = new DataTable();
                obj_globaldirectory.region_list(dtaa1);
                
                region.DisplayMember = "Region";
                region.DataSource = dtaa1;
                
                conn.Close();
                
            }
            catch (Exception ab)
            {
                MessageBox.Show("Error Generated Details: " + ab.ToString());
            }
        }

        public void subregion_list()
        {
            if (conn.State == ConnectionState.Open)
            {
                conn.Close();
            }

            try
            {
                GlobalDirectory obj_globaldirectory = new GlobalDirectory();
                DataTable dtaa1 = new DataTable();
                obj_globaldirectory.sub_region_list(dtaa1, region.Text);
                
                subregion.DataSource = dtaa1;
                subregion.DisplayMember = "Sub_Region_New";
                conn.Close();
                subregion.SelectedIndex = -1;
            }
            catch (Exception ab)
            {
                MessageBox.Show("Error Generated Details: " + ab.ToString());
            }
        }

        public void lob_list()
        {
            if (conn.State == ConnectionState.Open)
            {
                conn.Close();
            }

            try
            {
                GlobalDirectory obj_globaldirectory = new GlobalDirectory();
                DataTable dtaa1 = new DataTable();
                obj_globaldirectory.lob_list(dtaa1,segmentname.Text);

                lob.DataSource = dtaa1;
                lob.DisplayMember = "LOB";
                conn.Close();
                lob.SelectedIndex = -1;

            }
            catch (Exception ab)
            {
                MessageBox.Show("Error Generated Details: " + ab.ToString());
            }
        }

        public void businessunit_list()
        {
            if (conn.State == ConnectionState.Open)
            {
                conn.Close();
            }

            try
            {
                GlobalDirectory obj_globaldirectory = new GlobalDirectory();
                DataTable dtaa1 = new DataTable();
                obj_globaldirectory.requestorbusinessunit_list(dtaa1, lob.Text);
                
                requestorbusinessunit.DataSource = dtaa1;
                requestorbusinessunit.DisplayMember = "Business_Unit";
                conn.Close();
                requestorbusinessunit.SelectedIndex = -1;
            }
            catch (Exception ab)
            {
                MessageBox.Show("Error Generated Details: " + ab.ToString());
            }
        }

        public void country_list()
        {
            if (conn.State == ConnectionState.Open)
            {
                conn.Close();
            }

            try
            {
                GlobalDirectory obj_globaldirectory = new GlobalDirectory();
                DataTable dtaa1 = new DataTable();
                obj_globaldirectory.country_list(dtaa1, subregion.Text);

                country.DataSource = dtaa1;
                country.DisplayMember = "Country";
                conn.Close();
                country.SelectedIndex = -1;
                
            }
            catch (Exception ab)
            {
                MessageBox.Show("Error Generated Details: " + ab.ToString());
            }
        }

        

        public void inboxtype_list()
        {
            if (conn.State == ConnectionState.Open)
            {
                conn.Close();
            }

            try
            {
                InboxType obj_inboxtype = new InboxType();
                DataTable dtaa = new DataTable();
                obj_inboxtype.inboxtype_list(dtaa);
                inboxtype.DataSource = dtaa;
                inboxtype.DisplayMember = "SourceType";
                conn.Close();
                inboxtype.SelectedIndex = -1;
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
                DataTable dtaa = new DataTable();
                
                obj_workflowtype.workflowtype_list_party(dtaa);

                workflowtype_party.DataSource = dtaa;
                workflowtype_party.DisplayMember = "Source";
                conn.Close();
                workflowtype_party.SelectedIndex = -1;

            }
            catch (Exception ab)
            {
                MessageBox.Show("Error Generated Details: " + ab.ToString());
            }
        }

        



        private void requestorbusinessunit_TextUpdate(object sender, EventArgs e)
        {
            
        }

       

        

        

        private void requestorbusinessunit_Leave(object sender, EventArgs e)
        {
            //workflowtype_party.Visible = true;
            //inboxtype.Visible = true;
            //if (!string.IsNullOrEmpty(requestorbusinessunit.Text))
            //{
            //    validate_requestorbusinessunit();
            //}
        }

        private void requestorbusinessunit_MouseLeave(object sender, EventArgs e)
        {
            //datagridview_requestorbusinessunit.Visible = false;
            
        }

             
        private void insert_party_Click(object sender, EventArgs e)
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
                    cmd.CommandText = "dbo.usp_plc_v2_bu_insert_dotnet_new";
                    cmd.Parameters.Add("@Message", SqlDbType.NVarChar, 1000);
                    cmd.Parameters["@Message"].Direction = ParameterDirection.Output;
                    cmd.Parameters.AddWithValue("@RequestID",requestid_party.Text);
                    cmd.Parameters.AddWithValue("@BUName", requestorbusinessunit.Text);
                    cmd.Parameters.AddWithValue("@SegmentName", segmentname.Text);
                    cmd.Parameters.AddWithValue("@InboxType", inboxtype.Text);
                    cmd.Parameters.AddWithValue("@WorkflowType", workflowtype_party.Text);
                    cmd.Parameters.AddWithValue("@LastUpdatedBy", Environment.UserName.ToString());
                    cmd.Parameters.AddWithValue("@LastUpdatedTime", DateTime.Now.ToLocalTime());
                    cmd.Parameters.AddWithValue("@Region", region.Text);
                    cmd.Parameters.AddWithValue("@SubRegion", subregion.Text);
                    cmd.Parameters.AddWithValue("@LOB", lob.Text);
                    cmd.Parameters.AddWithValue("@Country", country.Text);
                    if (queryraiseddate.Text.Trim() == string.Empty)
                    {
                        cmd.Parameters.AddWithValue("@QueryRaisedDate", DBNull.Value);
                        cmd.Parameters.AddWithValue("@QueryRaisedTime", DBNull.Value);
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@QueryRaisedDate", queryraiseddate.Value.Date);
                        cmd.Parameters.AddWithValue("@QueryRaisedTime", queryraisedtime.Value.ToLongTimeString());
                    }
                    if (queryreceiveddate.Text.Trim() == string.Empty)
                    {
                        cmd.Parameters.AddWithValue("@QueryReceivedDate", DBNull.Value);
                        cmd.Parameters.AddWithValue("@QueryReceivedTime", DBNull.Value);
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@QueryReceivedDate", queryreceiveddate.Value.Date);
                        cmd.Parameters.AddWithValue("@QueryReceivedTime", queryreceivedtime.Value.ToLongTimeString());
                    }
                    

                    ///if conditions
                    if (string.IsNullOrEmpty(workflowtype_party.Text))
                    {
                        MessageBox.Show("Please update Workflow Type");
                    }
                    else if (string.IsNullOrEmpty(requestid_party.Text))
                    {
                        MessageBox.Show("Please update Request ID");
                    }
                    else if (string.IsNullOrEmpty(inboxtype.Text))
                    {
                        MessageBox.Show("Please update Inbox type");
                    }
                    else if (string.IsNullOrEmpty(requestorbusinessunit.Text))
                    {
                        MessageBox.Show("Please update Requestor Business Unit");
                    }
                    else if (string.IsNullOrEmpty(segmentname.Text))
                    {
                        MessageBox.Show("Please update Segment Name");
                    }
                    else if (string.IsNullOrEmpty(region.Text))
                    {
                        MessageBox.Show("Please update Region");
                    }
                    else if (string.IsNullOrEmpty(subregion.Text))
                    {
                        MessageBox.Show("Please update Subregion");
                    }
                    else if (string.IsNullOrEmpty(lob.Text))
                    {
                        MessageBox.Show("Please update LOB");
                    }
                    else if (string.IsNullOrEmpty(country.Text))
                    {
                        MessageBox.Show("Please update Country");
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
                requestid_party.Focus();
            }
                        
        }

        private void reset_party_Click(object sender, EventArgs e)
        {
            reset_overall();
        }

        private void update_party_Click(object sender, EventArgs e)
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
                    cmd.CommandText = "dbo.usp_plc_v2_bu_update_dotnet_new";
                    cmd.Parameters.Add("@Message", SqlDbType.NVarChar, 1000);
                    cmd.Parameters["@Message"].Direction = ParameterDirection.Output;
                    cmd.Parameters.AddWithValue("@RequestID", requestid_party.Text);
                    cmd.Parameters.AddWithValue("@BUName", requestorbusinessunit.Text);
                    cmd.Parameters.AddWithValue("@SegmentName", segmentname.Text);
                    cmd.Parameters.AddWithValue("@InboxType", inboxtype.Text);
                    cmd.Parameters.AddWithValue("@WorkflowType", workflowtype_party.Text);
                    cmd.Parameters.AddWithValue("@LastUpdatedBy", Environment.UserName.ToString());
                    cmd.Parameters.AddWithValue("@LastUpdatedTime", DateTime.Now.ToLocalTime());
                    cmd.Parameters.AddWithValue("@ID",id_party.Text);
                    cmd.Parameters.AddWithValue("@Region", region.Text);
                    cmd.Parameters.AddWithValue("@SubRegion", subregion.Text);
                    cmd.Parameters.AddWithValue("@LOB", lob.Text);
                    cmd.Parameters.AddWithValue("@Country", country.Text);
                    
                    if (queryraiseddate.Text.Trim() == string.Empty)
                    {
                        cmd.Parameters.AddWithValue("@QueryRaisedDate", DBNull.Value);
                        cmd.Parameters.AddWithValue("@QueryRaisedTime", DBNull.Value);
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@QueryRaisedDate", queryraiseddate.Value.Date);
                        cmd.Parameters.AddWithValue("@QueryRaisedTime", queryraisedtime.Value.ToLongTimeString());
                    }
                    if (queryreceiveddate.Text.Trim() == string.Empty)
                    {
                        cmd.Parameters.AddWithValue("@QueryReceivedDate", DBNull.Value);
                        cmd.Parameters.AddWithValue("@QueryReceivedTime", DBNull.Value);
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@QueryReceivedDate", queryreceiveddate.Value.Date);
                        cmd.Parameters.AddWithValue("@QueryReceivedTime", queryreceivedtime.Value.ToLongTimeString());
                    }
                    

                    ///if conditions
                    if (string.IsNullOrEmpty(workflowtype_party.Text))
                    {
                        MessageBox.Show("Please update Workflow Type");
                    }
                    else if (string.IsNullOrEmpty(requestid_party.Text))
                    {
                        MessageBox.Show("Please update Request ID");
                    }
                    else if (string.IsNullOrEmpty(inboxtype.Text))
                    {
                        MessageBox.Show("Please update Inbox type");
                    }
                    else if (string.IsNullOrEmpty(requestorbusinessunit.Text))
                    {
                        MessageBox.Show("Please update Requestor Business Unit");
                    }
                    else if (string.IsNullOrEmpty(segmentname.Text))
                    {
                        MessageBox.Show("Please update Segment Name");
                    }
                    else if (string.IsNullOrEmpty(region.Text))
                    {
                        MessageBox.Show("Please update Region");
                    }
                    else if (string.IsNullOrEmpty(subregion.Text))
                    {
                        MessageBox.Show("Please update Subregion");
                    }
                    else if (string.IsNullOrEmpty(lob.Text))
                    {
                        MessageBox.Show("Please update LOB");
                    }
                    else if (string.IsNullOrEmpty(country.Text))
                    {
                        MessageBox.Show("Please update Country");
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
                requestid_party.Focus();
            }
        }

        

        
        private void searchby_requestid_party_TextChanged(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(searchby_requestid_party.Text))
            {
                datagridview_party_overall();
            }
            else
            {
                datagridview_party_filter();
            }
        }

        private void datagridview_party_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            string messsage = "Do you want to update the record?";
            string title = "Message Box";
            MessageBoxButtons buttons = MessageBoxButtons.YesNo;
            DialogResult result = MessageBox.Show(messsage, title, buttons);
            if (result == DialogResult.Yes)
            {
                if (e.RowIndex >= 0)
                {
                    DataGridViewRow row = this.datagridview_party.Rows[e.RowIndex];
                    id_party.Text = row.Cells["txtID"].Value.ToString();
                    workflowtype_party.Text = row.Cells["txtWorkflowType"].Value.ToString();
                    requestid_party.Text = row.Cells["txtRequestID"].Value.ToString();
                    if (string.IsNullOrEmpty(row.Cells["txtInboxType"].Value.ToString()))
                    {
                        inboxtype.SelectedIndex = -1;
                    }
                    else
                    {
                        inboxtype.Text = row.Cells["txtInboxType"].Value.ToString();
                    }
                    if (string.IsNullOrEmpty(row.Cells["txtSegmentName"].Value.ToString()))
                    {
                        segmentname.SelectedIndex = -1;
                    }
                    else
                    {
                        segmentname.Text = row.Cells["txtSegmentName"].Value.ToString();
                    }
                    if (string.IsNullOrEmpty(row.Cells["txtLOB"].Value.ToString()))
                    {
                        lob.SelectedIndex = -1;
                    }
                    else
                    {
                        lob.Text = row.Cells["txtLOB"].Value.ToString();
                    }
                    if (string.IsNullOrEmpty(row.Cells["txtBUName"].Value.ToString()))
                    {
                        requestorbusinessunit.SelectedIndex = -1;
                    }
                    else
                    {
                        requestorbusinessunit.Text = row.Cells["txtBUName"].Value.ToString();
                    }
                    
                    if (string.IsNullOrEmpty(row.Cells["txtRegion"].Value.ToString()))
                    {
                        region.SelectedIndex = -1;
                    }
                    else
                    {
                        region.Text = row.Cells["txtRegion"].Value.ToString();
                    }
                    if (string.IsNullOrEmpty(row.Cells["txtSubRegion"].Value.ToString()))
                    {
                        subregion.SelectedIndex = -1;
                    }
                    else
                    {
                        subregion.Text = row.Cells["txtSubRegion"].Value.ToString();
                    }
                    
                    if (string.IsNullOrEmpty(row.Cells["txtCountry"].Value.ToString()))
                    {
                        country.SelectedIndex = -1;
                    }
                    else
                    {
                        country.Text = row.Cells["txtCountry"].Value.ToString();
                    }
                    if (string.IsNullOrEmpty(row.Cells["txtQueryRaisedDate"].Value.ToString()))
                    {
                        queryraiseddate.CustomFormat = " ";
                        queryraisedtime.CustomFormat = " ";
                    }
                    else
                    {
                        queryraiseddate.Text = row.Cells["txtQueryRaisedDate"].Value.ToString();
                        queryraiseddate.CustomFormat = "dd-MMMM-yyyy";
                        queryraisedtime.Text = row.Cells["txtQueryRaisedTime"].Value.ToString();
                        queryraisedtime.CustomFormat = "HH:mm:ss";
                    }
                    if (string.IsNullOrEmpty(row.Cells["txtQueryReceivedDate"].Value.ToString()))
                    {
                        queryreceiveddate.CustomFormat = " ";
                        queryreceivedtime.CustomFormat = " ";

                    }
                    else
                    {
                        queryreceiveddate.Text = row.Cells["txtQueryReceivedDate"].Value.ToString();
                        queryreceiveddate.CustomFormat = "dd-MMMM-yyyy";
                        queryreceivedtime.Text = row.Cells["txtQueryReceivedTime"].Value.ToString();
                        queryreceivedtime.CustomFormat = "HH:mm:ss";
                    }
                    
                }
                update_party.Enabled = true;
                insert_party.Enabled = false;
            }
            else
            {
                requestid_party.Focus();
                update_party.Enabled = false;
                insert_party.Enabled = true;
            }
        }

        private void workflowtype_party_SelectedIndexChanged(object sender, EventArgs e)
        {
            rdcrequests();
        }

        

        private void button5_Click(object sender, EventArgs e)
        {
            this.Hide();
            Form2 obj_form2 = new Form2();
            obj_form2.Show();
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            try
            {
                linkLabel1.LinkVisited = true;
                System.Diagnostics.Process.Start("http://A20-CB-DBSE01P/Reports/report/DRD%20MI%20Mumbai/DRD%20Reports/rpt_PLC_V2_BuNotMapped");
            }
            catch (Exception ab)
            {
                MessageBox.Show("Unable to open link that was clicked. Following are the error generated details" + ab.ToString());
            }
        }

        private void linkLabel2_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            try
            {
                linkLabel1.LinkVisited = true;
                System.Diagnostics.Process.Start("http://A20-CB-DBSE01P/Reports/report/DRD%20MI%20Mumbai/DRD%20Reports/rpt_SSRS_chasersandpreviousapprovalsvalid_dotnet");
            }
            catch (Exception ab)
            {
                MessageBox.Show("Unable to open link that was clicked. Following are the error generated details" + ab.ToString());
            }
        }

        private void Form1_Leave(object sender, EventArgs e)
        {
            
        }

        private void Form1_MouseHover(object sender, EventArgs e)
        {
            
        }

        private void groupBox1_MouseHover(object sender, EventArgs e)
        {
            
        }

      
        private void bulkupload_Click(object sender, EventArgs e)
        {
            this.Hide();
            BulkUpload obj_bulk = new BulkUpload();
            obj_bulk.Show();
        }

        private void requestoremailaddress_TextChanged(object sender, EventArgs e)
        {
            //autopopulate_requestorbusinessunit();
        }

        


        private void requestorbusinessunit_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

   

        private void bt_principlelevel_Click(object sender, EventArgs e)
        {
            this.Visible = false;
            Form3 obj_form3 = new Form3();
            obj_form3.Show();

        }

        private void searchby_requestoremailaddress_TextChanged(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(searchby_requestoremailaddress.Text))
            {
                datagridview_globaldirectory_search();
            }
            if (smso_required.Text == "Yes" && searchby_requestoremailaddress.Text != string.Empty)
            {
                compliance_list();
            }
        }

        private void datagridview_globaldirectory_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            string messsage = "Do you want to update the data?";
            string title = "Message Box";
            MessageBoxButtons buttons = MessageBoxButtons.YesNo;
            DialogResult result = MessageBox.Show(messsage, title, buttons);
            if (result == DialogResult.Yes)
            {
                if (e.RowIndex >= 0)
                {
                    DataGridViewRow row = this.datagridview_globaldirectory.Rows[e.RowIndex];
                    segmentname.Text = row.Cells["txtSegmentName1"].Value.ToString();
                    region.Text = row.Cells["txtRegion1"].Value.ToString();
                    subregion.Text = row.Cells["txtSubRegion1"].Value.ToString();
                    lob.Text = row.Cells["txtLOB1"].Value.ToString();
                    requestorbusinessunit.Text = row.Cells["txtBUName1"].Value.ToString();
                    country.Text = row.Cells["txtCountry1"].Value.ToString();
                }
                else
                {
                    requestid_party.Focus();
                }
            }
        }

        private void region_SelectedIndexChanged(object sender, EventArgs e)
        {
            subregion_list();
            
        }

        private void lob_SelectedIndexChanged(object sender, EventArgs e)
        {
            businessunit_list();
        }

        private void subregion_SelectedIndexChanged(object sender, EventArgs e)
        {
            country_list();
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void segmentname_SelectedIndexChanged(object sender, EventArgs e)
        {
            lob_list();
        }

        private void queryraiseddate_ValueChanged(object sender, EventArgs e)
        {
            queryraiseddate.CustomFormat = "dd-MMMM-yyyy";
        }

        private void queryraiseddate_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape || e.KeyCode == Keys.Delete || e.KeyCode == Keys.Space || e.KeyCode == Keys.Back)
            {
                queryraiseddate.CustomFormat = " ";
            }
        }

        private void queryraisedtime_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape || e.KeyCode == Keys.Delete || e.KeyCode == Keys.Space || e.KeyCode == Keys.Back)
            {
                queryraisedtime.CustomFormat = " ";
            }
        }

        private void queryraisedtime_MouseDown(object sender, MouseEventArgs e)
        {
            queryraisedtime.Text = DateTime.Now.ToLongTimeString();
            queryraisedtime.CustomFormat = "HH:mm:ss";
        }

        private void queryreceiveddate_ValueChanged(object sender, EventArgs e)
        {
            queryreceiveddate.CustomFormat = "dd-MMMM-yyyy";
        }

        private void queryreceiveddate_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape || e.KeyCode == Keys.Delete || e.KeyCode == Keys.Space || e.KeyCode == Keys.Back)
            {
                queryreceiveddate.CustomFormat = " ";
            }
        }

        private void queryreceivedtime_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape || e.KeyCode == Keys.Delete || e.KeyCode == Keys.Space || e.KeyCode == Keys.Back)
            {
                queryreceivedtime.CustomFormat = " ";
            }
        }

        private void queryreceivedtime_MouseDown(object sender, MouseEventArgs e)
        {
            queryreceivedtime.Text = DateTime.Now.ToLongTimeString();
            queryreceivedtime.CustomFormat = "HH:mm:ss";
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Visible = false;
            PR_Screening obj_pr = new PR_Screening();
            obj_pr.Show();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Visible = false;
            PR_CRA obj_pr_cra = new PR_CRA();
            obj_pr_cra.Show();
        }

        private void smso_required_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (smso_required.Text == "Yes" && searchby_requestoremailaddress.Text != string.Empty)
            {
                compliance_list();
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Visible = false;
            Synthetic_Tracker obj_synthetic = new Synthetic_Tracker();
            obj_synthetic.Show();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            this.Visible = false;
            PassFort_KYC obj_pf_kyc = new PassFort_KYC();
            obj_pf_kyc.Show();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            this.Visible = false;
            RDC_Bulk_Upload obj_rdc = new RDC_Bulk_Upload();
            obj_rdc.Show();
        }

       

        
    }
}
