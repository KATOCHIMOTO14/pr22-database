using DecanatApp_boevv_sivolap.Forms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DecanatApp_boevv_sivolap
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void оПрограммеToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OPrograme frm = new OPrograme();
            frm.ShowDialog();
        }

        private void выходToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void группыToolStripMenuItem_Click(object sender, EventArgs e)
        {
            GroupForm frm = new GroupForm();
            frm.ShowDialog();
        }

        private void студентыToolStripMenuItem_Click(object sender, EventArgs e)
        {
            fmStudent frm = new fmStudent();
            frm.ShowDialog();
        }

        private void дисциплиныToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SubjectForm frm = new SubjectForm();
                frm.ShowDialog();
        }

        private void ведомостьToolStripMenuItem_Click(object sender, EventArgs e)
        {
            StatmentForm frm = new StatmentForm();
            frm.ShowDialog();
        }
    }
}
