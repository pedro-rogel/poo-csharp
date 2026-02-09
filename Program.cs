using poo_exercicies.@class.Livro;
using poo_exercicies.@class.Passagem;
using poo_exercicies.@class.Area;
using poo_exercicies.@class.Filme;


// var livro = new Livro
// {
//     Autor = "Machhado de Assis",

//     Titulo = "Dom Casumurro"
// };


// System.Console.WriteLine(livro.Titulo);

// Passagem passagem = new("Pedro", "Nova York");


// System.Console.WriteLine($"Passageiro: {passagem.Passageiro}");
// System.Console.WriteLine($"Destino: {passagem.Destino}");


// var retangulo = new Retangulo(5, 8);

// var area = retangulo.CalcularArea();

// System.Console.WriteLine($"Área do retângulo: {area}");


Filme filme = new("O Poderoso Chefão", 18);

var resultado17 = filme.ExibirResultado(17);
var resultado18 = filme.ExibirResultado(18);
System.Console.WriteLine(resultado17);
System.Console.WriteLine(resultado18);