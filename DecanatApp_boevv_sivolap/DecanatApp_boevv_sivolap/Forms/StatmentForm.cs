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
    public partial class StatmentForm : Form
    {
        public StatmentForm()
        {
            InitializeComponent();
        }

        private void gradesBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            this.Validate();
            this.gradesBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this.decanat_boevv_sivolapDataSet);

        }

        private void StatmentForm_Load(object sender, EventArgs e)
        {
            // TODO: данная строка кода позволяет загрузить данные в таблицу "decanat_boevv_sivolapDataSet.Subjects". При необходимости она может быть перемещена или удалена.
            this.subjectsTableAdapter.Fill(this.decanat_boevv_sivolapDataSet.Subjects);
            // TODO: данная строка кода позволяет загрузить данные в таблицу "decanat_boevv_sivolapDataSet.Students". При необходимости она может быть перемещена или удалена.
            this.studentsTableAdapter.Fill(this.decanat_boevv_sivolapDataSet.Students);
            // TODO: данная строка кода позволяет загрузить данные в таблицу "decanat_boevv_sivolapDataSet.Grades". При необходимости она может быть перемещена или удалена.
            this.gradesTableAdapter.Fill(this.decanat_boevv_sivolapDataSet.Grades);

        }

        private void tableLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void statusStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }
    }
}
