using System;

namespace GerenciarPaginasWeb
{
    class Site
    {
        public string Nome { get; set; }
        public string URL { get; set; }

        public Site(string nome, string url)
        {
            Nome = nome;
            URL = url;
        }

        public Site()
        {
            Console.WriteLine("Digite o nome do site");
            Nome = Console.ReadLine();
            Console.WriteLine("Digite a URL do site");
            URL = Console.ReadLine();
        }

        public void Imprimir()
        {
            Console.WriteLine($"{Nome} - {URL}");
        }
    }

    class Celula
    {
        public Site Dado { get; set; }
        public Celula Prox { get; set; }

        public Celula(Site s)
        {
            Dado = s;
            Prox = null;
        }
    }
    class Lista
    {
        Celula Inicio, Fim;
        public int Qtd { get; set; }

        public Lista()
        {
            Inicio = Fim = new Celula(null);
            Qtd = 0;
        }

        public void InserirInicio(Site s)
        {
            Celula nova = new Celula(s);
            nova.Prox = Inicio.Prox;
            Inicio.Prox = nova;
            if (Inicio == Fim)
            {
                Fim = nova;
            }
            nova = null;
            Qtd++;
        }

        public Site Remover(int count)
        {
            if (Inicio == Fim || count < 0 || count >= Qtd)
            {
                Console.WriteLine("Erro.");
                return null;
            }

            Celula aux = Inicio;

            for (int i = 0; i < count; i++)
            {
                aux = aux.Prox;
            }
            Site site = aux.Prox.Dado;
            aux.Prox = aux.Prox.Prox;
            Qtd--;

            if(aux.Prox == null)
            {
                Fim = aux;
            }
            return site;
        }

        public void Imprimir()
        {
            Celula tmp = Inicio.Prox;
            while (tmp != null)
            {
                tmp.Dado.Imprimir();
                tmp = tmp.Prox;
            }
        }

        public int Busca(string nome)
        {
            int count = 0;

            if (Inicio == Fim)
            {
                Console.WriteLine("A lista está vazia.");
                return -1;
            }
            Celula atual = Inicio.Prox;

            while (atual != null)
            {
                if (atual.Dado.Nome == nome)
                {
                    return count;
                }
                atual = atual.Prox;
                count++;
            }
            Console.WriteLine($"Site {nome} não encontrado.");
            return -1;
        }
    } 

    internal class Program
    {
        static int Menu()
        {
            Console.WriteLine("### Gerenciar Acesso a Páginas Web ###");
            Console.WriteLine("1- Adicione um novo Site");
            Console.WriteLine("2- Busque um Site");
            Console.WriteLine("3- Listar Sites");
            Console.WriteLine("0- Sair");
            Console.Write("Digite uma opção: ");
            int opcao;
            if (!int.TryParse(Console.ReadLine(), out opcao))
            {
                Console.WriteLine("Opção inválida!");
                return -1;
            }

            return opcao;
        }

        static void Main(string[] args)
        {
            Lista s = new Lista();
            int opcao = 0;

            do
            {
                opcao = Menu();

                switch (opcao)
                {
                    case 0:
                        break;

                    case 1:
                        s.InserirInicio(new Site());
                        break;

                    case 2:
                        Console.WriteLine("Digite o nome do site: ");
                        string nome = Console.ReadLine();
                        int indice = s.Busca(nome);
                        if (indice != -1)
                        {
                            Site site = s.Remover(indice);
                            s.InserirInicio(site);
                            Console.WriteLine($"Site encontrado e movido para o topo!");
                        }
                        break;

                    case 3:
                        s.Imprimir();
                        break;
                }
            } while (opcao != 0);
        }
    }
}
