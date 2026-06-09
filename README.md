# observability-from-scratch

> Os **três pilares** da observabilidade — traces, métricas e logs — montados **na mão**
> com OpenTelemetry, **correlacionados numa vidraça só** (Grafana), com **SLO + error
> budget + alerta de burn-rate** e um **runbook** operável. Sem Aspire — o ponto é entender a mecânica.

[![CI](https://github.com/thomasmoreira/observability-from-scratch/actions/workflows/ci.yml/badge.svg)](https://github.com/thomasmoreira/observability-from-scratch/actions/workflows/ci.yml)

---

## A tese

Instrumentar não é "ligar uma lib". Observabilidade de verdade é:

1. Os **3 sinais correlacionados** por `trace_id` — do erro ao trace, do trace aos logs.
2. Métricas **RED** (Rate, Errors, Duration) que respondem "está ruim?".
3. Um **SLO + error budget** que diz "o quanto ruim importa" e **quando agir** (burn-rate).
4. **Operabilidade** — quando o alerta dispara, há um runbook.

## Arquitetura de coleta

A app exporta **um** protocolo (OTLP) para o **Collector**, que faz fan-out. Trocar ou
adicionar backend é configuração do Collector, não redeploy da app (ADR-001).

```mermaid
flowchart LR
  subgraph App[API .NET]
    SDK[OTel SDK<br/>traces + metrics + logs]
  end
  App -->|OTLP gRPC| COL[OTel Collector]
  COL -->|OTLP| TEMPO[(Tempo · traces)]
  COL -->|OTLP| LOKI[(Loki · logs)]
  COL -->|Prometheus exporter| PROM[(Prometheus · métricas)]
  TEMPO --> GRAF[Grafana]
  LOKI --> GRAF
  PROM --> GRAF
  App --- PG[(PostgreSQL)]
  k6[k6 load] -->|HTTP| App
```

## Os três pilares (e a correlação)

| Pilar | Como | Backend |
|-------|------|---------|
| **Traces** | auto-instr (ASP.NET Core, Npgsql) + `ActivitySource` manual; span HTTP → span de DB aninhado | Tempo |
| **Métricas (RED)** | histograma `http.server.request.duration` → Rate / Errors / Duration por rota | Prometheus |
| **Logs** | `ILogger` → OTLP, carregando `trace_id`/`span_id` | Loki |

No Grafana, os três se ligam: **clicar no `trace_id` de um log de erro abre o trace**;
de um span, **pular para os logs** daquele request. É a "vidraça única" (ADR-002).

## SLO + error budget

- **Disponibilidade:** 99,5% de requests não-5xx → error budget 0,5%.
- **Latência:** 99% das requests < 300ms → error budget 1% (a app usa uma View com bucket em 300ms).
- **Alerta de burn-rate** multi-janela (Google SRE): `fast` (1h&5m > 14,4× budget → page) e
  `slow` (6h&30m > 6× budget → ticket). O alerta protege o SLO, não o gráfico.

## Operabilidade (o killer detail)

Quando o pager toca, há um plano: [`docs/runbooks/AvailabilityBurn.md`](docs/runbooks/AvailabilityBurn.md)
— sintoma, queries PromQL/LogQL prontas, correlação trace↔log, causas prováveis, mitigação, escalonamento.

Tudo é **código**: datasources e dashboards do Grafana são **provisionados** (ADR-005);
configs de Collector/Prometheus/Tempo/Loki versionadas em `deploy/`.

## Como rodar

**Pré-requisitos:** Docker.

```bash
# 1) sobe tudo: app + postgres + collector + tempo + loki + prometheus + grafana
docker compose up --build -d

# 2) gera carga (3 min) — popula os 3 pilares e os painéis de SLO
docker compose --profile load up k6
#   (ou manualmente: curl -X POST localhost:8080/orders -H 'Content-Type: application/json' -d '{"sku":"Keyboard","quantity":1}')

# 3) abra o Grafana
#    http://localhost:3000  -> dashboards "RED — obs-api" e "SLO & Error Budget — obs-api"
```

### Portas

| Serviço | URL | O quê |
|---|---|---|
| API | http://localhost:8080 | `/products`, `/orders`, `/health` |
| Grafana | http://localhost:3000 | dashboards + Explore (Tempo/Loki/Prometheus) |
| Prometheus | http://localhost:9090 | métricas, rules, alertas |
| Tempo | http://localhost:3200 | API de traces |
| Loki | http://localhost:3100 | API de logs |
| Postgres | localhost:5433 | banco da app |

### O que você vê

- **RED — obs-api**: taxa, fração de 5xx e p95/p99 por rota (o `POST /orders` injeta ~5% de erro e cauda de latência).
- **SLO & Error Budget**: SLI de disponibilidade/latência vs SLO, **burn rate** com limiares (1×/6×/14,4×), p95/p99 vs a linha de 300ms.
- **Explore → Loki**: logs com `trace_id`; clique nele e o **trace** abre no Tempo, mostrando o span HTTP com a query Postgres aninhada.

Endpoints úteis para provocar sinais: `POST /orders?fail=1` (força 500), `?delayMs=600` (força latência).

## Estrutura

```
src/Api/              — Minimal API .NET 10 instrumentada (OTel SDK, na mão)
deploy/
  otel-collector/     — collector-config.yaml (receivers/processors/exporters)
  prometheus/         — prometheus.yml + rules/ (recording + burn-rate)
  tempo/ · loki/      — configs dos backends
  grafana/            — provisioning (datasources + dashboards) + dashboards/*.json
load/                 — k6 (tráfego com fração de erro/latência)
docs/adr/ · docs/runbooks/
docker-compose.yml
```

## Decisões de arquitetura

- [ADR-001 — Collector no meio](docs/adr/ADR-001-collector-in-the-middle.md)
- [ADR-002 — Stack Grafana LGTM](docs/adr/ADR-002-grafana-lgtm-stack.md)
- [ADR-003 — Instrumentação na mão (sem Aspire)](docs/adr/ADR-003-hand-rolled-instrumentation.md)
- [ADR-004 — RED + SLO via error budget](docs/adr/ADR-004-red-slo-error-budget.md)
- [ADR-005 — Observabilidade como código](docs/adr/ADR-005-observability-as-code.md)

> **Em produção, .NET Aspire (ou um Collector gerenciado) é uma escolha legítima.** Aqui foi
> proposital fazer na mão — quando você sabe a mecânica, sabe configurar e debugar a mágica.

---

_Lab de portfólio. Foco: OpenTelemetry, os 3 pilares correlacionados, SLO/error budget, operabilidade._
