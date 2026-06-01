using static System.Runtime.InteropServices.JavaScript.JSType;

Console.Write("Digite seu nome: ");
string nome = Console.ReadLine();

Console.Write("Digite seu Ano de Nascimento : ");
int ano = int.Parse(Console.ReadLine());

int idade = 2026 - ano;

if (idade >= 18)
{
    Console.WriteLine($"{nome}, você tem {idade} anos e já pode assinar o contrato.");
}
else
{
    Console.WriteLine($"{nome}, você tem {idade} anos e precisa da assinatura de um responsável.");
}