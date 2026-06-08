# ADR-001 — OpenTelemetry Collector no meio

**Status:** Aceito · **Data:** 2026-06-08

## Contexto

A aplicação precisa emitir traces, métricas e logs para backends (Tempo, Loki,
Prometheus). Ela pode exportar **direto** para cada backend, ou para um **Collector**
intermediário que faz o fan-out.

## Decisão

A aplicação exporta **um único protocolo (OTLP/gRPC) para o OpenTelemetry Collector**.
O Collector recebe os três sinais e faz fan-out para os backends (receivers →
processors → exporters).

## Consequências

- (+) A app conhece **um** endpoint (OTLP); trocar/adicionar backend é configuração do
  Collector, sem redeploy nem mudança de código.
- (+) Processamento centralizado (batching, sampling, atributos de recurso, redação) fora
  do hot path da app.
- (+) É o padrão de produção (o app não acopla a Tempo/Loki/Prometheus específicos).
- (−) Mais um componente para subir (aceitável; o `docker-compose` cuida disso).

## Alternativas rejeitadas

- **Export direto da app para cada backend** — acopla a app aos backends e espalha config
  de exportação pelo código; sem ponto central de processamento.
