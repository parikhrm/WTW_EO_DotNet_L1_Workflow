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
using System.IO;

namespace PLC_RDC_Form
{
    public partial class BulkUpload : Form
    {
        public string connectionstringtxt = "Data Source=A20-CB-DBSE01P;Initial Catalog=DRD;User ID=DRDUsers;Password=24252425";
        //public string connectionstringtxt = ConfigurationManager.ConnectionStrings["KYC_RDC_Workflow.Properties.Settings.DRDConnectionString"].ConnectionString;
        //string connectionstringtxt = System.Configuration.ConfigurationManager.ConnectionStrings["connection_string"].ConnectionString;
        SqlCommand cmd = new SqlCommand();
        SqlConnection conn = new SqlConnection();

        public BulkUpload()
        {
            InitializeComponent();
        }

        private void BulkUpload_Load(object sender, EventArgs e)
        {
            reset_overall();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Hide();
            Form1 obj_form1 = new Form1();
            obj_form1.Show();
        }

        public void reset_overall()
        {
            excelfilepath.Text = string.Empty;
            excelsheetname.Text = string.Empty;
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
                cmd.CommandType = CommandType.Text;
                cmd.CommandText = "select RequestID,BUName,InboxType,WorkflowType,SegmentName from dbo.tbl_plc_v2_bu_bulkupload_daily_dotnet with(nolock)";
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

        private void button4_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog1 = new OpenFileDialog();
            if (openFileDialog1.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                this.excelfilepath.Text = openFileDialog1.FileName;
            }
        }

        private void button8_Click(object sender, EventArgs e)
        {
            try
            {
                System.Diagnostics.Process.Start("https://wtwonlineap.sharepoint.com/:x:/r/sites/tctnonclient_edskycoms/_layouts/15/Doc.aspx?sourcedoc=%7BE062F0AF-40B8-4DF2-B060-2F327B086D03%7D&file=BulkUpload_Template_PartyLevel.xls&action=default&mobileredirect=true");
            }
            catch (Exception ab)
            {
                MessageBox.Show("Unable to open link that was clicked. Following are the error generated details" + ab.ToString());
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(excelsheetname.Text))
            {
                MessageBox.Show("Please enter excel sheet name");
            }
            else
            {
                string messsage = "Do you want to upload these records?";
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
                        button3.Enabled = true;
                        string pathconn = "Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" + excelfilepath.Text + ";Extended Properties=\"Excel 8.0;HDR=Yes;\";";
                        OleDbConnection conne = new OleDbConnection(pathconn);
                        OleDbDataAdapter da = new OleDbDataAdapter("select * from [" + excelsheetname.Text + "$]", conne);
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        dataGridView1.DataSource = dt;
                    }
                    catch (Exception ab)
                    {
                        MessageBox.Show("Rows Uploaded Unsuccessfully");
                        MessageBox.Show("Error Generated Details :" + ab.ToString());
                    }
                }
                else
                {
                    excelfilepath.Focus();
                }
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            if (dataGridView1.RowCount > 0)
            {
                string messsage = "Do you want to upload these records in the final table?";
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
                        conn.ConnectionString = connectionstringtxt;
                        cmd.Connection = conn;
                        conn.Open();
                        cmd.CommandType = CommandType.Text;
                        cmd.CommandText = "truncate table dbo.tbl_plc_v2_bu_bulkupload_daily_dotnet";
                        cmd.ExecuteNonQuery();
                        conn.Close();

                        string pathconn = "Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" + excelfilepath.Text + ";Extended Properties=\"Excel 8.0;HDR=Yes;\";";
                        OleDbConnection conne = new OleDbConnection(pathconn);
                        OleDbDataAdapter da = new OleDbDataAdapter("select * from [" + excelsheetname.Text + "$]", conne);
                        DataTable dt = new DataTable();
                        da.Fill(dt);

                        using (SqlBulkCopy sqlbulkcopy = new SqlBulkCopy(conn))
                        {
                            sqlbulkcopy.DestinationTableName = "dbo.tbl_plc_v2_bu_bulkupload_daily_dotnet";
                            sqlbulkcopy.ColumnMappings.Add("RequestID", "RequestID");
                            sqlbulkcopy.ColumnMappings.Add("BUName", "BUName");
                            sqlbulkcopy.ColumnMappings.Add("InboxType", "InboxType");
                            sqlbulkcopy.ColumnMappings.Add("WorkflowType", "WorkflowType");
                            sqlbulkcopy.ColumnMappings.Add("SegmentName","SegmentName");
                            sqlbulkcopy.ColumnMappings.Add("Region", "Region");
                            sqlbulkcopy.ColumnMappings.Add("SubRegion", "SubRegion");
                            sqlbulkcopy.ColumnMappings.Add("LOB", "LOB");
                            sqlbulkcopy.ColumnMappings.Add("Country", "Country");
                            conn.Open();
                            sqlbulkcopy.WriteToServer(dt);
                            conn.Close();
                        }

                        conn.Open();
                        cmd.Parameters.Clear();
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.CommandText = "dbo.usp_plc_v2_bu_bulkupload_dotnet";
                        cmd.Parameters.AddWithValue("@LastUpdatedBy", Environment.UserName.ToString());
                        cmd.Parameters.AddWithValue("@LastUpdatedDateTime", DateTime.Now.ToLocalTime());
                        cmd.Parameters.Add("@Message", SqlDbType.NVarChar, 4000);
                        cmd.Parameters["@Message"].Direction = ParameterDirection.Output;
                        cmd.ExecuteNonQuery();
                        string uploadmessage = cmd.Parameters["@Message"].Value.ToString();
                        MessageBox.Show("" + uploadmessage.ToString());
                        conn.Close();
                        cmd.Parameters.Clear();
                        reset_overall();
                        conn.Close();
                    }


                    catch (Exception ab)
                    {
                        MessageBox.Show("Rows uploaded unsuccessfully into final table");
                        if (conn.State == ConnectionState.Open)
                        {
                            conn.Close();
                        }
                        datagridview_display_overall();
                        MessageBox.Show("Error Generated Details :" + ab.ToString());
                    }
                }
                else
                {
                    excelfilepath.Focus();
                }
            }
            else
            {
                MessageBox.Show("There are no records to be uploaded");
            }
        }

        private void reset_Click(object sender, EventArgs e)
        {
            reset_overall();
        }

    
    }
}
