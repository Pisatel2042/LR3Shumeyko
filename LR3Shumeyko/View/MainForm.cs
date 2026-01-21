using LR3Shumeyko.Model;
using LR3Shumeyko.View;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Management.Instrumentation;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LR3Shumeyko
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }
        Model1 model1 = new Model1();
        private void buttonAdd_Click(object sender, EventArgs e)
        {
          

            FormAddUsers from = new FormAddUsers();
            from.ShowDialog();
            dataGridView1.DataSource = model1.Users.ToList();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            dataGridView1.DataSource = model1.Users.ToList();
        }
    }
}
