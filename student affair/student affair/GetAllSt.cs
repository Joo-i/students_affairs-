using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace student_affair
{
    public partial class GetAllSt : Form
    {
        public GetAllSt()
        {
            InitializeComponent();
            LoadStudents();

        }

        private void LoadStudents()
        {
            alldata.DataSource = StudentRepo.GetAllStudents();

            alldata.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.AllCells);

        } 

        private void Goback_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
} 
