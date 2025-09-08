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
    public partial class Form2 : Form
    {
        public string connectionstringtxt = "Data Source=A20-CB-DBSE01P;Initial Catalog=DRD;User ID=DRDUsers;Password=24252425";
        SqlConnection conn = new SqlConnection();
        SqlCommand cmd = new SqlCommand();
        
        public Form2()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Hide();
            Form1 obj_form1 = new Form1();
            obj_form1.Show();
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            RequestorBusinessUnit obj_bu = new RequestorBusinessUnit();
            reset_overall();
        }

        public void reset_overall()
        {
            receiveddate.CustomFormat = " ";
            receivedtime.CustomFormat = " ";
            subjectline.Text = string.Empty;
            requestoremailaddress.Text = string.Empty;
            requestorbusinessunit.SelectedIndex = -1;
            requestid.Text = string.Empty;
            requestid.Enabled = false;
            update.Enabled = false;
            insert.Enabled = true;
            datagridview_display_overall();
            todaydate.Visible = false;
            todaydate.Text = DateTime.Now.ToLongDateString();
            isdeleted.Visible = false;
            isdeleted.Value = 0;
            requestorbusinessunit_list();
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
                cmd.CommandText = "insert into dbo.tbl_rejectedcases_dotnet (ReceivedDate,ReceivedTime,SubjectLine,RequestorEmailAddress,RequestorBusinessUnit,LastUpdatedBy,MachineName,LastUpdatedTime,IsDeleted) values (@ReceivedDateparam,@ReceivedTimeparam,@SubjectLineparam,@RequestorEmailAddressparam,@RequestorBusinessUnitparam,@LastUpdatedByparam,@MachineNameparam,@LastUpdatedTimeparam,@IsDeletedparam)";
                cmd.Parameters.AddWithValue("@ReceivedDateparam", receiveddate.Value.Date);
                cmd.Parameters.AddWithValue("@ReceivedTimeparam", receivedtime.Value.ToLongTimeString());
                cmd.Parameters.AddWithValue("@SubjectLineparam", subjectline.Text);
                cmd.Parameters.AddWithValue("@RequestorEmailAddressparam", requestoremailaddress.Text);
                cmd.Parameters.AddWithValue("@RequestorBusinessUnitparam", requestorbusinessunit.Text);
                cmd.Parameters.AddWithValue("@LastUpdatedByparam", Environment.UserName.ToString());
                cmd.Parameters.AddWithValue("@MachineNameparam", Environment.MachineName.ToString());
                cmd.Parameters.AddWithValue("@LastUpdatedTimeparam", DateTime.Now.ToLocalTime());
                cmd.Parameters.AddWithValue("@IsDeletedparam", isdeleted.Value);

                //If Conditions
                if (string.IsNullOrEmpty(subjectline.Text))
                {
                    MessageBox.Show("Please update Email Subject Line");
                }
                else if (string.IsNullOrEmpty(requestoremailaddress.Text))
                {
                    MessageBox.Show("Please update Requestor Email Address");
                }
                else if (string.IsNullOrEmpty(requestorbusinessunit.Text))
                {
                    MessageBox.Show("Please update Requestor Business Unit");
                }
                else if (receiveddate.Text.Trim() == string.Empty)
                {
                    MessageBox.Show("Please update Received Date");
                }
                else if (receivedtime.Text.Trim() == string.Empty)
                {
                    MessageBox.Show("Please update Received Time");
                }
                else if (receiveddate.Value.Date > todaydate.Value.Date)
                {
                    MessageBox.Show("Received Date cannot be greater than Today's date");
                }
                else
                {
                    conn.Open();
                    cmd.Connection = conn;
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Records Inserted Successfully");
                    cmd.Parameters.Clear();
                    reset_overall();

                }
            }
            catch (Exception ab)
            {
                MessageBox.Show("Error Generated Details:" + ab.ToString());
            }
        }

        public void requestorbusinessunit_list()
        {
            if (conn.State == ConnectionState.Open)
            {
                conn.Close();
            }

            try
            {
                RequestorBusinessUnit obj_bu = new RequestorBusinessUnit();
                DataTable dtaa = new DataTable();
                obj_bu.requestorbusinessunit_list(dtaa);
                requestorbusinessunit.DataSource = dtaa;
                requestorbusinessunit.DisplayMember = "RequestorBusinessUnit";
                conn.Close();
                requestorbusinessunit.SelectedIndex = -1;
            }
            catch (Exception ab)
            {
                MessageBox.Show("Error Generated Details: " + ab.ToString());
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
                cmd.CommandText = "update dbo.tbl_rejectedcases_dotnet set ReceivedDate=@ReceivedDateparam,ReceivedTime=@ReceivedTimeparam,SubjectLine=@SubjectLineparam,RequestorEmailAddress=@RequestorEmailAddressparam,RequestorBusinessUnit=@RequestorBusinessUnitparam,LastUpdatedBy=@LastUpdatedByparam,MachineName=@MachineNameparam,LastUpdatedTime=@LastUpdatedTimeparam where 1=1 and RequestID=@RequestIDparam";
                cmd.Parameters.AddWithValue("@RequestIDparam", requestid.Text);
                cmd.Parameters.AddWithValue("@ReceivedDateparam", receiveddate.Value.Date);
                cmd.Parameters.AddWithValue("@ReceivedTimeparam", receivedtime.Value.ToLongTimeString());
                cmd.Parameters.AddWithValue("@SubjectLineparam", subjectline.Text);
                cmd.Parameters.AddWithValue("@RequestorEmailAddressparam", requestoremailaddress.Text);
                cmd.Parameters.AddWithValue("@RequestorBusinessUnitparam", requestorbusinessunit.Text);
                cmd.Parameters.AddWithValue("@LastUpdatedByparam", Environment.UserName.ToString());
                cmd.Parameters.AddWithValue("@MachineNameparam", Environment.MachineName.ToString());
                cmd.Parameters.AddWithValue("@LastUpdatedTimeparam", DateTime.Now.ToLocalTime());

                //If Conditions
                if (string.IsNullOrEmpty(subjectline.Text))
                {
                    MessageBox.Show("Please update Email Subject Line");
                }
                else if (string.IsNullOrEmpty(requestoremailaddress.Text))
                {
                    MessageBox.Show("Please update Requestor Email Address");
                }
                else if (string.IsNullOrEmpty(requestorbusinessunit.Text))
                {
                    MessageBox.Show("Please update Requestor Business Unit");
                }
                else if (receiveddate.Text.Trim() == string.Empty)
                {
                    MessageBox.Show("Please update Received Date");
                }
                else if (receivedtime.Text.Trim() == string.Empty)
                {
                    MessageBox.Show("Please update Received Time");
                }
                else if (receiveddate.Value.Date > todaydate.Value.Date)
                {
                    MessageBox.Show("Received Date cannot be greater than Today's date");
                }
                else
                {
                    conn.Open();
                    cmd.Connection = conn;
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Records Updated Successfully");
                    cmd.Parameters.Clear();
                    reset_overall();

                }
            }
            catch (Exception ab)
            {
                MessageBox.Show("Error Generated Details:" + ab.ToString());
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
                conn.Open();
                cmd.Connection = conn;
                cmd.CommandText = "select RequestID,ReceivedDate,ReceivedTime,SubjectLine,RequestorEmailAddress,RequestorBusinessUnit from dbo.tbl_rejectedcases_dotnet with(nolock) where isdeleted = 0 order by requestid asc";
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

        private void reset_Click(object sender, EventArgs e)
        {
            reset_overall();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            string message = "Do you want to update the record?";
            string title = "Message Box";
            MessageBoxButtons buttons = MessageBoxButtons.YesNo;
            DialogResult result = MessageBox.Show(message, title, buttons);
            if (result == DialogResult.Yes)
            {
                if (e.RowIndex >= 0)
                {
                    DataGridViewRow row = this.dataGridView1.Rows[e.RowIndex];
                    requestid.Text = row.Cells["requestIDDataGridViewTextBoxColumn"].Value.ToString();
                    receiveddate.CustomFormat = "dd-MMMM-yyyy";
                    receiveddate.Text = row.Cells["receiveddateDataGridViewTextBoxColumn"].Value.ToString();
                    receivedtime.CustomFormat = "HH:mm:ss";
                    receivedtime.Text = row.Cells["receivedTimeDataGridViewTextBoxColumn"].Value.ToString();
                    subjectline.Text = row.Cells["subjectLineDataGridViewTextBoxColumn"].Value.ToString();
                    requestoremailaddress.Text = row.Cells["requestorEmailAddressDataGridViewTextBoxColumn"].Value.ToString();
                    requestorbusinessunit.Text = row.Cells["requestorBusinessUnitDataGridViewTextBoxColumn"].Value.ToString();
                    insert.Enabled = false;
                    update.Enabled = true;
                }
            }
            else
            {
                requestid.Focus();
            }
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            try
            {
                linkLabel1.LinkVisited = true;
                System.Diagnostics.Process.Start("http://A20-CB-DBSE01P/Reports/report/DRD%20MI%20Mumbai/DRD%20Reports/rpt_SSRS_RejectedCases_RawData_DotNet");
            }
            catch (Exception ab)
            {
                MessageBox.Show("Unable to open link that was clicked. Following are the error generated details" + ab.ToString());
            }
        }


    }
}
