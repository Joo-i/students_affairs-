using System.Linq.Expressions;

namespace student_affair
{
    public partial class student : Form
    {
        List<Student> students = new List<Student>();
        public student()
        {
            InitializeComponent();
        }


        private void Save_Click(object sender, EventArgs e)
        {
            try
            {
                int studentAgeTest = int.Parse(StudentAge.Text);
            }
            catch (Exception exeption)
            {
                Error.Text = exeption.Message;
                return;
            }

            bool isagevalid = int.TryParse(StudentAge.Text, out int studentAge);
            var student = StudentRepo.CreateStudent(
                StudentName.Text.Trim(),
                isagevalid ? studentAge : 18,
                StudentMobil.Text.Trim()
            );

            Error.Text = string.Empty;

            Result.Text = $"Student {student.Name} added successfully!, Total student count = {StudentRepo.GetAllStudents().Count}";

        }

        private void Cancel_Click(object sender, EventArgs e)
        {
            StudentName.Text = string.Empty;
            StudentAge.Text = string.Empty;
            StudentMobil.Text = string.Empty;
        }


        private void button1_Click(object sender, EventArgs e)
        {
            var getallform = new GetAllSt();
            getallform.Show();

        }

        private void getbyid_Click(object sender, EventArgs e)
        {
            var getbyidform = new GetById();
            getbyidform.Show();
        }


    }
}


