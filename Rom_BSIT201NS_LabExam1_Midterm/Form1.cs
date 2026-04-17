using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Rom_BSIT201NS_LabExam1_Midterm
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void openCashierToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void jeePOSIncToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Example2 newMDIChild = new Example2();
            newMDIChild.MdiParent = this;
            newMDIChild.Show();
        }

        private void simplePOSToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Example1 f = new Example1(); f.MdiParent = this; f.Show();
        }

        private void jeePOSOrderingToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Example4 f = new Example4(); f.MdiParent = this; f.Show();
        }

        private void pOSCashierToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void userAccountPageToolStripMenuItem_Click(object sender, EventArgs e)
        {
            User_AccountFrm f = new User_AccountFrm(); f.MdiParent = this; f.Show();
        }

        private void jeePOSIncToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            POS_Admin f = new POS_Admin(); f.MdiParent = this; f.Show();
        }

        private void payrolApplicationToolStripMenuItem_Click(object sender, EventArgs e)
        {
            EmployeeRegisteredFrm employee = new EmployeeRegisteredFrm();
            employee.MdiParent = this;
            employee.Show();
        }

        private void employeeRegistrationPageToolStripMenuItem_Click(object sender, EventArgs e)
        {
            EmployeeRegisteredFrm empInfo = new EmployeeRegisteredFrm();
            empInfo.MdiParent = this;
            empInfo.Show();
        }

        private void logoutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void tileVerticalToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.LayoutMdi(MdiLayout.TileVertical);
        }

        private void tileHorizontalToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.LayoutMdi(MdiLayout.TileHorizontal);
        }

        private void cascadeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.LayoutMdi(MdiLayout.Cascade);
        }

        private void jeePOSOrderingToolStripMenuItem1_Click(object sender, EventArgs e)
        {

        }
    }
}
