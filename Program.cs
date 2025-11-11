namespace CalculoIMC;

public class Program
{

    public static void Main(string[] args)
    {

        string nome = Pessoa.Nome("Digite o seu Nome: ");

        double weight = Peso.weight("Digite o seu peso: ");

        double height = Altura.height("Digite a sua Altura: ");

        double imc = Calculo.IMC(height, weight);

        Grau.feedback(imc);


    }
}
