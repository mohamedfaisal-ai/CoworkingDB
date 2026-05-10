namespace Coworking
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
            this.components = new System.ComponentModel.Container();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.tabPage3 = new System.Windows.Forms.TabPage();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.txtMemberID = new System.Windows.Forms.TextBox();
            this.txtFullName = new System.Windows.Forms.TextBox();
            this.txtCorporate = new System.Windows.Forms.TextBox();
            this.txtDigitalID = new System.Windows.Forms.TextBox();
            this.btnInsertMember = new System.Windows.Forms.Button();
            this.btnDeleteMember = new System.Windows.Forms.Button();
            this.btnUpdateMember = new System.Windows.Forms.Button();
            this.btnShowMember = new System.Windows.Forms.Button();
            this.dgvMembers = new System.Windows.Forms.DataGridView();
            this.coworkingDBDataSet = new Coworking.CoworkingDBDataSet();
            this.mEMBERSBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.mEMBERSTableAdapter = new Coworking.CoworkingDBDataSetTableAdapters.MEMBERSTableAdapter();
            this.mEMBERIDDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.fULLNAMEDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cORPORATEAFFILIATIONDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dIGITALIDDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tabControl1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMembers)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.coworkingDBDataSet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.mEMBERSBindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Controls.Add(this.tabPage2);
            this.tabControl1.Controls.Add(this.tabPage3);
            this.tabControl1.Location = new System.Drawing.Point(0, 3);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(934, 465);
            this.tabControl1.TabIndex = 0;
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.dgvMembers);
            this.tabPage1.Controls.Add(this.btnShowMember);
            this.tabPage1.Controls.Add(this.btnUpdateMember);
            this.tabPage1.Controls.Add(this.btnDeleteMember);
            this.tabPage1.Controls.Add(this.btnInsertMember);
            this.tabPage1.Controls.Add(this.txtDigitalID);
            this.tabPage1.Controls.Add(this.txtCorporate);
            this.tabPage1.Controls.Add(this.txtFullName);
            this.tabPage1.Controls.Add(this.txtMemberID);
            this.tabPage1.Controls.Add(this.label4);
            this.tabPage1.Controls.Add(this.label3);
            this.tabPage1.Controls.Add(this.label2);
            this.tabPage1.Controls.Add(this.label1);
            this.tabPage1.Location = new System.Drawing.Point(4, 25);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(926, 436);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "Members";
            this.tabPage1.UseVisualStyleBackColor = true;
            this.tabPage1.Click += new System.EventHandler(this.tabPage1_Click);
            // 
            // tabPage2
            // 
            this.tabPage2.Location = new System.Drawing.Point(4, 25);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(557, 347);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "Reservations";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // tabPage3
            // 
            this.tabPage3.Location = new System.Drawing.Point(4, 25);
            this.tabPage3.Name = "tabPage3";
            this.tabPage3.Size = new System.Drawing.Size(557, 347);
            this.tabPage3.TabIndex = 2;
            this.tabPage3.Text = "Reports";
            this.tabPage3.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(61, 77);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(73, 16);
            this.label1.TabIndex = 0;
            this.label1.Text = "Member ID";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(61, 115);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(71, 16);
            this.label2.TabIndex = 1;
            this.label2.Text = "Full Name ";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(61, 156);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(126, 16);
            this.label3.TabIndex = 2;
            this.label3.Text = "Corporate Affiliation ";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(61, 193);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(61, 16);
            this.label4.TabIndex = 3;
            this.label4.Text = "Digital ID";
            // 
            // txtMemberID
            // 
            this.txtMemberID.Location = new System.Drawing.Point(191, 77);
            this.txtMemberID.Name = "txtMemberID";
            this.txtMemberID.Size = new System.Drawing.Size(100, 22);
            this.txtMemberID.TabIndex = 4;
            // 
            // txtFullName
            // 
            this.txtFullName.Location = new System.Drawing.Point(191, 115);
            this.txtFullName.Name = "txtFullName";
            this.txtFullName.Size = new System.Drawing.Size(100, 22);
            this.txtFullName.TabIndex = 5;
            // 
            // txtCorporate
            // 
            this.txtCorporate.Location = new System.Drawing.Point(191, 156);
            this.txtCorporate.Name = "txtCorporate";
            this.txtCorporate.Size = new System.Drawing.Size(100, 22);
            this.txtCorporate.TabIndex = 6;
            // 
            // txtDigitalID
            // 
            this.txtDigitalID.Location = new System.Drawing.Point(191, 193);
            this.txtDigitalID.Name = "txtDigitalID";
            this.txtDigitalID.Size = new System.Drawing.Size(100, 22);
            this.txtDigitalID.TabIndex = 7;
            // 
            // btnInsertMember
            // 
            this.btnInsertMember.Location = new System.Drawing.Point(66, 351);
            this.btnInsertMember.Name = "btnInsertMember";
            this.btnInsertMember.Size = new System.Drawing.Size(75, 23);
            this.btnInsertMember.TabIndex = 8;
            this.btnInsertMember.Text = "Insert";
            this.btnInsertMember.UseVisualStyleBackColor = true;
            this.btnInsertMember.Click += new System.EventHandler(this.button1_Click);
            // 
            // btnDeleteMember
            // 
            this.btnDeleteMember.Location = new System.Drawing.Point(289, 351);
            this.btnDeleteMember.Name = "btnDeleteMember";
            this.btnDeleteMember.Size = new System.Drawing.Size(75, 23);
            this.btnDeleteMember.TabIndex = 9;
            this.btnDeleteMember.Text = "Delete";
            this.btnDeleteMember.UseVisualStyleBackColor = true;
            this.btnDeleteMember.Click += new System.EventHandler(this.btnDeleteMember_Click);
            // 
            // btnUpdateMember
            // 
            this.btnUpdateMember.Location = new System.Drawing.Point(521, 351);
            this.btnUpdateMember.Name = "btnUpdateMember";
            this.btnUpdateMember.Size = new System.Drawing.Size(75, 23);
            this.btnUpdateMember.TabIndex = 10;
            this.btnUpdateMember.Text = "Update";
            this.btnUpdateMember.UseVisualStyleBackColor = true;
            this.btnUpdateMember.Click += new System.EventHandler(this.btnUpdateMember_Click);
            // 
            // btnShowMember
            // 
            this.btnShowMember.Location = new System.Drawing.Point(765, 351);
            this.btnShowMember.Name = "btnShowMember";
            this.btnShowMember.Size = new System.Drawing.Size(75, 23);
            this.btnShowMember.TabIndex = 11;
            this.btnShowMember.Text = "Show";
            this.btnShowMember.UseVisualStyleBackColor = true;
            this.btnShowMember.Click += new System.EventHandler(this.btnShowMember_Click);
            // 
            // dgvMembers
            // 
            this.dgvMembers.AutoGenerateColumns = false;
            this.dgvMembers.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvMembers.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.mEMBERIDDataGridViewTextBoxColumn,
            this.fULLNAMEDataGridViewTextBoxColumn,
            this.cORPORATEAFFILIATIONDataGridViewTextBoxColumn,
            this.dIGITALIDDataGridViewTextBoxColumn});
            this.dgvMembers.DataSource = this.mEMBERSBindingSource;
            this.dgvMembers.Location = new System.Drawing.Point(331, 31);
            this.dgvMembers.Name = "dgvMembers";
            this.dgvMembers.RowHeadersWidth = 51;
            this.dgvMembers.RowTemplate.Height = 24;
            this.dgvMembers.Size = new System.Drawing.Size(509, 240);
            this.dgvMembers.TabIndex = 12;
            // 
            // coworkingDBDataSet
            // 
            this.coworkingDBDataSet.DataSetName = "CoworkingDBDataSet";
            this.coworkingDBDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // mEMBERSBindingSource
            // 
            this.mEMBERSBindingSource.DataMember = "MEMBERS";
            this.mEMBERSBindingSource.DataSource = this.coworkingDBDataSet;
            // 
            // mEMBERSTableAdapter
            // 
            this.mEMBERSTableAdapter.ClearBeforeFill = true;
            // 
            // mEMBERIDDataGridViewTextBoxColumn
            // 
            this.mEMBERIDDataGridViewTextBoxColumn.DataPropertyName = "MEMBERID_";
            this.mEMBERIDDataGridViewTextBoxColumn.HeaderText = "MEMBERID_";
            this.mEMBERIDDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.mEMBERIDDataGridViewTextBoxColumn.Name = "mEMBERIDDataGridViewTextBoxColumn";
            this.mEMBERIDDataGridViewTextBoxColumn.Width = 125;
            // 
            // fULLNAMEDataGridViewTextBoxColumn
            // 
            this.fULLNAMEDataGridViewTextBoxColumn.DataPropertyName = "FULLNAME";
            this.fULLNAMEDataGridViewTextBoxColumn.HeaderText = "FULLNAME";
            this.fULLNAMEDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.fULLNAMEDataGridViewTextBoxColumn.Name = "fULLNAMEDataGridViewTextBoxColumn";
            this.fULLNAMEDataGridViewTextBoxColumn.Width = 125;
            // 
            // cORPORATEAFFILIATIONDataGridViewTextBoxColumn
            // 
            this.cORPORATEAFFILIATIONDataGridViewTextBoxColumn.DataPropertyName = "CORPORATEAFFILIATION";
            this.cORPORATEAFFILIATIONDataGridViewTextBoxColumn.HeaderText = "CORPORATEAFFILIATION";
            this.cORPORATEAFFILIATIONDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.cORPORATEAFFILIATIONDataGridViewTextBoxColumn.Name = "cORPORATEAFFILIATIONDataGridViewTextBoxColumn";
            this.cORPORATEAFFILIATIONDataGridViewTextBoxColumn.Width = 125;
            // 
            // dIGITALIDDataGridViewTextBoxColumn
            // 
            this.dIGITALIDDataGridViewTextBoxColumn.DataPropertyName = "DIGITALID";
            this.dIGITALIDDataGridViewTextBoxColumn.HeaderText = "DIGITALID";
            this.dIGITALIDDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.dIGITALIDDataGridViewTextBoxColumn.Name = "dIGITALIDDataGridViewTextBoxColumn";
            this.dIGITALIDDataGridViewTextBoxColumn.Width = 125;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(931, 468);
            this.Controls.Add(this.tabControl1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load_1);
            this.tabControl1.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.tabPage1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMembers)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.coworkingDBDataSet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.mEMBERSBindingSource)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.TabPage tabPage3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button btnShowMember;
        private System.Windows.Forms.Button btnUpdateMember;
        private System.Windows.Forms.Button btnDeleteMember;
        private System.Windows.Forms.Button btnInsertMember;
        private System.Windows.Forms.TextBox txtDigitalID;
        private System.Windows.Forms.TextBox txtCorporate;
        private System.Windows.Forms.TextBox txtFullName;
        private System.Windows.Forms.TextBox txtMemberID;
        private System.Windows.Forms.DataGridView dgvMembers;
        private CoworkingDBDataSet coworkingDBDataSet;
        private System.Windows.Forms.BindingSource mEMBERSBindingSource;
        private CoworkingDBDataSetTableAdapters.MEMBERSTableAdapter mEMBERSTableAdapter;
        private System.Windows.Forms.DataGridViewTextBoxColumn mEMBERIDDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn fULLNAMEDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn cORPORATEAFFILIATIONDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn dIGITALIDDataGridViewTextBoxColumn;
    }
}

