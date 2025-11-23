using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace StudentManagement
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            List<Student> studentList = new List<Student>();
            // Dữ liệu mẫu để test nhanh (có thể xóa nếu muốn nhập tay)
            studentList.Add(new Student("1", "Nguyen Van A", 9.0f, "CNTT"));
            studentList.Add(new Student("2", "Le Thi B", 4.5f, "CNTT"));
            studentList.Add(new Student("3", "Tran Van C", 8.0f, "Kinh Te"));

            bool exit = false;

            while (!exit)
            {
                Console.WriteLine("\n=== MENU LINQ ===");
                Console.WriteLine("1. Thêm sinh viên");
                Console.WriteLine("2. Hiển thị danh sách sinh viên");
                Console.WriteLine("3. DS Sinh viên khoa CNTT");
                Console.WriteLine("4. DS Sinh viên có ĐTB >= 5");
                Console.WriteLine("5. Sắp xếp sinh viên theo ĐTB tăng dần");
                Console.WriteLine("6. DS Sinh viên khoa CNTT và ĐTB >= 5");
                Console.WriteLine("7. DS Sinh viên có ĐTB cao nhất khoa CNTT");
                Console.WriteLine("0. Thoát");
                Console.Write("Chọn chức năng (0-7): ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        AddStudent(studentList);
                        break;
                    case "2":
                        DisplayStudentList(studentList);
                        break;
                    case "3":
                        DisplayStudentsByFaculty(studentList, "CNTT");
                        break;
                    case "4":
                        DisplayStudentsWithHighAverageScore(studentList, 5);
                        break;
                    case "5":
                        SortStudentsByAverageScore(studentList);
                        break;
                    case "6":
                        DisplayStudentsByFacultyAndScore(studentList, "CNTT", 5);
                        break;
                    case "7":
                        DisplayStudentsWithHighestAverageScoreByFaculty(studentList, "CNTT");
                        break;
                    case "0":
                        exit = true;
                        Console.WriteLine("Kết thúc chương trình.");
                        break;
                    default:
                        Console.WriteLine("Tùy chọn không hợp lệ.");
                        break;
                }
            }
        }

        static void AddStudent(List<Student> studentList)
        {
            Console.WriteLine("\n=== Nhập thông tin sinh viên ===");
            Student s = new Student();
            s.Input();
            studentList.Add(s);
            Console.WriteLine("Thêm thành công!");
        }

        static void DisplayStudentList(List<Student> studentList)
        {
            Console.WriteLine("\n=== Danh sách sinh viên ===");
            foreach (var item in studentList)
            {
                item.Show();
            }
        }

        static void DisplayStudentsByFaculty(List<Student> studentList, string faculty)
        {
            Console.WriteLine("\n=== Danh sách sinh viên thuộc khoa {0} ===", faculty);
            var students = studentList.Where(s => s.Faculty.Equals(faculty, StringComparison.OrdinalIgnoreCase)).ToList();
            DisplayStudentList(students);
        }

        static void DisplayStudentsWithHighAverageScore(List<Student> studentList, float minScore)
        {
            Console.WriteLine("\n=== Danh sách sinh viên có ĐTB >= {0} ===", minScore);
            var students = studentList.Where(s => s.AverageScore >= minScore).ToList();
            DisplayStudentList(students);
        }

        static void SortStudentsByAverageScore(List<Student> studentList)
        {
            Console.WriteLine("\n=== Danh sách sinh viên được sắp xếp theo điểm tăng dần ===");
            var sortedStudents = studentList.OrderBy(s => s.AverageScore).ToList();
            DisplayStudentList(sortedStudents);
        }

        static void DisplayStudentsByFacultyAndScore(List<Student> studentList, string faculty, float minScore)
        {
            Console.WriteLine("\n=== Danh sách SV khoa {0} có ĐTB >= {1} ===", faculty, minScore);
            var students = studentList.Where(s => s.AverageScore >= minScore &&
                                                  s.Faculty.Equals(faculty, StringComparison.OrdinalIgnoreCase)).ToList();
            DisplayStudentList(students);
        }

        static void DisplayStudentsWithHighestAverageScoreByFaculty(List<Student> studentList, string faculty)
        {
            Console.WriteLine("\n=== Danh sách SV có ĐTB cao nhất khoa {0} ===", faculty);


            if (facultyStudents.Count > 0)
            {
                float maxScore = facultyStudents.Max(s => s.AverageScore);
                var topStudents = facultyStudents.Where(s => s.AverageScore == maxScore).ToList();
                DisplayStudentList(topStudents);
            }
            else
            {
                Console.WriteLine("Không tìm thấy sinh viên nào thuộc khoa này.");
            }
        }
    }
}