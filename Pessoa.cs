public class Pessoa
{
    public static string Nome(string n)
    {
        Console.WriteLine(n);

        string input = Console.ReadLine();

        string nome = input ?? "Usuario Anônimo";
        if (string.IsNullOrWhiteSpace(nome))
        {
            Console.WriteLine("Nome não informado.");
        }
        else
        {
            Console.WriteLine($"Eae, {nome.Trim()}!");
        }

        return nome;
    }
}