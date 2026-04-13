# 📈 EcoTrack.NET — Cloud, Observabilidade e Testes (Sprint 3)

Na **Sprint 3**, a aplicação foi evoluída para incluir resiliência, observabilidade e garantia de qualidade automatizada.

### 🔍 Monitoramento e Observabilidade
A aplicação agora conta com telemetria básica e endpoints dedicados à verificação de saúde:

- **Health Checks**:
  - `GET /health` : Status geral da aplicação (Alive).
  - `GET /health/details` : Relatório detalhado incluindo verificação de conexão com o banco de dados (Entity Framework) e um serviço de rede externo.
- **Métricas Customizadas**:
  - `GET /api/metrics` : Exibe métricas de desempenho (tempo médio de resposta, quantidade de requisições, taxa de erros, etc).
- **Logging Estruturado (Serilog)**: Logs configurados na API salvos em arquivo (`logs/ecotrack-.log`) e exibidos no terminal, incluindo enriquecimento (CorrelationId, MachineName, ThreadId).
- **Distributed Tracing (OpenTelemetry)**: A API foi instrumentada com OpenTelemetry para rastrear requisições HTTP e operações do banco de dados (via Console Exporter).

### 🧪 Testes Automatizados (Padrão AAA)
A qualidade do código é garantida via testes unitários e de integração utilizando o framework **xUnit**:

- **Testes Unitários (`EcoTrack.Tests.Unit`)**: Cobre as camadas de Domínio (Entidades) e Aplicação (`ProductService`), utilizando a biblioteca **Moq** para simular o banco de dados via interfaces.
- **Testes de Integração (`EcoTrack.Tests.Integration`)**: Cobre a API rodando em memória utilizando o **WebApplicationFactory** para testar as rotas HTTP originais, testando o fluxo completo desde requisição e validação até o banco de dados *InMemory* configurado por injeção de dependência isolada.

#### Como Executar os Testes
Para rodar a suíte completa de testes, execute na pasta principal do projeto:

```bash
dotnet test EcoTrack.Net.sln --verbosity normal
```

Você verá o sumário informando que todos os 31 testes foram executados com sucesso (`bem-sucedido: 31`).

#### Como Executar a API Localmente
Para iniciar a API localmente com o profile de desenvolvimento (vendo o funcionamento do Serilog e do OpenTelemetry em tempo real no console):

```bash
cd EcoTrack.Net
dotnet run
```

> **Atenção às Portas em Desenvolvimento!**
> Diferente do Docker que força a porta `5000` (conforme deploy da Sprint 2 na nuvem), o ambiente local de desenvolvimento do `.NET 8` subirá as rotas utilizando o padrão do `launchSettings.json`.
>
> Você poderá acessar o **Swagger**, os **Health Checks** e as **Métricas** diretamente pelas portas de desenvolvimento locais:
> - Modo HTTP: `http://localhost:5267/swagger`
> - Modo HTTPS: `https://localhost:5268/swagger`

---

## ✅ Checklist — Requisitos Sprint 3 Atendidos

| Requisito | Status |
|------------|:------:|
| Health Checks implementados (DB + Externo) | ✅ |
| Logging estruturado com Serilog (Console + File) | ✅ |
| Tracing e Métricas com OpenTelemetry | ✅ |
| Middleware customizado de métricas | ✅ |
| Testes Unitários em xUnit (Domínio e Aplicação) com Moq | ✅ |
| Testes de Integração com WebApplicationFactory | ✅ |
| Fixtures e nomenclaturas padrões de teste configuradas | ✅ |
| README atualizado com instruções e documentação | ✅ |

---
---

## 👨‍💻 Integrantes
| Gustavo Dantas | RM560685
| Paulo Neto | RM560262
| Davi Vasconcelos Souza | RM559906

---

## 🏁 Conclusão

A evolução da aplicação **EcoTrack.NET** a tornou uma plataforma altamente madura. Além de ser completamente **containerizada** e **implantada na nuvem** (demonstrando domínio prático sobre Cloud Computing e DevOps), a API agora possui **Observabilidade profunda** e uma suíte sólida de **Testes Automatizados (AAA)**.  
A solução é resiliente, testável, escalável e pronta para o mercado.

---
