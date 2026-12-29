function minTransportCost(supply, demand, hubCapacity, toHub, fromHub) {
  const n = supply.length, h = hubCapacity.length, m = demand.length;
  const N = 2 + n + 2 * h + m, S = 0, T = N - 1;
  const BIG = 1e15, INF = 1e18;
  const graph = Array.from({ length: N }, () => []);
  const add = (u, v, cap, cost) => {
    graph[u].push({ to: v, rev: graph[v].length, cap: cap, cost: cost });
    graph[v].push({ to: u, rev: graph[u].length - 1, cap: 0, cost: -cost });
  };
  for (let i = 0; i < n; i++) {
    add(S, 1 + i, supply[i], 0);
    for (let j = 0; j < h; j++) add(1 + i, 1 + n + j, BIG, toHub[i][j]);
  }
  for (let j = 0; j < h; j++) {
    add(1 + n + j, 1 + n + h + j, hubCapacity[j], 0);
    for (let k = 0; k < m; k++) add(1 + n + h + j, 1 + n + 2 * h + k, BIG, fromHub[j][k]);
  }
  for (let k = 0; k < m; k++) add(1 + n + 2 * h + k, T, demand[k], 0);
  let need = 0;
  for (const d of demand) need += d;
  let flow = 0, total = 0;
  while (flow < need) {
    const dist = new Array(N).fill(INF);
    const pv = new Array(N).fill(-1);
    const pe = new Array(N).fill(-1);
    const inq = new Array(N).fill(false);
    const q = [S];
    let head = 0;
    dist[S] = 0;
    inq[S] = true;
    while (head < q.length) {
      const u = q[head++];
      inq[u] = false;
      for (let e = 0; e < graph[u].length; e++) {
        const ed = graph[u][e];
        if (ed.cap > 0 && dist[u] + ed.cost < dist[ed.to]) {
          dist[ed.to] = dist[u] + ed.cost;
          pv[ed.to] = u;
          pe[ed.to] = e;
          if (!inq[ed.to]) {
            inq[ed.to] = true;
            q.push(ed.to);
          }
        }
      }
    }
    const price = dist[T];
    if (price >= INF) break;
    let push = need - flow;
    for (let v = T; v !== S; v = pv[v]) push = Math.min(push, graph[pv[v]][pe[v]].cap);
    for (let v = T; v !== S; v = pv[v]) {
      const ed = graph[pv[v]][pe[v]];
      ed.cap -= push;
      graph[v][ed.rev].cap += push;
    }
    flow += push;
    total += push * price;
  }
  return flow === need ? total : -1;
}
