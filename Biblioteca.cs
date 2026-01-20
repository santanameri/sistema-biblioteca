public class Biblioteca
{
    public List<Livro> Livros {get; set;} = new List<Livro>();

    public List<Pessoa> Pessoas {get; set;} = new List<Pessoa>(); 

    public void cadastrarLivro(Livro livro)
    {
        Livros.Add(livro);
    }

    public void cadastrarUsuario (Pessoa pessoa)
    {
        Pessoas.Add(pessoa);
    }

    public void listarLivros()
    {
        if (Livros.Count == 0)
        {
            Console.WriteLine("A biblioteca está vazia!");
            return;
        }

        foreach (var livro in Livros)
        {
            Console.WriteLine($"ID: {livro.Id} | Título: {livro.Titulo} | Status: {livro.Status}");
        }
    }

    public void emprestarLivro(Livro livro, Pessoa pessoa)
    {
        livro.Emprestar(pessoa.Nome);
        pessoa.alugarLivro(livro);

        Console.WriteLine($"Sucesso: O livro '{livro.Titulo}' foi emprestado para {pessoa.Nome}.");

    }
    
}