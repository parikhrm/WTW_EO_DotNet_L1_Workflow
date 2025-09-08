namespace PLC_RDC_Form
{
    partial class PR_Screening_BulkUpload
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
            this.button5 = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.button4 = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.excelsheetname = new System.Windows.Forms.TextBox();
            this.excelfilepath = new System.Windows.Forms.TextBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.button2 = new System.Windows.Forms.Button();
            this.reset = new System.Windows.Forms.Button();
            this.button3 = new System.Windows.Forms.Button();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.txtType = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.txtScreeningDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.txtNameScreened = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.txtCaseID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.txtScreeningResults = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.txtKeyWords = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.txtDoneBy = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.txtVolumes = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // button5
            // 
            this.button5.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.button5.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button5.Location = new System.Drawing.Point(21, 81);
            this.button5.Name = "button5";
            this.button5.Size = new System.Drawing.Size(261, 88);
            this.button5.TabIndex = 108;
            this.button5.Text = "Download Template\r\n(Update date in dd/mm/yyyy format only)";
            this.button5.UseVisualStyleBackColor = false;
            this.button5.Click += new System.EventHandler(this.button5_Click);
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.button1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.Location = new System.Drawing.Point(21, 12);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(132, 34);
            this.button1.TabIndex = 107;
            this.button1.Text = "Back";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // button4
            // 
            this.button4.Location = new System.Drawing.Point(227, 9);
            this.button4.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.button4.Name = "button4";
            this.button4.Size = new System.Drawing.Size(123, 32);
            this.button4.TabIndex = 103;
            this.button4.Text = "Select File";
            this.button4.UseVisualStyleBackColor = true;
            this.button4.Click += new System.EventHandler(this.button4_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(864, 12);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(140, 20);
            this.label2.TabIndex = 105;
            this.label2.Text = "Excel Sheet Name";
            // 
            // excelsheetname
            // 
            this.excelsheetname.Location = new System.Drawing.Point(1037, 12);
            this.excelsheetname.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.excelsheetname.Name = "excelsheetname";
            this.excelsheetname.Size = new System.Drawing.Size(224, 26);
            this.excelsheetname.TabIndex = 106;
            // 
            // excelfilepath
            // 
            this.excelfilepath.Location = new System.Drawing.Point(382, 12);
            this.excelfilepath.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.excelfilepath.Name = "excelfilepath";
            this.excelfilepath.Size = new System.Drawing.Size(414, 26);
            this.excelfilepath.TabIndex = 104;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.button2);
            this.groupBox1.Controls.Add(this.reset);
            this.groupBox1.Controls.Add(this.button3);
            this.groupBox1.Location = new System.Drawing.Point(331, 56);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.groupBox1.Size = new System.Drawing.Size(608, 113);
            this.groupBox1.TabIndex = 109;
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
            // dataGridView1
            // 
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.AllowUserToDeleteRows = false;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.txtType,
            this.txtScreeningDate,
            this.txtNameScreened,
            this.txtCaseID,
            this.txtScreeningResults,
            this.txtKeyWords,
            this.txtDoneBy,
            this.txtVolumes});
            this.dataGridView1.Location = new System.Drawing.Point(21, 185);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.ReadOnly = true;
            this.dataGridView1.RowTemplate.Height = 28;
            this.dataGridView1.Size = new System.Drawing.Size(1653, 582);
            this.dataGridView1.TabIndex = 110;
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
            // PR_Screening_BulkUpload
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.ClientSize = new System.Drawing.Size(1746, 842);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.button5);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.button4);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.excelsheetname);
            this.Controls.Add(this.excelfilepath);
            this.Name = "PR_Screening_BulkUpload";
            this.Text = "PR_Screening_BulkUpload";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.PR_Screening_BulkUpload_Load);
            this.groupBox1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button button5;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button4;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox excelsheetname;
        private System.Windows.Forms.TextBox excelfilepath;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button reset;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.DataGridView dataGridView1;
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