using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CRUD_ACTIVITY
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        public void OutData()
        {
            DataBase db = new DataBase();
            dGridView.DataSource = db.selectCmd("select * from tblInfo");
        }

       

        public void clear()
        {
            txtID.Clear();
            txtNAME.Clear();
            cmbPROGRAM.SelectedIndex = - 1;
            txtNUM.Clear();
            txtEMAIL.Clear();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'dbinfoDataSet.tblInfo' table. You can move, or remove it, as needed.
            //this.tblInfoTableAdapter.Fill(this.dbinfoDataSet.tblInfo);
            OutData();
        }

        private void btnSAVE_Click(object sender, EventArgs e)
        {
            
            string sql = "insert into tblInfo Values ('"
                + txtID.Text +"','"
                + txtNAME.Text + "','"
                + cmbPROGRAM.Text + "','"
                + txtNUM.Text +"', '" 
                + txtEMAIL.Text +"')";

            DataBase dB = new DataBase();
            
            if (dB.cudCmd(sql) >= 0 )
            {
                
                OutData();
                clear();
                MessageBox.Show("Record has been successfully inserted.", "Success",
                MessageBoxButtons.OK, 
                MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Something is wrong.", "Success",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
            }
        }

       

        private void tblInfoBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            this.Validate();
            this.tblInfoBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this.dbinfoDataSet);

        }

        private void dGridView_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex < 0) return;

                DataGridViewRow row = dGridView.Rows[e.RowIndex];
                

                txtID.Text = row.Cells["dataGridViewTextBoxColumn1"].Value?.ToString() ?? "";
                txtNAME.Text = row.Cells["dataGridViewTextBoxColumn2"].Value?.ToString() ?? "";
                cmbPROGRAM.Text = row.Cells["dataGridViewTextBoxColumn3"].Value?.ToString() ?? "";
                txtNUM.Text = row.Cells["dataGridViewTextBoxColumn4"].Value?.ToString() ?? "";
                txtEMAIL.Text = row.Cells["dataGridViewTextBoxColumn5"].Value?.ToString() ?? "";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error Loading Data: " + ex.Message);
            }


        }

        

        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                string sql = "UPDATE tblInfo SET " +
                             "NameLCB='" + txtNAME.Text + "', " +
                             "ProgramLCB='" + cmbPROGRAM.Text + "', " +
                             "ContactNoLCB='" + txtNUM.Text + "', " +
                             "EmailLCB='" + txtEMAIL.Text + "' " +
                             "WHERE IdnoLCB='" + txtID.Text + "'";

                DataBase dB = new DataBase();

                if (dB.cudCmd(sql) > 0)
                {
                    OutData();
                    clear();

                    MessageBox.Show("Record has been updated.", "Update Success",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                }
                else
                {
                    MessageBox.Show("Something is wrong.", "Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }

        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            

            try
            {
                string sql = "Delete from tblInfo WHERE IdnoLCB='" + txtID.Text + "'";

                DataBase dB = new DataBase();

                if (dB.cudCmd(sql) > 0)
                {
                    OutData();
                    clear();

                    MessageBox.Show("Record has been deleted.", "Update Success",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                }
                else
                {
                    MessageBox.Show("Something is wrong.", "Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void dGridView_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex < 0) return;

                DataGridViewRow row = dGridView.Rows[e.RowIndex];


                txtID.Text = row.Cells["dataGridViewTextBoxColumn1"].Value?.ToString() ?? "";
                txtNAME.Text = row.Cells["dataGridViewTextBoxColumn2"].Value?.ToString() ?? "";
                cmbPROGRAM.Text = row.Cells["dataGridViewTextBoxColumn3"].Value?.ToString() ?? "";
                txtNUM.Text = row.Cells["dataGridViewTextBoxColumn4"].Value?.ToString() ?? "";
                txtEMAIL.Text = row.Cells["dataGridViewTextBoxColumn5"].Value?.ToString() ?? "";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error Loading Data: " + ex.Message);
            }
        }
    }
    
}
