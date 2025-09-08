namespace PLC_RDC_Form
{
    partial class Form2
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
            this.label5 = new System.Windows.Forms.Label();
            this.requestid = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.reset = new System.Windows.Forms.Button();
            this.update = new System.Windows.Forms.Button();
            this.insert = new System.Windows.Forms.Button();
            this.requestorbusinessunit = new System.Windows.Forms.ComboBox();
            this.requestoremailaddress = new System.Windows.Forms.TextBox();
            this.subjectline = new System.Windows.Forms.TextBox();
            this.receivedtime = new System.Windows.Forms.DateTimePicker();
            this.receiveddate = new System.Windows.Forms.DateTimePicker();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.button1 = new System.Windows.Forms.Button();
            this.isdeleted = new System.Windows.Forms.NumericUpDown();
            this.todaydate = new System.Windows.Forms.DateTimePicker();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.linkLabel1 = new System.Windows.Forms.LinkLabel();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.requestIDDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.receiveddateDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.receivedTimeDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.subjectLineDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.requestorEmailAddressDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.requestorBusinessUnitDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.isdeleted)).BeginInit();
            this.groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.BackColor = System.Drawing.Color.Purple;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.Color.White;
            this.label5.Location = new System.Drawing.Point(495, 22);
            this.label5.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(502, 46);
            this.label5.TabIndex = 11;
            this.label5.Text = "Rejected Cases Template";
            // 
            // requestid
            // 
            this.requestid.Location = new System.Drawing.Point(215, 77);
            this.requestid.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.requestid.Name = "requestid";
            this.requestid.Size = new System.Drawing.Size(148, 26);
            this.requestid.TabIndex = 16;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(7, 77);
            this.label6.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(87, 20);
            this.label6.TabIndex = 15;
            this.label6.Text = "RequestID";
            // 
            // reset
            // 
            this.reset.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.reset.Location = new System.Drawing.Point(385, 659);
            this.reset.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.reset.Name = "reset";
            this.reset.Size = new System.Drawing.Size(142, 68);
            this.reset.TabIndex = 28;
            this.reset.Text = "Reset";
            this.reset.UseVisualStyleBackColor = true;
            this.reset.Click += new System.EventHandler(this.reset_Click);
            // 
            // update
            // 
            this.update.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.update.Location = new System.Drawing.Point(215, 659);
            this.update.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.update.Name = "update";
            this.update.Size = new System.Drawing.Size(142, 68);
            this.update.TabIndex = 27;
            this.update.Text = "Update";
            this.update.UseVisualStyleBackColor = true;
            this.update.Click += new System.EventHandler(this.update_Click);
            // 
            // insert
            // 
            this.insert.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.insert.Location = new System.Drawing.Point(35, 659);
            this.insert.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.insert.Name = "insert";
            this.insert.Size = new System.Drawing.Size(142, 68);
            this.insert.TabIndex = 26;
            this.insert.Text = "Insert";
            this.insert.UseVisualStyleBackColor = true;
            this.insert.Click += new System.EventHandler(this.insert_Click);
            // 
            // requestorbusinessunit
            // 
            this.requestorbusinessunit.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.requestorbusinessunit.FormattingEnabled = true;
            this.requestorbusinessunit.Location = new System.Drawing.Point(215, 522);
            this.requestorbusinessunit.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.requestorbusinessunit.Name = "requestorbusinessunit";
            this.requestorbusinessunit.Size = new System.Drawing.Size(295, 28);
            this.requestorbusinessunit.TabIndex = 25;
            // 
            // requestoremailaddress
            // 
            this.requestoremailaddress.Location = new System.Drawing.Point(215, 391);
            this.requestoremailaddress.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.requestoremailaddress.Name = "requestoremailaddress";
            this.requestoremailaddress.Size = new System.Drawing.Size(396, 26);
            this.requestoremailaddress.TabIndex = 23;
            // 
            // subjectline
            // 
            this.subjectline.Location = new System.Drawing.Point(215, 274);
            this.subjectline.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.subjectline.Name = "subjectline";
            this.subjectline.Size = new System.Drawing.Size(554, 26);
            this.subjectline.TabIndex = 21;
            // 
            // receivedtime
            // 
            this.receivedtime.CustomFormat = " ";
            this.receivedtime.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.receivedtime.Location = new System.Drawing.Point(399, 162);
            this.receivedtime.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.receivedtime.Name = "receivedtime";
            this.receivedtime.ShowUpDown = true;
            this.receivedtime.Size = new System.Drawing.Size(96, 26);
            this.receivedtime.TabIndex = 19;
            // 
            // receiveddate
            // 
            this.receiveddate.CustomFormat = " ";
            this.receiveddate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.receiveddate.Location = new System.Drawing.Point(215, 162);
            this.receiveddate.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.receiveddate.Name = "receiveddate";
            this.receiveddate.Size = new System.Drawing.Size(172, 26);
            this.receiveddate.TabIndex = 18;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(7, 522);
            this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(186, 20);
            this.label4.TabIndex = 24;
            this.label4.Text = "Requestor Business Unit";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(4, 391);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(190, 20);
            this.label3.TabIndex = 22;
            this.label3.Text = "Requestor Email Address";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(4, 274);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(140, 20);
            this.label2.TabIndex = 20;
            this.label2.Text = "Email Subject Line";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(7, 162);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(114, 20);
            this.label1.TabIndex = 17;
            this.label1.Text = "Received Date";
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.label6);
            this.groupBox1.Controls.Add(this.requestid);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.reset);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.update);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.insert);
            this.groupBox1.Controls.Add(this.receiveddate);
            this.groupBox1.Controls.Add(this.requestorbusinessunit);
            this.groupBox1.Controls.Add(this.receivedtime);
            this.groupBox1.Controls.Add(this.requestoremailaddress);
            this.groupBox1.Controls.Add(this.subjectline);
            this.groupBox1.Location = new System.Drawing.Point(13, 110);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(810, 816);
            this.groupBox1.TabIndex = 29;
            this.groupBox1.TabStop = false;
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(92, 22);
            this.button1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(76, 35);
            this.button1.TabIndex = 30;
            this.button1.Text = "Back";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // isdeleted
            // 
            this.isdeleted.Location = new System.Drawing.Point(1048, 22);
            this.isdeleted.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.isdeleted.Name = "isdeleted";
            this.isdeleted.Size = new System.Drawing.Size(180, 26);
            this.isdeleted.TabIndex = 32;
            // 
            // todaydate
            // 
            this.todaydate.Location = new System.Drawing.Point(1238, 22);
            this.todaydate.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.todaydate.Name = "todaydate";
            this.todaydate.Size = new System.Drawing.Size(298, 26);
            this.todaydate.TabIndex = 31;
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.linkLabel1);
            this.groupBox2.Controls.Add(this.dataGridView1);
            this.groupBox2.Location = new System.Drawing.Point(852, 110);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(1335, 816);
            this.groupBox2.TabIndex = 33;
            this.groupBox2.TabStop = false;
            // 
            // linkLabel1
            // 
            this.linkLabel1.AutoSize = true;
            this.linkLabel1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.linkLabel1.Location = new System.Drawing.Point(42, 22);
            this.linkLabel1.Name = "linkLabel1";
            this.linkLabel1.Size = new System.Drawing.Size(239, 25);
            this.linkLabel1.TabIndex = 1;
            this.linkLabel1.TabStop = true;
            this.linkLabel1.Text = "Rejected Cases Raw Data";
            this.linkLabel1.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.linkLabel1_LinkClicked);
            // 
            // dataGridView1
            // 
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.AllowUserToDeleteRows = false;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.requestIDDataGridViewTextBoxColumn,
            this.receiveddateDataGridViewTextBoxColumn,
            this.receivedTimeDataGridViewTextBoxColumn,
            this.subjectLineDataGridViewTextBoxColumn,
            this.requestorEmailAddressDataGridViewTextBoxColumn,
            this.requestorBusinessUnitDataGridViewTextBoxColumn});
            this.dataGridView1.Location = new System.Drawing.Point(46, 66);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.ReadOnly = true;
            this.dataGridView1.RowTemplate.Height = 28;
            this.dataGridView1.Size = new System.Drawing.Size(1249, 708);
            this.dataGridView1.TabIndex = 0;
            this.dataGridView1.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
            // 
            // requestIDDataGridViewTextBoxColumn
            // 
            this.requestIDDataGridViewTextBoxColumn.DataPropertyName = "RequestID";
            this.requestIDDataGridViewTextBoxColumn.HeaderText = "RequestID";
            this.requestIDDataGridViewTextBoxColumn.Name = "requestIDDataGridViewTextBoxColumn";
            this.requestIDDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // receiveddateDataGridViewTextBoxColumn
            // 
            this.receiveddateDataGridViewTextBoxColumn.DataPropertyName = "Receiveddate";
            this.receiveddateDataGridViewTextBoxColumn.HeaderText = "Receiveddate";
            this.receiveddateDataGridViewTextBoxColumn.Name = "receiveddateDataGridViewTextBoxColumn";
            this.receiveddateDataGridViewTextBoxColumn.ReadOnly = true;
            this.receiveddateDataGridViewTextBoxColumn.Width = 150;
            // 
            // receivedTimeDataGridViewTextBoxColumn
            // 
            this.receivedTimeDataGridViewTextBoxColumn.DataPropertyName = "ReceivedTime";
            this.receivedTimeDataGridViewTextBoxColumn.HeaderText = "ReceivedTime";
            this.receivedTimeDataGridViewTextBoxColumn.Name = "receivedTimeDataGridViewTextBoxColumn";
            this.receivedTimeDataGridViewTextBoxColumn.ReadOnly = true;
            this.receivedTimeDataGridViewTextBoxColumn.Width = 150;
            // 
            // subjectLineDataGridViewTextBoxColumn
            // 
            this.subjectLineDataGridViewTextBoxColumn.DataPropertyName = "SubjectLine";
            this.subjectLineDataGridViewTextBoxColumn.HeaderText = "SubjectLine";
            this.subjectLineDataGridViewTextBoxColumn.Name = "subjectLineDataGridViewTextBoxColumn";
            this.subjectLineDataGridViewTextBoxColumn.ReadOnly = true;
            this.subjectLineDataGridViewTextBoxColumn.Width = 300;
            // 
            // requestorEmailAddressDataGridViewTextBoxColumn
            // 
            this.requestorEmailAddressDataGridViewTextBoxColumn.DataPropertyName = "RequestorEmailAddress";
            this.requestorEmailAddressDataGridViewTextBoxColumn.HeaderText = "RequestorEmailAddress";
            this.requestorEmailAddressDataGridViewTextBoxColumn.Name = "requestorEmailAddressDataGridViewTextBoxColumn";
            this.requestorEmailAddressDataGridViewTextBoxColumn.ReadOnly = true;
            this.requestorEmailAddressDataGridViewTextBoxColumn.Width = 200;
            // 
            // requestorBusinessUnitDataGridViewTextBoxColumn
            // 
            this.requestorBusinessUnitDataGridViewTextBoxColumn.DataPropertyName = "RequestorBusinessUnit";
            this.requestorBusinessUnitDataGridViewTextBoxColumn.HeaderText = "RequestorBusinessUnit";
            this.requestorBusinessUnitDataGridViewTextBoxColumn.Name = "requestorBusinessUnitDataGridViewTextBoxColumn";
            this.requestorBusinessUnitDataGridViewTextBoxColumn.ReadOnly = true;
            this.requestorBusinessUnitDataGridViewTextBoxColumn.Width = 200;
            // 
            // Form2
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1924, 956);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.isdeleted);
            this.Controls.Add(this.todaydate);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.label5);
            this.Name = "Form2";
            this.Text = "Form2";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.Form2_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.isdeleted)).EndInit();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox requestid;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Button reset;
        private System.Windows.Forms.Button update;
        private System.Windows.Forms.Button insert;
        private System.Windows.Forms.ComboBox requestorbusinessunit;
        private System.Windows.Forms.TextBox requestoremailaddress;
        private System.Windows.Forms.TextBox subjectline;
        private System.Windows.Forms.DateTimePicker receivedtime;
        private System.Windows.Forms.DateTimePicker receiveddate;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.NumericUpDown isdeleted;
        private System.Windows.Forms.DateTimePicker todaydate;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.DataGridViewTextBoxColumn requestIDDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn receiveddateDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn receivedTimeDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn subjectLineDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn requestorEmailAddressDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn requestorBusinessUnitDataGridViewTextBoxColumn;
        private System.Windows.Forms.LinkLabel linkLabel1;

    }
}