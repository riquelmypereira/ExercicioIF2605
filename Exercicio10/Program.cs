Console.Write("Digite seu nome completo: ");
string nome = Console.ReadLine();

Console.Write("Digite seu número de chamada: ");
int chamada = int.Parse(Console.ReadLine());


if (chamada <= 15)
{
    Console.WriteLine($"{nome}, seu projeto será focado em Desenvolvimento Web.");
}
else
{
    Console.WriteLine($"{nome}, seu projeto será focado em Banco de Dados.");
}


