import http from "k6/http";
import { check, sleep } from "k6";

// Drives traffic so the three pillars and the SLO panels have a signal. The errors and
// latency tail come from the app itself (Demo:ErrorRate / SlowRate); k6 just generates load.
export const options = {
  stages: [
    { duration: "30s", target: 20 }, // ramp up
    { duration: "3m", target: 20 }, // steady
    { duration: "30s", target: 0 }, // ramp down
  ],
  thresholds: {
    // The app injects ~5% errors on purpose, so allow it here.
    http_req_failed: ["rate<0.15"],
  },
};

const BASE = __ENV.BASE_URL || "http://localhost:8080";

export default function () {
  http.get(`${BASE}/products`);

  const res = http.post(
    `${BASE}/orders`,
    JSON.stringify({ sku: "Keyboard", quantity: 1 }),
    { headers: { "Content-Type": "application/json" } },
  );
  check(res, {
    "order created or simulated 5xx": (r) => r.status === 201 || r.status === 500,
  });

  sleep(0.5);
}
