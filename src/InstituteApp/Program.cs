namespace InstituteApp {
    public class Program {
        public static void Main(string[] args) {
            System.Console.WriteLine("ПРАКТИЧЕСКАЯ РАБОТА №2. МОДЕЛЬ ИНСТИТУТА\n");

            Student student1 = new Student("Иван", "Иванов", 19, "ПМИ-231");
            Student student2 = new Student("Мария", "Петрова", 20, "ПМИ-231");
            Student student3 = new Student("Алексей", "Смирнов", 19, "ПМИ-231");

            student1.Introduce();
            student1.Study();
            student2.Introduce();
            student2.Study();

            Group group = new Group("ПМИ-231");
            group.AddStudent(student1);
            group.AddStudent(student2);
            group.AddStudent(student3);

            group.ShowAllStudents();
            group.ShowCount();
        }
    }
}
