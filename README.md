O projeto é um programa em C# que simula o gerenciamento de páginas web acessadas pelo usuário, utilizando uma lista encadeada dinâmica.

O sistema permite cadastrar sites informando:
  -Nome do site
  -URL do site

Os sites ficam organizados em uma lista onde os mais acessados vão para o topo, simulando um sistema de acessos recentes.

O programa possui as seguintes funções:
  -Adicionar um novo site à lista
  -Buscar um site pelo nome
  -Listar todos os sites cadastrados

Quando um site é encontrado na busca, ele é removido da posição atual e reinserido no início da lista, indicando que foi acessado recentemente.
O sistema também possui tratamento básico para evitar erros de entrada no menu.

O projeto é dividido em classes que organizam o funcionamento do sistema:
  Site – armazena o nome e a URL da página
  Celula – representa cada nó da lista encadeada
  Lista – controla a inserção, remoção, busca e listagem dos sites
  Program – gerencia o menu e a execução do sistema

O objetivo principal é praticar estrutura de dados (lista encadeada), manipulação de nós, programação orientada a objetos e interação com o usuário via console.
