using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Text;
using System.IO;
using System.Text.Json;
using System.Windows.Forms;

namespace RaygienExam41026
{
    public partial class Student_Registration : Form
    {
        private List<Student> students;
        private readonly string filePath = @"C:\\Users\\Dell\\source\\repos\\RaygienExam41026\\RaygienExam41026\\students.json";

        public Student_Registration()
        {
            InitializeComponent();
            students = new List<Student>();
            LoadStudents();

        }

        private void LoadStudents()
        {
            if (File.Exists(filePath))
            {
                string json = File.ReadAllText(filePath);
                if (string.IsNullOrEmpty(json)) return;
                students = JsonSerializer.Deserialize<List<Student>>(json) ?? new List<Student>();
            }
        }

        private void SaveStudents()
        {
            var options = new JsonSerializerOptions { WriteIndented = true };
            string json = JsonSerializer.Serialize(students, options);
            File.WriteAllText(filePath, json);
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
        }


        // Keep your existing empty event handlers (if any) or delete them – they don't hurt
        private void label5_Click(object sender, EventArgs e) { }
        private void Student_Registration_Load(object sender, EventArgs e) { }
        private void FirstName_TextChanged(object sender, EventArgs e) { }
        private void LastName_TextChanged(object sender, EventArgs e) { }
        private void Course_SelectedIndexChanged(object sender, EventArgs e) { }
        private void Address_TextChanged(object sender, EventArgs e) { }
        private void dateTimePicker1_ValueChanged(object sender, EventArgs e) { }
        private void Gender_SelectedIndexChanged(object sender, EventArgs e) { }
        private void Year_SelectedIndexChanged(object sender, EventArgs e) { }


        private void ImageBox_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();

            ofd.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp;*.gif";
            if (ofd.ShowDialog() == DialogResult.OK)
            {

            }
        }



        private void button1_Click(object sender, EventArgs e)
        {
            // Get values from your form controls – use the actual names from your designer
            string firstName = FirstName.Text.Trim();      // TextBox named "FirstName"
            string lastName = LastName.Text.Trim();        // TextBox named "LastName"
            string address = Address.Text.Trim();          // TextBox named "Address"
            string gender = Gender.SelectedItem?.ToString() ?? "";   // ComboBox named "Gender"
            string birthdate = dateTimePicker1.Value.ToString("yyyy-MM-dd");
            string course = Course.SelectedItem?.ToString() ?? "";    // ComboBox named "Course"
            string year = Year.SelectedItem?.ToString() ?? "";        // ComboBox named "Year"

            if (string.IsNullOrWhiteSpace(firstName) || string.IsNullOrWhiteSpace(lastName))
            {
                MessageBox.Show("Please enter First Name and Last Name.");
                return;
            }


            Student student = new Student
            {
                FirstName = firstName,
                LastName = lastName,
                Address = address,
                Gender = gender,
                Birthdate = DateTime.Parse(birthdate),
                Course = course,
                Year = year,

            };

            students.Add(student);
            SaveStudents();

            MessageBox.Show("Student information saved successfully!");

            // Open Student List form
            Student_List studentListForm = new Student_List();
            studentListForm.Show();
            this.Hide();
        }
    }
}
    
