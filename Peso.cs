public class Peso
{
    public static double weight(string message)
    {
        Console.WriteLine(message);
        double weight = Convert.ToDouble(Console.ReadLine());
        return weight;
    }
}