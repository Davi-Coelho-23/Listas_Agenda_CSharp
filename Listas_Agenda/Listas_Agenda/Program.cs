using System;
using System.Collections.Generic;
using System.Linq;
//Matheus França e Davi Coelho


public class Data
{
    public int Dia { get; set; }
    public int Mes { get; set; }
    public int Ano { get; set; }

    public Data(int dia, int mes, int ano)
    {
        Dia = dia;
        Mes = mes;
        Ano = ano;
    }

    public override string ToString() => $"{Dia:D2}/{Mes:D2}/{Ano:D4}";
}

public class Telefone
{
    public string Tipo { get; set; }
    public string Numero { get; set; }
    public bool Principal { get; set; }

    public Telefone(string tipo, string numero, bool principal)
    {
        Tipo = tipo;
        Numero = numero;
        Principal = principal;
    }

    public override string ToString() => $"{Numero} ({Tipo})";
}

public class Contato
{
    public string Email { get; set; }
    public string Nome { get; set; }
    public Data DtNasc { get; set; }
    public List<Telefone> Telefones { get; } = new List<Telefone>();

    public Contato(string email, string nome, Data dtNasc)
    {
        Email = email;
        Nome = nome;
        DtNasc = dtNasc;
    }

    public int GetIdade()
    {
        var idade = DateTime.Now.Year - DtNasc.Ano;
        if (DateTime.Now.DayOfYear < new DateTime(DateTime.Now.Year, DtNasc.Mes, DtNasc.Dia).DayOfYear)
            idade--;
        return idade;
    }

    public void AdicionarTelefone(Telefone t)
    {
        if (t.Principal)
        {
            foreach (var tel in Telefones) tel.Principal = false;
        }
        Telefones.Add(t);
    }

    public string GetTelefonePrincipal()
    {
        var principal = Telefones.FirstOrDefault(t => t.Principal);
        return principal?.Numero ?? "N/A";
    }

    public override string ToString()
    {
        return $"Nome: {Nome}\n" +
               $"Email: {Email}\n" +
               $"Nascimento: {DtNasc.ToString()}\n" +
               $"Idade: {GetIdade()} anos\n" +
               $"Tel. Principal: {GetTelefonePrincipal()}";
    }

    public override bool Equals(object obj) => obj is Contato outro && Email.Equals(outro.Email, StringComparison.OrdinalIgnoreCase);
    public override int GetHashCode() => Email.GetHashCode();
}


public class Contatos
{
    private readonly List<Contato> agenda = new List<Contato>();

    public bool Adicionar(Contato c)
    {
        if (Pesquisar(c) != null) return false;
        agenda.Add(c);
        return true;
    }

    public Contato Pesquisar(Contato c) => agenda.FirstOrDefault(contato => contato.Equals(c));

    public bool Alterar(Contato c)
    {
        var contatoExistente = Pesquisar(c);
        if (contatoExistente == null) return false;
        
        contatoExistente.Nome = c.Nome;
        contatoExistente.DtNasc = c.DtNasc;
        contatoExistente.Telefones.Clear();
        contatoExistente.Telefones.AddRange(c.Telefones);
        return true;
    }

    public bool Remover(Contato c) => agenda.Remove(c);
    public List<Contato> Listar() => agenda;
}


public class Program
{
    private static readonly Contatos agenda = new Contatos();

    public static void Main()
    {
        int opcao;
        do
        {
            MostrarMenu();
            if (int.TryParse(Console.ReadLine(), out opcao))
            {
                ExecutarOpcao(opcao);
            }
            else
            {
                Console.WriteLine("\nOpção inválida. Digite um número de 0 a 5.\n");
            }
        } while (opcao != 0);
    }

    private static void MostrarMenu()
    {
        Console.WriteLine("\n--- AGENDA DE CONTATOS ---");
        Console.WriteLine("0. Sair");
        Console.WriteLine("1. Adicionar contato");
        Console.WriteLine("2. Pesquisar contato");
        Console.WriteLine("3. Alterar contato");
        Console.WriteLine("4. Remover contato");
        Console.WriteLine("5. Listar contatos");
        Console.Write("-------------------------\nEscolha uma opção: ");
    }

    private static void ExecutarOpcao(int opcao)
    {
        switch (opcao)
        {
            case 1: AdicionarContato(); break;
            case 2: PesquisarContato(); break;
            case 3: AlterarContato(); break;
            case 4: RemoverContato(); break;
            case 5: ListarContatos(); break;
            case 0: Console.WriteLine("\nAplicação encerrada."); break;
            default: Console.WriteLine("\nOpção inválida."); break;
        }
    }

    private static void AdicionarContato()
    {
        Console.Write("Email: ");
        string email = Console.ReadLine();
        Console.Write("Nome: ");
        string nome = Console.ReadLine();
        Console.Write("Data de Nascimento (dd/mm/aaaa): ");
        string[] dataStr = Console.ReadLine().Split('/');
        var dtNasc = new Data(int.Parse(dataStr[0]), int.Parse(dataStr[1]), int.Parse(dataStr[2]));

        var novoContato = new Contato(email, nome, dtNasc);
        Console.Write("Número de Telefone Principal: ");
        string numero = Console.ReadLine();
        novoContato.AdicionarTelefone(new Telefone("Principal", numero, true));

        if (agenda.Adicionar(novoContato))
        {
            Console.WriteLine("\nContato adicionado com sucesso!");
        }
        else
        {
            Console.WriteLine("\nErro: Contato com este email já existe.");
        }
    }

    private static void PesquisarContato()
    {
        Console.Write("Email para pesquisar: ");
        string email = Console.ReadLine();
        var contatoEncontrado = agenda.Pesquisar(new Contato(email, null, null));

        if (contatoEncontrado != null)
        {
            Console.WriteLine("\n--- Contato Encontrado ---\n" + contatoEncontrado);
        }
        else
        {
            Console.WriteLine("\nContato não encontrado.");
        }
    }

    private static void AlterarContato()
    {
        Console.Write("Email do contato a ser alterado: ");
        string email = Console.ReadLine();
        var contatoAntigo = new Contato(email, null, null);

        if (agenda.Pesquisar(contatoAntigo) == null)
        {
            Console.WriteLine("\nContato não encontrado.");
            return;
        }

        Console.Write("Novo Nome: ");
        string novoNome = Console.ReadLine();
        Console.Write("Nova Data de Nascimento (dd/mm/aaaa): ");
        string[] novaDataStr = Console.ReadLine().Split('/');
        var novaDtNasc = new Data(int.Parse(novaDataStr[0]), int.Parse(novaDataStr[1]), int.Parse(novaDataStr[2]));

        Console.Write("Novo Telefone Principal: ");
        string novoNumero = Console.ReadLine();

        var novoContato = new Contato(email, novoNome, novaDtNasc);
        novoContato.AdicionarTelefone(new Telefone("Principal", novoNumero, true));

        if (agenda.Alterar(novoContato))
        {
            Console.WriteLine("\nContato alterado com sucesso!");
        }
    }

    private static void RemoverContato()
    {
        Console.Write("Email para remover: ");
        string email = Console.ReadLine();
        if (agenda.Remover(new Contato(email, null, null)))
        {
            Console.WriteLine("\nContato removido com sucesso!");
        }
        else
        {
            Console.WriteLine("\nContato não encontrado.");
        }
    }

    private static void ListarContatos()
    {
        var lista = agenda.Listar();
        if (lista.Count == 0)
        {
            Console.WriteLine("\nA agenda está vazia.");
        }
        else
        {
            Console.WriteLine("\n--- Lista de Contatos ---");
            foreach (var contato in lista)
            {
                Console.WriteLine(contato);
                Console.WriteLine("-------------------------");
            }
        }
    }

}
