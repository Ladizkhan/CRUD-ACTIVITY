namespace CRUD_ACTIVITY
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
            this.lblID = new System.Windows.Forms.Label();
            this.txtID = new System.Windows.Forms.TextBox();
            this.cmbPROGRAM = new System.Windows.Forms.ComboBox();
            this.txtNAME = new System.Windows.Forms.TextBox();
            this.lblNAME = new System.Windows.Forms.Label();
            this.lblPROGRAM = new System.Windows.Forms.Label();
            this.txtNUM = new System.Windows.Forms.TextBox();
            this.lblNUM = new System.Windows.Forms.Label();
            this.txtEMAIL = new System.Windows.Forms.TextBox();
            this.lblEMAIL = new System.Windows.Forms.Label();
            this.btnSAVE = new System.Windows.Forms.Button();
            this.btnUPDATE = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.dbinfoDataSet = new CRUD_ACTIVITY.dbinfoDataSet();
            this.tblInfoBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.tblInfoTableAdapter = new CRUD_ACTIVITY.dbinfoDataSetTableAdapters.tblInfoTableAdapter();
            this.tableAdapterManager = new CRUD_ACTIVITY.dbinfoDataSetTableAdapters.TableAdapterManager();
            this.dGridView = new System.Windows.Forms.DataGridView();
            this.dataGridViewTextBoxColumn1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn5 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.dbinfoDataSet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tblInfoBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dGridView)).BeginInit();
            this.SuspendLayout();
            // 
            // lblID
            // 
            this.lblID.AutoSize = true;
            this.lblID.Font = new System.Drawing.Font("Microsoft Tai Le", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblID.Location = new System.Drawing.Point(57, 82);
            this.lblID.Name = "lblID";
            this.lblID.Size = new System.Drawing.Size(58, 21);
            this.lblID.TabIndex = 0;
            this.lblID.Text = "ID No:";
            // 
            // txtID
            // 
            this.txtID.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtID.Location = new System.Drawing.Point(117, 79);
            this.txtID.Multiline = true;
            this.txtID.Name = "txtID";
            this.txtID.Size = new System.Drawing.Size(163, 30);
            this.txtID.TabIndex = 1;
            // 
            // cmbPROGRAM
            // 
            this.cmbPROGRAM.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPROGRAM.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbPROGRAM.FormattingEnabled = true;
            this.cmbPROGRAM.Items.AddRange(new object[] {
            "BSIT",
            "BSCRIM",
            "BSED",
            "BSTM",
            "BSRM"});
            this.cmbPROGRAM.Location = new System.Drawing.Point(140, 151);
            this.cmbPROGRAM.Name = "cmbPROGRAM";
            this.cmbPROGRAM.Size = new System.Drawing.Size(140, 28);
            this.cmbPROGRAM.TabIndex = 2;
            // 
            // txtNAME
            // 
            this.txtNAME.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtNAME.Location = new System.Drawing.Point(117, 115);
            this.txtNAME.Multiline = true;
            this.txtNAME.Name = "txtNAME";
            this.txtNAME.Size = new System.Drawing.Size(163, 30);
            this.txtNAME.TabIndex = 4;
            // 
            // lblNAME
            // 
            this.lblNAME.AutoSize = true;
            this.lblNAME.Font = new System.Drawing.Font("Microsoft Tai Le", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNAME.Location = new System.Drawing.Point(57, 118);
            this.lblNAME.Name = "lblNAME";
            this.lblNAME.Size = new System.Drawing.Size(60, 21);
            this.lblNAME.TabIndex = 3;
            this.lblNAME.Text = "Name:";
            // 
            // lblPROGRAM
            // 
            this.lblPROGRAM.AutoSize = true;
            this.lblPROGRAM.Font = new System.Drawing.Font("Microsoft Tai Le", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPROGRAM.Location = new System.Drawing.Point(58, 155);
            this.lblPROGRAM.Name = "lblPROGRAM";
            this.lblPROGRAM.Size = new System.Drawing.Size(80, 21);
            this.lblPROGRAM.TabIndex = 7;
            this.lblPROGRAM.Text = "Program:";
            // 
            // txtNUM
            // 
            this.txtNUM.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtNUM.Location = new System.Drawing.Point(163, 185);
            this.txtNUM.MaxLength = 11;
            this.txtNUM.Multiline = true;
            this.txtNUM.Name = "txtNUM";
            this.txtNUM.Size = new System.Drawing.Size(117, 30);
            this.txtNUM.TabIndex = 9;
            // 
            // lblNUM
            // 
            this.lblNUM.AutoSize = true;
            this.lblNUM.Font = new System.Drawing.Font("Microsoft Tai Le", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNUM.Location = new System.Drawing.Point(57, 188);
            this.lblNUM.Name = "lblNUM";
            this.lblNUM.Size = new System.Drawing.Size(100, 21);
            this.lblNUM.TabIndex = 8;
            this.lblNUM.Text = "Contact No:";
            // 
            // txtEMAIL
            // 
            this.txtEMAIL.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtEMAIL.Location = new System.Drawing.Point(117, 221);
            this.txtEMAIL.Multiline = true;
            this.txtEMAIL.Name = "txtEMAIL";
            this.txtEMAIL.Size = new System.Drawing.Size(163, 30);
            this.txtEMAIL.TabIndex = 11;
            // 
            // lblEMAIL
            // 
            this.lblEMAIL.AutoSize = true;
            this.lblEMAIL.Font = new System.Drawing.Font("Microsoft Tai Le", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEMAIL.Location = new System.Drawing.Point(58, 230);
            this.lblEMAIL.Name = "lblEMAIL";
            this.lblEMAIL.Size = new System.Drawing.Size(57, 21);
            this.lblEMAIL.TabIndex = 10;
            this.lblEMAIL.Text = "Email:";
            // 
            // btnSAVE
            // 
            this.btnSAVE.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSAVE.Location = new System.Drawing.Point(44, 304);
            this.btnSAVE.Name = "btnSAVE";
            this.btnSAVE.Size = new System.Drawing.Size(75, 23);
            this.btnSAVE.TabIndex = 12;
            this.btnSAVE.Text = "SAVE";
            this.btnSAVE.UseVisualStyleBackColor = true;
            this.btnSAVE.Click += new System.EventHandler(this.btnSAVE_Click);
            // 
            // btnUPDATE
            // 
            this.btnUPDATE.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnUPDATE.Location = new System.Drawing.Point(145, 304);
            this.btnUPDATE.Name = "btnUPDATE";
            this.btnUPDATE.Size = new System.Drawing.Size(88, 23);
            this.btnUPDATE.TabIndex = 13;
            this.btnUPDATE.Text = "UPDATE";
            this.btnUPDATE.UseVisualStyleBackColor = true;
            this.btnUPDATE.Click += new System.EventHandler(this.button2_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDelete.Location = new System.Drawing.Point(259, 304);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(88, 23);
            this.btnDelete.TabIndex = 14;
            this.btnDelete.Text = "DELETE";
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // dbinfoDataSet
            // 
            this.dbinfoDataSet.DataSetName = "dbinfoDataSet";
            this.dbinfoDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // tblInfoBindingSource
            // 
            this.tblInfoBindingSource.DataMember = "tblInfo";
            this.tblInfoBindingSource.DataSource = this.dbinfoDataSet;
            // 
            // tblInfoTableAdapter
            // 
            this.tblInfoTableAdapter.ClearBeforeFill = true;
            // 
            // tableAdapterManager
            // 
            this.tableAdapterManager.BackupDataSetBeforeUpdate = false;
            this.tableAdapterManager.tblInfoTableAdapter = this.tblInfoTableAdapter;
            this.tableAdapterManager.UpdateOrder = CRUD_ACTIVITY.dbinfoDataSetTableAdapters.TableAdapterManager.UpdateOrderOption.InsertUpdateDelete;
            // 
            // dGridView
            // 
            this.dGridView.AutoGenerateColumns = false;
            this.dGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dGridView.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dataGridViewTextBoxColumn1,
            this.dataGridViewTextBoxColumn2,
            this.dataGridViewTextBoxColumn3,
            this.dataGridViewTextBoxColumn4,
            this.dataGridViewTextBoxColumn5});
            this.dGridView.DataSource = this.tblInfoBindingSource;
            this.dGridView.Location = new System.Drawing.Point(330, 48);
            this.dGridView.Name = "dGridView";
            this.dGridView.ReadOnly = true;
            this.dGridView.Size = new System.Drawing.Size(364, 222);
            this.dGridView.TabIndex = 16;
            this.dGridView.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dGridView_CellClick);
            this.dGridView.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dGridView_CellClick);
            // 
            // dataGridViewTextBoxColumn1
            // 
            this.dataGridViewTextBoxColumn1.DataPropertyName = "IdNoLCB";
            this.dataGridViewTextBoxColumn1.HeaderText = "IdNoLCB";
            this.dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
            this.dataGridViewTextBoxColumn1.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn2
            // 
            this.dataGridViewTextBoxColumn2.DataPropertyName = "NameLCB";
            this.dataGridViewTextBoxColumn2.HeaderText = "NameLCB";
            this.dataGridViewTextBoxColumn2.Name = "dataGridViewTextBoxColumn2";
            this.dataGridViewTextBoxColumn2.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn3
            // 
            this.dataGridViewTextBoxColumn3.DataPropertyName = "ProgramLCB";
            this.dataGridViewTextBoxColumn3.HeaderText = "ProgramLCB";
            this.dataGridViewTextBoxColumn3.Name = "dataGridViewTextBoxColumn3";
            this.dataGridViewTextBoxColumn3.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn4
            // 
            this.dataGridViewTextBoxColumn4.DataPropertyName = "ContactNoLCB";
            this.dataGridViewTextBoxColumn4.HeaderText = "ContactNoLCB";
            this.dataGridViewTextBoxColumn4.Name = "dataGridViewTextBoxColumn4";
            this.dataGridViewTextBoxColumn4.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn5
            // 
            this.dataGridViewTextBoxColumn5.DataPropertyName = "EmailLCB";
            this.dataGridViewTextBoxColumn5.HeaderText = "EmailLCB";
            this.dataGridViewTextBoxColumn5.Name = "dataGridViewTextBoxColumn5";
            this.dataGridViewTextBoxColumn5.ReadOnly = true;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(721, 768);
            this.Controls.Add(this.dGridView);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.btnUPDATE);
            this.Controls.Add(this.btnSAVE);
            this.Controls.Add(this.txtEMAIL);
            this.Controls.Add(this.lblEMAIL);
            this.Controls.Add(this.txtNUM);
            this.Controls.Add(this.lblNUM);
            this.Controls.Add(this.lblPROGRAM);
            this.Controls.Add(this.txtNAME);
            this.Controls.Add(this.lblNAME);
            this.Controls.Add(this.cmbPROGRAM);
            this.Controls.Add(this.txtID);
            this.Controls.Add(this.lblID);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dbinfoDataSet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tblInfoBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dGridView)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblID;
        private System.Windows.Forms.TextBox txtID;
        private System.Windows.Forms.ComboBox cmbPROGRAM;
        private System.Windows.Forms.TextBox txtNAME;
        private System.Windows.Forms.Label lblNAME;
        private System.Windows.Forms.Label lblPROGRAM;
        private System.Windows.Forms.TextBox txtNUM;
        private System.Windows.Forms.Label lblNUM;
        private System.Windows.Forms.TextBox txtEMAIL;
        private System.Windows.Forms.Label lblEMAIL;
        private System.Windows.Forms.Button btnSAVE;
        private System.Windows.Forms.Button btnUPDATE;
        private System.Windows.Forms.Button btnDelete;
        private dbinfoDataSet dbinfoDataSet;
        private System.Windows.Forms.BindingSource tblInfoBindingSource;
        private dbinfoDataSetTableAdapters.tblInfoTableAdapter tblInfoTableAdapter;
        private dbinfoDataSetTableAdapters.TableAdapterManager tableAdapterManager;
        private System.Windows.Forms.DataGridView dGridView;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn3;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn4;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn5;
    }
}

