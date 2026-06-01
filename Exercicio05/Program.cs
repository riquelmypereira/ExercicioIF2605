Console.Write("Digite seu nome: ");
string nome = Console.ReadLine();

Console.Write("Digite o dia do seu nascimento: ");
int dia = int.Parse(Console.ReadLine());

Console.Write("Digite sua nota bruta: ");
double notaBruta = double.Parse(Console.ReadLine());

double bonus = dia / 10.0;

 double notaFinal = notaBruta + bonus;

if (notaFinal >= 60)
{
    Console.WriteLine($"{nome} foi APROVADO com nota {notaFinal}");
}
else
{
    Console.WriteLine($"{nome} está em RECUPERAÇÃO com nota {notaFinal}");
}