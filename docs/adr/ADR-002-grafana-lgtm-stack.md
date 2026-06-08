# ADR-002 — Stack Grafana LGTM (Tempo, Loki, Prometheus, Grafana)

**Status:** Aceito · **Data:** 2026-06-08

## Contexto

Os três pilares precisam de backends e de uma forma de visualizá-los. A escolha clássica
é **Jaeger** (traces) + Prometheus + Grafana, com Jaeger numa UI própria. A alternativa é
o stack do Grafana: **Tempo** (traces), **Loki** (logs), **Prometheus** (métricas), tudo
no **Grafana**.

## Decisão

Usar **Tempo + Loki + Prometheus + Grafana**. Os três sinais ficam numa **única UI** e são
**correlacionados** por `trace_id` (clicar num log/erro abre o trace; de um span, pular
para os logs daquele request).

## Consequências

- (+) Uma vidraça só; correlação trace ↔ log ↔ métrica nativa (derived fields).
- (+) Demonstra o stack de observabilidade moderno e a operabilidade que é o foco do lab.
- (−) Mais componentes que Jaeger isolado (mitigado pelo `docker-compose`).

## Alternativas rejeitadas

- **Jaeger + Prometheus + Grafana** — sólido, mas traces ficam numa UI separada e a
  correlação trace↔log fica manual. Menos impactante para o objetivo do lab.
