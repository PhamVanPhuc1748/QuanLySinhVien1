using System;

namespace StudentManagement
{
    class Student
    {
        public string StudentID { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public float AverageScore { get; set; }
        public string Faculty { get; set; } = string.Empty;

        public Student() { }

        public Student(string id, string name, float score, string faculty)
        {
            StudentID = id;
            FullName = name;
            AverageScore = score;
            Faculty = faculty;
        }

        public void Input()
        {
            Console.Write("Nh?p MSSV: ");
            StudentID = Console.ReadLine() ?? string.Empty;
            Console.Write("Nh?p H? tên: ");
            FullName = Console.ReadLine() ?? string.Empty;
            Console.Write("Nh?p ?i?m TB: ");
            float.TryParse(Console.ReadLine(), out float score);
            AverageScore = score;
            Console.Write("Nh?p Khoa: ");
            Faculty = Console.ReadLine() ?? string.Empty;
        }

        public void Show()
        {
            Console.WriteLine("MSSV:{0} - Tên:{1} - Khoa:{2} - ?TB:{3}",
                StudentID, FullName, Faculty, AverageScore);
        }
    }
}
