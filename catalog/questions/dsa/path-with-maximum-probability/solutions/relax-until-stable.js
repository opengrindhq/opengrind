function maxProbability(n, edges, succProb, startNode, endNode) {
  const best = new Array(n).fill(0);
  best[startNode] = 1;
  let changed = true;
  while (changed) {
    changed = false;
    edges.forEach(([a, b], i) => {
      const p = succProb[i];
      if (best[a] * p > best[b]) {
        best[b] = best[a] * p;
        changed = true;
      }
      if (best[b] * p > best[a]) {
        best[a] = best[b] * p;
        changed = true;
      }
    });
  }
  return best[endNode];
}
