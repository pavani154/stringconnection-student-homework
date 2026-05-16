using System;
using System.Data.SqlClient;
using System.Security.Principal;

namespace stringconnection_student
{
    //class Student
    //{
    //    int sid;
    //    string sname;
    //    int sage;

    //    string connectionString;
    //    SqlConnection connection;

    //    public Student(int id, string name, int age, string connString)
    //    {
    //        sid = id;
    //        sname = name;
    //        sage = age;


    //    }

    //    public void DisplayStudent()
    //    {
    //        Console.WriteLine("Student ID: " + sid);
    //        Console.WriteLine("Student Name: " + sname);
    //        Console.WriteLine("Student Age: " + sage);
    //    }

    //    public void OpenConnection()
    //    {
    //        connection.Open();
    //        Console.WriteLine("Connection Opened Successfully");
    //    }

    //    public void CloseConnection()
    //    {
    //        connection.Close();
    //        Console.WriteLine("Connection Closed Successfully");
    class student
    {
        int sid;
        string name;
        int age;
        public student(int Sid,string Sname,int Age)
        {
            sid = Sid;
            name = Sname;
            age = Age;
        }
        public void displaystudent()
        {
            Console.WriteLine("student id is :" + sid);
            Console.WriteLine("student name is:" +name);
            Console.WriteLine("student age is:" + age);
        }
            
            

    }





    internal class Program
    {
        static void Main(string[] args)
        {
            //string connString = "your_connection_string_here";

            //Student s1 = new Student(101, "Pavani", 22, connString);

            //s1.DisplayStudent();
            student std = new student(101,"Abc",21);
            std.displaystudent();
            student st = new student(102, "XYZ", 22);
            st.displaystudent();


        }
    }

}
