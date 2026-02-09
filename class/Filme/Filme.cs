using System.Reflection.Metadata;

namespace poo_exercicies.@class.Filme
{
    public class Filme(string titulo, int classificacaoEtaria)
    {
        public string Titulo = titulo;
        public int ClassificacaoEtaria = classificacaoEtaria;

        public bool PodeAssistir(int idade)
        {
            return idade >= ClassificacaoEtaria;
        }

        public string ExibirResultado(int idade)
        {

            return PodeAssistir(idade) ? $"Usuário com {idade} pode assistir ao filme \"{Titulo}\"." : $"Usuário com {idade} não pode assistir ao filme \"{Titulo}\".";
        }

    }
}