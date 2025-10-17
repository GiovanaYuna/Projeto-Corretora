using System;
using System.Collections.Generic;

namespace Projeto_Corretora
{
class Program
{
static List<Imovel> imoveis = new List<Imovel>();

static void Main(string[] args)
{
int opcao;
do
{
Console.WriteLine("1 - Cadastrar Casa");
Console.WriteLine("2 - Cadastrar Apartamento");
Console.WriteLine("3 - Listar Imóveis");
Console.WriteLine("4 - Alugar/Disponibilizar Imóvel");
Console.WriteLine("5 - Calcular Valor Total do Aluguel");
Console.WriteLine("6 - Deletar Imóvel");
 Console.WriteLine("0 - Sair");
Console.Write("Escolha uma opção: ");
int.TryParse(Console.ReadLine(), out opcao);

switch (opcao)
{
case 1: CadastrarCasa(); break;
case 2: CadastrarApartamento(); break;
case 3: ListarImoveis(); break;
case 4: AlugarOuDisponibilizar(); break;
case 5: CalcularValorTotal(); break;
case 6: DeletarImovel(); break;
case 0: Console.WriteLine("Saindo..."); break;
default: Console.WriteLine("Opção inválida!"); break;
}

} while (opcao != 0);
}

static void CadastrarCasa()
{
Console.Write("Endereço: ");
string end = Console.ReadLine()!;
Console.Write("Número: ");
int num = int.Parse(Console.ReadLine()!);
Console.Write("Valor mensal: ");
int valor = int.Parse(Console.ReadLine()!);

Console.Write("Nome do proprietário: ");
string nome = Console.ReadLine()!;
Console.Write("Telefone: ");
string tel = Console.ReadLine()!;
Console.Write("CPF: ");
string cpf = Console.ReadLine()!;

var prop = new Proprietario(nome, tel, cpf);
var casa = new Casa(end, num, prop, valor);
imoveis.Add(casa);

Console.WriteLine("Casa cadastrada com sucesso!");
}

static void CadastrarApartamento()
{
Console.Write("Endereço: ");
string end = Console.ReadLine()!;
Console.Write("Número: ");
int num = int.Parse(Console.ReadLine()!);
Console.Write("Valor mensal: ");
int valor = int.Parse(Console.ReadLine()!);

Console.Write("Nome do proprietário: ");
string nome = Console.ReadLine()!;
Console.Write("Telefone: ");
string tel = Console.ReadLine()!;
Console.Write("CPF: ");
string cpf = Console.ReadLine()!;

var prop = new Proprietario(nome, tel, cpf);
var ap = new Apartamento(end, num, prop, valor);
imoveis.Add(ap);

Console.WriteLine("Apartamento cadastrado com sucesso!");
}

static void ListarImoveis()
{
if (imoveis.Count == 0)
{
Console.WriteLine("Nenhum imóvel cadastrado.");
return;
}

Console.WriteLine("\nLISTA DE IMÓVEIS");
int i = 1;
foreach (var im in imoveis)
{
Console.WriteLine($"{i++} - {im.GetType().Name}: {im.EstaAlugado()}");
Console.WriteLine(im.ContatoProprietario());
}
}

static void AlugarOuDisponibilizar()
{
ListarImoveis();
Console.Write("Escolha o número do imóvel: ");
int indice = int.Parse(Console.ReadLine()!) - 1;

if (indice < 0 || indice >= imoveis.Count)
{
Console.WriteLine("Imóvel inválido.");
return;
}

var imovel = imoveis[indice];
imovel.SetAlugado(!imovel.GetAlugado());
Console.WriteLine(imovel.EstaAlugado());
}

static void CalcularValorTotal()
{
ListarImoveis();
Console.Write("Escolha o número do imóvel: ");
int indice = int.Parse(Console.ReadLine()!) - 1;

if (indice < 0 || indice >= imoveis.Count)
{
Console.WriteLine("Imóvel inválido.");
return;
}

Console.Write("Informe o número de meses: ");
int meses = int.Parse(Console.ReadLine()!);

var imovel = imoveis[indice];
Console.WriteLine($"Valor total do aluguel: R$ {imovel.CalcularAluguel(meses)}");
}

static void DeletarImovel()
{
ListarImoveis();
Console.Write("Escolha o número do imóvel para deletar: ");
int indice = int.Parse(Console.ReadLine()!) - 1;


if (indice < 0 || indice >= imoveis.Count)
{
Console.WriteLine("Imóvel inválido.");
return;
}

imoveis.RemoveAt(indice);
Console.WriteLine("Imóvel removido com sucesso!");
}
}
}