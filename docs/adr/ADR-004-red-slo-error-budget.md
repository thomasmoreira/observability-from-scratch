# ADR-004 — RED + SLO via error budget e burn-rate

**Status:** Aceito · **Data:** 2026-06-08

## Contexto

Dashboards de métricas mostram "como está", mas não dizem "o quanto ruim importa" nem
quando agir. Sem isso, observabilidade vira parede de gráficos.

## Decisão

- Métricas no padrão **RED** (Rate, Errors, Duration) por rota, a partir do histograma
  `http.server.request.duration`.
- Definir **SLOs** explícitos (disponibilidade e latência) com **error budget**.
- Um **alerta de burn-rate** (multi-janela) que dispara quando o orçamento queima rápido
  demais — não a cada blip.

## Consequências

- (+) Métrica vira **acionável**: o alerta protege o SLO, não o gráfico.
- (+) Introduz o vocabulário de SRE (SLI/SLO/error budget/burn-rate) — sinal de operabilidade.
- (−) Exige recording rules e pensar nas janelas de burn-rate (conteúdo desejado do lab).

## Alternativas rejeitadas

- **Só dashboards de métricas** — bonito, mas não diz quando acordar alguém.
- **Alerta por limiar fixo** (ex: erro > 1%) — gera ruído; o burn-rate multi-janela é o
  padrão moderno para alertar com base no SLO.
