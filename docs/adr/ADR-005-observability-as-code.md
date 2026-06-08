# ADR-005 — Dashboards e datasources provisionados como código

**Status:** Aceito · **Data:** 2026-06-08

## Contexto

Grafana permite criar datasources e dashboards pela UI. Mas configuração clicada não é
reproduzível, não versiona e se perde quando o container é recriado.

## Decisão

Tudo da observabilidade vive **como código** no repositório e sobe via **provisioning**:
- Datasources (Tempo, Loki, Prometheus) em `deploy/grafana/provisioning/datasources`.
- Dashboards (JSON) em `deploy/grafana/dashboards`, carregados por provider de provisioning.
- Configs de Collector, Prometheus (rules), Tempo, Loki versionados em `deploy/`.

`docker compose up` sobe um Grafana já com datasources e dashboards prontos — zero clique.

## Consequências

- (+) Reprodutível e versionado: observabilidade também é IaC.
- (+) Onboarding instantâneo (clone + up = tudo configurado).
- (−) Editar dashboard pela UI exige exportar o JSON de volta para o repo (disciplina).

## Alternativas rejeitadas

- **Configurar pela UI** — não reproduzível, não versiona, frágil.
