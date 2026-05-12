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
            this.txt = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.dgvMembers = new System.Windows.Forms.DataGridView();
            this.mEMBERIDDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.fULLNAMEDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cORPORATEAFFILIATIONDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dIGITALIDDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.mEMBERSBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.coworkingDBDataSet = new Coworking.CoworkingDBDataSet();
            this.btnShowMember = new System.Windows.Forms.Button();
            this.btnUpdateMember = new System.Windows.Forms.Button();
            this.btnDeleteMember = new System.Windows.Forms.Button();
            this.btnInsertMember = new System.Windows.Forms.Button();
            this.txtDigitalID = new System.Windows.Forms.TextBox();
            this.txtCorporate = new System.Windows.Forms.TextBox();
            this.txtFullName = new System.Windows.Forms.TextBox();
            this.txtMemberID = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.txtTOTALHOURS = new System.Windows.Forms.TextBox();
            this.label10 = new System.Windows.Forms.Label();
            this.txtSTATUS = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.txtENDTIME = new System.Windows.Forms.TextBox();
            this.label9 = new System.Windows.Forms.Label();
            this.txtSTARTTIME = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.wORKSPACEIDDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.mEMBERIDDataGridViewTextBoxColumn1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.rESERVATIONIDDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.rESERVATIONDATEDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.sTARTTIMEDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.eNDTIMEDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tOTALHOURSDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.sTATUSDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.rESERVATIONBindingSource1 = new System.Windows.Forms.BindingSource(this.components);
            this.btnRESERVATIONShow = new System.Windows.Forms.Button();
            this.btnRESERVATIONUpdate = new System.Windows.Forms.Button();
            this.btnRESERVATIONDelete = new System.Windows.Forms.Button();
            this.btnRESERVATIONInsert = new System.Windows.Forms.Button();
            this.txtRESERVATIONDATE = new System.Windows.Forms.TextBox();
            this.txtRESERVATIONID = new System.Windows.Forms.TextBox();
            this.tetMEMBERIDFK = new System.Windows.Forms.TextBox();
            this.txtWORKSPACEID = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.labe12 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label = new System.Windows.Forms.Label();
            this.tabPage3 = new System.Windows.Forms.TabPage();
            this.Show = new System.Windows.Forms.Button();
            this.dataGridView2 = new System.Windows.Forms.DataGridView();
            this.mEMBERSTableAdapter = new Coworking.CoworkingDBDataSetTableAdapters.MEMBERSTableAdapter();
            this.rESERVATIONBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.rESERVATIONTableAdapter = new Coworking.CoworkingDBDataSetTableAdapters.RESERVATIONTableAdapter();
            this.coworkingDBDataSetBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.rESERVATIONBindingSource2 = new System.Windows.Forms.BindingSource(this.components);
            this.mEMBERSBindingSource1 = new System.Windows.Forms.BindingSource(this.components);
            this.coworkingDBDataSet1 = new Coworking.CoworkingDBDataSet();
            this.rEPORTBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.rEPORTTableAdapter = new Coworking.CoworkingDBDataSetTableAdapters.REPORTTableAdapter();
            this.coworkingDBDataSet2 = new Coworking.CoworkingDBDataSet();
            this.rEPORTBindingSource1 = new System.Windows.Forms.BindingSource(this.components);
            this.fULLNAMEDataGridViewTextBoxColumn1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cORPORATEAFFILIATIONDataGridViewTextBoxColumn1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.rESERVATIONDATEDataGridViewTextBoxColumn1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.sTARTTIMEDataGridViewTextBoxColumn1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.eNDTIMEDataGridViewTextBoxColumn1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.sTATUSDataGridViewTextBoxColumn1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.txt.SuspendLayout();
            this.tabPage1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMembers)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.mEMBERSBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.coworkingDBDataSet)).BeginInit();
            this.tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.rESERVATIONBindingSource1)).BeginInit();
            this.tabPage3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.rESERVATIONBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.coworkingDBDataSetBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.rESERVATIONBindingSource2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.mEMBERSBindingSource1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.coworkingDBDataSet1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.rEPORTBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.coworkingDBDataSet2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.rEPORTBindingSource1)).BeginInit();
            this.SuspendLayout();
            // 
            // txt
            // 
            this.txt.Controls.Add(this.tabPage1);
            this.txt.Controls.Add(this.tabPage2);
            this.txt.Controls.Add(this.tabPage3);
            this.txt.Location = new System.Drawing.Point(0, 3);
            this.txt.Name = "txt";
            this.txt.SelectedIndex = 0;
            this.txt.Size = new System.Drawing.Size(934, 465);
            this.txt.TabIndex = 0;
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
            this.dgvMembers.Location = new System.Drawing.Point(256, 6);
            this.dgvMembers.Name = "dgvMembers";
            this.dgvMembers.RowHeadersWidth = 51;
            this.dgvMembers.RowTemplate.Height = 24;
            this.dgvMembers.Size = new System.Drawing.Size(664, 370);
            this.dgvMembers.TabIndex = 12;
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
            // mEMBERSBindingSource
            // 
            this.mEMBERSBindingSource.DataMember = "MEMBERS";
            this.mEMBERSBindingSource.DataSource = this.coworkingDBDataSet;
            // 
            // coworkingDBDataSet
            // 
            this.coworkingDBDataSet.DataSetName = "CoworkingDBDataSet";
            this.coworkingDBDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // btnShowMember
            // 
            this.btnShowMember.Location = new System.Drawing.Point(765, 382);
            this.btnShowMember.Name = "btnShowMember";
            this.btnShowMember.Size = new System.Drawing.Size(75, 23);
            this.btnShowMember.TabIndex = 11;
            this.btnShowMember.Text = "Show";
            this.btnShowMember.UseVisualStyleBackColor = true;
            this.btnShowMember.Click += new System.EventHandler(this.btnShowMember_Click);
            // 
            // btnUpdateMember
            // 
            this.btnUpdateMember.Location = new System.Drawing.Point(521, 382);
            this.btnUpdateMember.Name = "btnUpdateMember";
            this.btnUpdateMember.Size = new System.Drawing.Size(75, 23);
            this.btnUpdateMember.TabIndex = 10;
            this.btnUpdateMember.Text = "Update";
            this.btnUpdateMember.UseVisualStyleBackColor = true;
            this.btnUpdateMember.Click += new System.EventHandler(this.btnUpdateMember_Click);
            // 
            // btnDeleteMember
            // 
            this.btnDeleteMember.Location = new System.Drawing.Point(289, 382);
            this.btnDeleteMember.Name = "btnDeleteMember";
            this.btnDeleteMember.Size = new System.Drawing.Size(75, 23);
            this.btnDeleteMember.TabIndex = 9;
            this.btnDeleteMember.Text = "Delete";
            this.btnDeleteMember.UseVisualStyleBackColor = true;
            this.btnDeleteMember.Click += new System.EventHandler(this.btnDeleteMember_Click);
            // 
            // btnInsertMember
            // 
            this.btnInsertMember.Location = new System.Drawing.Point(66, 382);
            this.btnInsertMember.Name = "btnInsertMember";
            this.btnInsertMember.Size = new System.Drawing.Size(75, 23);
            this.btnInsertMember.TabIndex = 8;
            this.btnInsertMember.Text = "Insert";
            this.btnInsertMember.UseVisualStyleBackColor = true;
            this.btnInsertMember.Click += new System.EventHandler(this.btnInsertMember_Click);
            // 
            // txtDigitalID
            // 
            this.txtDigitalID.Location = new System.Drawing.Point(150, 211);
            this.txtDigitalID.Name = "txtDigitalID";
            this.txtDigitalID.Size = new System.Drawing.Size(100, 22);
            this.txtDigitalID.TabIndex = 7;
            // 
            // txtCorporate
            // 
            this.txtCorporate.Location = new System.Drawing.Point(150, 174);
            this.txtCorporate.Name = "txtCorporate";
            this.txtCorporate.Size = new System.Drawing.Size(100, 22);
            this.txtCorporate.TabIndex = 6;
            // 
            // txtFullName
            // 
            this.txtFullName.Location = new System.Drawing.Point(150, 133);
            this.txtFullName.Name = "txtFullName";
            this.txtFullName.Size = new System.Drawing.Size(100, 22);
            this.txtFullName.TabIndex = 5;
            // 
            // txtMemberID
            // 
            this.txtMemberID.Location = new System.Drawing.Point(150, 95);
            this.txtMemberID.Name = "txtMemberID";
            this.txtMemberID.Size = new System.Drawing.Size(100, 22);
            this.txtMemberID.TabIndex = 4;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(20, 211);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(61, 16);
            this.label4.TabIndex = 3;
            this.label4.Text = "Digital ID";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(20, 174);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(126, 16);
            this.label3.TabIndex = 2;
            this.label3.Text = "Corporate Affiliation ";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(20, 133);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(71, 16);
            this.label2.TabIndex = 1;
            this.label2.Text = "Full Name ";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(20, 95);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(73, 16);
            this.label1.TabIndex = 0;
            this.label1.Text = "Member ID";
            // 
            // tabPage2
            // 
            this.tabPage2.Controls.Add(this.txtTOTALHOURS);
            this.tabPage2.Controls.Add(this.label10);
            this.tabPage2.Controls.Add(this.txtSTATUS);
            this.tabPage2.Controls.Add(this.label8);
            this.tabPage2.Controls.Add(this.txtENDTIME);
            this.tabPage2.Controls.Add(this.label9);
            this.tabPage2.Controls.Add(this.txtSTARTTIME);
            this.tabPage2.Controls.Add(this.label6);
            this.tabPage2.Controls.Add(this.dataGridView1);
            this.tabPage2.Controls.Add(this.btnRESERVATIONShow);
            this.tabPage2.Controls.Add(this.btnRESERVATIONUpdate);
            this.tabPage2.Controls.Add(this.btnRESERVATIONDelete);
            this.tabPage2.Controls.Add(this.btnRESERVATIONInsert);
            this.tabPage2.Controls.Add(this.txtRESERVATIONDATE);
            this.tabPage2.Controls.Add(this.txtRESERVATIONID);
            this.tabPage2.Controls.Add(this.tetMEMBERIDFK);
            this.tabPage2.Controls.Add(this.txtWORKSPACEID);
            this.tabPage2.Controls.Add(this.label5);
            this.tabPage2.Controls.Add(this.labe12);
            this.tabPage2.Controls.Add(this.label7);
            this.tabPage2.Controls.Add(this.label);
            this.tabPage2.Location = new System.Drawing.Point(4, 25);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(926, 436);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "Reservations";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // txtTOTALHOURS
            // 
            this.txtTOTALHOURS.Location = new System.Drawing.Point(148, 275);
            this.txtTOTALHOURS.Name = "txtTOTALHOURS";
            this.txtTOTALHOURS.Size = new System.Drawing.Size(100, 22);
            this.txtTOTALHOURS.TabIndex = 33;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(18, 275);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(77, 16);
            this.label10.TabIndex = 32;
            this.label10.Text = "Total Hours";
            // 
            // txtSTATUS
            // 
            this.txtSTATUS.Location = new System.Drawing.Point(148, 313);
            this.txtSTATUS.Name = "txtSTATUS";
            this.txtSTATUS.Size = new System.Drawing.Size(100, 22);
            this.txtSTATUS.TabIndex = 31;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(18, 313);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(44, 16);
            this.label8.TabIndex = 30;
            this.label8.Text = "Status";
            // 
            // txtENDTIME
            // 
            this.txtENDTIME.Location = new System.Drawing.Point(148, 236);
            this.txtENDTIME.Name = "txtENDTIME";
            this.txtENDTIME.Size = new System.Drawing.Size(100, 22);
            this.txtENDTIME.TabIndex = 29;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(18, 236);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(65, 16);
            this.label9.TabIndex = 28;
            this.label9.Text = "End Time";
            // 
            // txtSTARTTIME
            // 
            this.txtSTARTTIME.Location = new System.Drawing.Point(148, 199);
            this.txtSTARTTIME.Name = "txtSTARTTIME";
            this.txtSTARTTIME.Size = new System.Drawing.Size(100, 22);
            this.txtSTARTTIME.TabIndex = 27;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(18, 199);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(68, 16);
            this.label6.TabIndex = 26;
            this.label6.Text = "Start Time";
            // 
            // dataGridView1
            // 
            this.dataGridView1.AutoGenerateColumns = false;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.wORKSPACEIDDataGridViewTextBoxColumn,
            this.mEMBERIDDataGridViewTextBoxColumn1,
            this.rESERVATIONIDDataGridViewTextBoxColumn,
            this.rESERVATIONDATEDataGridViewTextBoxColumn,
            this.sTARTTIMEDataGridViewTextBoxColumn,
            this.eNDTIMEDataGridViewTextBoxColumn,
            this.tOTALHOURSDataGridViewTextBoxColumn,
            this.sTATUSDataGridViewTextBoxColumn});
            this.dataGridView1.DataSource = this.rESERVATIONBindingSource1;
            this.dataGridView1.Location = new System.Drawing.Point(254, 6);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.Size = new System.Drawing.Size(664, 367);
            this.dataGridView1.TabIndex = 25;
            // 
            // wORKSPACEIDDataGridViewTextBoxColumn
            // 
            this.wORKSPACEIDDataGridViewTextBoxColumn.DataPropertyName = "WORKSPACEID_";
            this.wORKSPACEIDDataGridViewTextBoxColumn.HeaderText = "WORKSPACEID_";
            this.wORKSPACEIDDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.wORKSPACEIDDataGridViewTextBoxColumn.Name = "wORKSPACEIDDataGridViewTextBoxColumn";
            this.wORKSPACEIDDataGridViewTextBoxColumn.Width = 125;
            // 
            // mEMBERIDDataGridViewTextBoxColumn1
            // 
            this.mEMBERIDDataGridViewTextBoxColumn1.DataPropertyName = "MEMBERID_";
            this.mEMBERIDDataGridViewTextBoxColumn1.HeaderText = "MEMBERID_";
            this.mEMBERIDDataGridViewTextBoxColumn1.MinimumWidth = 6;
            this.mEMBERIDDataGridViewTextBoxColumn1.Name = "mEMBERIDDataGridViewTextBoxColumn1";
            this.mEMBERIDDataGridViewTextBoxColumn1.Width = 125;
            // 
            // rESERVATIONIDDataGridViewTextBoxColumn
            // 
            this.rESERVATIONIDDataGridViewTextBoxColumn.DataPropertyName = "RESERVATIONID";
            this.rESERVATIONIDDataGridViewTextBoxColumn.HeaderText = "RESERVATIONID";
            this.rESERVATIONIDDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.rESERVATIONIDDataGridViewTextBoxColumn.Name = "rESERVATIONIDDataGridViewTextBoxColumn";
            this.rESERVATIONIDDataGridViewTextBoxColumn.Width = 125;
            // 
            // rESERVATIONDATEDataGridViewTextBoxColumn
            // 
            this.rESERVATIONDATEDataGridViewTextBoxColumn.DataPropertyName = "RESERVATIONDATE";
            this.rESERVATIONDATEDataGridViewTextBoxColumn.HeaderText = "RESERVATIONDATE";
            this.rESERVATIONDATEDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.rESERVATIONDATEDataGridViewTextBoxColumn.Name = "rESERVATIONDATEDataGridViewTextBoxColumn";
            this.rESERVATIONDATEDataGridViewTextBoxColumn.Width = 125;
            // 
            // sTARTTIMEDataGridViewTextBoxColumn
            // 
            this.sTARTTIMEDataGridViewTextBoxColumn.DataPropertyName = "STARTTIME";
            this.sTARTTIMEDataGridViewTextBoxColumn.HeaderText = "STARTTIME";
            this.sTARTTIMEDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.sTARTTIMEDataGridViewTextBoxColumn.Name = "sTARTTIMEDataGridViewTextBoxColumn";
            this.sTARTTIMEDataGridViewTextBoxColumn.Width = 125;
            // 
            // eNDTIMEDataGridViewTextBoxColumn
            // 
            this.eNDTIMEDataGridViewTextBoxColumn.DataPropertyName = "ENDTIME";
            this.eNDTIMEDataGridViewTextBoxColumn.HeaderText = "ENDTIME";
            this.eNDTIMEDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.eNDTIMEDataGridViewTextBoxColumn.Name = "eNDTIMEDataGridViewTextBoxColumn";
            this.eNDTIMEDataGridViewTextBoxColumn.Width = 125;
            // 
            // tOTALHOURSDataGridViewTextBoxColumn
            // 
            this.tOTALHOURSDataGridViewTextBoxColumn.DataPropertyName = "TOTALHOURS";
            this.tOTALHOURSDataGridViewTextBoxColumn.HeaderText = "TOTALHOURS";
            this.tOTALHOURSDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.tOTALHOURSDataGridViewTextBoxColumn.Name = "tOTALHOURSDataGridViewTextBoxColumn";
            this.tOTALHOURSDataGridViewTextBoxColumn.Width = 125;
            // 
            // sTATUSDataGridViewTextBoxColumn
            // 
            this.sTATUSDataGridViewTextBoxColumn.DataPropertyName = "STATUS";
            this.sTATUSDataGridViewTextBoxColumn.HeaderText = "STATUS";
            this.sTATUSDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.sTATUSDataGridViewTextBoxColumn.Name = "sTATUSDataGridViewTextBoxColumn";
            this.sTATUSDataGridViewTextBoxColumn.Width = 125;
            // 
            // rESERVATIONBindingSource1
            // 
            this.rESERVATIONBindingSource1.DataMember = "RESERVATION";
            this.rESERVATIONBindingSource1.DataSource = this.coworkingDBDataSet;
            // 
            // btnRESERVATIONShow
            // 
            this.btnRESERVATIONShow.Location = new System.Drawing.Point(763, 379);
            this.btnRESERVATIONShow.Name = "btnRESERVATIONShow";
            this.btnRESERVATIONShow.Size = new System.Drawing.Size(75, 23);
            this.btnRESERVATIONShow.TabIndex = 24;
            this.btnRESERVATIONShow.Text = "Show";
            this.btnRESERVATIONShow.UseVisualStyleBackColor = true;
            this.btnRESERVATIONShow.Click += new System.EventHandler(this.btnRESERVATIONShow_Click);
            // 
            // btnRESERVATIONUpdate
            // 
            this.btnRESERVATIONUpdate.Location = new System.Drawing.Point(519, 379);
            this.btnRESERVATIONUpdate.Name = "btnRESERVATIONUpdate";
            this.btnRESERVATIONUpdate.Size = new System.Drawing.Size(75, 23);
            this.btnRESERVATIONUpdate.TabIndex = 23;
            this.btnRESERVATIONUpdate.Text = "Update";
            this.btnRESERVATIONUpdate.UseVisualStyleBackColor = true;
            this.btnRESERVATIONUpdate.Click += new System.EventHandler(this.btnRESERVATIONUpdate_Click);
            // 
            // btnRESERVATIONDelete
            // 
            this.btnRESERVATIONDelete.Location = new System.Drawing.Point(287, 379);
            this.btnRESERVATIONDelete.Name = "btnRESERVATIONDelete";
            this.btnRESERVATIONDelete.Size = new System.Drawing.Size(75, 23);
            this.btnRESERVATIONDelete.TabIndex = 22;
            this.btnRESERVATIONDelete.Text = "Delete";
            this.btnRESERVATIONDelete.UseVisualStyleBackColor = true;
            this.btnRESERVATIONDelete.Click += new System.EventHandler(this.btnRESERVATIONDelete_Click);
            // 
            // btnRESERVATIONInsert
            // 
            this.btnRESERVATIONInsert.Location = new System.Drawing.Point(64, 379);
            this.btnRESERVATIONInsert.Name = "btnRESERVATIONInsert";
            this.btnRESERVATIONInsert.Size = new System.Drawing.Size(75, 23);
            this.btnRESERVATIONInsert.TabIndex = 21;
            this.btnRESERVATIONInsert.Text = "Insert";
            this.btnRESERVATIONInsert.UseVisualStyleBackColor = true;
            this.btnRESERVATIONInsert.Click += new System.EventHandler(this.btnRESERVATIONInsert_Click);
            // 
            // txtRESERVATIONDATE
            // 
            this.txtRESERVATIONDATE.Location = new System.Drawing.Point(148, 160);
            this.txtRESERVATIONDATE.Name = "txtRESERVATIONDATE";
            this.txtRESERVATIONDATE.Size = new System.Drawing.Size(100, 22);
            this.txtRESERVATIONDATE.TabIndex = 20;
            // 
            // txtRESERVATIONID
            // 
            this.txtRESERVATIONID.Location = new System.Drawing.Point(148, 123);
            this.txtRESERVATIONID.Name = "txtRESERVATIONID";
            this.txtRESERVATIONID.Size = new System.Drawing.Size(100, 22);
            this.txtRESERVATIONID.TabIndex = 19;
            // 
            // tetMEMBERIDFK
            // 
            this.tetMEMBERIDFK.Location = new System.Drawing.Point(148, 82);
            this.tetMEMBERIDFK.Name = "tetMEMBERIDFK";
            this.tetMEMBERIDFK.Size = new System.Drawing.Size(100, 22);
            this.tetMEMBERIDFK.TabIndex = 18;
            // 
            // txtWORKSPACEID
            // 
            this.txtWORKSPACEID.Location = new System.Drawing.Point(148, 44);
            this.txtWORKSPACEID.Name = "txtWORKSPACEID";
            this.txtWORKSPACEID.Size = new System.Drawing.Size(100, 22);
            this.txtWORKSPACEID.TabIndex = 17;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(18, 160);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(110, 16);
            this.label5.TabIndex = 16;
            this.label5.Text = "Reservation data";
            // 
            // labe12
            // 
            this.labe12.AutoSize = true;
            this.labe12.Location = new System.Drawing.Point(18, 123);
            this.labe12.Name = "labe12";
            this.labe12.Size = new System.Drawing.Size(94, 16);
            this.labe12.TabIndex = 15;
            this.labe12.Text = "Reservation Id";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(18, 82);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(71, 16);
            this.label7.TabIndex = 14;
            this.label7.Text = "Member Id";
            // 
            // label
            // 
            this.label.AutoSize = true;
            this.label.Location = new System.Drawing.Point(18, 44);
            this.label.Name = "label";
            this.label.Size = new System.Drawing.Size(91, 16);
            this.label.TabIndex = 13;
            this.label.Text = "Workspace Id";
            // 
            // tabPage3
            // 
            this.tabPage3.Controls.Add(this.Show);
            this.tabPage3.Controls.Add(this.dataGridView2);
            this.tabPage3.Location = new System.Drawing.Point(4, 25);
            this.tabPage3.Name = "tabPage3";
            this.tabPage3.Size = new System.Drawing.Size(926, 436);
            this.tabPage3.TabIndex = 2;
            this.tabPage3.Text = "Reports";
            this.tabPage3.UseVisualStyleBackColor = true;
            // 
            // Show
            // 
            this.Show.Location = new System.Drawing.Point(426, 393);
            this.Show.Name = "Show";
            this.Show.Size = new System.Drawing.Size(75, 23);
            this.Show.TabIndex = 1;
            this.Show.Text = "Show";
            this.Show.UseVisualStyleBackColor = true;
            this.Show.Click += new System.EventHandler(this.Show_Click);
            // 
            // dataGridView2
            // 
            this.dataGridView2.AllowUserToDeleteRows = false;
            this.dataGridView2.AutoGenerateColumns = false;
            this.dataGridView2.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView2.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.fULLNAMEDataGridViewTextBoxColumn1,
            this.cORPORATEAFFILIATIONDataGridViewTextBoxColumn1,
            this.rESERVATIONDATEDataGridViewTextBoxColumn1,
            this.sTARTTIMEDataGridViewTextBoxColumn1,
            this.eNDTIMEDataGridViewTextBoxColumn1,
            this.sTATUSDataGridViewTextBoxColumn1});
            this.dataGridView2.DataSource = this.rEPORTBindingSource1;
            this.dataGridView2.Location = new System.Drawing.Point(3, 3);
            this.dataGridView2.Name = "dataGridView2";
            this.dataGridView2.RowHeadersWidth = 51;
            this.dataGridView2.RowTemplate.Height = 24;
            this.dataGridView2.Size = new System.Drawing.Size(923, 369);
            this.dataGridView2.TabIndex = 0;
            this.dataGridView2.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView2_CellContentClick);
            // 
            // mEMBERSTableAdapter
            // 
            this.mEMBERSTableAdapter.ClearBeforeFill = true;
            // 
            // rESERVATIONBindingSource
            // 
            this.rESERVATIONBindingSource.DataMember = "RESERVATION";
            this.rESERVATIONBindingSource.DataSource = this.coworkingDBDataSet;
            // 
            // rESERVATIONTableAdapter
            // 
            this.rESERVATIONTableAdapter.ClearBeforeFill = true;
            // 
            // coworkingDBDataSetBindingSource
            // 
            this.coworkingDBDataSetBindingSource.DataSource = this.coworkingDBDataSet;
            this.coworkingDBDataSetBindingSource.Position = 0;
            // 
            // rESERVATIONBindingSource2
            // 
            this.rESERVATIONBindingSource2.DataMember = "RESERVATION";
            this.rESERVATIONBindingSource2.DataSource = this.coworkingDBDataSetBindingSource;
            // 
            // mEMBERSBindingSource1
            // 
            this.mEMBERSBindingSource1.DataMember = "MEMBERS";
            this.mEMBERSBindingSource1.DataSource = this.coworkingDBDataSetBindingSource;
            // 
            // coworkingDBDataSet1
            // 
            this.coworkingDBDataSet1.DataSetName = "CoworkingDBDataSet";
            this.coworkingDBDataSet1.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // rEPORTBindingSource
            // 
            this.rEPORTBindingSource.DataMember = "REPORT";
            this.rEPORTBindingSource.DataSource = this.coworkingDBDataSet1;
            // 
            // rEPORTTableAdapter
            // 
            this.rEPORTTableAdapter.ClearBeforeFill = true;
            // 
            // coworkingDBDataSet2
            // 
            this.coworkingDBDataSet2.DataSetName = "CoworkingDBDataSet";
            this.coworkingDBDataSet2.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // rEPORTBindingSource1
            // 
            this.rEPORTBindingSource1.DataMember = "REPORT";
            this.rEPORTBindingSource1.DataSource = this.coworkingDBDataSet2;
            // 
            // fULLNAMEDataGridViewTextBoxColumn1
            // 
            this.fULLNAMEDataGridViewTextBoxColumn1.DataPropertyName = "FULLNAME";
            this.fULLNAMEDataGridViewTextBoxColumn1.HeaderText = "FULLNAME";
            this.fULLNAMEDataGridViewTextBoxColumn1.MinimumWidth = 6;
            this.fULLNAMEDataGridViewTextBoxColumn1.Name = "fULLNAMEDataGridViewTextBoxColumn1";
            this.fULLNAMEDataGridViewTextBoxColumn1.Width = 125;
            // 
            // cORPORATEAFFILIATIONDataGridViewTextBoxColumn1
            // 
            this.cORPORATEAFFILIATIONDataGridViewTextBoxColumn1.DataPropertyName = "CORPORATEAFFILIATION";
            this.cORPORATEAFFILIATIONDataGridViewTextBoxColumn1.HeaderText = "CORPORATEAFFILIATION";
            this.cORPORATEAFFILIATIONDataGridViewTextBoxColumn1.MinimumWidth = 6;
            this.cORPORATEAFFILIATIONDataGridViewTextBoxColumn1.Name = "cORPORATEAFFILIATIONDataGridViewTextBoxColumn1";
            this.cORPORATEAFFILIATIONDataGridViewTextBoxColumn1.Width = 125;
            // 
            // rESERVATIONDATEDataGridViewTextBoxColumn1
            // 
            this.rESERVATIONDATEDataGridViewTextBoxColumn1.DataPropertyName = "RESERVATIONDATE";
            this.rESERVATIONDATEDataGridViewTextBoxColumn1.HeaderText = "RESERVATIONDATE";
            this.rESERVATIONDATEDataGridViewTextBoxColumn1.MinimumWidth = 6;
            this.rESERVATIONDATEDataGridViewTextBoxColumn1.Name = "rESERVATIONDATEDataGridViewTextBoxColumn1";
            this.rESERVATIONDATEDataGridViewTextBoxColumn1.Width = 125;
            // 
            // sTARTTIMEDataGridViewTextBoxColumn1
            // 
            this.sTARTTIMEDataGridViewTextBoxColumn1.DataPropertyName = "STARTTIME";
            this.sTARTTIMEDataGridViewTextBoxColumn1.HeaderText = "STARTTIME";
            this.sTARTTIMEDataGridViewTextBoxColumn1.MinimumWidth = 6;
            this.sTARTTIMEDataGridViewTextBoxColumn1.Name = "sTARTTIMEDataGridViewTextBoxColumn1";
            this.sTARTTIMEDataGridViewTextBoxColumn1.Width = 125;
            // 
            // eNDTIMEDataGridViewTextBoxColumn1
            // 
            this.eNDTIMEDataGridViewTextBoxColumn1.DataPropertyName = "ENDTIME";
            this.eNDTIMEDataGridViewTextBoxColumn1.HeaderText = "ENDTIME";
            this.eNDTIMEDataGridViewTextBoxColumn1.MinimumWidth = 6;
            this.eNDTIMEDataGridViewTextBoxColumn1.Name = "eNDTIMEDataGridViewTextBoxColumn1";
            this.eNDTIMEDataGridViewTextBoxColumn1.Width = 125;
            // 
            // sTATUSDataGridViewTextBoxColumn1
            // 
            this.sTATUSDataGridViewTextBoxColumn1.DataPropertyName = "STATUS";
            this.sTATUSDataGridViewTextBoxColumn1.HeaderText = "STATUS";
            this.sTATUSDataGridViewTextBoxColumn1.MinimumWidth = 6;
            this.sTATUSDataGridViewTextBoxColumn1.Name = "sTATUSDataGridViewTextBoxColumn1";
            this.sTATUSDataGridViewTextBoxColumn1.Width = 125;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(931, 468);
            this.Controls.Add(this.txt);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load_1);
            this.txt.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.tabPage1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMembers)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.mEMBERSBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.coworkingDBDataSet)).EndInit();
            this.tabPage2.ResumeLayout(false);
            this.tabPage2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.rESERVATIONBindingSource1)).EndInit();
            this.tabPage3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.rESERVATIONBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.coworkingDBDataSetBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.rESERVATIONBindingSource2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.mEMBERSBindingSource1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.coworkingDBDataSet1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.rEPORTBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.coworkingDBDataSet2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.rEPORTBindingSource1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl txt;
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
        private System.Windows.Forms.Button btnRESERVATIONShow;
        private System.Windows.Forms.Button btnRESERVATIONUpdate;
        private System.Windows.Forms.Button btnRESERVATIONDelete;
        private System.Windows.Forms.Button btnRESERVATIONInsert;
        private System.Windows.Forms.TextBox txtRESERVATIONDATE;
        private System.Windows.Forms.TextBox txtRESERVATIONID;
        private System.Windows.Forms.TextBox tetMEMBERIDFK;
        private System.Windows.Forms.TextBox txtWORKSPACEID;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label labe12;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label;
        private System.Windows.Forms.BindingSource rESERVATIONBindingSource;
        private CoworkingDBDataSetTableAdapters.RESERVATIONTableAdapter rESERVATIONTableAdapter;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.DataGridViewTextBoxColumn wORKSPACEIDDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn mEMBERIDDataGridViewTextBoxColumn1;
        private System.Windows.Forms.DataGridViewTextBoxColumn rESERVATIONIDDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn rESERVATIONDATEDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn sTARTTIMEDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn eNDTIMEDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn tOTALHOURSDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn sTATUSDataGridViewTextBoxColumn;
        private System.Windows.Forms.BindingSource rESERVATIONBindingSource1;
        private System.Windows.Forms.TextBox txtSTARTTIME;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txtSTATUS;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox txtENDTIME;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.TextBox txtTOTALHOURS;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Button Show;
        private System.Windows.Forms.DataGridView dataGridView2;
        private System.Windows.Forms.BindingSource rESERVATIONBindingSource2;
        private System.Windows.Forms.BindingSource coworkingDBDataSetBindingSource;
        private System.Windows.Forms.BindingSource mEMBERSBindingSource1;
        private CoworkingDBDataSet coworkingDBDataSet1;
        private System.Windows.Forms.BindingSource rEPORTBindingSource;
        private CoworkingDBDataSetTableAdapters.REPORTTableAdapter rEPORTTableAdapter;
        private CoworkingDBDataSet coworkingDBDataSet2;
        private System.Windows.Forms.BindingSource rEPORTBindingSource1;
        private System.Windows.Forms.DataGridViewTextBoxColumn fULLNAMEDataGridViewTextBoxColumn1;
        private System.Windows.Forms.DataGridViewTextBoxColumn cORPORATEAFFILIATIONDataGridViewTextBoxColumn1;
        private System.Windows.Forms.DataGridViewTextBoxColumn rESERVATIONDATEDataGridViewTextBoxColumn1;
        private System.Windows.Forms.DataGridViewTextBoxColumn sTARTTIMEDataGridViewTextBoxColumn1;
        private System.Windows.Forms.DataGridViewTextBoxColumn eNDTIMEDataGridViewTextBoxColumn1;
        private System.Windows.Forms.DataGridViewTextBoxColumn sTATUSDataGridViewTextBoxColumn1;
    }
}

