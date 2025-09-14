using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace student_affair
{
    public partial class GetById : Form
    {
        public GetById()
        {
            InitializeComponent();
        }

        private Student? CurrentStudent = null;
        private void search_Click(object sender, EventArgs e)
        {
            label3.Visible = false;
            label4.Visible = false;
            label5.Visible = false;
            textBox1.Visible = false;
            textBox2.Visible = false;
            textBox3.Visible = false;
            save.Visible = false;

            bool isIdValid = int.TryParse(id.Text, out int studentId);
            if (!isIdValid)
            {
                label2.Text = "Please enter a valid numeric ID.";
                ubdate.Visible = false;
                delete.Visible = false;
                CurrentStudent = null;
                return;
            }

            CurrentStudent = StudentRepo.GetStudentById(studentId);

            if (CurrentStudent != null)
            {
                label2.Text = $"ID: {CurrentStudent.Id}\nName: {CurrentStudent.Name}\nAge: {CurrentStudent.Age}\nMobile: {CurrentStudent.Mobil}";

                ubdate.Visible = true;
                delete.Visible = true;
            }
            else
            {
                label2.Text = "Student not found.";
                ubdate.Visible = false;
                delete.Visible = false;
                CurrentStudent = null;

            }


        }

        private void ubdate_Click(object sender, EventArgs e)
        {
            label3.Visible = true;
            label4.Visible = true;
            label5.Visible = true;
            textBox1.Visible = true;
            textBox2.Visible = true;
            textBox3.Visible = true;
            save.Visible = true;

            label3.Text = CurrentStudent.Name;
            label5.Text = CurrentStudent.Age.ToString();
            label4.Text = CurrentStudent.Mobil;
        }

        private void save_Click(object sender, EventArgs e)
        {
            bool isAgeValid = int.TryParse(textBox2.Text, out int updatedAge);
            if (!isAgeValid)
            {
                label2.Text = "Please enter a valid numeric age.";
                return;
            }
            CurrentStudent.Name = textBox3.Text.Trim();
            CurrentStudent.Age = updatedAge;
            CurrentStudent.Mobil = textBox1.Text.Trim();

            StudentRepo.UpdateStudent(CurrentStudent);
            label2.Text = $"Student ID {CurrentStudent.Id} updated successfully.";
        }

        private void delete_Click(object sender, EventArgs e)
        {
           
                StudentRepo.DeleteStudent(CurrentStudent.Id);
                label2.Text = $"Student ID {CurrentStudent.Id} deleted successfully.";
                CurrentStudent = null;
                ubdate.Visible = false;
                delete.Visible = false;

                label3.Visible = false;
                label4.Visible = false;
                label5.Visible = false;
                textBox1.Visible = false;
                textBox2.Visible = false;
                textBox3.Visible = false;
                save.Visible = false;

        }

        private void goback_Click(object sender, EventArgs e)
        {
            this.Close();
        }

    }
}
