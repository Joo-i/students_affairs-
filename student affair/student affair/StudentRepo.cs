namespace student_affair;

using System;   
using System.Collections.Generic;
using System.Linq;
using System.IO;
using System.Text.Json;


public class StudentRepo
{
    private static List<Student> students = new List<Student>();
    private static readonly string filePath = "students.json";

    private static int nextId = 1;

    // Create student
    public static Student CreateStudent(string name, int age, string mobil)
    {
        var NewStudent = new Student {Id = nextId++, Name = name, Age = age, Mobil = mobil };
        students.Add(NewStudent);
        return NewStudent;
    }
    //Get all students
    public static List<Student> GetAllStudents()
    {
        return students;
    }

    //Get student by id
    public static Student? GetStudentById(int id)
    {
        return students.FirstOrDefault(NewStudent => NewStudent.Id == id);
    }

    //Update student
    public static void UpdateStudent(Student updatedStudent)
    {
        var existingStudent = GetStudentById(updatedStudent.Id);
        if (existingStudent != null)
        {
            existingStudent.Name = updatedStudent.Name;
            existingStudent.Age = updatedStudent.Age;
            existingStudent.Mobil = updatedStudent.Mobil;
            SaveChanges();
        }
    }

    //Delete student
    public static void DeleteStudent(int id)
    {
        var studentToRemove = GetStudentById(id);
        if (studentToRemove != null)
        {
            students.Remove(studentToRemove);
            SaveChanges();
        }
    }

    // Save changes to JSON file
    private static void SaveChanges()
    {
        var jsonData = JsonSerializer.Serialize(students, new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText("Students.json", jsonData);
    }
}