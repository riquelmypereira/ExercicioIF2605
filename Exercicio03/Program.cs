Console.Write("Digite seu nome: ");
string nome = Console.ReadLine();

Console.Write("Digite seu número de chamada: ");
int chamada= int.Parse(Console.ReadLine());

Console.Write("Digite seu ano de nascimento: ");
int ano = int.Parse(Console.ReadLine());

int senhaMestra = ano + chamada;

Console.Write("Digite a senha para abrir o cofre: ");
int senhaDigitada = int.Parse(Console.ReadLine());

if (senhaDigitada == senhaMestra)
{
    Console.WriteLine($"{nome}, desbloqueado com sucesso!");
}
else
{
    Console.WriteLine($"{nome}, acesso negado.");
}