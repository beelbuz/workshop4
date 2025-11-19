public class Student
{
    // Instance fields
    public string name;
    public int age;
    public string course;

    // Static field
    public static string college = "ABC International College";
}

public class Program
{
    public static void Main(string[] args)
    {
        Student s1 = new Student();
        s1.name = "David";
        s1.age = 20;
        s1.course = "BSc IT";

        Student s2 = new Student();
        s2.name = "Alex";
        s2.age = 22;
        s2.course = "CS";

        Console.WriteLine("Student 1: " + s1.name + ", " + s1.age + ", " + s1.course);
        Console.WriteLine("Student 2: " + s2.name + ", " + s2.age + ", " + s2.course);
        Console.WriteLine("College: " + Student.college);
    }
}
