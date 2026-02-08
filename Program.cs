using poo_exercicies;


var livro = new Livro
{
    Autor = "Machhado de Assis",

    Titulo = "Dom Casumurro"
};


System.Console.WriteLine(livro.Titulo);

Passagem passagem = new("Pedro", "Nova York");


System.Console.WriteLine($"Passageiro: {passagem.Passageiro}");
System.Console.WriteLine($"Destino: {passagem.Destino}");