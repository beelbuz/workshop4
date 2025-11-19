namespace Workshop4;
public class ParameterDe

{
    public void Increase(ref int num)
    {
        num = num + 10;
    }
    public void GetFullName(out string fullname)
    {
        fullname = "Ram bahadur";

    }
    public int SumAll(params int[] numbers)
    {
        int sum = 0;

        foreach (int n in numbers)
        {
            sum += n;
        }

        return sum;
    }

}