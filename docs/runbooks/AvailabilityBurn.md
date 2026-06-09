# Runbook — Availability error budget burn (obs-api)

**Alertas:** `AvailabilityFastBurn` (page) · `AvailabilitySlowBurn` (ticket)
**SLO:** 99,5% das requests não-5xx (error budget 0,5% / 30 dias)

> O alerta dispara por **burn-rate multi-janela**, não por um blip. Se ele tocou, o
> error budget está sendo consumido rápido o suficiente para importar.

---

## 1. Sintoma

A taxa de respostas 5xx do `obs-api` está alta o bastante para queimar o error budget de
30 dias em ~2 dias (fast) ou de forma sustentada (slow).

## 2. Avaliar o impacto (1 min)

Abra o dashboard **SLO & Error Budget — obs-api** no Grafana (`localhost:3000`). Olhe:

- **Burn rate de disponibilidade** — quantas vezes o budget (1×). Acima de 14,4× = grave.
- **Error ratio por janela** — 5m vs 1h confirma se é um pico recente ou sustentado.

PromQL (Explore → Prometheus):

```promql
# error ratio atual (5m)
slo:request_errors:ratio_rate5m

# burn rate (× budget)
slo:request_errors:ratio_rate1h / 0.005

# erros por rota (onde dói)
sum by (http_route) (rate(http_server_request_duration_seconds_count{http_response_status_code=~"5.."}[5m]))
```

## 3. Achar a causa (correlação trace ↔ log)

1. No dashboard **RED — obs-api**, identifique a **rota** com mais 5xx.
2. Em **Explore → Loki**, liste os erros e pegue um `trace_id`:

   ```logql
   {service_name="obs-api"} | json | severity_text="Error" or severity_text="Warning"
   ```

3. Clique no **`trace_id`** do log (derived field) → abre o **trace no Tempo**. Veja qual
   span falhou: a query no Postgres (span `postgresql`)? um downstream? o handler?

## 4. Causas prováveis e ações

| Causa provável | Como confirmar | Ação |
|---|---|---|
| Dependência (Postgres) lenta/indisponível | spans `postgresql` lentos/com erro no trace | checar saúde do Postgres; pool/conexões; reverter migração recente |
| Deploy ruim | o burn começou junto com um deploy | **rollback** do deploy |
| Pico de tráfego / saturação | RPS subiu; latência p99 estourou junto | escalar a app; checar saturação (CPU/conn) |
| Bug em uma rota específica | 5xx concentrado numa rota | hotfix; feature flag off |

> Neste lab os 5xx são **injetados de propósito** (`Demo:ErrorRate`). Em produção, a
> investigação acima (rota → trace → span culpado) é o caminho real.

## 5. Mitigar

- **Rollback** é quase sempre a mitigação mais rápida se houve deploy.
- Reduzir a fonte do erro (desligar a feature, escalar a dependência).
- Confirmar recuperação: o **burn rate** deve cair abaixo de 1× e o **error ratio 5m** voltar ao normal.

## 6. Escalonar

- `AvailabilityFastBurn` (page) sem mitigação em **15 min** → acionar o on-call de plataforma.
- Após resolver: registrar o consumo de error budget e abrir um **postmortem** se o budget foi materialmente afetado.
