namespace InstituteApp {
    public class Student {
        public string FirstName;
        public string LastName;
        public int Age;
        public string GroupName;

        public Student(string firstName, string lastName, int age, string groupName) {
            FirstName = firstName;
            LastName = lastName;
            Age = age;
            GroupName = groupName;
        }

        public void Introduce() {
            System.Console.WriteLine($"Привет! Я {FirstName} {LastName}, мне {Age} лет, группа {GroupName}.");
        }

        public void Study() {
            System.Console.WriteLine($"{FirstName} {LastName} сейчас изучает ООП.");
        }
    }
}
