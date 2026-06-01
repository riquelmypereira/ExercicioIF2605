Console.WriteLine("Digite o seu nome: ");
string nome  = Console.ReadLine();

Console.WriteLine("Digite seu mês de nascimento: ");
int mes = int.Parse (Console.ReadLine());

Console.WriteLine("Digite o valor total da compra: ");
double valor = double.Parse (Console.ReadLine());       

if(mes <= 6)
{
    Console.WriteLine(valor * 0.10);

}
else
{
    Console.WriteLine(valor * 0.05);
}