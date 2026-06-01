
Console.Write("Digite o nome do operaador: ");
string nome = Console.ReadLine();

Console.Write("Digite o ano do nascimento: ");
int anoNascimento= int.Parse(Console.ReadLine());

Console.Write("Digite a Temperatura Atual do servidor: ");
double temperatura = double.Parse(Console.ReadLine());

int idade = 2026 - anoNascimento;

int limite = 80 - idade;

if (temperatura > limite)
{
    Console.WriteLine($"ALERTA: {nome}, desligue a máquina!");
}
else
{
    Console.WriteLine("Sistema operando em temperatura segura.");
}