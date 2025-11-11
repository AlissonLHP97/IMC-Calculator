public class Altura
{
    public static double height(string msg)
    {
        Console.WriteLine(msg);
        double height = Convert.ToDouble(Console.ReadLine()) / 100.0;
        return height;
    }
}