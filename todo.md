# Implementação do CRUD de Vendas - Ambev.DeveloperEvaluation

## Análise da Estrutura do Projeto
- [x] Organizar arquivos do projeto modelo
- [x] Identificar projetos e dependências (.csproj)
- [x] Analisar estrutura de camadas (Domain, Application, etc.)
- [x] Identificar padrões utilizados (MediatR, AutoMapper, FluentValidation)
- [x] Analisar implementação de entidades existentes (User)
- [x] Verificar padrão de comandos e handlers

## Planejamento da Implementação
- [ ] Definir modelo de domínio para vendas (Sale)
- [ ] Planejar repositório e interfaces
- [ ] Mapear comandos CRUD necessários
- [ ] Definir DTOs e resultados
- [ ] Planejar implementação das regras de negócio para descontos
- [ ] Definir estrutura de eventos (opcional)

## Implementação
- [ ] Criar entidade de domínio Sale e SaleItem
- [ ] Implementar validadores de domínio
- [ ] Criar interfaces de repositório
- [ ] Implementar repositório
- [ ] Criar comandos e handlers para CRUD
- [ ] Implementar endpoints da API
- [ ] Implementar regras de negócio para descontos
- [ ] Implementar paginação, ordenação e filtros
- [ ] Implementar eventos (opcional)

## Testes
- [ ] Criar testes unitários para entidades e regras de negócio
- [ ] Implementar testes para comandos e handlers
- [ ] Criar testes de integração para API
- [ ] Validar cobertura de testes

## Documentação
- [ ] Atualizar README com descrição do projeto
- [ ] Documentar tecnologias utilizadas
- [ ] Criar guia de instalação e execução (ELI5)
- [ ] Documentar endpoints da API
- [ ] Incluir exemplos de uso

## Entrega
- [ ] Validar implementação completa
- [ ] Verificar cobertura de testes
- [ ] Garantir que o projeto pode ser executado sem erros
- [ ] Preparar relatório final

## Requisitos de Negócio
- Compras acima de 4 itens idênticos têm 10% de desconto
- Compras entre 10 e 20 itens idênticos têm 20% de desconto
- Não é possível vender acima de 20 itens idênticos
- Compras abaixo de 4 itens não podem ter desconto

## Informações que a API deve fornecer
- Número da venda
- Data da venda
- Cliente
- Valor total da venda
- Filial onde a venda foi realizada
- Produtos
- Quantidades
- Preços unitários
- Descontos
- Valor total por item
- Status de cancelamento (Cancelado/Não Cancelado)

## Eventos (opcional)
- SaleCreated
- SaleModified
- SaleCancelled
- ItemCancelled
