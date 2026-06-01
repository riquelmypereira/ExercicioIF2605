Console.Write("Digite seu nome: ");
string nome = Console.ReadLine();

Console.Write("Digite seu número de chamada: ");
int chamada = int.Parse(Console.ReadLine());

Console.Write("Quantidade Vendida no mês: ");
int vendas = int.Parse(Console.ReadLine());

int meta = 30 + chamada;

if (vendas >= meta)
{
    Console.WriteLine($"Parabéns, {nome} Você atingiu a meta.");
}
else
{
    int faltou = meta - vendas;

    Console.WriteLine($"{nome}, faltaram {faltou} vendas para atingir a meta.");

}