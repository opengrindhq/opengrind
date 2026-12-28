function bestSpread(n, edges, price) {
  const adj = Array.from({ length: n }, () => []);
  for (const [a, b] of edges) {
    adj[a].push(b);
    adj[b].push(a);
  }

  let best = 0;
  for (let root = 0; root < n; root++) {
    // sums[u]: the price sum of the path from this root to u.
    const sums = new Array(n).fill(0);
    const stack = [[root, -1, price[root]]];
    while (stack.length > 0) {
      const [u, parent, total] = stack.pop();
      sums[u] = total;
      for (const v of adj[u]) {
        if (v !== parent) stack.push([v, u, total + price[v]]);
      }
    }
    let largest = sums[0];
    let smallest = sums[0];
    for (const total of sums) {
      largest = Math.max(largest, total);
      smallest = Math.min(smallest, total);
    }
    const spread = largest - smallest;
    best = Math.max(best, spread);
  }
  return best;
}
