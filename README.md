# 🛡️ Sistema de Seguros - Propostas & Contratação

Este projeto é um exercício de arquitetura de software com **C# .NET 8**, utilizando:

- Arquitetura **Hexagonal (Ports & Adapters)**
- **Microserviços** (2 serviços: Proposta e Contratação)
- Banco de dados **PostgreSQL**
- Boas práticas: **DDD, SOLID, Clean Code**
- Testes unitários
- Contêineres **Docker** + **Docker Compose**

---

## 📊 Arquitetura do Sistema

O sistema é composto por dois microserviços e um banco de dados:

- **PropostaService**

  - Criar propostas de seguro
  - Listar propostas
  - Alterar status (Em Análise, Aprovada, Rejeitada)
  - Expor API REST

- **ContratacaoService**

  - Contratar propostas (somente se aprovadas)
  - Armazenar informações da contratação
  - Consultar status no `PropostaService` via HTTP REST
  - Expor API REST

- **Banco de Dados**
  - PostgreSQL para armazenamento das propostas e contratações

![Arquitetura do Sistema](./arquitetura_sistema.png)

---

## 📂 Estrutura do Projeto

```
/InsurancePlatform
  /PropostaService
     Dockerfile
     ...
  /ContratacaoService
     Dockerfile
     ...
  docker-compose.yml
  README.md
```

---

## 🛠️ Tecnologias Utilizadas

- [.NET 8](https://dotnet.microsoft.com/)
- [PostgreSQL](https://www.postgresql.org/)
- [Docker](https://www.docker.com/) e [Docker Compose](https://docs.docker.com/compose/)
- Arquitetura Hexagonal
- Clean Architecture + DDD

---

## ▶️ Como executar o projeto

### 1. Clonar o repositório

```bash
git clone [https://github.com/seu-usuario/sistema-seguros.git](https://github.com/thiagowatanabe/InsurancePlatform.git)
cd sistema-seguros
```

### 2. Subir os contêineres

```bash
docker-compose up --build
```

Isso vai:

- Subir o **Postgres** (porta `5432`)
- Subir o **PropostaService** (porta `5001`)
- Subir o **ContratacaoService** (porta `5002`)

### 3. Testar a API

#### Criar proposta

```bash
curl -X POST http://localhost:5001/api/propostas   -H "Content-Type: application/json"   -d '{"cliente":"João Silva","tipoSeguro":"Auto","valor":1500.0}'
```

#### Listar propostas

```bash
curl http://localhost:5001/api/propostas
```

#### Contratar proposta

```bash
curl -X POST http://localhost:5002/api/contratacoes   -H "Content-Type: application/json"   -d '{"propostaId":1}'
```

---

## ✅ Rodando Testes

Se quiser rodar os testes localmente (sem Docker):

```bash
cd PropostaService
dotnet test

cd ../ContratacaoService
dotnet test
```

---

## 📌 Próximos Passos (Melhorias)

- Implementar comunicação assíncrona via mensageria (RabbitMQ ou SQS)
- Criar migrations automáticas com **EF Core**
- Adicionar **Swagger** para documentação das APIs
- Melhorar cobertura de testes com mocks e testes de integração

---
