namespace PLC_RDC_Form
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.requestid_party = new System.Windows.Forms.TextBox();
            this.inboxtype = new System.Windows.Forms.ComboBox();
            this.requestorbusinessunit = new System.Windows.Forms.ComboBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.compliance_approver_list_combobox = new System.Windows.Forms.ComboBox();
            this.label11 = new System.Windows.Forms.Label();
            this.compliance_approver_list = new System.Windows.Forms.TextBox();
            this.smso_required = new System.Windows.Forms.ComboBox();
            this.label10 = new System.Windows.Forms.Label();
            this.queryreceivedtime = new System.Windows.Forms.DateTimePicker();
            this.queryreceiveddate = new System.Windows.Forms.DateTimePicker();
            this.queryraisedtime = new System.Windows.Forms.DateTimePicker();
            this.queryraiseddate = new System.Windows.Forms.DateTimePicker();
            this.label25 = new System.Windows.Forms.Label();
            this.label24 = new System.Windows.Forms.Label();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.datagridview_globaldirectory = new System.Windows.Forms.DataGridView();
            this.txtRequestorEmailAddress = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.txtSegmentName1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.txtRegion1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.txtSubRegion1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.txtLOB1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.txtBUName1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.txtCountry1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.searchby_requestoremailaddress = new System.Windows.Forms.TextBox();
            this.label9 = new System.Windows.Forms.Label();
            this.country = new System.Windows.Forms.ComboBox();
            this.label8 = new System.Windows.Forms.Label();
            this.lob = new System.Windows.Forms.ComboBox();
            this.label7 = new System.Windows.Forms.Label();
            this.subregion = new System.Windows.Forms.ComboBox();
            this.region = new System.Windows.Forms.ComboBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.segmentname = new System.Windows.Forms.ComboBox();
            this.label26 = new System.Windows.Forms.Label();
            this.insert_party = new System.Windows.Forms.Button();
            this.update_party = new System.Windows.Forms.Button();
            this.reset_party = new System.Windows.Forms.Button();
            this.workflowtype_party = new System.Windows.Forms.ComboBox();
            this.label6 = new System.Windows.Forms.Label();
            this.id_party = new System.Windows.Forms.TextBox();
            this.searchby_requestid_party = new System.Windows.Forms.TextBox();
            this.label15 = new System.Windows.Forms.Label();
            this.datagridview_party = new System.Windows.Forms.DataGridView();
            this.txtID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.txtWorkflowType = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.txtRequestID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.txtInboxType = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.txtSegmentName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.txtRegion = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.txtSubRegion = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.txtLOB = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.txtBUName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.txtCountry = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.txtQueryRaisedDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.txtQueryRaisedTime = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.txtQueryReceivedDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.txtQueryReceivedTime = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.adminlevel = new System.Windows.Forms.ComboBox();
            this.label17 = new System.Windows.Forms.Label();
            this.linkLabel1 = new System.Windows.Forms.LinkLabel();
            this.button5 = new System.Windows.Forms.Button();
            this.linkLabel2 = new System.Windows.Forms.LinkLabel();
            this.todaysdate = new System.Windows.Forms.DateTimePicker();
            this.bulkupload = new System.Windows.Forms.Button();
            this.bt_principlelevel = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.button3 = new System.Windows.Forms.Button();
            this.button4 = new System.Windows.Forms.Button();
            this.button6 = new System.Windows.Forms.Button();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.datagridview_globaldirectory)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.datagridview_party)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(408, 27);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(87, 20);
            this.label1.TabIndex = 2;
            this.label1.Text = "RequestID";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(777, 30);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(82, 20);
            this.label2.TabIndex = 4;
            this.label2.Text = "Inbox type";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(1258, 89);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(107, 40);
            this.label3.TabIndex = 14;
            this.label3.Text = "Requestor \r\nBusiness Unit";
            // 
            // requestid_party
            // 
            this.requestid_party.Location = new System.Drawing.Point(530, 27);
            this.requestid_party.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.requestid_party.Name = "requestid_party";
            this.requestid_party.Size = new System.Drawing.Size(228, 26);
            this.requestid_party.TabIndex = 3;
            // 
            // inboxtype
            // 
            this.inboxtype.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.inboxtype.FormattingEnabled = true;
            this.inboxtype.Location = new System.Drawing.Point(897, 30);
            this.inboxtype.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.inboxtype.Name = "inboxtype";
            this.inboxtype.Size = new System.Drawing.Size(368, 28);
            this.inboxtype.TabIndex = 5;
            // 
            // requestorbusinessunit
            // 
            this.requestorbusinessunit.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.requestorbusinessunit.FormattingEnabled = true;
            this.requestorbusinessunit.Location = new System.Drawing.Point(1365, 89);
            this.requestorbusinessunit.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.requestorbusinessunit.Name = "requestorbusinessunit";
            this.requestorbusinessunit.Size = new System.Drawing.Size(345, 28);
            this.requestorbusinessunit.TabIndex = 15;
            this.requestorbusinessunit.SelectedIndexChanged += new System.EventHandler(this.requestorbusinessunit_SelectedIndexChanged);
            this.requestorbusinessunit.TextUpdate += new System.EventHandler(this.requestorbusinessunit_TextUpdate);
            this.requestorbusinessunit.Leave += new System.EventHandler(this.requestorbusinessunit_Leave);
            this.requestorbusinessunit.MouseLeave += new System.EventHandler(this.requestorbusinessunit_MouseLeave);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.compliance_approver_list_combobox);
            this.groupBox1.Controls.Add(this.label11);
            this.groupBox1.Controls.Add(this.compliance_approver_list);
            this.groupBox1.Controls.Add(this.smso_required);
            this.groupBox1.Controls.Add(this.label10);
            this.groupBox1.Controls.Add(this.queryreceivedtime);
            this.groupBox1.Controls.Add(this.queryreceiveddate);
            this.groupBox1.Controls.Add(this.queryraisedtime);
            this.groupBox1.Controls.Add(this.queryraiseddate);
            this.groupBox1.Controls.Add(this.label25);
            this.groupBox1.Controls.Add(this.label24);
            this.groupBox1.Controls.Add(this.groupBox2);
            this.groupBox1.Controls.Add(this.country);
            this.groupBox1.Controls.Add(this.label8);
            this.groupBox1.Controls.Add(this.lob);
            this.groupBox1.Controls.Add(this.label7);
            this.groupBox1.Controls.Add(this.subregion);
            this.groupBox1.Controls.Add(this.region);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.segmentname);
            this.groupBox1.Controls.Add(this.label26);
            this.groupBox1.Controls.Add(this.insert_party);
            this.groupBox1.Controls.Add(this.update_party);
            this.groupBox1.Controls.Add(this.reset_party);
            this.groupBox1.Controls.Add(this.workflowtype_party);
            this.groupBox1.Controls.Add(this.label6);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.requestorbusinessunit);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.inboxtype);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.requestid_party);
            this.groupBox1.Location = new System.Drawing.Point(12, 53);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.groupBox1.Size = new System.Drawing.Size(1716, 645);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Party Level";
            this.groupBox1.Enter += new System.EventHandler(this.groupBox1_Enter);
            this.groupBox1.MouseHover += new System.EventHandler(this.groupBox1_MouseHover);
            // 
            // compliance_approver_list_combobox
            // 
            this.compliance_approver_list_combobox.FormattingEnabled = true;
            this.compliance_approver_list_combobox.Location = new System.Drawing.Point(1064, 207);
            this.compliance_approver_list_combobox.Name = "compliance_approver_list_combobox";
            this.compliance_approver_list_combobox.Size = new System.Drawing.Size(121, 28);
            this.compliance_approver_list_combobox.TabIndex = 39;
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(307, 207);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(189, 20);
            this.label11.TabIndex = 38;
            this.label11.Text = "Compliance Approver List";
            // 
            // compliance_approver_list
            // 
            this.compliance_approver_list.Location = new System.Drawing.Point(514, 207);
            this.compliance_approver_list.Multiline = true;
            this.compliance_approver_list.Name = "compliance_approver_list";
            this.compliance_approver_list.Size = new System.Drawing.Size(526, 100);
            this.compliance_approver_list.TabIndex = 37;
            // 
            // smso_required
            // 
            this.smso_required.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.smso_required.FormattingEnabled = true;
            this.smso_required.Items.AddRange(new object[] {
            "Yes",
            "No"});
            this.smso_required.Location = new System.Drawing.Point(150, 207);
            this.smso_required.Name = "smso_required";
            this.smso_required.Size = new System.Drawing.Size(121, 28);
            this.smso_required.TabIndex = 36;
            this.smso_required.SelectedIndexChanged += new System.EventHandler(this.smso_required_SelectedIndexChanged);
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(6, 207);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(125, 20);
            this.label10.TabIndex = 35;
            this.label10.Text = "SMSO Required";
            // 
            // queryreceivedtime
            // 
            this.queryreceivedtime.CustomFormat = " ";
            this.queryreceivedtime.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.queryreceivedtime.Location = new System.Drawing.Point(1477, 146);
            this.queryreceivedtime.Name = "queryreceivedtime";
            this.queryreceivedtime.ShowUpDown = true;
            this.queryreceivedtime.Size = new System.Drawing.Size(140, 26);
            this.queryreceivedtime.TabIndex = 23;
            this.queryreceivedtime.KeyDown += new System.Windows.Forms.KeyEventHandler(this.queryreceivedtime_KeyDown);
            this.queryreceivedtime.MouseDown += new System.Windows.Forms.MouseEventHandler(this.queryreceivedtime_MouseDown);
            // 
            // queryreceiveddate
            // 
            this.queryreceiveddate.CustomFormat = " ";
            this.queryreceiveddate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.queryreceiveddate.Location = new System.Drawing.Point(1245, 146);
            this.queryreceiveddate.Name = "queryreceiveddate";
            this.queryreceiveddate.Size = new System.Drawing.Size(224, 26);
            this.queryreceiveddate.TabIndex = 22;
            this.queryreceiveddate.ValueChanged += new System.EventHandler(this.queryreceiveddate_ValueChanged);
            this.queryreceiveddate.KeyDown += new System.Windows.Forms.KeyEventHandler(this.queryreceiveddate_KeyDown);
            // 
            // queryraisedtime
            // 
            this.queryraisedtime.CustomFormat = " ";
            this.queryraisedtime.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.queryraisedtime.Location = new System.Drawing.Point(840, 146);
            this.queryraisedtime.Name = "queryraisedtime";
            this.queryraisedtime.ShowUpDown = true;
            this.queryraisedtime.Size = new System.Drawing.Size(141, 26);
            this.queryraisedtime.TabIndex = 20;
            this.queryraisedtime.KeyDown += new System.Windows.Forms.KeyEventHandler(this.queryraisedtime_KeyDown);
            this.queryraisedtime.MouseDown += new System.Windows.Forms.MouseEventHandler(this.queryraisedtime_MouseDown);
            // 
            // queryraiseddate
            // 
            this.queryraiseddate.CustomFormat = " ";
            this.queryraiseddate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.queryraiseddate.Location = new System.Drawing.Point(610, 146);
            this.queryraiseddate.Name = "queryraiseddate";
            this.queryraiseddate.Size = new System.Drawing.Size(224, 26);
            this.queryraiseddate.TabIndex = 19;
            this.queryraiseddate.ValueChanged += new System.EventHandler(this.queryraiseddate_ValueChanged);
            this.queryraiseddate.KeyDown += new System.Windows.Forms.KeyEventHandler(this.queryraiseddate_KeyDown);
            // 
            // label25
            // 
            this.label25.AutoSize = true;
            this.label25.Location = new System.Drawing.Point(1020, 146);
            this.label25.Name = "label25";
            this.label25.Size = new System.Drawing.Size(208, 40);
            this.label25.TabIndex = 21;
            this.label25.Text = "Query Received Date/\r\nInvestigation Received Date";
            // 
            // label24
            // 
            this.label24.AutoSize = true;
            this.label24.Location = new System.Drawing.Point(418, 146);
            this.label24.Name = "label24";
            this.label24.Size = new System.Drawing.Size(190, 40);
            this.label24.TabIndex = 18;
            this.label24.Text = "Query Sent Date/\r\nInvestigation Placed Date";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.datagridview_globaldirectory);
            this.groupBox2.Controls.Add(this.searchby_requestoremailaddress);
            this.groupBox2.Controls.Add(this.label9);
            this.groupBox2.Location = new System.Drawing.Point(477, 340);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(1192, 289);
            this.groupBox2.TabIndex = 34;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Search Global Directory";
            // 
            // datagridview_globaldirectory
            // 
            this.datagridview_globaldirectory.AllowUserToAddRows = false;
            this.datagridview_globaldirectory.AllowUserToDeleteRows = false;
            this.datagridview_globaldirectory.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.datagridview_globaldirectory.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.txtRequestorEmailAddress,
            this.txtSegmentName1,
            this.txtRegion1,
            this.txtSubRegion1,
            this.txtLOB1,
            this.txtBUName1,
            this.txtCountry1});
            this.datagridview_globaldirectory.Location = new System.Drawing.Point(29, 87);
            this.datagridview_globaldirectory.Name = "datagridview_globaldirectory";
            this.datagridview_globaldirectory.ReadOnly = true;
            this.datagridview_globaldirectory.RowTemplate.Height = 28;
            this.datagridview_globaldirectory.Size = new System.Drawing.Size(1071, 196);
            this.datagridview_globaldirectory.TabIndex = 34;
            this.datagridview_globaldirectory.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.datagridview_globaldirectory_CellContentClick);
            // 
            // txtRequestorEmailAddress
            // 
            this.txtRequestorEmailAddress.DataPropertyName = "Requestor_Email_address";
            this.txtRequestorEmailAddress.HeaderText = "RequestorEmailAddress";
            this.txtRequestorEmailAddress.Name = "txtRequestorEmailAddress";
            this.txtRequestorEmailAddress.ReadOnly = true;
            this.txtRequestorEmailAddress.Width = 200;
            // 
            // txtSegmentName1
            // 
            this.txtSegmentName1.DataPropertyName = "SegmentName";
            this.txtSegmentName1.HeaderText = "SegmentName";
            this.txtSegmentName1.Name = "txtSegmentName1";
            this.txtSegmentName1.ReadOnly = true;
            this.txtSegmentName1.Width = 150;
            // 
            // txtRegion1
            // 
            this.txtRegion1.DataPropertyName = "Region";
            this.txtRegion1.HeaderText = "Region";
            this.txtRegion1.Name = "txtRegion1";
            this.txtRegion1.ReadOnly = true;
            // 
            // txtSubRegion1
            // 
            this.txtSubRegion1.DataPropertyName = "Sub_Region_New";
            this.txtSubRegion1.HeaderText = "SubRegion";
            this.txtSubRegion1.Name = "txtSubRegion1";
            this.txtSubRegion1.ReadOnly = true;
            // 
            // txtLOB1
            // 
            this.txtLOB1.DataPropertyName = "LOB";
            this.txtLOB1.HeaderText = "LOB";
            this.txtLOB1.Name = "txtLOB1";
            this.txtLOB1.ReadOnly = true;
            // 
            // txtBUName1
            // 
            this.txtBUName1.DataPropertyName = "Business_Unit";
            this.txtBUName1.HeaderText = "BUName";
            this.txtBUName1.Name = "txtBUName1";
            this.txtBUName1.ReadOnly = true;
            // 
            // txtCountry1
            // 
            this.txtCountry1.DataPropertyName = "Country";
            this.txtCountry1.HeaderText = "Country";
            this.txtCountry1.Name = "txtCountry1";
            this.txtCountry1.ReadOnly = true;
            // 
            // searchby_requestoremailaddress
            // 
            this.searchby_requestoremailaddress.Location = new System.Drawing.Point(190, 20);
            this.searchby_requestoremailaddress.Name = "searchby_requestoremailaddress";
            this.searchby_requestoremailaddress.Size = new System.Drawing.Size(434, 26);
            this.searchby_requestoremailaddress.TabIndex = 33;
            this.searchby_requestoremailaddress.TextChanged += new System.EventHandler(this.searchby_requestoremailaddress_TextChanged);
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(267, 55);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(265, 20);
            this.label9.TabIndex = 32;
            this.label9.Text = "Search by Requestor Email Address";
            // 
            // country
            // 
            this.country.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.country.FormattingEnabled = true;
            this.country.Location = new System.Drawing.Point(93, 143);
            this.country.Name = "country";
            this.country.Size = new System.Drawing.Size(303, 28);
            this.country.TabIndex = 17;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(6, 143);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(64, 20);
            this.label8.TabIndex = 16;
            this.label8.Text = "Country";
            // 
            // lob
            // 
            this.lob.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.lob.FormattingEnabled = true;
            this.lob.Location = new System.Drawing.Point(905, 89);
            this.lob.Name = "lob";
            this.lob.Size = new System.Drawing.Size(337, 28);
            this.lob.TabIndex = 13;
            this.lob.SelectedIndexChanged += new System.EventHandler(this.lob_SelectedIndexChanged);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(860, 89);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(41, 20);
            this.label7.TabIndex = 12;
            this.label7.Text = "LOB";
            // 
            // subregion
            // 
            this.subregion.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.subregion.FormattingEnabled = true;
            this.subregion.Location = new System.Drawing.Point(514, 89);
            this.subregion.Name = "subregion";
            this.subregion.Size = new System.Drawing.Size(330, 28);
            this.subregion.TabIndex = 11;
            this.subregion.SelectedIndexChanged += new System.EventHandler(this.subregion_SelectedIndexChanged);
            // 
            // region
            // 
            this.region.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.region.FormattingEnabled = true;
            this.region.Location = new System.Drawing.Point(72, 86);
            this.region.Name = "region";
            this.region.Size = new System.Drawing.Size(306, 28);
            this.region.TabIndex = 9;
            this.region.SelectedIndexChanged += new System.EventHandler(this.region_SelectedIndexChanged);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(402, 89);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(93, 20);
            this.label5.TabIndex = 10;
            this.label5.Text = "Sub Region";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(6, 86);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(60, 20);
            this.label4.TabIndex = 8;
            this.label4.Text = "Region";
            // 
            // segmentname
            // 
            this.segmentname.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.segmentname.FormattingEnabled = true;
            this.segmentname.Location = new System.Drawing.Point(1418, 30);
            this.segmentname.Name = "segmentname";
            this.segmentname.Size = new System.Drawing.Size(292, 28);
            this.segmentname.TabIndex = 7;
            this.segmentname.SelectedIndexChanged += new System.EventHandler(this.segmentname_SelectedIndexChanged);
            // 
            // label26
            // 
            this.label26.AutoSize = true;
            this.label26.Location = new System.Drawing.Point(1290, 30);
            this.label26.Name = "label26";
            this.label26.Size = new System.Drawing.Size(120, 20);
            this.label26.TabIndex = 6;
            this.label26.Text = "Segment Name";
            // 
            // insert_party
            // 
            this.insert_party.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.insert_party.Location = new System.Drawing.Point(6, 349);
            this.insert_party.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.insert_party.Name = "insert_party";
            this.insert_party.Size = new System.Drawing.Size(140, 42);
            this.insert_party.TabIndex = 24;
            this.insert_party.Text = "Insert";
            this.insert_party.UseVisualStyleBackColor = true;
            this.insert_party.Click += new System.EventHandler(this.insert_party_Click);
            // 
            // update_party
            // 
            this.update_party.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.update_party.Location = new System.Drawing.Point(161, 349);
            this.update_party.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.update_party.Name = "update_party";
            this.update_party.Size = new System.Drawing.Size(140, 42);
            this.update_party.TabIndex = 25;
            this.update_party.Text = "Update";
            this.update_party.UseVisualStyleBackColor = true;
            this.update_party.Click += new System.EventHandler(this.update_party_Click);
            // 
            // reset_party
            // 
            this.reset_party.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.reset_party.Location = new System.Drawing.Point(307, 349);
            this.reset_party.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.reset_party.Name = "reset_party";
            this.reset_party.Size = new System.Drawing.Size(140, 42);
            this.reset_party.TabIndex = 26;
            this.reset_party.Text = "Reset";
            this.reset_party.UseVisualStyleBackColor = true;
            this.reset_party.Click += new System.EventHandler(this.reset_party_Click);
            // 
            // workflowtype_party
            // 
            this.workflowtype_party.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.workflowtype_party.FormattingEnabled = true;
            this.workflowtype_party.Location = new System.Drawing.Point(150, 27);
            this.workflowtype_party.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.workflowtype_party.Name = "workflowtype_party";
            this.workflowtype_party.Size = new System.Drawing.Size(228, 28);
            this.workflowtype_party.TabIndex = 1;
            this.workflowtype_party.SelectedIndexChanged += new System.EventHandler(this.workflowtype_party_SelectedIndexChanged);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(6, 27);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(112, 20);
            this.label6.TabIndex = 0;
            this.label6.Text = "Workflow Type";
            // 
            // id_party
            // 
            this.id_party.Location = new System.Drawing.Point(1745, 105);
            this.id_party.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.id_party.Name = "id_party";
            this.id_party.Size = new System.Drawing.Size(100, 26);
            this.id_party.TabIndex = 20;
            // 
            // searchby_requestid_party
            // 
            this.searchby_requestid_party.Location = new System.Drawing.Point(185, 702);
            this.searchby_requestid_party.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.searchby_requestid_party.Name = "searchby_requestid_party";
            this.searchby_requestid_party.Size = new System.Drawing.Size(289, 26);
            this.searchby_requestid_party.TabIndex = 19;
            this.searchby_requestid_party.TextChanged += new System.EventHandler(this.searchby_requestid_party_TextChanged);
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Location = new System.Drawing.Point(8, 702);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(162, 20);
            this.label15.TabIndex = 18;
            this.label15.Text = "Search by RequestID";
            // 
            // datagridview_party
            // 
            this.datagridview_party.AllowUserToAddRows = false;
            this.datagridview_party.AllowUserToDeleteRows = false;
            this.datagridview_party.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.datagridview_party.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.txtID,
            this.txtWorkflowType,
            this.txtRequestID,
            this.txtInboxType,
            this.txtSegmentName,
            this.txtRegion,
            this.txtSubRegion,
            this.txtLOB,
            this.txtBUName,
            this.txtCountry,
            this.txtQueryRaisedDate,
            this.txtQueryRaisedTime,
            this.txtQueryReceivedDate,
            this.txtQueryReceivedTime});
            this.datagridview_party.Location = new System.Drawing.Point(12, 756);
            this.datagridview_party.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.datagridview_party.Name = "datagridview_party";
            this.datagridview_party.ReadOnly = true;
            this.datagridview_party.RowTemplate.Height = 28;
            this.datagridview_party.Size = new System.Drawing.Size(1862, 243);
            this.datagridview_party.TabIndex = 17;
            this.datagridview_party.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.datagridview_party_CellContentClick);
            // 
            // txtID
            // 
            this.txtID.DataPropertyName = "ID";
            this.txtID.HeaderText = "ID";
            this.txtID.Name = "txtID";
            this.txtID.ReadOnly = true;
            this.txtID.Visible = false;
            // 
            // txtWorkflowType
            // 
            this.txtWorkflowType.DataPropertyName = "WorkflowType";
            this.txtWorkflowType.HeaderText = "WorkflowType";
            this.txtWorkflowType.Name = "txtWorkflowType";
            this.txtWorkflowType.ReadOnly = true;
            // 
            // txtRequestID
            // 
            this.txtRequestID.DataPropertyName = "RequestID";
            this.txtRequestID.HeaderText = "RequestID";
            this.txtRequestID.Name = "txtRequestID";
            this.txtRequestID.ReadOnly = true;
            // 
            // txtInboxType
            // 
            this.txtInboxType.DataPropertyName = "InboxType";
            this.txtInboxType.HeaderText = "InboxType";
            this.txtInboxType.Name = "txtInboxType";
            this.txtInboxType.ReadOnly = true;
            this.txtInboxType.Width = 200;
            // 
            // txtSegmentName
            // 
            this.txtSegmentName.DataPropertyName = "SegmentName";
            this.txtSegmentName.HeaderText = "SegmentName";
            this.txtSegmentName.Name = "txtSegmentName";
            this.txtSegmentName.ReadOnly = true;
            this.txtSegmentName.Width = 200;
            // 
            // txtRegion
            // 
            this.txtRegion.DataPropertyName = "Region";
            this.txtRegion.HeaderText = "Region";
            this.txtRegion.Name = "txtRegion";
            this.txtRegion.ReadOnly = true;
            this.txtRegion.Width = 200;
            // 
            // txtSubRegion
            // 
            this.txtSubRegion.DataPropertyName = "SubRegion";
            this.txtSubRegion.HeaderText = "SubRegion";
            this.txtSubRegion.Name = "txtSubRegion";
            this.txtSubRegion.ReadOnly = true;
            this.txtSubRegion.Width = 200;
            // 
            // txtLOB
            // 
            this.txtLOB.DataPropertyName = "LOB";
            this.txtLOB.HeaderText = "LOB";
            this.txtLOB.Name = "txtLOB";
            this.txtLOB.ReadOnly = true;
            this.txtLOB.Width = 200;
            // 
            // txtBUName
            // 
            this.txtBUName.DataPropertyName = "BUName";
            this.txtBUName.HeaderText = "BUName";
            this.txtBUName.Name = "txtBUName";
            this.txtBUName.ReadOnly = true;
            this.txtBUName.Width = 200;
            // 
            // txtCountry
            // 
            this.txtCountry.DataPropertyName = "Country";
            this.txtCountry.HeaderText = "Country";
            this.txtCountry.Name = "txtCountry";
            this.txtCountry.ReadOnly = true;
            this.txtCountry.Width = 200;
            // 
            // txtQueryRaisedDate
            // 
            this.txtQueryRaisedDate.DataPropertyName = "QueryRaisedDate";
            this.txtQueryRaisedDate.HeaderText = "QueryRaisedDate";
            this.txtQueryRaisedDate.Name = "txtQueryRaisedDate";
            this.txtQueryRaisedDate.ReadOnly = true;
            // 
            // txtQueryRaisedTime
            // 
            this.txtQueryRaisedTime.DataPropertyName = "QueryRaisedTime";
            this.txtQueryRaisedTime.HeaderText = "QueryRaisedTime";
            this.txtQueryRaisedTime.Name = "txtQueryRaisedTime";
            this.txtQueryRaisedTime.ReadOnly = true;
            // 
            // txtQueryReceivedDate
            // 
            this.txtQueryReceivedDate.DataPropertyName = "QueryReceivedDate";
            this.txtQueryReceivedDate.HeaderText = "QueryReceivedDate";
            this.txtQueryReceivedDate.Name = "txtQueryReceivedDate";
            this.txtQueryReceivedDate.ReadOnly = true;
            // 
            // txtQueryReceivedTime
            // 
            this.txtQueryReceivedTime.DataPropertyName = "QueryReceivedTime";
            this.txtQueryReceivedTime.HeaderText = "QueryReceivedTime";
            this.txtQueryReceivedTime.Name = "txtQueryReceivedTime";
            this.txtQueryReceivedTime.ReadOnly = true;
            // 
            // adminlevel
            // 
            this.adminlevel.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.adminlevel.FormattingEnabled = true;
            this.adminlevel.Location = new System.Drawing.Point(2012, 12);
            this.adminlevel.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.adminlevel.Name = "adminlevel";
            this.adminlevel.Size = new System.Drawing.Size(240, 28);
            this.adminlevel.TabIndex = 11;
            // 
            // label17
            // 
            this.label17.AutoSize = true;
            this.label17.BackColor = System.Drawing.Color.Purple;
            this.label17.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label17.ForeColor = System.Drawing.Color.White;
            this.label17.Location = new System.Drawing.Point(15, 5);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(347, 46);
            this.label17.TabIndex = 17;
            this.label17.Text = "L1 Workflow Tool";
            // 
            // linkLabel1
            // 
            this.linkLabel1.AutoSize = true;
            this.linkLabel1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.linkLabel1.Location = new System.Drawing.Point(1366, 5);
            this.linkLabel1.Name = "linkLabel1";
            this.linkLabel1.Size = new System.Drawing.Size(258, 40);
            this.linkLabel1.TabIndex = 25;
            this.linkLabel1.TabStop = true;
            this.linkLabel1.Text = "Click here for India Operations \r\nBU Not Mapped cases report";
            this.linkLabel1.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.linkLabel1_LinkClicked);
            // 
            // button5
            // 
            this.button5.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.button5.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button5.ForeColor = System.Drawing.Color.Black;
            this.button5.Location = new System.Drawing.Point(1770, 5);
            this.button5.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.button5.Name = "button5";
            this.button5.Size = new System.Drawing.Size(133, 41);
            this.button5.TabIndex = 26;
            this.button5.Text = "Rejected Cases";
            this.button5.UseVisualStyleBackColor = false;
            this.button5.Click += new System.EventHandler(this.button5_Click);
            // 
            // linkLabel2
            // 
            this.linkLabel2.AutoSize = true;
            this.linkLabel2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.linkLabel2.Location = new System.Drawing.Point(1660, 9);
            this.linkLabel2.Name = "linkLabel2";
            this.linkLabel2.Size = new System.Drawing.Size(89, 20);
            this.linkLabel2.TabIndex = 27;
            this.linkLabel2.TabStop = true;
            this.linkLabel2.Text = "MI Report";
            this.linkLabel2.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.linkLabel2_LinkClicked);
            // 
            // todaysdate
            // 
            this.todaysdate.Location = new System.Drawing.Point(1745, 74);
            this.todaysdate.Name = "todaysdate";
            this.todaysdate.Size = new System.Drawing.Size(44, 26);
            this.todaysdate.TabIndex = 28;
            // 
            // bulkupload
            // 
            this.bulkupload.Location = new System.Drawing.Point(1785, 178);
            this.bulkupload.Name = "bulkupload";
            this.bulkupload.Size = new System.Drawing.Size(118, 38);
            this.bulkupload.TabIndex = 29;
            this.bulkupload.Text = "Bulk Upload";
            this.bulkupload.UseVisualStyleBackColor = true;
            this.bulkupload.Click += new System.EventHandler(this.bulkupload_Click);
            // 
            // bt_principlelevel
            // 
            this.bt_principlelevel.Location = new System.Drawing.Point(383, 5);
            this.bt_principlelevel.Name = "bt_principlelevel";
            this.bt_principlelevel.Size = new System.Drawing.Size(135, 37);
            this.bt_principlelevel.TabIndex = 30;
            this.bt_principlelevel.Text = "Principal Level";
            this.bt_principlelevel.UseVisualStyleBackColor = true;
            this.bt_principlelevel.Click += new System.EventHandler(this.bt_principlelevel_Click);
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(540, 5);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(135, 37);
            this.button1.TabIndex = 31;
            this.button1.Text = "PR Screening";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(686, 5);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(135, 37);
            this.button2.TabIndex = 32;
            this.button2.Text = "PR CRA";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // button3
            // 
            this.button3.Location = new System.Drawing.Point(835, 5);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(155, 37);
            this.button3.TabIndex = 33;
            this.button3.Text = "Synthetic Tracker";
            this.button3.UseVisualStyleBackColor = true;
            this.button3.Click += new System.EventHandler(this.button3_Click);
            // 
            // button4
            // 
            this.button4.Location = new System.Drawing.Point(1003, 5);
            this.button4.Name = "button4";
            this.button4.Size = new System.Drawing.Size(155, 37);
            this.button4.TabIndex = 34;
            this.button4.Text = "PassFort KYC";
            this.button4.UseVisualStyleBackColor = true;
            this.button4.Click += new System.EventHandler(this.button4_Click);
            // 
            // button6
            // 
            this.button6.Location = new System.Drawing.Point(1164, 5);
            this.button6.Name = "button6";
            this.button6.Size = new System.Drawing.Size(155, 37);
            this.button6.TabIndex = 35;
            this.button6.Text = "RDC Bulk Upload";
            this.button6.UseVisualStyleBackColor = true;
            this.button6.Click += new System.EventHandler(this.button6_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.ClientSize = new System.Drawing.Size(1924, 1050);
            this.Controls.Add(this.button6);
            this.Controls.Add(this.button4);
            this.Controls.Add(this.button3);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.bt_principlelevel);
            this.Controls.Add(this.bulkupload);
            this.Controls.Add(this.todaysdate);
            this.Controls.Add(this.linkLabel2);
            this.Controls.Add(this.button5);
            this.Controls.Add(this.linkLabel1);
            this.Controls.Add(this.label17);
            this.Controls.Add(this.id_party);
            this.Controls.Add(this.adminlevel);
            this.Controls.Add(this.searchby_requestid_party);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.label15);
            this.Controls.Add(this.datagridview_party);
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "Form1";
            this.Text = "PLC/RDC Workflow";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.Form1_Load);
            this.Leave += new System.EventHandler(this.Form1_Leave);
            this.MouseHover += new System.EventHandler(this.Form1_MouseHover);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.datagridview_globaldirectory)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.datagridview_party)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox requestid_party;
        private System.Windows.Forms.ComboBox inboxtype;
        private System.Windows.Forms.ComboBox requestorbusinessunit;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.ComboBox workflowtype_party;
        private System.Windows.Forms.ComboBox adminlevel;
        private System.Windows.Forms.Button insert_party;
        private System.Windows.Forms.Button update_party;
        private System.Windows.Forms.Button reset_party;
        private System.Windows.Forms.DataGridView datagridview_party;
        private System.Windows.Forms.TextBox searchby_requestid_party;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.Label label17;
        private System.Windows.Forms.LinkLabel linkLabel1;
        private System.Windows.Forms.Button button5;
        private System.Windows.Forms.LinkLabel linkLabel2;
        private System.Windows.Forms.TextBox id_party;
        private System.Windows.Forms.DateTimePicker todaysdate;
        private System.Windows.Forms.Button bulkupload;
        private System.Windows.Forms.ComboBox segmentname;
        private System.Windows.Forms.Label label26;
        private System.Windows.Forms.Button bt_principlelevel;
        private System.Windows.Forms.ComboBox subregion;
        private System.Windows.Forms.ComboBox region;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ComboBox lob;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.ComboBox country;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox searchby_requestoremailaddress;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.DataGridView datagridview_globaldirectory;
        private System.Windows.Forms.DateTimePicker queryreceivedtime;
        private System.Windows.Forms.DateTimePicker queryreceiveddate;
        private System.Windows.Forms.DateTimePicker queryraisedtime;
        private System.Windows.Forms.DateTimePicker queryraiseddate;
        private System.Windows.Forms.Label label25;
        private System.Windows.Forms.Label label24;
        private System.Windows.Forms.DataGridViewTextBoxColumn txtRequestorEmailAddress;
        private System.Windows.Forms.DataGridViewTextBoxColumn txtSegmentName1;
        private System.Windows.Forms.DataGridViewTextBoxColumn txtRegion1;
        private System.Windows.Forms.DataGridViewTextBoxColumn txtSubRegion1;
        private System.Windows.Forms.DataGridViewTextBoxColumn txtLOB1;
        private System.Windows.Forms.DataGridViewTextBoxColumn txtBUName1;
        private System.Windows.Forms.DataGridViewTextBoxColumn txtCountry1;
        private System.Windows.Forms.DataGridViewTextBoxColumn txtID;
        private System.Windows.Forms.DataGridViewTextBoxColumn txtWorkflowType;
        private System.Windows.Forms.DataGridViewTextBoxColumn txtRequestID;
        private System.Windows.Forms.DataGridViewTextBoxColumn txtInboxType;
        private System.Windows.Forms.DataGridViewTextBoxColumn txtSegmentName;
        private System.Windows.Forms.DataGridViewTextBoxColumn txtRegion;
        private System.Windows.Forms.DataGridViewTextBoxColumn txtSubRegion;
        private System.Windows.Forms.DataGridViewTextBoxColumn txtLOB;
        private System.Windows.Forms.DataGridViewTextBoxColumn txtBUName;
        private System.Windows.Forms.DataGridViewTextBoxColumn txtCountry;
        private System.Windows.Forms.DataGridViewTextBoxColumn txtQueryRaisedDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn txtQueryRaisedTime;
        private System.Windows.Forms.DataGridViewTextBoxColumn txtQueryReceivedDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn txtQueryReceivedTime;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.ComboBox smso_required;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.TextBox compliance_approver_list;
        private System.Windows.Forms.ComboBox compliance_approver_list_combobox;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Button button4;
        private System.Windows.Forms.Button button6;
    }
}

