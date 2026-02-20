using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Part01.Context;
using Part01.Models;

namespace Part01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ITIDBContext db = new ITIDBContext();


            #region CRUD

            //// CREATE 
            //var topics = new List<Topic>
            //{
            //    new Topic { TopId = 6, TopName = "Programming" },
            //    new Topic { TopId = 7, TopName = "Databases" },
            //    new Topic { TopId = 8, TopName = "Networks" },
            //    new Topic { TopId = 9, TopName = "AI" },
            //    new Topic { TopId = 10, TopName = "CyberSecurity" }
            //};


            //db.Topics.AddRange(topics);

            //// READ
            //var allTopics = db.Topics.ToList();
            //foreach (var t in allTopics)
            //{
            //    Console.WriteLine($"{t.TopId} - {t.TopName}");
            //}

            //// UPDATE
            //var topicToUpdate = db.Topics.FirstOrDefault(t => t.TopId == 1);
            //if (topicToUpdate != null)
            //{
            //    topicToUpdate.TopName = "Advanced Programming";
            //}

            //// DELETE
            //var topicToDelete = db.Topics.FirstOrDefault(t => t.TopId == 5);
            //if (topicToDelete != null)
            //{
            //    db.Topics.Remove(topicToDelete);
            //}

            //#endregion

            //#region Departments CRUD

            ////CREATE(AddRange)
            //var departments = new List<Department>
            //{
            //    new Department {DeptId = 80, DeptName = "SD", DeptDesc = "Software Dev", DeptLocation = "Smart", ManagerHiredate = new DateOnly(2024,1,1) },
            //    new Department {DeptId = 90, DeptName = "BI", DeptDesc = "Business Intel", DeptLocation = "Nasr City", ManagerHiredate = new DateOnly(2023,5,1) },
            //    new Department {DeptId = 100, DeptName = "AI", DeptDesc = "AI Track", DeptLocation = "Giza", ManagerHiredate = new DateOnly(2022,3,10) },
            //    new Department {DeptId = 110,  DeptName = "Networks", DeptDesc = "Network Track", DeptLocation = "Alex", ManagerHiredate = new DateOnly(2021,6,15) },
            //    new Department {DeptId = 120,  DeptName = "Cyber", DeptDesc = "Cyber Sec", DeptLocation = "Cairo", ManagerHiredate = new DateOnly(2020,8,20) }
            //};

            //db.Departments.AddRange(departments);

            //// READ
            //var allDepartments = db.Departments.ToList();
            //foreach (var d in allDepartments)
            //{
            //    Console.WriteLine($"{d.DeptId} - {d.DeptName}");
            //}

            //// UPDATE
            //var deptToUpdate = db.Departments.FirstOrDefault(d => d.DeptId == 1);
            //if (deptToUpdate != null)
            //{
            //    deptToUpdate.DeptLocation = "New Capital";
            //}

            //// DELETE
            //var deptToDelete = db.Departments.FirstOrDefault(d => d.DeptId == 5);
            //if (deptToDelete != null)
            //{
            //    db.Departments.Remove(deptToDelete);
            //}

            //#endregion

            //#region Courses CRUD

            // CREATE (AddRange)
            //var courses = new List<Course>
            //{
            //    new Course {CrsId = 1300, CrsName = "C#", CrsDuration = 40, TopId = 1 },
            //    new Course {CrsId = 1400, CrsName = "SQL", CrsDuration = 30, TopId = 2 },
            //    new Course {CrsId = 1500, CrsName = "CCNA", CrsDuration = 50, TopId = 3 },
            //    new Course {CrsId = 1600,  CrsName = "Machine Learning", CrsDuration = 45, TopId = 4 },
            //    new Course {CrsId = 1700,  CrsName = "Ethical Hacking", CrsDuration = 35, TopId = 5 }
            //};

            //db.Courses.AddRange(courses);

            // READ
            //var allCourses = db.Courses.ToList();
            //foreach (var c in allCourses)
            //{
            //    Console.WriteLine($"{c.CrsId} - {c.CrsName}");
            //}

            // UPDATE
            //var courseToUpdate = db.Courses.FirstOrDefault(c => c.CrsId == 1);
            //if (courseToUpdate != null)
            //{
            //    courseToUpdate.CrsDuration = 60;
            //}

            //// DELETE
            //var courseToDelete = db.Courses.FirstOrDefault(c => c.CrsId == 5);
            //if (courseToDelete != null)
            //{
            //    db.Courses.Remove(courseToDelete);
            //}

            //#endregion

            //#region Instructors CRUD

            //// CREATE (AddRange)
            //var instructors = new List<Instructor>
            //{
            //    new Instructor {InsId = 16, InsName = "Ahmed", InsDegree = "PHD", Salary = 20000, DeptId = 3 },
            //    new Instructor {InsId = 17, InsName = "Mona", InsDegree = "Master", Salary = 15000, DeptId = 4 },
            //    new Instructor {InsId = 18, InsName = "Hassan", InsDegree = "PHD", Salary = 22000, DeptId = 5 },
            //    new Instructor {InsId = 19,  InsName = "Sara", InsDegree = "Master", Salary = 14000, DeptId = 6 },
            //    new Instructor {InsId = 20,  InsName = "Omar", InsDegree = "Bachelor", Salary = 12000, DeptId = 7 }
            //};

            //db.Instructors.AddRange(instructors);

            //// READ
            //var allInstructors = db.Instructors.ToList();
            //foreach (var i in allInstructors)
            //{
            //    Console.WriteLine($"{i.InsId} - {i.InsName}");
            //}

            //// UPDATE
            //var insToUpdate = db.Instructors.FirstOrDefault(i => i.InsId == 1);
            //if (insToUpdate != null)
            //{
            //    insToUpdate.Salary = 25000;
            //}

            //// DELETE
            //var insToDelete = db.Instructors.FirstOrDefault(i => i.InsId == 5);
            //if (insToDelete != null)
            //{
            //    db.Instructors.Remove(insToDelete);
            //}

            //#endregion

            //#region Students CRUD

            //// CREATE (AddRange)
            //var students = new List<Student>
            //{
            //    new Student {StId = 15, StFname = "Ali", StLname = "Hassan", StAddress = "Cairo", StAge = 22, DeptId = 3 },
            //    new Student {StId = 16, StFname = "Youssef", StLname = "Ahmed", StAddress = "Giza", StAge = 23, DeptId = 4 },
            //    new Student {StId = 17,  StFname = "Nour", StLname = "Samy", StAddress = "Alex", StAge = 21, DeptId = 5 },
            //    new Student {StId = 18,  StFname = "Salma", StLname = "Adel", StAddress = "Mansoura", StAge = 24, DeptId = 6 },
            //    new Student {StId = 19,  StFname = "Karim", StLname = "Ibrahim", StAddress = "Tanta", StAge = 22, DeptId = 7 }
            //};

            //db.Students.AddRange(students);

            //// READ
            //var allStudents = db.Students.ToList();
            //foreach (var s in allStudents)
            //{
            //    Console.WriteLine($"{s.StId} - {s.StFname} - {s.StAddress}");
            //}

            //// UPDATE
            //var studentToUpdate = db.Students.FirstOrDefault(s => s.StId == 1);
            //if (studentToUpdate != null)
            //{
            //    studentToUpdate.StAddress = "New Cairo";
            //}

            //// DELETE
            //var studentToDelete = db.Students.FirstOrDefault(s => s.StId == 5);
            //if (studentToDelete != null)
            //{
            //    db.Students.Remove(studentToDelete);
            //}

            //db.SaveChanges();

            #endregion


            #region Find Method

            //var std1 = db.Students.Find(3);
            //if (std1 is not null)
            //{
            //    Console.WriteLine(std1.StFname);
            //}
            //else
            //{
            //    Console.WriteLine("Not Found");
            //}
            #endregion


            #region AsQueryable vs AsEnumerable

            //Console.WriteLine("--------------------------");

            //var q1 = db.Students.AsQueryable();
            //var q1F = q1.Where(s => s.StAge > 25).ToList();
            //foreach (var item in q1F)
            //{
            //    Console.WriteLine(item.StFname);
            //}
            //Console.WriteLine("--------------------------");

            //var q2 = db.Students.AsEnumerable();
            //var q2F = q2.Where(s => s.StAge > 25).ToList();
            //foreach (var item in q2F)
            //{
            //    Console.WriteLine(item.StFname);
            //}
            //Console.WriteLine("--------------------------");
            #endregion


            #region SQL Query
            ////// Select * from students
            //var q1 = db.Students.FromSqlRaw("SELECT * FROM student").ToList();
            //var q2 = db.Students.FromSqlRaw("SELECT * FROM student").OrderBy(a => a.StFname).ToList();

            //var id = 5;
            //var q3 = db.Students.FromSqlRaw($"SELECT * FROM student where St_Id = {id}").ToList();

            //var q4 = db.Students.FromSqlRaw($"SELECT * FROM student where St_Id = @id", new SqlParameter("@id", id)).ToList();

            //var q5 = db.Students.FromSqlInterpolated($"SELECT * FROM student where St_Id = {id}").ToList();


            //foreach (var item in q5)
            //{
            //    Console.WriteLine(item.StFname);
            //}
            #endregion

        }
    }
}
