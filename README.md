# observability-from-scratch

> Os **três pilares** da observabilidade — traces, métricas e logs — montados **na mão**
> com OpenTelemetry, **correlacionados numa vidraça só** (Grafana), com **SLO + error
> budget** e um **runbook** operável. Sem Aspire — o ponto é entender a mecânica.

[![CI](https://github.com/thomasmoreira/observability-from-scratch/actions/workflows/ci.yml/badge.svg)](https://github.com/thomasmoreira/observability-from-scratch/actions/workflows/ci.yml)

---

## A tese

Instrumentar não é "ligar uma lib". Observabilidade de verdade é:

1. Os **3 sinais correlacionados** por `trace_id` — do erro ao trace, do trace aos logs.
2. Métricas **RED** que respondem "está ruim?".
3. Um **SLO + error budget** que diz "o quanto ruim importa" e quando agir.
4. **Operabilidade** — quando o alerta dispara, há um runbook.

## Arquitetura de coleta

A app exporta **um** protocolo (OTLP) para o **Collector**, que faz fan-out. Trocar ou
adicionar backend é configuração do Collector, não redeploy da app.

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

## Os três pilares

| Pilar | Como | Backend |
|-------|------|---------|
| **Traces** | auto-instr (ASP.NET Core, Npgsql) + `ActivitySource` manual; span HTTP → span de DB aninhado | Tempo |
| **Métricas (RED)** | histograma `http.server.request.duration` → Rate / Errors / Duration por rota | Prometheus |
| **Logs** | `ILogger` → OTLP, carregando `trace_id`/`span_id`; correlacionados ao trace | Loki |

## SLO + error budget

- **Disponibilidade:** 99,5% de requests não-5xx (30 dias).
- **Latência:** 99% das requests < 300ms.
- **Error budget** + **alerta de burn-rate** (multi-janela) — alerta protege o SLO, não o gráfico.

## Operabilidade (o killer detail)

- **Runbooks** em [`docs/runbooks/`](docs/runbooks) — por alerta: sintoma, queries prontas, ações, escalonamento.
- **Tudo como código:** datasources e dashboards do Grafana provisionados; configs de Collector/Prometheus/Tempo/Loki versionados.

## Como rodar

> Em construção (fases 1-6). O objetivo: `docker compose up` sobe app + Postgres + Collector
> + Tempo + Loki + Prometheus + Grafana; um `k6 run` popula os três pilares + o SLO.

## Estrutura

```
src/Api/              — Minimal API .NET 10 instrumentada (OTel SDK)
deploy/
  otel-collector/     — collector-config.yaml
  prometheus/         — prometheus.yml + rules (recording + burn-rate)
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

_Lab de portfólio. Foco: OpenTelemetry, os 3 pilares, SLO/error budget, operabilidade._
