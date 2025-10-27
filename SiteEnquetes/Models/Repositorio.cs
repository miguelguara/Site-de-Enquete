using System.Collections;

namespace PrimeiroSite.Models
{
    public static class Repositorio
    {
        private static List<Resposta> respostas = new List<Resposta>();

        public static IEnumerable<Resposta> Respostas { get { return respostas; } }

        public static void AddResposta(Resposta resposta)
        {
            respostas.Add(resposta);
        }
         
         static Repositorio()
        {
            respostas.Add(new Resposta() { Nome = "Fulano", Email = "Fulano@gmail.com", Sim = true });
            respostas.Add(new Resposta() { Nome = "Ciclano", Email = "Ciclano@gmail.com", Sim = false });
            respostas.Add(new Resposta() { Nome = "Ana Marcia", Email = "Ana.marcia@gmail.com", Sim = false });
            respostas.Add(new Resposta() { Nome = "Miguel", Email = "Miguel.Santos@gmail.com", Sim = true });
            respostas.Add(new Resposta(){Nome = "João Almeida", Email = "João@gmail.com" ,Sim = true});
        }

     }
}