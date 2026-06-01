Console.WriteLine("Digite o seu nome");
string nome = Console.ReadLine();

Console.WriteLine("Digite o Numero de chamada");
int numChamada = int.Parse(Console.ReadLine());

if(numChamada % 2 == 0)
{
    Console.WriteLine($"{nome}, acesso liberado as Terças e Quintas.");
}

else
{
    Console.WriteLine($"{nome}, acesso liberado ás Segundas e Quartas");
}