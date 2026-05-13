namespace Coworking
{
    partial class Available_Workspaces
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Available_Workspaces));
            System.Windows.Forms.Label dISTRICTLabel;
            System.Windows.Forms.Label aRCHITECTURALLAYOUTLabel;
            System.Windows.Forms.Label hUBNAMELabel;
            this.coworkingDBDataSet = new Coworking.CoworkingDBDataSet();
            this.uRBAN_HUBBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.uRBAN_HUBTableAdapter = new Coworking.CoworkingDBDataSetTableAdapters.URBAN_HUBTableAdapter();
            this.tableAdapterManager = new Coworking.CoworkingDBDataSetTableAdapters.TableAdapterManager();
            this.uRBAN_HUBBindingNavigator = new System.Windows.Forms.BindingNavigator(this.components);
            this.bindingNavigatorMoveFirstItem = new System.Windows.Forms.ToolStripButton();
            this.bindingNavigatorMovePreviousItem = new System.Windows.Forms.ToolStripButton();
            this.bindingNavigatorSeparator = new System.Windows.Forms.ToolStripSeparator();
            this.bindingNavigatorPositionItem = new System.Windows.Forms.ToolStripTextBox();
            this.bindingNavigatorCountItem = new System.Windows.Forms.ToolStripLabel();
            this.bindingNavigatorSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.bindingNavigatorMoveNextItem = new System.Windows.Forms.ToolStripButton();
            this.bindingNavigatorMoveLastItem = new System.Windows.Forms.ToolStripButton();
            this.bindingNavigatorSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.bindingNavigatorAddNewItem = new System.Windows.Forms.ToolStripButton();
            this.bindingNavigatorDeleteItem = new System.Windows.Forms.ToolStripButton();
            this.uRBAN_HUBBindingNavigatorSaveItem = new System.Windows.Forms.ToolStripButton();
            this.dISTRICTTextBox = new System.Windows.Forms.TextBox();
            this.aRCHITECTURALLAYOUTTextBox = new System.Windows.Forms.TextBox();
            this.wORKSPACEBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.wORKSPACETableAdapter = new Coworking.CoworkingDBDataSetTableAdapters.WORKSPACETableAdapter();
            this.wORKSPACEDataGridView = new System.Windows.Forms.DataGridView();
            this.dataGridViewTextBoxColumn1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn5 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewCheckBoxColumn1 = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.fKWORKSPACCONTAINSURBANHUBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.filter = new System.Windows.Forms.Button();
            this.hUBNAMETextBox = new System.Windows.Forms.TextBox();
            dISTRICTLabel = new System.Windows.Forms.Label();
            aRCHITECTURALLAYOUTLabel = new System.Windows.Forms.Label();
            hUBNAMELabel = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.coworkingDBDataSet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.uRBAN_HUBBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.uRBAN_HUBBindingNavigator)).BeginInit();
            this.uRBAN_HUBBindingNavigator.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.wORKSPACEBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.wORKSPACEDataGridView)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.fKWORKSPACCONTAINSURBANHUBindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // coworkingDBDataSet
            // 
            this.coworkingDBDataSet.DataSetName = "CoworkingDBDataSet";
            this.coworkingDBDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // uRBAN_HUBBindingSource
            // 
            this.uRBAN_HUBBindingSource.DataMember = "URBAN_HUB";
            this.uRBAN_HUBBindingSource.DataSource = this.coworkingDBDataSet;
            // 
            // uRBAN_HUBTableAdapter
            // 
            this.uRBAN_HUBTableAdapter.ClearBeforeFill = true;
            // 
            // tableAdapterManager
            // 
            this.tableAdapterManager.BackupDataSetBeforeUpdate = false;
            this.tableAdapterManager.EQUIPMENTTableAdapter = null;
            this.tableAdapterManager.MEMBERSTableAdapter = null;
            this.tableAdapterManager.RESERVATIONTableAdapter = null;
            this.tableAdapterManager.RESERVED_EQUIPMENTTableAdapter = null;
            this.tableAdapterManager.UpdateOrder = Coworking.CoworkingDBDataSetTableAdapters.TableAdapterManager.UpdateOrderOption.InsertUpdateDelete;
            this.tableAdapterManager.URBAN_HUBTableAdapter = this.uRBAN_HUBTableAdapter;
            this.tableAdapterManager.WORKSPACETableAdapter = this.wORKSPACETableAdapter;
            // 
            // uRBAN_HUBBindingNavigator
            // 
            this.uRBAN_HUBBindingNavigator.AddNewItem = this.bindingNavigatorAddNewItem;
            this.uRBAN_HUBBindingNavigator.BindingSource = this.uRBAN_HUBBindingSource;
            this.uRBAN_HUBBindingNavigator.CountItem = this.bindingNavigatorCountItem;
            this.uRBAN_HUBBindingNavigator.DeleteItem = this.bindingNavigatorDeleteItem;
            this.uRBAN_HUBBindingNavigator.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.bindingNavigatorMoveFirstItem,
            this.bindingNavigatorMovePreviousItem,
            this.bindingNavigatorSeparator,
            this.bindingNavigatorPositionItem,
            this.bindingNavigatorCountItem,
            this.bindingNavigatorSeparator1,
            this.bindingNavigatorMoveNextItem,
            this.bindingNavigatorMoveLastItem,
            this.bindingNavigatorSeparator2,
            this.bindingNavigatorAddNewItem,
            this.bindingNavigatorDeleteItem,
            this.uRBAN_HUBBindingNavigatorSaveItem});
            this.uRBAN_HUBBindingNavigator.Location = new System.Drawing.Point(0, 0);
            this.uRBAN_HUBBindingNavigator.MoveFirstItem = this.bindingNavigatorMoveFirstItem;
            this.uRBAN_HUBBindingNavigator.MoveLastItem = this.bindingNavigatorMoveLastItem;
            this.uRBAN_HUBBindingNavigator.MoveNextItem = this.bindingNavigatorMoveNextItem;
            this.uRBAN_HUBBindingNavigator.MovePreviousItem = this.bindingNavigatorMovePreviousItem;
            this.uRBAN_HUBBindingNavigator.Name = "uRBAN_HUBBindingNavigator";
            this.uRBAN_HUBBindingNavigator.PositionItem = this.bindingNavigatorPositionItem;
            this.uRBAN_HUBBindingNavigator.Size = new System.Drawing.Size(800, 25);
            this.uRBAN_HUBBindingNavigator.TabIndex = 0;
            this.uRBAN_HUBBindingNavigator.Text = "bindingNavigator1";
            // 
            // bindingNavigatorMoveFirstItem
            // 
            this.bindingNavigatorMoveFirstItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.bindingNavigatorMoveFirstItem.Image = ((System.Drawing.Image)(resources.GetObject("bindingNavigatorMoveFirstItem.Image")));
            this.bindingNavigatorMoveFirstItem.Name = "bindingNavigatorMoveFirstItem";
            this.bindingNavigatorMoveFirstItem.RightToLeftAutoMirrorImage = true;
            this.bindingNavigatorMoveFirstItem.Size = new System.Drawing.Size(23, 22);
            this.bindingNavigatorMoveFirstItem.Text = "Move first";
            // 
            // bindingNavigatorMovePreviousItem
            // 
            this.bindingNavigatorMovePreviousItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.bindingNavigatorMovePreviousItem.Image = ((System.Drawing.Image)(resources.GetObject("bindingNavigatorMovePreviousItem.Image")));
            this.bindingNavigatorMovePreviousItem.Name = "bindingNavigatorMovePreviousItem";
            this.bindingNavigatorMovePreviousItem.RightToLeftAutoMirrorImage = true;
            this.bindingNavigatorMovePreviousItem.Size = new System.Drawing.Size(23, 22);
            this.bindingNavigatorMovePreviousItem.Text = "Move previous";
            // 
            // bindingNavigatorSeparator
            // 
            this.bindingNavigatorSeparator.Name = "bindingNavigatorSeparator";
            this.bindingNavigatorSeparator.Size = new System.Drawing.Size(6, 25);
            // 
            // bindingNavigatorPositionItem
            // 
            this.bindingNavigatorPositionItem.AccessibleName = "Position";
            this.bindingNavigatorPositionItem.AutoSize = false;
            this.bindingNavigatorPositionItem.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.bindingNavigatorPositionItem.Name = "bindingNavigatorPositionItem";
            this.bindingNavigatorPositionItem.Size = new System.Drawing.Size(50, 23);
            this.bindingNavigatorPositionItem.Text = "0";
            this.bindingNavigatorPositionItem.ToolTipText = "Current position";
            // 
            // bindingNavigatorCountItem
            // 
            this.bindingNavigatorCountItem.Name = "bindingNavigatorCountItem";
            this.bindingNavigatorCountItem.Size = new System.Drawing.Size(35, 22);
            this.bindingNavigatorCountItem.Text = "of {0}";
            this.bindingNavigatorCountItem.ToolTipText = "Total number of items";
            // 
            // bindingNavigatorSeparator1
            // 
            this.bindingNavigatorSeparator1.Name = "bindingNavigatorSeparator";
            this.bindingNavigatorSeparator1.Size = new System.Drawing.Size(6, 25);
            // 
            // bindingNavigatorMoveNextItem
            // 
            this.bindingNavigatorMoveNextItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.bindingNavigatorMoveNextItem.Image = ((System.Drawing.Image)(resources.GetObject("bindingNavigatorMoveNextItem.Image")));
            this.bindingNavigatorMoveNextItem.Name = "bindingNavigatorMoveNextItem";
            this.bindingNavigatorMoveNextItem.RightToLeftAutoMirrorImage = true;
            this.bindingNavigatorMoveNextItem.Size = new System.Drawing.Size(23, 22);
            this.bindingNavigatorMoveNextItem.Text = "Move next";
            // 
            // bindingNavigatorMoveLastItem
            // 
            this.bindingNavigatorMoveLastItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.bindingNavigatorMoveLastItem.Image = ((System.Drawing.Image)(resources.GetObject("bindingNavigatorMoveLastItem.Image")));
            this.bindingNavigatorMoveLastItem.Name = "bindingNavigatorMoveLastItem";
            this.bindingNavigatorMoveLastItem.RightToLeftAutoMirrorImage = true;
            this.bindingNavigatorMoveLastItem.Size = new System.Drawing.Size(23, 22);
            this.bindingNavigatorMoveLastItem.Text = "Move last";
            // 
            // bindingNavigatorSeparator2
            // 
            this.bindingNavigatorSeparator2.Name = "bindingNavigatorSeparator";
            this.bindingNavigatorSeparator2.Size = new System.Drawing.Size(6, 25);
            // 
            // bindingNavigatorAddNewItem
            // 
            this.bindingNavigatorAddNewItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.bindingNavigatorAddNewItem.Image = ((System.Drawing.Image)(resources.GetObject("bindingNavigatorAddNewItem.Image")));
            this.bindingNavigatorAddNewItem.Name = "bindingNavigatorAddNewItem";
            this.bindingNavigatorAddNewItem.RightToLeftAutoMirrorImage = true;
            this.bindingNavigatorAddNewItem.Size = new System.Drawing.Size(23, 22);
            this.bindingNavigatorAddNewItem.Text = "Add new";
            // 
            // bindingNavigatorDeleteItem
            // 
            this.bindingNavigatorDeleteItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.bindingNavigatorDeleteItem.Image = ((System.Drawing.Image)(resources.GetObject("bindingNavigatorDeleteItem.Image")));
            this.bindingNavigatorDeleteItem.Name = "bindingNavigatorDeleteItem";
            this.bindingNavigatorDeleteItem.RightToLeftAutoMirrorImage = true;
            this.bindingNavigatorDeleteItem.Size = new System.Drawing.Size(23, 22);
            this.bindingNavigatorDeleteItem.Text = "Delete";
            // 
            // uRBAN_HUBBindingNavigatorSaveItem
            // 
            this.uRBAN_HUBBindingNavigatorSaveItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.uRBAN_HUBBindingNavigatorSaveItem.Image = ((System.Drawing.Image)(resources.GetObject("uRBAN_HUBBindingNavigatorSaveItem.Image")));
            this.uRBAN_HUBBindingNavigatorSaveItem.Name = "uRBAN_HUBBindingNavigatorSaveItem";
            this.uRBAN_HUBBindingNavigatorSaveItem.Size = new System.Drawing.Size(23, 22);
            this.uRBAN_HUBBindingNavigatorSaveItem.Text = "Save Data";
            this.uRBAN_HUBBindingNavigatorSaveItem.Click += new System.EventHandler(this.uRBAN_HUBBindingNavigatorSaveItem_Click);
            // 
            // dISTRICTLabel
            // 
            dISTRICTLabel.AutoSize = true;
            dISTRICTLabel.Location = new System.Drawing.Point(235, 113);
            dISTRICTLabel.Name = "dISTRICTLabel";
            dISTRICTLabel.Size = new System.Drawing.Size(60, 13);
            dISTRICTLabel.TabIndex = 5;
            dISTRICTLabel.Text = "DISTRICT:";
            // 
            // dISTRICTTextBox
            // 
            this.dISTRICTTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.uRBAN_HUBBindingSource, "DISTRICT", true));
            this.dISTRICTTextBox.Location = new System.Drawing.Point(384, 110);
            this.dISTRICTTextBox.Name = "dISTRICTTextBox";
            this.dISTRICTTextBox.Size = new System.Drawing.Size(100, 20);
            this.dISTRICTTextBox.TabIndex = 6;
            // 
            // aRCHITECTURALLAYOUTLabel
            // 
            aRCHITECTURALLAYOUTLabel.AutoSize = true;
            aRCHITECTURALLAYOUTLabel.Location = new System.Drawing.Point(235, 139);
            aRCHITECTURALLAYOUTLabel.Name = "aRCHITECTURALLAYOUTLabel";
            aRCHITECTURALLAYOUTLabel.Size = new System.Drawing.Size(143, 13);
            aRCHITECTURALLAYOUTLabel.TabIndex = 7;
            aRCHITECTURALLAYOUTLabel.Text = "ARCHITECTURALLAYOUT:";
            // 
            // aRCHITECTURALLAYOUTTextBox
            // 
            this.aRCHITECTURALLAYOUTTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.uRBAN_HUBBindingSource, "ARCHITECTURALLAYOUT", true));
            this.aRCHITECTURALLAYOUTTextBox.Location = new System.Drawing.Point(384, 136);
            this.aRCHITECTURALLAYOUTTextBox.Name = "aRCHITECTURALLAYOUTTextBox";
            this.aRCHITECTURALLAYOUTTextBox.Size = new System.Drawing.Size(100, 20);
            this.aRCHITECTURALLAYOUTTextBox.TabIndex = 8;
            // 
            // wORKSPACEBindingSource
            // 
            this.wORKSPACEBindingSource.DataMember = "WORKSPACE";
            this.wORKSPACEBindingSource.DataSource = this.coworkingDBDataSet;
            // 
            // wORKSPACETableAdapter
            // 
            this.wORKSPACETableAdapter.ClearBeforeFill = true;
            // 
            // wORKSPACEDataGridView
            // 
            this.wORKSPACEDataGridView.AutoGenerateColumns = false;
            this.wORKSPACEDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.wORKSPACEDataGridView.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dataGridViewTextBoxColumn1,
            this.dataGridViewTextBoxColumn2,
            this.dataGridViewTextBoxColumn3,
            this.dataGridViewTextBoxColumn4,
            this.dataGridViewTextBoxColumn5,
            this.dataGridViewCheckBoxColumn1});
            this.wORKSPACEDataGridView.DataSource = this.fKWORKSPACCONTAINSURBANHUBindingSource;
            this.wORKSPACEDataGridView.Location = new System.Drawing.Point(57, 293);
            this.wORKSPACEDataGridView.Name = "wORKSPACEDataGridView";
            this.wORKSPACEDataGridView.Size = new System.Drawing.Size(674, 220);
            this.wORKSPACEDataGridView.TabIndex = 9;
            this.wORKSPACEDataGridView.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.wORKSPACEDataGridView_CellContentClick);
            // 
            // dataGridViewTextBoxColumn1
            // 
            this.dataGridViewTextBoxColumn1.DataPropertyName = "HUBID";
            this.dataGridViewTextBoxColumn1.HeaderText = "HUBID";
            this.dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
            // 
            // dataGridViewTextBoxColumn2
            // 
            this.dataGridViewTextBoxColumn2.DataPropertyName = "WORKSPACEID_";
            this.dataGridViewTextBoxColumn2.HeaderText = "WORKSPACEID_";
            this.dataGridViewTextBoxColumn2.Name = "dataGridViewTextBoxColumn2";
            // 
            // dataGridViewTextBoxColumn3
            // 
            this.dataGridViewTextBoxColumn3.DataPropertyName = "WORKSPACETYPE";
            this.dataGridViewTextBoxColumn3.HeaderText = "WORKSPACETYPE";
            this.dataGridViewTextBoxColumn3.Name = "dataGridViewTextBoxColumn3";
            // 
            // dataGridViewTextBoxColumn4
            // 
            this.dataGridViewTextBoxColumn4.DataPropertyName = "HOURLYRATE";
            this.dataGridViewTextBoxColumn4.HeaderText = "HOURLYRATE";
            this.dataGridViewTextBoxColumn4.Name = "dataGridViewTextBoxColumn4";
            // 
            // dataGridViewTextBoxColumn5
            // 
            this.dataGridViewTextBoxColumn5.DataPropertyName = "DAILYRATE";
            this.dataGridViewTextBoxColumn5.HeaderText = "DAILYRATE";
            this.dataGridViewTextBoxColumn5.Name = "dataGridViewTextBoxColumn5";
            // 
            // dataGridViewCheckBoxColumn1
            // 
            this.dataGridViewCheckBoxColumn1.DataPropertyName = "AVAILABILITYSTATUS";
            this.dataGridViewCheckBoxColumn1.HeaderText = "AVAILABILITYSTATUS";
            this.dataGridViewCheckBoxColumn1.Name = "dataGridViewCheckBoxColumn1";
            // 
            // fKWORKSPACCONTAINSURBANHUBindingSource
            // 
            this.fKWORKSPACCONTAINSURBANHUBindingSource.DataMember = "FK_WORKSPAC_CONTAINS_URBAN_HU";
            this.fKWORKSPACCONTAINSURBANHUBindingSource.DataSource = this.uRBAN_HUBBindingSource;
            // 
            // filter
            // 
            this.filter.Location = new System.Drawing.Point(321, 243);
            this.filter.Name = "filter";
            this.filter.Size = new System.Drawing.Size(75, 23);
            this.filter.TabIndex = 10;
            this.filter.Text = "Filter Data";
            this.filter.UseVisualStyleBackColor = true;
            this.filter.Click += new System.EventHandler(this.filter_Click);
            // 
            // hUBNAMELabel
            // 
            hUBNAMELabel.AutoSize = true;
            hUBNAMELabel.Location = new System.Drawing.Point(235, 87);
            hUBNAMELabel.Name = "hUBNAMELabel";
            hUBNAMELabel.Size = new System.Drawing.Size(64, 13);
            hUBNAMELabel.TabIndex = 3;
            hUBNAMELabel.Text = "HUBNAME:";
            // 
            // hUBNAMETextBox
            // 
            this.hUBNAMETextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.uRBAN_HUBBindingSource, "HUBNAME", true));
            this.hUBNAMETextBox.Location = new System.Drawing.Point(384, 84);
            this.hUBNAMETextBox.Name = "hUBNAMETextBox";
            this.hUBNAMETextBox.Size = new System.Drawing.Size(100, 20);
            this.hUBNAMETextBox.TabIndex = 4;
            // 
            // Available_Workspaces
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 514);
            this.Controls.Add(this.filter);
            this.Controls.Add(this.wORKSPACEDataGridView);
            this.Controls.Add(hUBNAMELabel);
            this.Controls.Add(this.hUBNAMETextBox);
            this.Controls.Add(dISTRICTLabel);
            this.Controls.Add(this.dISTRICTTextBox);
            this.Controls.Add(aRCHITECTURALLAYOUTLabel);
            this.Controls.Add(this.aRCHITECTURALLAYOUTTextBox);
            this.Controls.Add(this.uRBAN_HUBBindingNavigator);
            this.Name = "Available_Workspaces";
            this.Text = "Available_Workspaces";
            this.Load += new System.EventHandler(this.Available_Workspaces_Load);
            ((System.ComponentModel.ISupportInitialize)(this.coworkingDBDataSet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.uRBAN_HUBBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.uRBAN_HUBBindingNavigator)).EndInit();
            this.uRBAN_HUBBindingNavigator.ResumeLayout(false);
            this.uRBAN_HUBBindingNavigator.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.wORKSPACEBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.wORKSPACEDataGridView)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.fKWORKSPACCONTAINSURBANHUBindingSource)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private CoworkingDBDataSet coworkingDBDataSet;
        private System.Windows.Forms.BindingSource uRBAN_HUBBindingSource;
        private CoworkingDBDataSetTableAdapters.URBAN_HUBTableAdapter uRBAN_HUBTableAdapter;
        private CoworkingDBDataSetTableAdapters.TableAdapterManager tableAdapterManager;
        private System.Windows.Forms.BindingNavigator uRBAN_HUBBindingNavigator;
        private System.Windows.Forms.ToolStripButton bindingNavigatorAddNewItem;
        private System.Windows.Forms.ToolStripLabel bindingNavigatorCountItem;
        private System.Windows.Forms.ToolStripButton bindingNavigatorDeleteItem;
        private System.Windows.Forms.ToolStripButton bindingNavigatorMoveFirstItem;
        private System.Windows.Forms.ToolStripButton bindingNavigatorMovePreviousItem;
        private System.Windows.Forms.ToolStripSeparator bindingNavigatorSeparator;
        private System.Windows.Forms.ToolStripTextBox bindingNavigatorPositionItem;
        private System.Windows.Forms.ToolStripSeparator bindingNavigatorSeparator1;
        private System.Windows.Forms.ToolStripButton bindingNavigatorMoveNextItem;
        private System.Windows.Forms.ToolStripButton bindingNavigatorMoveLastItem;
        private System.Windows.Forms.ToolStripSeparator bindingNavigatorSeparator2;
        private System.Windows.Forms.ToolStripButton uRBAN_HUBBindingNavigatorSaveItem;
        private System.Windows.Forms.TextBox dISTRICTTextBox;
        private System.Windows.Forms.TextBox aRCHITECTURALLAYOUTTextBox;
        private CoworkingDBDataSetTableAdapters.WORKSPACETableAdapter wORKSPACETableAdapter;
        private System.Windows.Forms.BindingSource wORKSPACEBindingSource;
        private System.Windows.Forms.DataGridView wORKSPACEDataGridView;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn3;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn4;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn5;
        private System.Windows.Forms.DataGridViewCheckBoxColumn dataGridViewCheckBoxColumn1;
        private System.Windows.Forms.BindingSource fKWORKSPACCONTAINSURBANHUBindingSource;
        private System.Windows.Forms.Button filter;
        private System.Windows.Forms.TextBox hUBNAMETextBox;
    }
}