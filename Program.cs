// See https://aka.ms/new-console-template for more information

//Teste Classe Livro

Livro livro1 = new Livro(1, "Graça Transformadora");

Livro livro2 = new Livro (2, "Inteligência Humilhada");

livro1.Emprestar("Elias Júnior");
Console.WriteLine($"{livro1.Titulo} - Status do livro 1: {livro1.Status} - Locatário: {livro1.Locatario}");

livro1.Devolver();
Console.WriteLine($"Confirmação de Devolução do livro {livro1.Titulo} - Status do livro 1: {livro1.Status}");

livro2.Emprestar("Elias William");
Console.WriteLine($"{livro2.Titulo} - Status do livro 2: {livro2.Status} - Locatário: {livro2.Locatario}");

livro2.Devolver();
Console.WriteLine($"Confirmação de Devolução do livro {livro2.Titulo} - Status do livro 2: {livro2.Status}");

//Teste Classe Livro
Pessoa pessoa1 = new Pessoa (1, "Maria Lourenço");
pessoa1.alugarLivro(livro1);
Console.WriteLine($"Livro Adicionado: {livro1.Titulo}");
pessoa1.alugarLivro(livro2);
Console.WriteLine($"Livro Devolvido: {livro2.Titulo} - Status do livro: {livro2.Status}");

pessoa1.devolverLivro(livro2);
Console.WriteLine($"{livro2.Titulo} - Status: {livro2.Status}");

//Teste Classe Biblioteca
Pessoa pessoa2 = new Pessoa (2, "Merielly Santana");
Biblioteca biblioteca = new Biblioteca ();
biblioteca.cadastrarLivro(livro1);
biblioteca.cadastrarLivro(livro2);

Console.WriteLine("Lista de Livros Cadastrados na Biblioteca");
biblioteca.listarLivros();

biblioteca.cadastrarUsuario(pessoa2);
Console.WriteLine($"Usuário cadastrado na biblioteca: {pessoa2.Nome}");

Console.WriteLine("Empréstimo de Livro");
biblioteca.emprestarLivro(livro1, pessoa2);
Console.WriteLine($"Usuário: {pessoa2.Nome} alugou o livro {livro1}");


Console.WriteLine("Bem Vindo à Biblioteca");
Console.WriteLine("Escolha uma opção:");
Console.WriteLine("1 - Listar todos os livros");
Console.WriteLine("2- Emprestar um livro");
Console.WriteLine("3 - Sair");

int opcaoEscolhida = int.Parse(Console.ReadLine());

if (opcaoEscolhida == 1)
{
    biblioteca.listarLivros();
    return;
} 
    
if (opcaoEscolhida == 2)
{
    Console.WriteLine("Digite o nome do locatário: ");
    string nome = Console.ReadLine();
    Pessoa novoUsuario = new Pessoa(1, nome);

    biblioteca.cadastrarUsuario(novoUsuario);
    
    Console.WriteLine ("Escolha o livro desejado");
    biblioteca.listarLivros();
    int idLivroEscolhido = int.Parse(Console.ReadLine());

    Livro? livroEscolhido = biblioteca.Livros.Find(item => item.Id == idLivroEscolhido);
    
    if (livroEscolhido == null)
    {
        Console.WriteLine("Erro");
        return;
    }

    biblioteca.emprestarLivro(livroEscolhido, novoUsuario);

    Console.WriteLine("Empréstimo concluído! Verifique o estoque atualizado: ");

    biblioteca.listarLivros();

    if (opcaoEscolhida == 3)
    {
        Console.WriteLine("Você saiu do sistema!");
    }

}






