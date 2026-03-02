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
    public partial class SubjectForm : Form
    {
        public SubjectForm()
        {
            InitializeComponent();
        }

        private void subjectsBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            this.Validate();
            this.subjectsBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this.decanat_boevv_sivolapDataSet);

        }

        private void SubjectForm_Load(object sender, EventArgs e)
        {
            // TODO: данная строка кода позволяет загрузить данные в таблицу "decanat_boevv_sivolapDataSet.Subjects". При необходимости она может быть перемещена или удалена.
            this.subjectsTableAdapter.Fill(this.decanat_boevv_sivolapDataSet.Subjects);

        }

        private void button1_Click(object sender, EventArgs e)
        {
            subjectsBindingSource.Filter = "semestr=" + comboBox1.Text+ "'";
        }

        private void button2_Click(object sender, EventArgs e)
        {
            subjectsBindingSource.Filter = String.Empty;
        }
    }
}
