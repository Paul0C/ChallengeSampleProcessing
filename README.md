## Execucao Local

### Pre-requisitos
- [.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)
- [Node.js](https://nodejs.org/) >= 20.19.0 ou >= 22.12.0
- [RabbitMQ](https://www.rabbitmq.com/download.html) rodando localmente (ou via Docker)

### 1. RabbitMQ

Se nao tiver o RabbitMQ instalado, suba apenas ele via Docker:


### 2. Backend (HTTPS)

```bash
cd backend
dotnet run --project ProcessamentoDeAmostras.Api --launch-profile https
```

A API estara disponivel em `https://localhost:7276`.

### 3. Frontend

```bash
cd frontend/SampleProcessing
npm install
npm run dev
```

O frontend estara disponivel em `http://localhost:5173` e ja aponta para a API em `https://localhost:7276`.

---

## Execucao via Docker

### Pre-requisitos
- [Docker](https://www.docker.com/products/docker-desktop/) e Docker Compose

### Subir todos os servicos

```bash
docker compose up --build -d
```

### URLs

| Servico | URL |
|---|---|
| Frontend | http://localhost:4173 |
| API | http://localhost:5080 |
| RabbitMQ Management | http://localhost:15672 (guest/guest) |

### Parar os servicos

```bash
docker compose down
```


## Tecnologias

### Backend
- **.NET 9** (ASP.NET Core Web API)
- **C#** c
- **RabbitMQ** 7.2.1 — publicacao de notificacoes

### Frontend
- **Vue 3**
- **TypeScript** 
- **Chart.js** + **vue-chartjs** 5.3 — graficos temporais


---

## Estrutura do Projeto

```
ChallengerIngaCode/
├── backend/
│   ├── ProcessamentoDeAmostras.Api/       # Camada de apresentacao
│   │   ├── Controllers/                   # Endpoints REST
│   │   ├── Workers/                       # WorkerAnalise (BackgroundService)
│   │   ├── Extensions/                    # Registro de servicos (DI)
│   │   └── Program.cs                     # Ponto de entrada
│   └── ProcessamentoDeAmostras.Core/      # Camada de dominio
│       ├── Models/                        # Entidades e DTOs
│       ├── Services/                      # Logica de negocio
│       ├── Infrastructure/                # Canal e armazenamento in-memory
│       ├── Config/                        # RabbitMqSettings
│       ├── Enums/                         # StatusJob, StatusAnalise, StatusAnomalia
│       └── Common/                        # RespostaApi<T>
├── frontend/
│   └── SampleProcessing/
│       └── src/
│           ├── views/                     # UploadView, DashboardView
│           ├── services/                  # api.ts (fetch wrapper)
│           ├── types/                     # Interfaces e enums TypeScript
│           └── router/                    # Rotas da SPA
└── docker-compose.yml
```

---

## Principais Componentes

### Backend

| Componente | Descricao |
|---|---|
| **AmostrasController** | Endpoints REST: upload de arquivo JSON, consulta de status e resultados |
| **AnaliseService** | Orquestra o processamento: enfileira jobs, analisa amostras, coordena deteccao de anomalias e notificacoes, a análise de amostras possui um delay para dar tempo do frontend processar o json e acompanhar o status do processamento |
| **WorkerAnalise** | BackgroundService que consome jobs do canal e delega para o AnaliseService |
| **DetectorAnomalia** | Detecta anomalias |
| **RegrasAnalise** | Classifica valores em Normal/Alerta/Critico com base em faixas pre-definidas |
| **NotificacaoService** | Publica alertas no RabbitMQ para amostras criticas ou com anomalia |
| **CanalUploadAmostras** | Channel (System.Threading.Channels) para fila de jobs in-memory |
| **ArmazenamentoJobs** | ConcurrentDictionary para armazenar estado dos jobs |

### Frontend

| Componente | Descricao |
|---|---|
| **UploadView** | Tela de upload com drag-and-drop, barra de progresso e polling de status a cada 500ms |
| **DashboardView** | Dashboard com KPIs, tabela de distribuicao por status, filtro por tipo de sensor e 3 graficos temporais (temperatura, umidade, ponto de orvalho) com linhas de limites |

### Endpoints da API

| Metodo | Rota | Descricao |
|---|---|---|
| POST | `/api/amostras/upload` | Upload de arquivo JSON (multipart/form-data) |
| GET | `/api/amostras/status/{jobId}` | Status do processamento |
| GET | `/api/amostras/resultados/{jobId}` | Resultados da analise |

---
