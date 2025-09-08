namespace PLC_RDC_Form
{
    partial class BulkUpload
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
            this.button4 = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.excelsheetname = new System.Windows.Forms.TextBox();
            this.excelfilepath = new System.Windows.Forms.TextBox();
            this.button8 = new System.Windows.Forms.Button();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.button3 = new System.Windows.Forms.Button();
            this.reset = new System.Windows.Forms.Button();
            this.button5 = new System.Windows.Forms.Button();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.txtRequestID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.txtBUName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.txtInboxType = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.txtWorkflowType = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.txtSegmentName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.txtRegion = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.txtSubRegion = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.txtLOB = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.txtCountry = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(14, 16);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(87, 33);
            this.button1.TabIndex = 0;
            this.button1.Text = "Back";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // button4
            // 
            this.button4.Location = new System.Drawing.Point(186, 41);
            this.button4.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.button4.Name = "button4";
            this.button4.Size = new System.Drawing.Size(123, 32);
            this.button4.TabIndex = 25;
            this.button4.Text = "Select File";
            this.button4.UseVisualStyleBackColor = true;
            this.button4.Click += new System.EventHandler(this.button4_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(848, 41);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(140, 20);
            this.label2.TabIndex = 27;
            this.label2.Text = "Excel Sheet Name";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(518, 16);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(113, 20);
            this.label1.TabIndex = 29;
            this.label1.Text = "Excel File Path";
            // 
            // excelsheetname
            // 
            this.excelsheetname.Location = new System.Drawing.Point(1021, 41);
            this.excelsheetname.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.excelsheetname.Name = "excelsheetname";
            this.excelsheetname.Size = new System.Drawing.Size(224, 26);
            this.excelsheetname.TabIndex = 28;
            // 
            // excelfilepath
            // 
            this.excelfilepath.Location = new System.Drawing.Point(366, 41);
            this.excelfilepath.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.excelfilepath.Name = "excelfilepath";
            this.excelfilepath.Size = new System.Drawing.Size(414, 26);
            this.excelfilepath.TabIndex = 26;
            // 
            // button8
            // 
            this.button8.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.button8.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button8.Location = new System.Drawing.Point(14, 115);
            this.button8.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.button8.Name = "button8";
            this.button8.Size = new System.Drawing.Size(243, 66);
            this.button8.TabIndex = 133;
            this.button8.Text = "Click here to download the upload template.";
            this.button8.UseVisualStyleBackColor = false;
            this.button8.Click += new System.EventHandler(this.button8_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.button3);
            this.groupBox1.Controls.Add(this.reset);
            this.groupBox1.Controls.Add(this.button5);
            this.groupBox1.Location = new System.Drawing.Point(379, 115);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.groupBox1.Size = new System.Drawing.Size(665, 112);
            this.groupBox1.TabIndex = 132;
            this.groupBox1.TabStop = false;
            // 
            // button3
            // 
            this.button3.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button3.Location = new System.Drawing.Point(7, 25);
            this.button3.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(172, 58);
            this.button3.TabIndex = 0;
            this.button3.Text = "Load the records below";
            this.button3.UseVisualStyleBackColor = true;
            this.button3.Click += new System.EventHandler(this.button3_Click);
            // 
            // reset
            // 
            this.reset.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.reset.Location = new System.Drawing.Point(431, 25);
            this.reset.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.reset.Name = "reset";
            this.reset.Size = new System.Drawing.Size(179, 58);
            this.reset.TabIndex = 2;
            this.reset.Text = "Reset";
            this.reset.UseVisualStyleBackColor = true;
            this.reset.Click += new System.EventHandler(this.reset_Click);
            // 
            // button5
            // 
            this.button5.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button5.Location = new System.Drawing.Point(206, 25);
            this.button5.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.button5.Name = "button5";
            this.button5.Size = new System.Drawing.Size(195, 58);
            this.button5.TabIndex = 1;
            this.button5.Text = "Upload Final";
            this.button5.UseVisualStyleBackColor = true;
            this.button5.Click += new System.EventHandler(this.button5_Click);
            // 
            // dataGridView1
            // 
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.AllowUserToDeleteRows = false;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.txtRequestID,
            this.txtBUName,
            this.txtInboxType,
            this.txtWorkflowType,
            this.txtSegmentName,
            this.txtRegion,
            this.txtSubRegion,
            this.txtLOB,
            this.txtCountry});
            this.dataGridView1.Location = new System.Drawing.Point(95, 263);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.ReadOnly = true;
            this.dataGridView1.RowTemplate.Height = 28;
            this.dataGridView1.Size = new System.Drawing.Size(1393, 661);
            this.dataGridView1.TabIndex = 134;
            // 
            // txtRequestID
            // 
            this.txtRequestID.DataPropertyName = "RequestID";
            this.txtRequestID.HeaderText = "RequestID";
            this.txtRequestID.Name = "txtRequestID";
            this.txtRequestID.ReadOnly = true;
            // 
            // txtBUName
            // 
            this.txtBUName.DataPropertyName = "BUName";
            this.txtBUName.HeaderText = "BUName";
            this.txtBUName.Name = "txtBUName";
            this.txtBUName.ReadOnly = true;
            // 
            // txtInboxType
            // 
            this.txtInboxType.DataPropertyName = "InboxType";
            this.txtInboxType.HeaderText = "InboxType";
            this.txtInboxType.Name = "txtInboxType";
            this.txtInboxType.ReadOnly = true;
            // 
            // txtWorkflowType
            // 
            this.txtWorkflowType.DataPropertyName = "WorkflowType";
            this.txtWorkflowType.HeaderText = "WorkflowType";
            this.txtWorkflowType.Name = "txtWorkflowType";
            this.txtWorkflowType.ReadOnly = true;
            // 
            // txtSegmentName
            // 
            this.txtSegmentName.DataPropertyName = "SegmentName";
            this.txtSegmentName.HeaderText = "SegmentName";
            this.txtSegmentName.Name = "txtSegmentName";
            this.txtSegmentName.ReadOnly = true;
            // 
            // txtRegion
            // 
            this.txtRegion.DataPropertyName = "Region";
            this.txtRegion.HeaderText = "Region";
            this.txtRegion.Name = "txtRegion";
            this.txtRegion.ReadOnly = true;
            // 
            // txtSubRegion
            // 
            this.txtSubRegion.DataPropertyName = "SubRegion";
            this.txtSubRegion.HeaderText = "SubRegion";
            this.txtSubRegion.Name = "txtSubRegion";
            this.txtSubRegion.ReadOnly = true;
            // 
            // txtLOB
            // 
            this.txtLOB.DataPropertyName = "LOB";
            this.txtLOB.HeaderText = "LOB";
            this.txtLOB.Name = "txtLOB";
            this.txtLOB.ReadOnly = true;
            // 
            // txtCountry
            // 
            this.txtCountry.DataPropertyName = "Country";
            this.txtCountry.HeaderText = "Country";
            this.txtCountry.Name = "txtCountry";
            this.txtCountry.ReadOnly = true;
            // 
            // BulkUpload
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1727, 960);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.button8);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.button4);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.excelsheetname);
            this.Controls.Add(this.excelfilepath);
            this.Controls.Add(this.button1);
            this.Name = "BulkUpload";
            this.Text = "BulkUpload";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.BulkUpload_Load);
            this.groupBox1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button4;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox excelsheetname;
        private System.Windows.Forms.TextBox excelfilepath;
        private System.Windows.Forms.Button button8;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Button reset;
        private System.Windows.Forms.Button button5;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.DataGridViewTextBoxColumn txtRequestID;
        private System.Windows.Forms.DataGridViewTextBoxColumn txtBUName;
        private System.Windows.Forms.DataGridViewTextBoxColumn txtInboxType;
        private System.Windows.Forms.DataGridViewTextBoxColumn txtWorkflowType;
        private System.Windows.Forms.DataGridViewTextBoxColumn txtSegmentName;
        private System.Windows.Forms.DataGridViewTextBoxColumn txtRegion;
        private System.Windows.Forms.DataGridViewTextBoxColumn txtSubRegion;
        private System.Windows.Forms.DataGridViewTextBoxColumn txtLOB;
        private System.Windows.Forms.DataGridViewTextBoxColumn txtCountry;
    }
}