function minCostConnectPoints(points) {
  const n = points.length;
  const infinity = Number.MAX_SAFE_INTEGER;
  const inTree = new Array(n).fill(false);
  const cheapest = new Array(n).fill(infinity); // cheapest link from the group to each point
  const link = new Array(n).fill(0); // the group point that cheapest link goes to
  cheapest[0] = 0;
  let total = 0;
  let u = 0;
  for (let round = 0; round < n; round++) {
    inTree[u] = true;
    total += cheapest[u];
    let next = -1, best = infinity;
    for (let v = 0; v < n; v++) {
      if (!inTree[v]) {
        const d = Math.abs(points[v][0] - points[u][0]) + Math.abs(points[v][1] - points[u][1]);
        if (d < cheapest[v]) {
          cheapest[v] = d;
          link[v] = u;
        }
        if (cheapest[v] < best) {
          best = cheapest[v];
          next = v;
        }
      }
    }
    u = next;
  }
  return total;
}
