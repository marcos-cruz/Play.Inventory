# Play.Inventory

Play.Inventory é um microserviço escrito em dotnet core 8.0 que fornece suporte para leitura e gravação de itens no inventário.

## Ambiente de Desenvolvimento

| TOOL                                                      | DESCRIPTION                                     |
| :-------------------------------------------------------- | :---------------------------------------------- |
| [Ubuntu 24.04.3 LTS](https://ubuntu.com/download/desktop) | Sistema operacional desktop                     |
| [Visual Studio Code](https://aka.ms/vscode)               | IDE para desenvolvimento                        |
| [.Net 8.0 SDK](https://dotnet.microsoft.com/download)     | Kit para desenvolvimento do software            |
| [Docker](https://docs.docker.com/get-started/)            | Serviço provedor de container de infraestrutura |

[Back](#playinventory)


## Objetivos

### Módulo 1

* Entender os estilos de comunicação entre microserviços
* Implementar comunicação sincrona utilizando REST + HTTP
* Aprender sobre falhas parciais em microserviços (partial failures)
* Atribuir timeou para comunicação entre microserviços
* Implementar tentativas com exponential backoff
* Implementar padrão circuit breaker
  
## REST API Inventory

Operações definidas e que serão expostas pelo microserviço.

| OPERAÇÃO | ROTA                  | DESCRIÇÃO                                            |
| :------- | :-------------------- | :--------------------------------------------------- |
| POST     | api/itens             | Adiciona um novo item no invetário do jogador        |
| GET      | api/itens?userId={id} | Obtém todos os itens de um usuário no seu inventário |
