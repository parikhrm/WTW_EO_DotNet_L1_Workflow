namespace PLC_RDC_Form
{
    partial class RDC_Bulk_Upload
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
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.button2 = new System.Windows.Forms.Button();
            this.reset = new System.Windows.Forms.Button();
            this.button3 = new System.Windows.Forms.Button();
            this.button5 = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.button4 = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.excelsheetname = new System.Windows.Forms.TextBox();
            this.excelfilepath = new System.Windows.Forms.TextBox();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.txt_Type = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.txt_Name = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.txt_Country = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.txt_Batch_ID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.txt_Requestor_Email_Address = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.txt_KYC_Status = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.txt_Received_Date = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.txt_Completion_Date = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.txt_MailBox = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.txt_Comments = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.button6 = new System.Windows.Forms.Button();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.button2);
            this.groupBox1.Controls.Add(this.reset);
            this.groupBox1.Controls.Add(this.button3);
            this.groupBox1.Location = new System.Drawing.Point(329, 67);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.groupBox1.Size = new System.Drawing.Size(608, 113);
            this.groupBox1.TabIndex = 116;
            this.groupBox1.TabStop = false;
            // 
            // button2
            // 
            this.button2.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button2.Location = new System.Drawing.Point(7, 25);
            this.button2.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(172, 58);
            this.button2.TabIndex = 0;
            this.button2.Text = "Load the records below";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // reset
            // 
            this.reset.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.reset.Location = new System.Drawing.Point(431, 25);
            this.reset.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.reset.Name = "reset";
            this.reset.Size = new System.Drawing.Size(142, 58);
            this.reset.TabIndex = 2;
            this.reset.Text = "Reset";
            this.reset.UseVisualStyleBackColor = true;
            this.reset.Click += new System.EventHandler(this.reset_Click);
            // 
            // button3
            // 
            this.button3.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button3.Location = new System.Drawing.Point(208, 25);
            this.button3.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(192, 58);
            this.button3.TabIndex = 1;
            this.button3.Text = "Upload Final";
            this.button3.UseVisualStyleBackColor = true;
            this.button3.Click += new System.EventHandler(this.button3_Click);
            // 
            // button5
            // 
            this.button5.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.button5.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button5.Location = new System.Drawing.Point(19, 92);
            this.button5.Name = "button5";
            this.button5.Size = new System.Drawing.Size(261, 88);
            this.button5.TabIndex = 115;
            this.button5.Text = "Download Template\r\n(Update date in dd/mm/yyyy format only)";
            this.button5.UseVisualStyleBackColor = false;
            this.button5.Click += new System.EventHandler(this.button5_Click);
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.button1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.Location = new System.Drawing.Point(19, 23);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(132, 41);
            this.button1.TabIndex = 114;
            this.button1.Text = "Back";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // button4
            // 
            this.button4.Location = new System.Drawing.Point(225, 20);
            this.button4.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.button4.Name = "button4";
            this.button4.Size = new System.Drawing.Size(123, 32);
            this.button4.TabIndex = 110;
            this.button4.Text = "Select File";
            this.button4.UseVisualStyleBackColor = true;
            this.button4.Click += new System.EventHandler(this.button4_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(862, 23);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(140, 20);
            this.label2.TabIndex = 112;
            this.label2.Text = "Excel Sheet Name";
            // 
            // excelsheetname
            // 
            this.excelsheetname.Location = new System.Drawing.Point(1035, 23);
            this.excelsheetname.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.excelsheetname.Name = "excelsheetname";
            this.excelsheetname.Size = new System.Drawing.Size(224, 26);
            this.excelsheetname.TabIndex = 113;
            // 
            // excelfilepath
            // 
            this.excelfilepath.Location = new System.Drawing.Point(380, 23);
            this.excelfilepath.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.excelfilepath.Name = "excelfilepath";
            this.excelfilepath.Size = new System.Drawing.Size(414, 26);
            this.excelfilepath.TabIndex = 111;
            // 
            // dataGridView1
            // 
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.AllowUserToDeleteRows = false;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.txt_Type,
            this.txt_Name,
            this.txt_Country,
            this.txt_Batch_ID,
            this.txt_Requestor_Email_Address,
            this.txt_KYC_Status,
            this.txt_Received_Date,
            this.txt_Completion_Date,
            this.txt_MailBox,
            this.txt_Comments});
            this.dataGridView1.Location = new System.Drawing.Point(19, 205);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.ReadOnly = true;
            this.dataGridView1.RowTemplate.Height = 28;
            this.dataGridView1.Size = new System.Drawing.Size(1410, 716);
            this.dataGridView1.TabIndex = 117;
            // 
            // txt_Type
            // 
            this.txt_Type.DataPropertyName = "Type";
            this.txt_Type.HeaderText = "Type";
            this.txt_Type.Name = "txt_Type";
            this.txt_Type.ReadOnly = true;
            // 
            // txt_Name
            // 
            this.txt_Name.DataPropertyName = "Name";
            this.txt_Name.HeaderText = "Name";
            this.txt_Name.Name = "txt_Name";
            this.txt_Name.ReadOnly = true;
            // 
            // txt_Country
            // 
            this.txt_Country.DataPropertyName = "Country";
            this.txt_Country.HeaderText = "Country";
            this.txt_Country.Name = "txt_Country";
            this.txt_Country.ReadOnly = true;
            // 
            // txt_Batch_ID
            // 
            this.txt_Batch_ID.DataPropertyName = "Batch_ID";
            this.txt_Batch_ID.HeaderText = "Batch_ID";
            this.txt_Batch_ID.Name = "txt_Batch_ID";
            this.txt_Batch_ID.ReadOnly = true;
            // 
            // txt_Requestor_Email_Address
            // 
            this.txt_Requestor_Email_Address.DataPropertyName = "Requestor_Email_Address";
            this.txt_Requestor_Email_Address.HeaderText = "Requestor_Email_Address";
            this.txt_Requestor_Email_Address.Name = "txt_Requestor_Email_Address";
            this.txt_Requestor_Email_Address.ReadOnly = true;
            // 
            // txt_KYC_Status
            // 
            this.txt_KYC_Status.DataPropertyName = "KYC_Status";
            this.txt_KYC_Status.HeaderText = "KYC_Status";
            this.txt_KYC_Status.Name = "txt_KYC_Status";
            this.txt_KYC_Status.ReadOnly = true;
            // 
            // txt_Received_Date
            // 
            this.txt_Received_Date.DataPropertyName = "Received_Date";
            this.txt_Received_Date.HeaderText = "Received_Date";
            this.txt_Received_Date.Name = "txt_Received_Date";
            this.txt_Received_Date.ReadOnly = true;
            // 
            // txt_Completion_Date
            // 
            this.txt_Completion_Date.DataPropertyName = "Completion_Date";
            this.txt_Completion_Date.HeaderText = "Completion_Date";
            this.txt_Completion_Date.Name = "txt_Completion_Date";
            this.txt_Completion_Date.ReadOnly = true;
            // 
            // txt_MailBox
            // 
            this.txt_MailBox.DataPropertyName = "MailBox";
            this.txt_MailBox.HeaderText = "MailBox";
            this.txt_MailBox.Name = "txt_MailBox";
            this.txt_MailBox.ReadOnly = true;
            // 
            // txt_Comments
            // 
            this.txt_Comments.DataPropertyName = "Comments";
            this.txt_Comments.HeaderText = "Comments";
            this.txt_Comments.Name = "txt_Comments";
            this.txt_Comments.ReadOnly = true;
            // 
            // button6
            // 
            this.button6.Location = new System.Drawing.Point(1035, 103);
            this.button6.Name = "button6";
            this.button6.Size = new System.Drawing.Size(101, 36);
            this.button6.TabIndex = 118;
            this.button6.Text = "Raw Data";
            this.button6.UseVisualStyleBackColor = true;
            this.button6.Click += new System.EventHandler(this.button6_Click);
            // 
            // RDC_Bulk_Upload
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.ClientSize = new System.Drawing.Size(1454, 1012);
            this.Controls.Add(this.button6);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.button5);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.button4);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.excelsheetname);
            this.Controls.Add(this.excelfilepath);
            this.Name = "RDC_Bulk_Upload";
            this.Text = "RDC_Bulk_Upload";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.RDC_Bulk_Upload_Load);
            this.groupBox1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button reset;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Button button5;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button4;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox excelsheetname;
        private System.Windows.Forms.TextBox excelfilepath;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.DataGridViewTextBoxColumn txt_Type;
        private System.Windows.Forms.DataGridViewTextBoxColumn txt_Name;
        private System.Windows.Forms.DataGridViewTextBoxColumn txt_Country;
        private System.Windows.Forms.DataGridViewTextBoxColumn txt_Batch_ID;
        private System.Windows.Forms.DataGridViewTextBoxColumn txt_Requestor_Email_Address;
        private System.Windows.Forms.DataGridViewTextBoxColumn txt_KYC_Status;
        private System.Windows.Forms.DataGridViewTextBoxColumn txt_Received_Date;
        private System.Windows.Forms.DataGridViewTextBoxColumn txt_Completion_Date;
        private System.Windows.Forms.DataGridViewTextBoxColumn txt_MailBox;
        private System.Windows.Forms.DataGridViewTextBoxColumn txt_Comments;
        private System.Windows.Forms.Button button6;
    }
}