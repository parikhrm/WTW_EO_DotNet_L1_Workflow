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
    class GlobalDirectory
    {
        public void segmentname_list(DataTable dta)
        {
            string connectionstringtxt = "Data Source=A20-CB-DBSE01P;Initial Catalog=DRD;User ID=DRDUsers;Password=24252425";
            SqlCommand cmd = new SqlCommand();
            SqlConnection conn = new SqlConnection();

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
                //cmd.CommandText = "select SegmentName from dbo.tbl_segmentname_dotnet with(nolock) where IsDeleted = 0 order by SegmentName asc";
                cmd.CommandText = "select distinct SegmentName from dbo.vw_Globaldirectory_Upload_New where SegmentName is not null and SegmentName <> '' and SegmentName <> '(blank)' and segmentname in ('Health, Wealth & Career','Corporate','Risk & Broking') order by SegmentName asc";
                sda.SelectCommand = cmd;
                dt = dta;
                sda.Fill(dta);
            }
            catch (Exception ab)
            {
                MessageBox.Show("Error Generated Details : " + ab.ToString());
            }
        }

        public void requestorbusinessunit_list(DataTable dta, string lob_param)
        {
            string connectionstringtxt = "Data Source=A20-CB-DBSE01P;Initial Catalog=DRD;User ID=DRDUsers;Password=24252425";
            SqlCommand cmd = new SqlCommand();
            SqlConnection conn = new SqlConnection();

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
                //cmd.CommandText = "select RequestorBusinessUnit from dbo.vw_kycrdcworkflow_requestorbusinessunit_dotnet order by RequestorBusinessUnit asc";
                cmd.CommandText = "select distinct Business_Unit from dbo.vw_Globaldirectory_Upload_New where Business_Unit is not null and Business_Unit <> '' and Business_Unit <> '(blank)' and lob = @lob and Business_Unit <> 'Unmapped' order by Business_Unit asc";
                cmd.Parameters.AddWithValue("@lob",lob_param);
                sda.SelectCommand = cmd;
                dt = dta;
                sda.Fill(dta);
            }
            catch (Exception ab)
            {
                MessageBox.Show("Error Generated Details : " + ab.ToString());
            }
        }

        public void region_list(DataTable dta)
        {
            string connectionstringtxt = "Data Source=A20-CB-DBSE01P;Initial Catalog=DRD;User ID=DRDUsers;Password=24252425";
            SqlCommand cmd = new SqlCommand();
            SqlConnection conn = new SqlConnection();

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
                //cmd.CommandText = "select SegmentName from dbo.tbl_segmentname_dotnet with(nolock) where IsDeleted = 0 order by SegmentName asc";
                cmd.CommandText = "select distinct Region from dbo.vw_Globaldirectory_Upload_New where Region is not null and Region <> '' and Region <> '(blank)' order by Region asc";
                sda.SelectCommand = cmd;
                dt = dta;
                sda.Fill(dta);
            }
            catch (Exception ab)
            {
                MessageBox.Show("Error Generated Details : " + ab.ToString());
            }
        }

        public void sub_region_list(DataTable dta, string region_param)
        {
            string connectionstringtxt = "Data Source=A20-CB-DBSE01P;Initial Catalog=DRD;User ID=DRDUsers;Password=24252425";
            SqlCommand cmd = new SqlCommand();
            SqlConnection conn = new SqlConnection();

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
                //cmd.CommandText = "select SegmentName from dbo.tbl_segmentname_dotnet with(nolock) where IsDeleted = 0 order by SegmentName asc";
                cmd.CommandText = "select distinct Sub_Region_New from dbo.vw_Globaldirectory_Upload_New where Sub_Region_New is not null and Sub_Region_New <> '' and Sub_Region_New <> '(blank)' and region = @region  order by Sub_Region_New asc";
                cmd.Parameters.AddWithValue("@region",region_param);
                sda.SelectCommand = cmd;
                dt = dta;
                sda.Fill(dta);
            }
            catch (Exception ab)
            {
                MessageBox.Show("Error Generated Details : " + ab.ToString());
            }
        }

        public void lob_list(DataTable dta,string segment)
        {
            string connectionstringtxt = "Data Source=A20-CB-DBSE01P;Initial Catalog=DRD;User ID=DRDUsers;Password=24252425";
            SqlCommand cmd = new SqlCommand();
            SqlConnection conn = new SqlConnection();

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
                //cmd.CommandText = "select SegmentName from dbo.tbl_segmentname_dotnet with(nolock) where IsDeleted = 0 order by SegmentName asc";
                cmd.CommandText = "select distinct LOB from dbo.vw_Globaldirectory_Upload_New where LOB is not null and LOB <> '' and LOB <> '(blank)' and segmentname = @segmentname and lob <> 'unmapped' order by LOB asc";
                cmd.Parameters.AddWithValue("@segmentname",segment);
                sda.SelectCommand = cmd;
                dt = dta;
                sda.Fill(dta);
            }
            catch (Exception ab)
            {
                MessageBox.Show("Error Generated Details : " + ab.ToString());
            }
        }

        public void country_list(DataTable dta,string subregion_param)
        {
            string connectionstringtxt = "Data Source=A20-CB-DBSE01P;Initial Catalog=DRD;User ID=DRDUsers;Password=24252425";
            SqlCommand cmd = new SqlCommand();
            SqlConnection conn = new SqlConnection();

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
                //cmd.CommandText = "select SegmentName from dbo.tbl_segmentname_dotnet with(nolock) where IsDeleted = 0 order by SegmentName asc";
                cmd.CommandText = "select distinct Country from dbo.vw_Globaldirectory_Upload_New where Country is not null and Country <> '' and Country <> '(blank)' and [Sub_Region_New] = @subregionnew order by Country asc";
                cmd.Parameters.AddWithValue("@subregionnew",subregion_param);
                sda.SelectCommand = cmd;
                dt = dta;
                sda.Fill(dta);
            }
            catch (Exception ab)
            {
                MessageBox.Show("Error Generated Details : " + ab.ToString());
            }
        }
    }
}
