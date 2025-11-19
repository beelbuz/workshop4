public class Calculator
{
    public void PrintWelcome()
    {
        Console.WriteLine("Welcome to the Calculator");
    }

    public int Add(int num1, int num2)
    {
        return num1 + num2;
    }

    public int Multiply(int num1, int num2 = 1)
    {
        return num1 * num2;
    }
}

public class Program
{
    public static void Main(string[] args)
    {
        Calculator c = new Calculator();
        c.PrintWelcome();

        int add = c.Add(5, 10);
        int mul = c.Multiply(6);

        Console.WriteLine("Addition: " + add);
        Console.WriteLine("Multiplication: " + mul);
    }
}
