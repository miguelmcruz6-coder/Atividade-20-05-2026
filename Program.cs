// 

using System.Reflection;
using Aula_POO_20._05._2026.models.Atividade1;
using Aula_POO_20._05._2026.models.Atividade2;
using Aula_POO_20._05._2026.models.Atividade3;
using Aula_POO_20._05._2026.models.Atividade4;
using Aula_POO_20._05._2026.models.Atividade5;

Random random = new Random();

Console.WriteLine();
/*============================================================================================================*/
// Atividade 1

Aluno aluno = new Aluno();
Professor professor = new Professor();
Diretor diretor = new Diretor();

aluno.Nome = "Alberto";
aluno.Idade = 14;
aluno.Nota = 8;

professor.Nome = "Bernardo";
professor.Idade = 34;
professor.Salario = 1500;

diretor.Nome = "Cassius";
diretor.Idade = 45;
diretor.Salario = 5000;

aluno.Apresentar();
Console.WriteLine();
professor.Apresentar();
Console.WriteLine();
diretor.Apresentar();

Console.WriteLine();
/*============================================================================================================*/
// Atividade 2


List<Funcionario> funcionarios = new List<Funcionario>();

for(int i = 0; i < 5; i++)
{
    int aleatorio = random.Next(1, 4);
    switch (aleatorio)
    {
        case 1:
            Estagiario estagiario = new Estagiario();
            estagiario.Nome = PreencherNome();
            estagiario.Salario = PreencherSalario();
            funcionarios.Add(estagiario);
        break;
        case 2:
            Desenvolvedor desenvolvedor = new Desenvolvedor();
            desenvolvedor.Nome = PreencherNome();
            desenvolvedor.Salario = PreencherSalario();
            funcionarios.Add(desenvolvedor);
        break;
        case 3:
            Gerente gerente = new Gerente();
            gerente.Nome = PreencherNome();
            gerente.Salario = PreencherSalario();
            funcionarios.Add(gerente);
        break;
        default:
        break;
    }
}

string PreencherNome()
{
    Console.WriteLine("Digite um nome: ");
    return Console.ReadLine()!;
}

decimal PreencherSalario()
{
    Console.WriteLine("Digite um nome: ");
    return decimal.Parse(Console.ReadLine()!);
}


Console.WriteLine();
/*============================================================================================================*/
// Atividade 3

ContaCorrente contaCorrente = new ContaCorrente();
ContaPoupanca contaPoupanca = new ContaPoupanca();

contaCorrente.Titular = "Diogo";
contaCorrente.Depositar(5000);


contaPoupanca.Titular = "Ester";
contaPoupanca.Depositar(3000);

contaCorrente.SacarTaxado(1000);
contaPoupanca.Rendimento(5);

Console.WriteLine();
/*============================================================================================================*/
// Atividade 4

Guerreiro guerreiro = new Guerreiro();
Mago mago = new Mago();
Arqueiro arqueira = new Arqueiro();

guerreiro.Nome = "Flávio";
mago.Nome = "Gabriel";
arqueira.Nome = "Helena";

guerreiro.ReceberDano(20);
guerreiro.Status();
guerreiro.RecuperarVida(30);
guerreiro.Status();
guerreiro.ReceberDano(100);
guerreiro.Status();



Console.WriteLine();
/*============================================================================================================*/
// Atividade 5

PedidoNormal pedidoNormal = new PedidoNormal();
PedidoExpresso pedidoExpresso = new PedidoExpresso();
PedidoInternacional pedidoInternacional = new PedidoInternacional();

pedidoNormal.ValorTotal = 100;
pedidoExpresso.ValorTotal = 200;
pedidoInternacional.ValorTotal = 300;


/*============================================================================================================*/
Console.WriteLine();