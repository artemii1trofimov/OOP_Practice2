using System.Collections.Generic;

namespace InstituteApp {
    public class Group {
        public string Name;
        public List<Student> Students;

        public Group(string name) {
            Name = name;
            Students = new List<Student>();
        }

        public void AddStudent(Student student) {
            Students.Add(student);
            System.Console.WriteLine($"Студент {student.FirstName} {student.LastName} добавлен в группу {Name}.");
        }

        public void ShowAllStudents() {
            System.Console.WriteLine($"\nСписок студентов группы {Name}:");

            if (Students.Count == 0) {
                System.Console.WriteLine("Список пуст.");
                return;
            }

            for (int i = 0; i < Students.Count; i++) {
                Student student = Students[i];
                System.Console.WriteLine($"{i + 1}. {student.FirstName} {student.LastName}, {student.Age} лет");
            }
        }

        public void ShowCount() {
            System.Console.WriteLine($"Количество студентов в группе {Name}: {Students.Count}");
        }
    }
}
