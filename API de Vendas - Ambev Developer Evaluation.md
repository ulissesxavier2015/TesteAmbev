# API de Vendas - Ambev Developer Evaluation

## Descrição do Projeto

Este projeto é uma API RESTful para gerenciamento de vendas, desenvolvida como parte do processo de avaliação técnica da Ambev. A API permite o registro, consulta, atualização e cancelamento de vendas, com suporte a múltiplos itens por venda e aplicação automática de descontos baseados em quantidade.

O sistema resolve o problema de registro e acompanhamento de vendas em diferentes filiais, permitindo que a empresa tenha visibilidade sobre as transações comerciais, aplique regras de desconto de forma consistente e mantenha um histórico organizado das vendas realizadas.

## Tecnologias Utilizadas

- **.NET 6**: Framework base para desenvolvimento da aplicação
- **ASP.NET Core**: Framework web para criação de APIs RESTful
- **Entity Framework Core**: ORM (Object-Relational Mapping) para acesso a dados
- **SQL Server**: Banco de dados relacional para armazenamento persistente
- **MediatR**: Implementação do padrão Mediator para desacoplamento de componentes
- **AutoMapper**: Biblioteca para mapeamento entre objetos de domínio e DTOs
- **FluentValidation**: Biblioteca para validação de dados de entrada
- **Serilog**: Framework de logging estruturado
- **Swagger/OpenAPI**: Documentação interativa da API
- **xUnit**: Framework de testes unitários
- **Moq**: Biblioteca para criação de mocks em testes
- **Bogus**: Geração de dados fake para testes
- **Docker**: Containerização da aplicação e dependências

## Guia de Instalação e Execução

### Pré-requisitos

- [.NET 6 SDK](https://dotnet.microsoft.com/download/dotnet/6.0)
- [Docker Desktop](https://www.docker.com/products/docker-desktop)
- [Git](https://git-scm.com/downloads)

### Instalação Local

1. **Clone o repositório**

   ```bash
   git clone https://github.com/seu-usuario/ambev-developer-evaluation.git
   cd ambev-developer-evaluation
   ```

2. **Restaure os pacotes**

   ```bash
   dotnet restore
   ```

3. **Configure o banco de dados**

   O projeto está configurado para usar SQL Server. Você pode:

   - Usar o SQL Server local (se já tiver instalado)
   - Usar o SQL Server via Docker (recomendado para desenvolvimento)

   Para usar via Docker, execute:

   ```bash
   docker run -e "ACCEPT_EULA=Y" -e "SA_PASSWORD=YourStrong@Passw0rd" -p 1433:1433 -d mcr.microsoft.com/mssql/server:2019-latest
   ```

4. **Atualize a string de conexão**

   Abra o arquivo `appsettings.Development.json` e ajuste a string de conexão conforme necessário:

   ```json
   "ConnectionStrings": {
     "DefaultConnection": "Server=localhost,1433;Database=AmbevEvaluation;User Id=sa;Password=YourStrong@Passw0rd;TrustServerCertificate=True"
   }
   ```

5. **Execute as migrações do banco de dados**

   ```bash
   dotnet ef database update --project Ambev.DeveloperEvaluation.ORM --startup-project Ambev.DeveloperEvaluation.WebApi
   ```

6. **Execute a aplicação**

   ```bash
   dotnet run --project Ambev.DeveloperEvaluation.WebApi
   ```

7. **Acesse a documentação da API**

   Abra seu navegador e acesse:
   ```
   https://localhost:5001/swagger
   ```

### Execução via Docker Compose

1. **Clone o repositório**

   ```bash
   git clone https://github.com/seu-usuario/ambev-developer-evaluation.git
   cd ambev-developer-evaluation
   ```

2. **Execute com Docker Compose**

   ```bash
   docker-compose up -d
   ```

   Isso irá:
   - Criar um container para o SQL Server
   - Criar um container para a aplicação
   - Configurar a rede entre os containers
   - Executar as migrações do banco de dados
   - Iniciar a API

3. **Acesse a documentação da API**

   Abra seu navegador e acesse:
   ```
   http://localhost:8080/swagger
   ```

## Endpoints da API

### Vendas

- **GET /api/v1/sales** - Lista todas as vendas com paginação
- **GET /api/v1/sales/{id}** - Obtém uma venda específica pelo ID
- **POST /api/v1/sales** - Cria uma nova venda
- **PUT /api/v1/sales/{id}** - Atualiza uma venda existente
- **DELETE /api/v1/sales/{id}** - Cancela uma venda existente

### Exemplo de Uso

#### Criar uma nova venda

```http
POST /api/v1/sales
Content-Type: application/json

{
  "customerId": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
  "customerName": "Cliente Exemplo",
  "branchId": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
  "branchName": "Filial Centro",
  "items": [
    {
      "productId": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
      "productName": "Cerveja Exemplo 600ml",
      "quantity": 5,
      "unitPrice": 8.90
    },
    {
      "productId": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
      "productName": "Refrigerante 2L",
      "quantity": 2,
      "unitPrice": 7.50
    }
  ]
}
```

## Regras de Negócio

### Descontos por Quantidade

O sistema aplica automaticamente descontos baseados na quantidade de itens:

- 1-3 itens: Sem desconto
- 4-9 itens: 10% de desconto
- 10-20 itens: 20% de desconto
- Não é possível vender mais de 20 itens idênticos em uma única venda

### Cancelamento de Vendas

- Uma venda pode ser cancelada, mas não excluída fisicamente do banco
- Itens individuais de uma venda podem ser cancelados
- Vendas canceladas não são contabilizadas nos relatórios de vendas ativas

## Executando os Testes

### Testes Unitários

```bash
dotnet test Ambev.DeveloperEvaluation.Tests
```

### Relatório de Cobertura

Para gerar um relatório de cobertura de testes:

#### Windows
```bash
.\coverage-report.bat
```

#### Linux/macOS
```bash
./coverage-report.sh
```

O relatório será gerado na pasta `coverage-report` no formato HTML.

## Estrutura do Projeto

- **Ambev.DeveloperEvaluation.Application**: Contém a lógica de aplicação, comandos, handlers e DTOs
- **Ambev.DeveloperEvaluation.Domain**: Contém as entidades de domínio, regras de negócio e interfaces de repositório
- **Ambev.DeveloperEvaluation.ORM**: Implementação do acesso a dados com Entity Framework Core
- **Ambev.DeveloperEvaluation.WebApi**: API RESTful e configuração da aplicação
- **Ambev.DeveloperEvaluation.Tests**: Testes unitários e de integração
- **Ambev.DeveloperEvaluation.Common**: Componentes compartilhados entre os projetos
- **Ambev.DeveloperEvaluation.IoC**: Configuração de injeção de dependências

## Contribuição

Para contribuir com este projeto:

1. Faça um fork do repositório
2. Crie uma branch para sua feature (`git checkout -b feature/nova-funcionalidade`)
3. Faça commit das suas alterações (`git commit -m 'feat: adiciona nova funcionalidade'`)
4. Faça push para a branch (`git push origin feature/nova-funcionalidade`)
5. Abra um Pull Request

## Licença

Este projeto está licenciado sob a licença MIT - veja o arquivo LICENSE para mais detalhes.
