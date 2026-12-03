# Sistema de Pedidos

Projeto de gerenciamento de pedidos desenvolvido em **C# e .NET**, com o objetivo de aplicar conceitos de arquitetura de software, boas práticas de desenvolvimento e princípios SOLID.

A aplicação possui uma API REST para gerenciamento de pedidos e uma aplicação desktop desenvolvida em VB.NET, explorando a comunicação entre diferentes tecnologias dentro do ecossistema .NET.

## Tecnologias utilizadas

- **C# / .NET** – Desenvolvimento da API e regras de negócio.
- **VB.NET** – Desenvolvimento da aplicação desktop.
- **ASP.NET Core Web API** – Construção dos endpoints REST.
- **Entity Framework Core** – Mapeamento objeto-relacional (ORM) e persistência de dados.
- **SQL Server** – Banco de dados.
- **Swagger** – Documentação e testes dos endpoints.
- **xUnit** – Testes automatizados.
- **Git** – Controle de versão.

## Arquitetura e organização

O projeto utiliza uma arquitetura em camadas, separando as responsabilidades para facilitar a manutenção, evolução e testabilidade do código.

- **Domain:** Entidades, enums e regras de negócio.
- **Application:** Interfaces, DTOs e casos de uso.
- **Infrastructure:** Persistência de dados, Entity Framework Core e implementações dos repositórios.
- **API:** Controllers e endpoints para comunicação HTTP.
- **Desktop:** Interface gráfica para interação com o sistema.
- **Tests:** Testes automatizados das regras de negócio.

## Funcionalidades

- Cadastro de pedidos.
- Consulta de pedidos por identificador.
- Listagem de pedidos.
- Atualização de pedidos.
- Aprovação de pedidos.
- Controle de status e validações de negócio.
- Persistência de dados utilizando Entity Framework Core.
- Testes automatizados das regras de negócio.

## Conceitos aplicados

- Princípios SOLID.
- Separação de responsabilidades.
- Injeção de dependência (Dependency Injection).
- Repository Pattern.
- Programação assíncrona com async/await.
- DTOs (Data Transfer Objects).
- Encapsulamento e orientação a objetos.
- Testes unitários.

## Objetivo

Projeto desenvolvido com foco no aprofundamento dos conhecimentos em C#, .NET, desenvolvimento de APIs REST, arquitetura de software e boas práticas de programação, simulando um cenário próximo ao encontrado em aplicações comerciais.
