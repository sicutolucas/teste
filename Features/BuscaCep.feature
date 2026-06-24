#language: pt-BR
Funcionalidade: Busca CEP e Rastreamento nos Correios

  Cenário: Busca por CEP inexistente
    Dado que estou na página inicial dos Correios
    Quando busco pelo CEP "80700-000"
    Então devo ver a mensagem de CEP não encontrado
    E retorno à página inicial

  Cenário: Busca por CEP válido
    Dado que estou na página inicial dos Correios
    Quando busco pelo CEP "01013-001"
    Então devo ver o endereço "Quinze de Novembro" em "São Paulo/SP"
    E retorno à página inicial

  Cenário: Rastreamento com código inválido
    Dado que estou na página inicial dos Correios
    Quando rastreio o objeto "SS987654321BR"
    Então devo ver a mensagem de código inválido
