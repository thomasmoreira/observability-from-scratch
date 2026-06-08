# ADR-003 — Instrumentação na mão (auto + manual), sem Aspire

**Status:** Aceito · **Data:** 2026-06-08

## Contexto

O .NET Aspire monta observabilidade (OTel + dashboards) quase automaticamente. Seria o
caminho mais rápido para um app instrumentado.

## Decisão

Configurar o OpenTelemetry **na mão**: instrumentação automática (`AspNetCore`, `Npgsql`)
combinada com instrumentação **manual** (um `ActivitySource` para spans de negócio e um
`Meter` para métricas RED), e o pipeline de export OTLP explícito. **Sem Aspire.**

## Consequências

- (+) Expõe a mecânica que o auto-setup esconde — o objetivo do lab é entender, não só ligar.
- (+) Mostra domínio do SDK (Resource, samplers, processors, semconv).
- (−) Mais boilerplate de wiring (é justamente o conteúdo do lab).

O README inclui a nota: **"em produção, .NET Aspire (ou um Collector gerenciado) é uma
escolha legítima"** — a decisão aqui é pedagógica, não um julgamento contra o Aspire.

## Alternativas rejeitadas

- **.NET Aspire** — abstrairia exatamente o que o lab quer mostrar.
