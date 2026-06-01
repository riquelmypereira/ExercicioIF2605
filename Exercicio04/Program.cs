Console.Write("Digite seu nome: ");
string nome = Console.ReadLine();

Console.Write("Digite seu número de chamada: ");
int chamada = int.Parse(Console.ReadLine());

Console.Write("Digite o custo total das peças: ");
double custo = double.Parse(Console.ReadLine());

double limite = 1500 + (chamada * 15);

if (custo <= limite)
{
    Console.WriteLine($"{nome}, orçamento aprovado! Seu limite era R$ {limite}");
}
else
{
    Console.WriteLine($"{nome}, orçamento reprovado! Você excedeu o limite.");
}