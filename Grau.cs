public class Grau
{
    public static void feedback(double imc)
    {
        Console.WriteLine($" Seu IMC é:{imc}");

        if (imc < 18.5)
        {
            Console.WriteLine("Abaixo do Peso");
        }
        if (imc >= 18.5 && imc <= 24.9)
        {
            Console.WriteLine("Peso Normal");
        }
        if (imc >= 25 && imc <= 29.9)
        {
            Console.WriteLine("Sobrepeso");
        }
        if (imc >= 30 && imc <= 34.9)
        {
            Console.WriteLine("Obesidade grau I");
        }
        if (imc >= 35 && imc <= 39.9)
        {
            Console.WriteLine("Obesidade grau II");
        }
        if (imc >= 40)
        {
            Console.WriteLine("Obesidade grau III");
        }
    }

}