using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DecanatApp_boevv_sivolap.Forms
{
    public partial class fmStudent : Form
    {
        public fmStudent()
        {
            InitializeComponent();
        }

        private void groupsBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            this.Validate();
            this.groupsBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this.decanat_boevv_sivolapDataSet);

        }

        private void groupsBindingNavigatorSaveItem_Click_1(object sender, EventArgs e)
        {
            this.Validate();
            this.groupsBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this.decanat_boevv_sivolapDataSet);

        }

        private void fmStudent_Load(object sender, EventArgs e)
        {
            // TODO: данная строка кода позволяет загрузить данные в таблицу "decanat_boevv_sivolapDataSet.Students". При необходимости она может быть перемещена или удалена.
            this.studentsTableAdapter.Fill(this.decanat_boevv_sivolapDataSet.Students);
            // TODO: данная строка кода позволяет загрузить данные в таблицу "decanat_boevv_sivolapDataSet.Groups". При необходимости она может быть перемещена или удалена.
            this.groupsTableAdapter.Fill(this.decanat_boevv_sivolapDataSet.Groups);

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void groupNameLabel_Click(object sender, EventArgs e)
        {

        }

        private void groupNameComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
