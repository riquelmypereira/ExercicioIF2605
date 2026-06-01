Console.Write("Digite seu nome: ");
string nome = Console.ReadLine();

Console.Write("Digite o dia do seu nascimento: ");
int dia = int.Parse(Console.ReadLine());

Console.Write("Digite o mês do seu nascimento: ");
int mes = int.Parse(Console.ReadLine());

int numeroSecreto = dia * mes;

Console.Write("Digite seu palpite: ");
int palpite = int.Parse(Console.ReadLine());

if (palpite == numeroSecreto)
{
    Console.WriteLine($"Incrível, {nome}! Você acertou.");
}
else
{
    Console.WriteLine($"Que pena, {nome}! O número correto era {numeroSecreto}.");
}