function bestSpread(n, edges, price) {
  const adj = Array.from({ length: n }, () => []);
  for (const [a, b] of edges) {
    adj[a].push(b);
    adj[b].push(a);
  }

  const parent = new Array(n).fill(-1);
  const order = [0];
  const seen = new Array(n).fill(false);
  seen[0] = true;
  for (let i = 0; i < order.length; i++) {
    const u = order[i];
    for (const v of adj[u]) {
      if (!seen[v]) {
        seen[v] = true;
        parent[v] = u;
        order.push(v);
      }
    }
  }

  const down = new Array(n).fill(0);
  const top1 = new Array(n).fill(0);
  const top2 = new Array(n).fill(0);
  const top1Child = new Array(n).fill(-1);
  for (let i = n - 1; i >= 0; i--) {
    const u = order[i];
    down[u] = price[u] + top1[u];
    const p = parent[u];
    if (p >= 0) {
      if (down[u] > top1[p]) {
        top2[p] = top1[p];
        top1[p] = down[u];
        top1Child[p] = u;
      } else if (down[u] > top2[p]) {
        top2[p] = down[u];
      }
    }
  }

  const up = new Array(n).fill(0);
  let best = 0;
  for (const u of order) {
    for (const c of adj[u]) {
      if (c === parent[u]) continue;
      const other = top1Child[u] === c ? top2[u] : top1[u];
      up[c] = price[u] + Math.max(up[u], other);
      best = Math.max(best, down[c], up[c]);
    }
  }
  return best;
}
