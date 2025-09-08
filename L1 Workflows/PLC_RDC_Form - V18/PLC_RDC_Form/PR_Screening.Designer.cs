namespace PLC_RDC_Form
{
    partial class PR_Screening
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
            this.button1 = new System.Windows.Forms.Button();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.bulkupload = new System.Windows.Forms.Button();
            this.reset = new System.Windows.Forms.Button();
            this.update = new System.Windows.Forms.Button();
            this.insert = new System.Windows.Forms.Button();
            this.keywords = new System.Windows.Forms.ComboBox();
            this.volumes = new System.Windows.Forms.NumericUpDown();
            this.doneby = new System.Windows.Forms.ComboBox();
            this.label9 = new System.Windows.Forms.Label();
            this.screeningresults = new System.Windows.Forms.ComboBox();
            this.caseid = new System.Windows.Forms.TextBox();
            this.namescreened = new System.Windows.Forms.TextBox();
            this.screeningdate = new System.Windows.Forms.DateTimePicker();
            this.type = new System.Windows.Forms.ComboBox();
            this.id = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.searchby_namescreened = new System.Windows.Forms.TextBox();
            this.label10 = new System.Windows.Forms.Label();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.txtID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.txtType = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.txtScreeningDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.txtNameScreened = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.txtCaseID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.txtScreeningResults = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.txtKeyWords = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.txtDoneBy = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.txtVolumes = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.volumes)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.button1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.Location = new System.Drawing.Point(12, 3);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(132, 34);
            this.button1.TabIndex = 2;
            this.button1.Text = "Home Page";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.bulkupload);
            this.groupBox1.Controls.Add(this.reset);
            this.groupBox1.Controls.Add(this.update);
            this.groupBox1.Controls.Add(this.insert);
            this.groupBox1.Controls.Add(this.keywords);
            this.groupBox1.Controls.Add(this.volumes);
            this.groupBox1.Controls.Add(this.doneby);
            this.groupBox1.Controls.Add(this.label9);
            this.groupBox1.Controls.Add(this.screeningresults);
            this.groupBox1.Controls.Add(this.caseid);
            this.groupBox1.Controls.Add(this.namescreened);
            this.groupBox1.Controls.Add(this.screeningdate);
            this.groupBox1.Controls.Add(this.type);
            this.groupBox1.Controls.Add(this.id);
            this.groupBox1.Controls.Add(this.label8);
            this.groupBox1.Controls.Add(this.label7);
            this.groupBox1.Controls.Add(this.label6);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Location = new System.Drawing.Point(12, 43);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(1543, 266);
            this.groupBox1.TabIndex = 3;
            this.groupBox1.TabStop = false;
            // 
            // bulkupload
            // 
            this.bulkupload.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bulkupload.Location = new System.Drawing.Point(502, 187);
            this.bulkupload.Name = "bulkupload";
            this.bulkupload.Size = new System.Drawing.Size(165, 46);
            this.bulkupload.TabIndex = 5;
            this.bulkupload.Text = "Bulk Upload";
            this.bulkupload.UseVisualStyleBackColor = true;
            this.bulkupload.Click += new System.EventHandler(this.bulkupload_Click);
            // 
            // reset
            // 
            this.reset.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.reset.Location = new System.Drawing.Point(364, 187);
            this.reset.Name = "reset";
            this.reset.Size = new System.Drawing.Size(119, 46);
            this.reset.TabIndex = 20;
            this.reset.Text = "Reset";
            this.reset.UseVisualStyleBackColor = true;
            this.reset.Click += new System.EventHandler(this.reset_Click);
            // 
            // update
            // 
            this.update.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.update.Location = new System.Drawing.Point(211, 187);
            this.update.Name = "update";
            this.update.Size = new System.Drawing.Size(119, 46);
            this.update.TabIndex = 19;
            this.update.Text = "Update";
            this.update.UseVisualStyleBackColor = true;
            this.update.Click += new System.EventHandler(this.update_Click);
            // 
            // insert
            // 
            this.insert.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.insert.Location = new System.Drawing.Point(59, 187);
            this.insert.Name = "insert";
            this.insert.Size = new System.Drawing.Size(119, 46);
            this.insert.TabIndex = 18;
            this.insert.Text = "Insert";
            this.insert.UseVisualStyleBackColor = true;
            this.insert.Click += new System.EventHandler(this.insert_Click);
            // 
            // keywords
            // 
            this.keywords.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.keywords.FormattingEnabled = true;
            this.keywords.Location = new System.Drawing.Point(123, 135);
            this.keywords.Name = "keywords";
            this.keywords.Size = new System.Drawing.Size(222, 28);
            this.keywords.TabIndex = 13;
            // 
            // volumes
            // 
            this.volumes.Location = new System.Drawing.Point(1156, 122);
            this.volumes.Name = "volumes";
            this.volumes.Size = new System.Drawing.Size(120, 26);
            this.volumes.TabIndex = 17;
            this.volumes.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // doneby
            // 
            this.doneby.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.doneby.FormattingEnabled = true;
            this.doneby.Location = new System.Drawing.Point(622, 135);
            this.doneby.Name = "doneby";
            this.doneby.Size = new System.Drawing.Size(205, 28);
            this.doneby.TabIndex = 15;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(1018, 129);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(71, 20);
            this.label9.TabIndex = 16;
            this.label9.Text = "Volumes";
            // 
            // screeningresults
            // 
            this.screeningresults.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.screeningresults.FormattingEnabled = true;
            this.screeningresults.Location = new System.Drawing.Point(1156, 71);
            this.screeningresults.Name = "screeningresults";
            this.screeningresults.Size = new System.Drawing.Size(258, 28);
            this.screeningresults.TabIndex = 11;
            // 
            // caseid
            // 
            this.caseid.Location = new System.Drawing.Point(622, 71);
            this.caseid.Name = "caseid";
            this.caseid.Size = new System.Drawing.Size(220, 26);
            this.caseid.TabIndex = 9;
            // 
            // namescreened
            // 
            this.namescreened.Location = new System.Drawing.Point(123, 71);
            this.namescreened.Multiline = true;
            this.namescreened.Name = "namescreened";
            this.namescreened.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.namescreened.Size = new System.Drawing.Size(336, 40);
            this.namescreened.TabIndex = 7;
            // 
            // screeningdate
            // 
            this.screeningdate.CustomFormat = " ";
            this.screeningdate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.screeningdate.Location = new System.Drawing.Point(1156, 26);
            this.screeningdate.Name = "screeningdate";
            this.screeningdate.Size = new System.Drawing.Size(266, 26);
            this.screeningdate.TabIndex = 5;
            this.screeningdate.ValueChanged += new System.EventHandler(this.screeningdate_ValueChanged);
            this.screeningdate.KeyDown += new System.Windows.Forms.KeyEventHandler(this.screeningdate_KeyDown);
            // 
            // type
            // 
            this.type.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.type.FormattingEnabled = true;
            this.type.Location = new System.Drawing.Point(622, 26);
            this.type.Name = "type";
            this.type.Size = new System.Drawing.Size(251, 28);
            this.type.TabIndex = 3;
            // 
            // id
            // 
            this.id.Location = new System.Drawing.Point(123, 28);
            this.id.Name = "id";
            this.id.Size = new System.Drawing.Size(165, 26);
            this.id.TabIndex = 1;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(511, 135);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(70, 20);
            this.label8.TabIndex = 14;
            this.label8.Text = "Done By";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(24, 135);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(85, 20);
            this.label7.TabIndex = 12;
            this.label7.Text = "Key Words";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(1014, 71);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(81, 40);
            this.label6.TabIndex = 10;
            this.label6.Text = "Screening\r\nResults";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(508, 71);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(67, 20);
            this.label5.TabIndex = 8;
            this.label5.Text = "Case ID";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(24, 71);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(78, 40);
            this.label4.TabIndex = 6;
            this.label4.Text = "Name\r\nScreened";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(1014, 26);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(120, 20);
            this.label3.TabIndex = 4;
            this.label3.Text = "Screening Date";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(508, 26);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(43, 20);
            this.label2.TabIndex = 2;
            this.label2.Text = "Type";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(24, 26);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(26, 20);
            this.label1.TabIndex = 0;
            this.label1.Text = "ID";
            // 
            // searchby_namescreened
            // 
            this.searchby_namescreened.Location = new System.Drawing.Point(210, 323);
            this.searchby_namescreened.Name = "searchby_namescreened";
            this.searchby_namescreened.Size = new System.Drawing.Size(323, 26);
            this.searchby_namescreened.TabIndex = 6;
            this.searchby_namescreened.TextChanged += new System.EventHandler(this.searchby_namescreened_TextChanged);
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(266, 359);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(193, 20);
            this.label10.TabIndex = 5;
            this.label10.Text = "SearchBy NameScreened";
            // 
            // dataGridView1
            // 
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.AllowUserToDeleteRows = false;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.txtID,
            this.txtType,
            this.txtScreeningDate,
            this.txtNameScreened,
            this.txtCaseID,
            this.txtScreeningResults,
            this.txtKeyWords,
            this.txtDoneBy,
            this.txtVolumes});
            this.dataGridView1.Location = new System.Drawing.Point(12, 397);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.ReadOnly = true;
            this.dataGridView1.RowTemplate.Height = 28;
            this.dataGridView1.Size = new System.Drawing.Size(1543, 445);
            this.dataGridView1.TabIndex = 7;
            this.dataGridView1.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
            // 
            // txtID
            // 
            this.txtID.DataPropertyName = "ID";
            this.txtID.HeaderText = "ID";
            this.txtID.Name = "txtID";
            this.txtID.ReadOnly = true;
            // 
            // txtType
            // 
            this.txtType.DataPropertyName = "Type";
            this.txtType.HeaderText = "Type";
            this.txtType.Name = "txtType";
            this.txtType.ReadOnly = true;
            // 
            // txtScreeningDate
            // 
            this.txtScreeningDate.DataPropertyName = "ScreeningDate";
            this.txtScreeningDate.HeaderText = "ScreeningDate";
            this.txtScreeningDate.Name = "txtScreeningDate";
            this.txtScreeningDate.ReadOnly = true;
            // 
            // txtNameScreened
            // 
            this.txtNameScreened.DataPropertyName = "NameScreened";
            this.txtNameScreened.HeaderText = "NameScreened";
            this.txtNameScreened.Name = "txtNameScreened";
            this.txtNameScreened.ReadOnly = true;
            // 
            // txtCaseID
            // 
            this.txtCaseID.DataPropertyName = "CaseID";
            this.txtCaseID.HeaderText = "CaseID";
            this.txtCaseID.Name = "txtCaseID";
            this.txtCaseID.ReadOnly = true;
            // 
            // txtScreeningResults
            // 
            this.txtScreeningResults.DataPropertyName = "ScreeningResults";
            this.txtScreeningResults.HeaderText = "ScreeningResults";
            this.txtScreeningResults.Name = "txtScreeningResults";
            this.txtScreeningResults.ReadOnly = true;
            // 
            // txtKeyWords
            // 
            this.txtKeyWords.DataPropertyName = "KeyWords";
            this.txtKeyWords.HeaderText = "KeyWords";
            this.txtKeyWords.Name = "txtKeyWords";
            this.txtKeyWords.ReadOnly = true;
            // 
            // txtDoneBy
            // 
            this.txtDoneBy.DataPropertyName = "DoneBy";
            this.txtDoneBy.HeaderText = "DoneBy";
            this.txtDoneBy.Name = "txtDoneBy";
            this.txtDoneBy.ReadOnly = true;
            // 
            // txtVolumes
            // 
            this.txtVolumes.DataPropertyName = "Volumes";
            this.txtVolumes.HeaderText = "Volumes";
            this.txtVolumes.Name = "txtVolumes";
            this.txtVolumes.ReadOnly = true;
            // 
            // PR_Screening
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.ClientSize = new System.Drawing.Size(1747, 874);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.searchby_namescreened);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.button1);
            this.Name = "PR_Screening";
            this.Text = "PR_Screening";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.PR_Screening_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.volumes)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button bulkupload;
        private System.Windows.Forms.Button reset;
        private System.Windows.Forms.Button update;
        private System.Windows.Forms.Button insert;
        private System.Windows.Forms.ComboBox keywords;
        private System.Windows.Forms.NumericUpDown volumes;
        private System.Windows.Forms.ComboBox doneby;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.ComboBox screeningresults;
        private System.Windows.Forms.TextBox caseid;
        private System.Windows.Forms.TextBox namescreened;
        private System.Windows.Forms.DateTimePicker screeningdate;
        private System.Windows.Forms.ComboBox type;
        private System.Windows.Forms.TextBox id;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox searchby_namescreened;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.DataGridViewTextBoxColumn txtID;
        private System.Windows.Forms.DataGridViewTextBoxColumn txtType;
        private System.Windows.Forms.DataGridViewTextBoxColumn txtScreeningDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn txtNameScreened;
        private System.Windows.Forms.DataGridViewTextBoxColumn txtCaseID;
        private System.Windows.Forms.DataGridViewTextBoxColumn txtScreeningResults;
        private System.Windows.Forms.DataGridViewTextBoxColumn txtKeyWords;
        private System.Windows.Forms.DataGridViewTextBoxColumn txtDoneBy;
        private System.Windows.Forms.DataGridViewTextBoxColumn txtVolumes;
    }
}